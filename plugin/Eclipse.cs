using BepInEx;
using UnityEngine;

namespace JpT.NuclearOption.Fs41Wso
{
    [BepInPlugin("jpt.fs41wso", "FS-41 Eclipse WSO", "0.1.9.1")]
    [BepInDependency("com.nikkorap.blueprinter")]
    [BepInDependency("Aryx_NavalInterceptor1")]
    public sealed class Eclipse : BaseUnityPlugin
    {
        internal static bool Matches(AircraftDefinition definition) =>
            definition && definition.jsonKey == "Aryx_Interceptor1";

        private void Awake() => Fs41Multicrew.Install(this, Config, Logger);

        // Local coordinates of the native rear head and apertures in Eclipse 1.2.5.
        // The same planes serve both rendering and Alt+mouse picking.
        internal static readonly Vector3 Eye = new Vector3(-.001f, .855f, 5.476f);
        internal static readonly int[] ScreenSlots = { 0, 1, 2, 3 };
        internal readonly struct Pane
        {
            internal readonly Vector3 Origin, Width, Up;
            internal Pane(float left, float right, float bottom, float top, float near, float far)
            {
                Origin = new Vector3(left, bottom, near - .003f);
                Width = Vector3.right * (right - left);
                Up = new Vector3(0, top - bottom, far - near);
            }
            internal bool Intersect(Vector3 direction, out Vector2 uv, float margin = 0f)
            {
                uv = default;
                var normal = Vector3.Cross(Width, Up);
                float denom = Vector3.Dot(normal, direction);
                if (denom <= 1e-6f) return false;
                float distance = Vector3.Dot(normal, Origin - Eye) / denom;
                if (distance <= 0f) return false;
                var point = Eye + direction * distance - Origin;
                uv = new Vector2(point.x / Width.x, point.y / Up.y);
                float dx = margin / Width.magnitude, dy = margin / Up.magnitude;
                return uv.x >= -dx && uv.x <= 1f + dx && uv.y >= -dy && uv.y <= 1f + dy;
            }
        }
        internal static readonly Pane[] Panes = {
            new Pane(-.166f, .167f, .586f, .798f, 6.010f, 6.091f),
            new Pane(-.176f, .175f, .322f, .546f, 5.952f, 6.038f),
            new Pane(-.382f, -.235f, .611f, .655f, 6.052f, 6.069f),
            new Pane(.233f, .374f, .550f, .674f, 6.029f, 6.078f)
        };

        internal static Mesh BuildGlass()
        {
            var mesh = new Mesh { name = "Eclipse rear screen glass", subMeshCount = Panes.Length };
            var vertices = new Vector3[4 * Panes.Length];
            var uv = new Vector2[vertices.Length];
            for (int i = 0; i < Panes.Length; ++i)
            {
                var pane = Panes[i];
                for (int j = 0; j < 4; ++j)
                {
                    var local = new Vector2(j & 1, j >> 1);
                    vertices[4*i+j] = pane.Origin + local.x * pane.Width + local.y * pane.Up;
                    uv[4*i+j] = Fs41WsoDisplay.WindowUv(i, local);
                }
            }
            mesh.vertices = vertices;
            mesh.uv = uv;
            for (int i = 0; i < Panes.Length; ++i)
            {
                int k = 4*i;
                mesh.SetTriangles(new[] { k, k+2, k+1, k+1, k+2, k+3 }, i);
            }
            mesh.RecalculateNormals();
            mesh.RecalculateTangents();
            mesh.RecalculateBounds();
            return mesh;
        }
    }
}

