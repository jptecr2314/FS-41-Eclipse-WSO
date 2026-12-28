using UnityEngine;

namespace JpT.NuclearOption.Fs41Wso
{
    internal sealed class Fs41WsoPointer
    {
        private readonly Transform cockpit;
        private readonly Quaternion inverse;
        private readonly Fs41WsoMfdNavigation navigation;
        private bool active, visible;
        private CursorLockMode priorLock;
        private int hover = -1;
        private static readonly string[] Pages = { "Flight", "Tactical", "Stores", "Systems" };

        internal Fs41WsoPointer(Transform tub, Vector3 eye, Quaternion orientation, Fs41WsoMfdNavigation nav)
        {
            cockpit = tub;
            inverse = Quaternion.Inverse(orientation);
            navigation = nav;
        }

        internal bool Update(Camera camera, bool available)
        {
            if (!available || !camera || !cockpit || !Application.isFocused ||
                !(Input.GetKey(KeyCode.LeftAlt) || Input.GetKey(KeyCode.RightAlt)))
            {
                Release();
                return false;
            }
            if (!active)
            {
                priorLock = Cursor.lockState;
                visible = Cursor.visible;
                active = true;
            }
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            var ray = camera.ScreenPointToRay(Input.mousePosition);
            Process(inverse * cockpit.InverseTransformDirection(ray.direction),
                Input.GetMouseButtonDown(0), Input.GetMouseButtonDown(1), Input.mouseScrollDelta.y);
            return true;
        }

        private void Process(Vector3 direction, bool left, bool right, float scroll)
        {
            hover = -1;
            if (right) { navigation.Handle(Fs41WsoMfdKey.Back); return; }
            if (left && Eclipse.Panes[2].Intersect(direction, out var defense))
            {
                var crew = Fs41Multicrew.Instance;
                if (crew && defense.x < .49f) crew.RequestAction(Fs41WsoAction.Flare);
                else if (crew && defense.x > .51f) crew.ToggleJammer();
                return;
            }
            for (int i = 0; i < 2; ++i)
            {
                if (!Eclipse.Panes[i].Intersect(direction, out var uv)) continue;
                if (scroll != 0) navigation.Step(i, scroll < 0 ? -1 : 1);
                float x = uv.x * 600 - 15, y = (1 - uv.y) * 330;
                if (left && y < 296) { navigation.Activate(i, x + 15, y); return; }
                if (x < 0 || x >= 580 || x % 145 >= 135 || y < 296 || y > 322) return;
                hover = (int)(x / 145);
                if (left) navigation.Select(i, hover);
                return;
            }
        }

        internal void Draw()
        {
            if (!active || hover < 0 || Event.current.type != EventType.Repaint) return;
            var p = Event.current.mousePosition;
            GUI.Box(new Rect(p.x + 14, p.y + 12, 98, 26), Pages[hover]);
        }

        internal void Release()
        {
            if (!active) return;
            active = false;
            hover = -1;
            Cursor.lockState = priorLock;
            Cursor.visible = visible;
        }
        internal void Dispose() => Release();
    }
}
