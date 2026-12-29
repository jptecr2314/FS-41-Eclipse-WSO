using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using HarmonyLib;
using TMPro;
using UnityEngine.UI;
using UnityEngine;
using Object = UnityEngine.Object;

namespace JpT.NuclearOption.Fs41Wso
{
    /// <summary>Owns the local operator's instruments for the duration of one seat assignment.</summary>
    internal sealed partial class Fs41WsoDisplay : IDisposable
    {
        private const float KnotsPerMetrePerSecond = 1.9438445f;
        private const float FeetPerMetre = 3.28084f;
        internal const string PanelName = "FS-41 | WSO displays";
        private static readonly string[] PageNames = { "PFD / FLIGHT", "TSD / TACTICAL", "SMS / STORES", "ENGINE / SYSTEMS" };
        private static readonly string[] TabNames = { "FLT", "TAC", "STRS", "SYS" };
        private static readonly AccessTools.FieldRef<TacScreen, TextMeshProUGUI> TacticalClock =
            AccessTools.FieldRefAccess<TacScreen, TextMeshProUGUI>("timeDisplay");
        private readonly Aircraft aircraft;
        private readonly List<Object> resources = new List<Object>();
        internal const int UpperDefault = 0, LowerDefault = 2;
        private readonly int[] pages = { UpperDefault, LowerDefault };
        // Both main displays and the side repeater share the operator's scope.
        private static readonly int[] RangeKm = { 10, 20, 40, 80, 160 };
        private static readonly int[] RangeNm = { 5, 10, 20, 40, 80 };
        private static readonly RectInt RangePlus = new RectInt(330, 221, 38, 25);
        private static readonly RectInt RangeMinus = new RectInt(330, 251, 38, 25);
        private int rangeIndex = 2;
        private GameObject panel;
        private RearMfdCanvas canvas;
        private MeshFilter panelMesh;
        private MeshRenderer panelRenderer;
        private Mesh normalMesh, faultMesh;
        private Material[] normalMaterials, faultMaterials, offMaterials;
        private UnitPart cockpitPart;
        private DisplayState shown;
        private float nextDraw;
        private int focusedScreen = -1, highlightedPage;
        private bool pageOpen;
        private bool disposed;
        private enum DisplayState { Live, Fault, Off }

        private Fs41WsoDisplay(Aircraft aircraft) => this.aircraft = aircraft;

        internal static Fs41WsoDisplay Create(Aircraft aircraft)
        {
            var display = new Fs41WsoDisplay(aircraft);
            try
            {
                display.Load();
                display.Update();
                return display;
            }
            catch (Exception error)
            {
                display.Dispose();
                Debug.LogWarning("FS-41 WSO display could not open: " + error.Message);
                return null;
            }
        }

        private void Load()
        {
            // Both native seats share one non-readable TacScreen mesh. A local
            // overlay covers only the rear apertures while the WSO is seated.
            var screen = aircraft.cockpit.GetComponentsInChildren<MeshRenderer>(true)
                .First(r => r.name == "TacScreen" && r.sharedMaterial);
            cockpitPart = aircraft.cockpit;
            navLights = aircraft.GetComponentInChildren<NavLights>(true);
            panel = new GameObject(PanelName) { layer = screen.gameObject.layer };
            panel.transform.SetParent(screen.transform, false);
            panel.transform.SetPositionAndRotation(aircraft.transform.position, aircraft.transform.rotation);
            panelMesh = panel.AddComponent<MeshFilter>();
            normalMesh = Eclipse.BuildGlass();
            resources.Add(normalMesh);
            panelMesh.sharedMesh = normalMesh;
            panelRenderer = panel.AddComponent<MeshRenderer>();
            panelRenderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            panelRenderer.receiveShadows = false;
            var off = PoweredOffMaterial(screen.sharedMaterial);
            offMaterials = new[] { off, off, off, off };

            var font = InstrumentFont(aircraft);
            canvas = new RearMfdCanvas(font);
            var liveScreen = ScreenMaterial(offMaterials[0], canvas.Texture);
            normalMaterials = ReplaceScreenMaterials(liveScreen);
            SetScreens(DisplayState.Live, normalMaterials, normalMesh);
        }

        internal static TMP_FontAsset InstrumentFont(Aircraft aircraft)
        {
            var tacticalScreen = aircraft.GetComponentInChildren<TacScreen>(true);
            if (!tacticalScreen && GameAssets.i && GameAssets.i.tacScreen)
                tacticalScreen = GameAssets.i.tacScreen.GetComponentInChildren<TacScreen>(true);
            var clock = tacticalScreen ? TacticalClock(tacticalScreen) : null;
            var font = clock && clock.font ? clock.font : TMP_Settings.defaultFontAsset;
            if (!font) throw new InvalidOperationException("The native instrument font is missing.");
            return font;
        }

        private Material PoweredOffMaterial(Material screen)
        {
            var off = new Material(screen) { name = "FS-41 rear display powered off" };
            resources.Add(off);
            foreach (string property in new[] { "_BaseMap", "_MainTex", "_EmissionMap" })
                if (off.HasProperty(property)) off.SetTexture(property, null);
            foreach (string property in new[] { "_BaseColor", "_Color", "_EmissionColor" })
                if (off.HasProperty(property)) off.SetColor(property, Color.black);
            off.DisableKeyword("_EMISSION");
            return off;
        }

        private Material ScreenMaterial(Material source, Texture texture)
        {
            var material = new Material(source) { name = "FS-41 rear instrument screen" };
            resources.Add(material);
            SetScreenMap(material.HasProperty("_BaseMap") ? "_BaseMap" : "_MainTex");
            if (material.HasProperty("_BaseColor")) material.SetColor("_BaseColor", Color.white);
            if (material.HasProperty("_EmissionMap"))
            {
                SetScreenMap("_EmissionMap");
                material.SetColor("_EmissionColor", new Color(.74f, .74f, .74f));
                material.EnableKeyword("_EMISSION");
            }
            return material;

            void SetScreenMap(string property)
            {
                material.SetTexture(property, texture);
                material.SetTextureScale(property, Vector2.one);
                material.SetTextureOffset(property, Vector2.zero);
            }
        }

        internal static Vector2 WindowUv(int screen, Vector2 uv) => RearMfdCanvas.WindowUv(screen, uv);

        internal void Update()
        {
            if (disposed || !aircraft || !panel) return;
            var bus = aircraft.GetPowerSupply();
            if (bus && bus.GetPowerAvailable() <= .001f && bus.GetCharge() <= .001f)
            {
                PowerOff();
                return;
            }
            if (aircraft.pilots.Length > 1 && aircraft.pilots[1] && aircraft.pilots[1].ejected)
            {
                PowerOff();
                return;
            }
            if (!cockpitPart || cockpitPart.IsDetached() || aircraft.disabled)
            {
                ShowInstrumentFault();
                return;
            }
            if (shown != DisplayState.Live)
            {
                SetScreens(DisplayState.Live, normalMaterials, normalMesh);
                nextDraw = 0f;
            }
            float now = Time.unscaledTime;
            if (now < nextDraw) return;
            nextDraw = now + .1f;
            UpdateScope();
            canvas.Begin();
            for (int screen = 0; screen < pages.Length; screen++)
                DrawPage(screen, pages[screen]);
            DrawStatus();
            canvas.Screen(3, new RectInt(0, 0, 315, 330));
            canvas.Text(21, 5, 270, 36, "TAC / " + RadarState(), 26, canvas.Green);
            DrawTactical(true);
            canvas.Commit();
        }

        private Material[] ReplaceScreenMaterials(Material glass)
        {
            var materials = (Material[])offMaterials.Clone();
            foreach (int slot in Eclipse.ScreenSlots) materials[slot] = glass;
            return materials;
        }

        private void ShowInstrumentFault()
        {
            if (shown == DisplayState.Fault || !GameAssets.i || !GameAssets.i.BSOD) return;
            if (!faultMesh)
            {
                // The live UVs address separate windows of an atlas. Each
                // screen needs full-range UVs for the stock fault material.
                faultMesh = Object.Instantiate(normalMesh);
                resources.Add(faultMesh);
                var uv = faultMesh.uv;
                for (int screen = 0; screen < Eclipse.ScreenSlots.Length; screen++)
                {
                    Vector2 origin = WindowUv(screen, Vector2.zero);
                    Vector2 extent = WindowUv(screen, Vector2.one) - origin;
                    int submesh = Eclipse.ScreenSlots[screen];
                    foreach (int index in faultMesh.GetTriangles(submesh).Distinct())
                    {
                        Vector2 point = uv[index] - origin;
                        uv[index] = new Vector2(point.x / extent.x, point.y / extent.y);
                    }
                }
                faultMesh.uv = uv;
                faultMaterials = ReplaceScreenMaterials(GameAssets.i.BSOD);
            }
            SetScreens(DisplayState.Fault, faultMaterials, faultMesh);
        }

        internal void PowerOff()
        {
            if (!disposed && panel && shown != DisplayState.Off)
                SetScreens(DisplayState.Off, offMaterials, normalMesh);
        }

        private void SetScreens(DisplayState state, Material[] materials, Mesh mesh)
        {
            panelMesh.sharedMesh = mesh;
            panelRenderer.sharedMaterials = materials;
            shown = state;
        }

        internal bool Interactive => !disposed && panel && shown == DisplayState.Live &&
            normalMesh && normalMesh.subMeshCount == 4 && normalMesh.GetIndexCount(3) > 0;

        internal void SetPage(int screen, int page)
        {
            if ((uint)screen >= pages.Length || (uint)page >= PageNames.Length || pages[screen] == page) return;
            pages[screen] = page;
            nextDraw = 0f;
        }

        internal void SetNavigation(int screen, int page, bool open)
        {
            if (focusedScreen == screen && highlightedPage == page && pageOpen == open) return;
            focusedScreen = screen;
            highlightedPage = page;
            pageOpen = open;
            nextDraw = 0f;
        }

        private void DrawStatus()
        {
            canvas.Screen(2);
            var cm = aircraft.countermeasureManager;
            string flares = cm != null && cm.TryGetFlareEjector(out var bank) && bank ? bank.GetAmmo().ToString(CultureInfo.InvariantCulture) : "N/A";
            string ecm = aircraft.GetECMIntensity() > .001f ? "ON" :
                Fs41WsoControls.CanUseCountermeasure(aircraft, Fs41WsoAction.JammerOn) ? "RDY" : "OFF";
            string selected = Fs41WsoView.DefenseName;
            bool flr = selected == "FLR", jam = selected == "ECM";
            canvas.Text(16, 5, 275, 44, flr ? "[FLARES]" : "FLARES", 32, flr ? canvas.Green : canvas.Dim, RearMfdCanvas.Align.Center);
            canvas.Text(312, 5, 272, 44, jam ? "[JAMMER]" : "JAMMER", 32, jam ? canvas.Green : canvas.Dim, RearMfdCanvas.Align.Center);
            canvas.Line(300, 11, 300, selected == "CHF" ? 45 : 133, canvas.Rule, 3f);
            if (selected == "CHF")
                canvas.Text(209, 52, 182, 44, "[CHF]", 28, canvas.Green, RearMfdCanvas.Align.Center);
            canvas.Text(16, 52, 275, 80, flares, 52, flares == "0" ? canvas.Amber : RearMfdCanvas.White, RearMfdCanvas.Align.Center);
            canvas.Text(312, 52, 272, 80, ecm, 52, ecm == "ON" ? canvas.Amber : canvas.Green, RearMfdCanvas.Align.Center);
        }

        private void DrawPage(int screen, int page)
        {
            canvas.Screen(screen);
            bool focused = screen == focusedScreen;
            if (page == 1) DrawTactical(screen: screen);
            else DrawStandardPage(screen, page, focused);
            DrawTabs(page, focused);
        }

        private void DrawStandardPage(int screen, int page, bool focused)
        {
            canvas.Text(16, 8, 372, 29, PageNames[page], 24, canvas.Green);
            if (focused) canvas.Box(388, 6, 195, 30, canvas.Green);
            canvas.Text(391, 8, 184, 26, focused ? (pageOpen ? "ACTIVE" : "SELECT") : "LIVE",
                17, focused ? canvas.Green : canvas.Dim, RearMfdCanvas.Align.Right);
            canvas.Line(14, 39, 586, 39, canvas.Dim);
            switch (page)
            {
                case 0: DrawFlight(screen); break;
                case 2: DrawStores(); break;
                case 3: DrawSystems(); break;
            }
        }

        private void DrawTabs(int page, bool focused)
        {
            canvas.Line(14, 288, 586, 288, canvas.Dim);
            for (int tab = 0; tab < TabNames.Length; tab++)
            {
                int x = 15 + 145 * tab;
                bool cursor = focused && !pageOpen && tab == highlightedPage;
                canvas.Fill(x, 296, 135, 26, cursor ? canvas.Green : RearMfdCanvas.Rail);
                canvas.Box(x, 296, 135, 26, tab == page || cursor ? canvas.Green : canvas.Rule);
                canvas.Text(x + 2, 296, 131, 26, TabNames[tab], 17,
                    cursor ? RearMfdCanvas.Black : tab == page ? canvas.Green : canvas.Dim, RearMfdCanvas.Align.Center);
            }
        }

        private void DrawFlight(int screen)
        {
            bool metric = PlayerSettings.unitSystem == PlayerSettings.UnitSystem.Metric;
            var body = aircraft.CockpitRB();
            var velocity = body ? body.velocity : Vector3.zero;
            float heightScale = metric ? 1f : FeetPerMetre;
            Tape(14, true, "SPD", metric ? "KM/H" : "KT",
                aircraft.speed * (metric ? 3.6f : KnotsPerMetrePerSecond), metric ? 50 : 20);
            Tape(494, false, "ALT", metric ? "M MSL" : "FT MSL",
                (float)aircraft.GlobalPosition().y * heightScale, metric ? 200 : 500);

            canvas.Box(115, 50, 370, 195, canvas.Rule);
            canvas.Screen(screen, new RectInt(116, 51, 368, 193));
            var attitude = aircraft.transform.eulerAngles;
            float pitch = -Mathf.DeltaAngle(0f, attitude.x);
            float roll = Mathf.DeltaAngle(0f, attitude.z) * Mathf.Deg2Rad;
            var right = new Vector2(Mathf.Cos(roll), Mathf.Sin(roll));
            var down = new Vector2(-right.y, right.x);
            right.x *= canvas.UnitX;
            down.x *= canvas.UnitX;
            var center = new Vector2(300, 150);
            for (int mark = -90; mark <= 90; mark += 5)
            {
                if (Mathf.Abs(mark - pitch) > 35f) continue;
                var slot = center + down * (pitch - mark) * 4.2f;
                float length = mark == 0 ? 300 : mark % 10 == 0 ? 58 : 29;
                canvas.Line(slot - right * length, slot + right * length, mark == 0 ? canvas.Green : canvas.Dim);
            }
            canvas.Line(238, 150, 277, 150, RearMfdCanvas.White, 2f);
            canvas.Line(323, 150, 362, 150, RearMfdCanvas.White, 2f);
            int halfWidth = Mathf.RoundToInt(5 * canvas.UnitX);
            canvas.Box(300 - halfWidth, 145, 2 * halfWidth, 10, RearMfdCanvas.White);
            canvas.Screen(screen);

            Readout(14, 250, 160, "RA", Number(aircraft.radarAlt * heightScale) + (metric ? " M" : " FT"));
            Readout(184, 250, 158, "HDG", Bearing(aircraft.transform.eulerAngles.y));
            Readout(351, 250, 234, "V/S", Number(velocity.y * (metric ? 1f : FeetPerMetre * 60f), "+0;-0;0") +
                (metric ? " M/S" : " FT/MIN"));
        }

        private void Tape(int x, bool speed, string label, string unit, float value, int step)
        {
            const int mid = 163;
            int edge = speed ? x + 90 : x + 1;
            int inward = speed ? -1 : 1;
            canvas.Text(x, 46, 92, 27, label, 22, canvas.Green, RearMfdCanvas.Align.Center);
            canvas.Text(x, 72, 92, 21, unit, 15, canvas.Dim, RearMfdCanvas.Align.Center);
            canvas.Line(edge, 97, edge, 236, canvas.Dim);
            if (float.IsFinite(value))
            {
                int start = Mathf.FloorToInt(value / step) - 2;
                for (int tick = start; tick <= start + 5; tick++)
                {
                    int number = tick * step;
                    int y = mid - Mathf.RoundToInt(29f * (number - value) / step);
                    if (y < 103 || y > 230 || Mathf.Abs(y - mid) < 22 || speed && number < 0) continue;
                    canvas.Line(edge, y, edge + 12 * inward, y, canvas.Dim);
                    canvas.Text(x + (speed ? 3 : 18), y - 10, 70, 20,
                        number.ToString(CultureInfo.InvariantCulture), 16, canvas.Dim, RearMfdCanvas.Align.Center);
                }
            }
            canvas.Fill(x, mid - 15, 92, 30, RearMfdCanvas.Black);
            canvas.Box(x, mid - 15, 92, 30, canvas.Green);
            canvas.Text(x + 2, mid - 15, 88, 30, Number(value), 24, RearMfdCanvas.White, RearMfdCanvas.Align.Center);
        }

        private void DrawRangeKey(RectInt key, bool plus, bool available)
        {
            var ink = available ? canvas.Green : canvas.Rule;
            canvas.Fill(key.x, key.y, key.width, key.height, RearMfdCanvas.Rail);
            canvas.Box(key.x, key.y, key.width, key.height, available ? canvas.Dim : canvas.Rule);
            var c = key.center;
            canvas.Line(c.x - 10, c.y, c.x + 10, c.y, ink, 3f);
            if (plus) canvas.Line(c.x, c.y - 8, c.x, c.y + 8, ink, 3f);
        }


        private static RectInt StoreCell(int count, int i)
        {
            int columns = count <= 6 ? 2 : count <= 12 ? 3 : 4;
            int pitch = 576 / columns;
            int row = count <= 6 ? 60 : 45;
            return new RectInt(15 + i % columns * pitch, 100 + i / columns * row, pitch - 6, row - 4);
        }

        internal void Activate(int screen, float x, float y)
        {
            if (!Interactive || !aircraft || (uint)screen >= pages.Length) return;
            if (pages[screen] == 1)
            {
                var point = Vector2Int.FloorToInt(new Vector2(x, y));
                if (RangePlus.Contains(point) && rangeIndex < RangeKm.Length - 1) rangeIndex++;
                else if (RangeMinus.Contains(point) && rangeIndex > 0) rangeIndex--;
                else return;
                nextDraw = 0f;
                return;
            }
            if (pages[screen] != 2) return;
            if (x >= 416 && x < 585 && y >= 50 && y < 91)
            {
                Fs41WsoView.ReleaseStore(aircraft);
                return;
            }
            int count = Mathf.Min(aircraft.weaponStations?.Count ?? 0, 16);
            for (int i = 0; i < count; i++)
                if (StoreCell(count, i).Contains(new Vector2Int((int)x, (int)y)))
                {
                    Fs41WsoView.SelectStore(aircraft.weaponStations[i]);
                    return;
                }
        }

        private void DrawStores()
        {
            var current = aircraft.weaponManager ? aircraft.weaponManager.currentWeaponStation : null;
            canvas.Box(15, 50, 570, 41, canvas.Rule);
            canvas.Text(22, 52, 387, 37, current?.WeaponInfo ? current.WeaponInfo.weaponName.ToUpperInvariant() : "NO STATION",
                23, RearMfdCanvas.White);
            bool safe = current == null || current.SafetyIsOn(aircraft);
            bool ready = Fs41WsoView.CanRelease(aircraft, current);
            canvas.Box(416, 50, 169, 41, ready ? canvas.Green : canvas.Rule);
            canvas.Text(416, 52, 160, 37, !Fs41WsoControls.CanSelectStation(current) ? "PILOT" :
                safe ? "SAFE" : ready ? "RELEASE" : "WAIT", 21,
                ready ? canvas.Green : canvas.Dim, RearMfdCanvas.Align.Right);

            var stations = aircraft.weaponStations;
            int count = Mathf.Min(stations?.Count ?? 0, 16);
            if (count == 0) canvas.Text(23, 109, 530, 34, "NO STORES LOADED", 21, canvas.Dim);
            for (int i = 0; i < count; i++)
            {
                var station = stations[i];
                if (station == null) continue;
                var cell = StoreCell(count, i);
                int x = cell.x, y = cell.y, pitch = cell.width + 6, row = cell.height + 4;
                int title = row == 60 ? 24 : 17;
                bool active = station == current;
                Color32 tint = active ? canvas.Green : canvas.Dim;
                if (active) canvas.Fill(x, y, pitch - 6, row - 4, RearMfdCanvas.Rail);
                canvas.Box(x, y, pitch - 6, row - 4, active ? canvas.Green : canvas.Rule);
                canvas.Text(x + 6, y + 1, pitch - 66, title, "STA " + station.Number.ToString("00"), title - 3, tint);
                canvas.Text(x + pitch - 59, y + 1, 47, title, station.GetAmmoReadout(), title - 2,
                    station.Ammo > 0 ? RearMfdCanvas.White : canvas.Amber, RearMfdCanvas.Align.Right);
                canvas.Text(x + 6, y + title + 1, pitch - 18, row - title - 7,
                    station.WeaponInfo ? station.WeaponInfo.weaponName.ToUpperInvariant() : "EMPTY",
                    row == 60 ? 23 : 17, active ? RearMfdCanvas.White : canvas.Green);
            }
        }

        private void DrawSystems()
        {
            for (int i = 0; i < 2; i++) Engine(i, 94 + 164 * i);
            canvas.Line(176, 54, 176, 223, canvas.Rule);
            canvas.Line(339, 54, 339, 223, canvas.Rule);
            canvas.Text(354, 54, 228, 26, "SYSTEM STATUS", 19, canvas.Green);
            string gear = aircraft.gearState == LandingGear.GearState.LockedRetracted ? "UP" :
                aircraft.gearState == LandingGear.GearState.LockedExtended ? "DOWN" : "TRANSIT";
            Readout(353, 83, 230, "RADAR", RadarState());
            Readout(353, 113, 230, "FCS", aircraft.flightAssist ? "ASSIST" : "MAN");
            Readout(353, 143, 230, "GEAR", gear);
            var power = aircraft.GetPowerSupply();
            Readout(353, 173, 230, "POWER", power ? Percent(power.GetCharge()) : "--");
            var countermeasures = aircraft.countermeasureManager;
            Readout(353, 203, 230, "FLARES", countermeasures != null && countermeasures.TryGetFlareEjector(out var flares) && flares
                ? flares.GetAmmo().ToString(CultureInfo.InvariantCulture) : "--");

            canvas.Line(16, 237, 584, 237, canvas.Dim);
            float fuel = aircraft.NetworkfuelLevel;
            canvas.Text(17, 242, 227, 38, "FUEL " + Number(aircraft.GetFuelQuantity()) + " KG", 22, canvas.Green);
            canvas.Box(245, 252, 266, 17, canvas.Dim);
            int fill = Mathf.RoundToInt(260 * Mathf.Clamp01(fuel));
            canvas.Fill(248, 255, fill, 11, canvas.Green);
            for (int tick = 1; tick < 10; tick++)
                canvas.Line(248 + 26 * tick, 254, 248 + 26 * tick, 267, canvas.Rule);
            canvas.Text(516, 243, 66, 35, Percent(fuel), 19, RearMfdCanvas.White, RearMfdCanvas.Align.Right);
        }

        private void Engine(int index, int x)
        {
            // Eclipse uses the same engineStates list as Aircraft.GetCombinedJetEngineRPMRatio.
            var engines = aircraft.engineStates != null && aircraft.engineStates.Count != 0
                ? aircraft.engineStates : aircraft.engines;
            var engine = engines != null && index < engines.Count ? engines[index] : null;
            if (engines != null && engines.Count == 2 && engines[0]?.transform && engines[1]?.transform &&
                aircraft.transform.InverseTransformPoint(engines[0].transform.position).x >
                aircraft.transform.InverseTransformPoint(engines[1].transform.position).x)
                engine = engines[1 - index];
            if (engine is Object unityEngine && !unityEngine) engine = null;
            float ratio = engine != null ? engine.GetRPMRatio() : float.NaN;
            var jet = engine as Turbojet;
            Color32 tint = jet && jet.engineFire ? canvas.Red : canvas.Green;
            canvas.Text(x - 67, 54, 134, 25, index == 0 ? "ENG L" : "ENG R", 19, canvas.Green, RearMfdCanvas.Align.Center);
            canvas.Arc(x, 134, 46, -130, 130, canvas.Rule, 5f);
            if (float.IsFinite(ratio)) canvas.Arc(x, 134, 46, -130, -130 + 260 * Mathf.Clamp01(ratio), tint, 5f);
            canvas.Text(x - 40, 104, 80, 20, "RPM", 15, canvas.Dim, RearMfdCanvas.Align.Center);
            canvas.Text(x - 49, 124, 98, 38, Percent(ratio), 29, RearMfdCanvas.White, RearMfdCanvas.Align.Center);
            Readout(x - 68, 188, 136, "THR", engine != null ? Number(engine.GetThrust() / 1000f, "0.0") + " KN" : "--");
            if (jet && jet.engineFire)
                canvas.Text(x - 63, 213, 126, 20, "FIRE", 18, tint, RearMfdCanvas.Align.Center);
        }

        private void Readout(int x, int y, int width, string label, string value)
        {
            int labelWidth = label.Length <= 3 ? width / 3 : width / 2 + 6;
            canvas.Box(x, y, width, 26, canvas.Rule);
            canvas.Text(x + 4, y, labelWidth - 7, 26, label, 16, canvas.Green);
            canvas.Text(x + labelWidth, y, width - labelWidth - 5, 26, value, 17, RearMfdCanvas.White, RearMfdCanvas.Align.Right);
        }

        private string RadarState() => Fs41WsoControls.RadarLabel(aircraft);

        private static string Bearing(float angle) =>
            (Mathf.RoundToInt(Mathf.Repeat(angle, 360f)) % 360).ToString("000", CultureInfo.InvariantCulture);

        private static string Percent(float ratio) => float.IsFinite(ratio) ? Number(ratio * 100f) + "%" : "--";

        private static string Number(float value, string format = "0") =>
            float.IsFinite(value) ? value.ToString(format, CultureInfo.InvariantCulture) : "--";

        public void Dispose()
        {
            if (disposed) return;
            disposed = true;
            BindRadar(null);
            if (panel) { panel.SetActive(false); panel.transform.SetParent(null, false); Object.Destroy(panel); }
            canvas?.Dispose();
            foreach (var resource in resources)
                if (resource) Object.Destroy(resource);
            resources.Clear();
        }
    }

    // Adapted from the FS-20E's retained, clipped uGUI instrument compositor.
    internal sealed class RearMfdCanvas : IDisposable
    {
        // Two columns preserve native glass proportions and keep the atlas below the main target.
        private const int Width = 600, Height = 720, PageHeight = 330,
            StatusTop = 416, StatusHeight = 144, Layer = 5; // Unity UI. Cold Front URP excludes layer 30, even for camera.Render().
        private const float UpperHeight = 409f, LowerHeight = 410f, RepeaterHeight = 192.5f;
        internal float UnitX { get; private set; }
        internal static readonly Color32 Black = new Color32(2, 7, 4, 255);
        internal static readonly Color32 Rail = new Color32(8, 22, 12, 255);
        internal static readonly Color32 White = new Color32(221, 238, 217, 255);
        internal readonly Color32 Green, Dim, Rule, Amber, Red;
        internal RenderTexture Texture { get; }
        private static int slot;
        private readonly GameObject rig;
        private readonly Camera camera;
        private readonly TMP_FontAsset font;
        private readonly RectTransform[] windows = new RectTransform[4];
        private readonly Dictionary<(int, RectInt), Group> groups = new Dictionary<(int, RectInt), Group>();
        private Group group;

        internal enum Align { Left, Center, Right }

        private sealed class Group
        {
            internal RectInt Bounds;
            internal RectTransform Fills, Strokes, Texts;
            internal readonly List<Image> Images = new List<Image>();
            internal readonly List<RearMfdStroke> Lines = new List<RearMfdStroke>();
            internal readonly List<TextMeshProUGUI> Labels = new List<TextMeshProUGUI>();
            internal int ImageCount, LineCount, LabelCount;

            internal void Begin() => ImageCount = LineCount = LabelCount = 0;

            internal void End()
            {
                HideUnused(Images, ImageCount);
                HideUnused(Lines, LineCount);
                HideUnused(Labels, LabelCount);
            }

            private static void HideUnused<T>(List<T> widgets, int active) where T : Component
            {
                for (int i = active; i < widgets.Count; i++) widgets[i].gameObject.SetActive(false);
            }
        }

        internal RearMfdCanvas(TMP_FontAsset nativeFont)
        {
            font = nativeFont;
            var theme = global::NuclearOption.UIStyleSystem.ThemeManager.Active?.ColorTheme;
            Green = theme != null ? Tint(theme.AllClear, new Color32(140, 255, 89, 255)) : new Color32(140, 255, 89, 255);
            Amber = theme != null ? Tint(theme.Warning, new Color32(255, 183, 48, 255)) : new Color32(255, 183, 48, 255);
            Red = theme != null ? Tint(theme.Alert, new Color32(255, 75, 40, 255)) : new Color32(255, 75, 40, 255);
            Dim = Color32.Lerp(Black, Green, .77f);
            Rule = Color32.Lerp(Black, Green, .38f);

            rig = new GameObject("FS-41 WSO instrument compositor");
            var root = Rect("Rear instrument windows", rig.transform);
            root.sizeDelta = new Vector2(2 * Width, Height);
            root.position = new Vector3(-20000, -20000, 40000 + 20 * (slot++ % 2048));
            var sheet = root.gameObject.AddComponent<Canvas>();
            sheet.renderMode = RenderMode.WorldSpace;
            windows[0] = Rect("Upper MFD", root);
            windows[1] = Rect("Lower MFD", root);
            windows[2] = Rect("Status repeater", root);
            windows[3] = Rect("Radar scope", root);
            foreach (var window in windows) window.sizeDelta = new Vector2(Width, PageHeight);
            windows[2].sizeDelta = new Vector2(Width, StatusHeight);
            for (int i = 0; i < windows.Length; i++)
            {
                var (top, height) = Aperture(i);
                windows[i].anchoredPosition = new Vector2((i % 2) * Width, -top);
                windows[i].localScale = new Vector3(1f, height / windows[i].sizeDelta.y, 1f);
            }

            int scale = AtlasScale();
            Texture = new RenderTexture(15 * scale, 9 * scale, 24, RenderTextureFormat.ARGB32)
            {
                name = "FS-41 rear MFDs / native SDF",
                filterMode = FilterMode.Trilinear,
                anisoLevel = 4,
                mipMapBias = .10f,
                wrapMode = TextureWrapMode.Clamp,
                useMipMap = true,
                autoGenerateMips = false
            };
            Texture.Create();
            var eye = new GameObject("FS-41 private instrument camera");
            eye.transform.SetParent(rig.transform, false);
            eye.transform.position = root.position + new Vector3(Width, -Height * .5f, -5f);
            camera = eye.AddComponent<Camera>();
            camera.orthographic = true;
            camera.orthographicSize = Height * .5f;
            camera.nearClipPlane = .1f;
            camera.farClipPlane = 10f;
            camera.cullingMask = 1 << Layer;
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = Black;
            camera.targetTexture = Texture;
            camera.aspect = (float)Texture.width / Texture.height;
            camera.allowHDR = false;
            camera.allowMSAA = false;
            camera.enabled = false;
            sheet.worldCamera = camera;
        }

        private static Color32 Tint(Color color, Color32 fallback) => color.r + color.g + color.b < .05f ? fallback :
            (Color32)new Color(color.r, color.g, color.b, 1f);

        private static (float top, float height) Aperture(int screen) => screen switch
            {
                0 => (0f, (float)UpperHeight),
                1 => (0f, LowerHeight),
                2 => ((float)StatusTop, RepeaterHeight),
                _ => ((float)StatusTop, 297.9f)
            };

        internal static Vector2 WindowUv(int screen, Vector2 uv)
        {
            var (top, height) = Aperture(screen);
            return new Vector2(((screen % 2) + (screen == 3 ? uv.x * .525f : uv.x)) * .5f, 1f - (top + (1f - uv.y) * height) / Height);
        }

        internal void Begin()
        {
            foreach (var entry in groups.Values) entry.Begin();
        }

        internal void Screen(int screen, RectInt? clip = null)
        {
            UnitX = windows[screen].localScale.y;
            var bounds = clip ?? new RectInt(0, 0, Width, screen == 2 ? StatusHeight : PageHeight);
            if (groups.TryGetValue((screen, bounds), out group)) return;
            var root = Rect("Instrument aperture", windows[screen]);
            root.anchoredPosition = new Vector2(bounds.x, -bounds.y);
            root.sizeDelta = new Vector2(bounds.width, bounds.height);
            root.gameObject.AddComponent<RectMask2D>();
            group = new Group { Bounds = bounds, Fills = Rect("Fills", root), Strokes = Rect("Strokes", root), Texts = Rect("Readouts", root) };
            groups.Add((screen, bounds), group);
        }

        // Cold Front shares render targets with the main camera. An oversized
        // auxiliary pass can break the sky pass for the rest of the session.
        // Fit the four apertures inside the render budget of the main camera.
        private static int AtlasScale() => Mathf.Clamp(Mathf.Min(
            UnityEngine.Screen.width / 15, UnityEngine.Screen.height / 9), 1, 128);

        internal void Commit()
        {
            foreach (var entry in groups.Values) entry.End();
            int scale = AtlasScale();
            if (Texture.height != 9 * scale)
            {
                // Keep the same texture instance referenced by the screen materials.
                camera.targetTexture = null;
                Texture.Release();
                Texture.width = 15 * scale;
                Texture.height = 9 * scale;
                Texture.Create();
                camera.targetTexture = Texture;
            }
            Canvas.ForceUpdateCanvases();
            camera.Render();
            // URP may leave the lower levels stale for a manually rendered
            // world-space UI camera. Filter the completed frame once per update.
            Texture.GenerateMips();
        }

        private static RectTransform Rect(string name, Transform parent)
        {
            var child = new GameObject(name, typeof(RectTransform)) { layer = Layer };
            child.transform.SetParent(parent, false);
            var rect = (RectTransform)child.transform;
            rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(0f, 1f);
            return rect;
        }

        private static T Widget<T>(List<T> cache, int index, string name, RectTransform owner) where T : Graphic
        {
            if (index < cache.Count) return cache[index];
            var rect = Rect(name, owner);
            rect.gameObject.AddComponent<CanvasRenderer>();
            var widget = rect.gameObject.AddComponent<T>();
            widget.raycastTarget = false;
            cache.Add(widget);
            return widget;
        }

        private void Place(RectTransform rect, float x, float y, float w, float h)
        {
            rect.anchoredPosition = new Vector2(x - group.Bounds.x, group.Bounds.y - y);
            rect.sizeDelta = new Vector2(w, h);
            if (!rect.gameObject.activeSelf) rect.gameObject.SetActive(true);
        }

        internal void Text(float x, float y, float w, float h, string value, float size, Color32 color, Align align = Align.Left)
        {
            bool initialize = group.LabelCount == group.Labels.Count;
            var label = Widget(group.Labels, group.LabelCount++, "Native instrument label", group.Texts);
            if (initialize)
            {
                label.font = font;
                label.enableWordWrapping = false;
                label.enableAutoSizing = true;
                label.enableKerning = false;
                label.richText = false;
                label.overflowMode = TextOverflowModes.Ellipsis;
            }
            // Restore square glyph metrics inside each scaled layout. Expand
            // in local space so TMP still fits text to the exact same cell.
            label.rectTransform.localScale = new Vector3(UnitX, 1f, 1f);
            Place(label.rectTransform, x, y - 1f, w / UnitX, h + 2f);
            size = Mathf.Min(h + 1, size * (UnitX < .75f ? 1.58f : 1.33f));
            label.fontSizeMin = .48f * size;
            label.fontSizeMax = size;
            label.fontSize = size;
            label.color = color;
            label.alignment = align == Align.Center ? TextAlignmentOptions.Midline :
                align == Align.Right ? TextAlignmentOptions.MidlineRight : TextAlignmentOptions.MidlineLeft;
            if (label.text != value) label.text = value;
        }

        internal void Fill(int x, int y, int w, int h, Color32 color)
        {
            if (w <= 0 || h <= 0) return;
            var image = Widget(group.Images, group.ImageCount++, "Instrument fill", group.Fills);
            Place(image.rectTransform, x, y, w, h);
            image.color = color;
        }

        internal void Box(int x, int y, int w, int h, Color32 color)
        {
            Fill(x, y, w, 1, color);
            Fill(x, y + h - 1, w, 1, color);
            Fill(x, y, 1, h, color);
            Fill(x + w - 1, y, 1, h, color);
        }

        private RearMfdStroke Stroke(Color32 color, float thickness)
        {
            var stroke = Widget(group.Lines, group.LineCount++, "Instrument vector", group.Strokes);
            var bounds = group.Bounds;
            Place(stroke.rectTransform, bounds.x, bounds.y, bounds.width, bounds.height);
            stroke.color = color;
            stroke.Origin = bounds.position;
            stroke.UnitX = UnitX;
            stroke.Thickness = thickness;
            return stroke;
        }

        internal void Line(Vector2 a, Vector2 b, Color32 color, float thickness = 1.25f) => Stroke(color, thickness).Line(a, b);

        internal void Line(float x, float y, float u, float v, Color32 color, float thickness = 1.25f) =>
            Line(new Vector2(x, y), new Vector2(u, v), color, thickness);

        internal void Arc(float x, float y, float radius, float from, float to, Color32 color, float thickness = 1.25f) =>
            Stroke(color, thickness).Arc(new Vector2(x, y), radius, from, to);

        internal void Sector(Vector2 center, float radius, float from, float to, Color32 color) =>
            Stroke(color, 0).Arc(center, radius, from, to, RearMfdStroke.Shape.Sector);

        internal void Ticks(Vector2 center, float radius, Color32 color) =>
            Stroke(color, 1.5f).Arc(center, radius, 0, 360, RearMfdStroke.Shape.Ticks);

        public void Dispose()
        {
            if (camera) camera.targetTexture = null;
            if (rig) { rig.SetActive(false); Object.Destroy(rig); }
            if (Texture) { Texture.Release(); Object.Destroy(Texture); }
        }
    }

    internal sealed class RearMfdStroke : MaskableGraphic
    {
        internal Vector2 Origin;
        internal float UnitX;
        internal float Thickness;
        private Vector2 start, end;
        private float radius, fromAngle, toAngle;
        internal enum Shape { Line, Arc, Sector, Ticks }
        private Shape shape;

        internal void Line(Vector2 a, Vector2 b)
        {
            start = a;
            end = b;
            shape = Shape.Line;
            SetVerticesDirty();
        }

        internal void Arc(Vector2 center, float r, float from, float to, Shape mode = Shape.Arc)
        {
            start = center;
            radius = r;
            fromAngle = from;
            toAngle = to;
            shape = mode;
            SetVerticesDirty();
        }

        protected override void OnPopulateMesh(VertexHelper mesh)
        {
            mesh.Clear();
            bool curved = shape != Shape.Line;
            int count = curved ? Mathf.Max(1, Mathf.CeilToInt(Mathf.Abs(toAngle - fromAngle) / 3f)) : 1;
            Vector2 previous = curved ? Polar(fromAngle) : start;
            var solid = (Color32)color;
            var clear = solid;
            clear.a = 0;
            float half = Thickness * .5f;
            if (shape == Shape.Ticks)
            {
                // One retained graphic for the whole azimuth scale.
                for (int i = 0; i < 72; i++)
                {
                    bool major = i % 6 == 0;
                    var a = Polar(i * 5);
                    var b = start + (a - start) * (1 + (major ? 5f : i % 2 == 0 ? 4f : 2f) / radius);
                    var dir = (b - a).normalized;
                    var normal = new Vector2(-dir.y, dir.x);
                    float h = major ? 1.25f : half;
                    Strip(mesh, a, b, normal, -h, h, solid, solid);
                }
                return;
            }
            if (shape == Shape.Sector)
            {
                mesh.AddVert(Point(start), solid, Vector2.zero);
                for (int i = 0; i <= count; i++)
                {
                    mesh.AddVert(Point(Polar(Mathf.Lerp(fromAngle, toAngle, (float)i / count))), clear, Vector2.zero);
                    if (i > 0) mesh.AddTriangle(0, i, i + 1);
                }
                return;
            }
            for (int i = 1; i <= count; i++)
            {
                Vector2 next = curved ? Polar(Mathf.Lerp(fromAngle, toAngle, (float)i / count)) : end;
                Vector2 direction = (next - previous).normalized;
                var normal = new Vector2(-direction.y, direction.x);
                Strip(mesh, previous, next, normal, -half, half, solid, solid);
                Strip(mesh, previous, next, normal, half, half + .75f, solid, clear);
                Strip(mesh, previous, next, normal, -half - .75f, -half, clear, solid);
                previous = next;
            }
        }

        private Vector2 Polar(float angle)
        {
            float radians = angle * Mathf.Deg2Rad;
            return start + new Vector2(Mathf.Sin(radians) * UnitX, -Mathf.Cos(radians)) * radius;
        }

        private Vector2 Point(Vector2 position) => new Vector2(position.x - Origin.x, Origin.y - position.y);

        private void Strip(VertexHelper mesh, Vector2 a, Vector2 b, Vector2 normal, float inner, float outer,
            Color32 first, Color32 last)
        {
            int index = mesh.currentVertCount;
            mesh.AddVert(Point(a + normal * inner), first, Vector2.zero);
            mesh.AddVert(Point(b + normal * inner), first, Vector2.zero);
            mesh.AddVert(Point(b + normal * outer), last, Vector2.zero);
            mesh.AddVert(Point(a + normal * outer), last, Vector2.zero);
            mesh.AddTriangle(index, index + 1, index + 2);
            mesh.AddTriangle(index + 2, index + 3, index);
        }
    }
}

