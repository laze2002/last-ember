using LastEmber.Simulation;
using UnityEngine;

namespace LastEmber.World
{
    // Add to an empty scene; geometry is built at play time.
    public sealed class SnowfieldView : MonoBehaviour
    {
        [SerializeField] int seed = Snowfield.DefaultSeed;
        Camera view;
        Material material;
        Vector3 dragStart;
        bool dragging;

        void Awake()
        {
            var shader = Shader.Find("Sprites/Default");
            if (shader == null) { Debug.LogError("Snowfield requires the Sprites/Default shader."); enabled = false; return; }
            material = new Material(shader);
            int layer = 0;
            foreach (var shape in Snowfield.Shapes)
            {
                var tile = GameObject.CreatePrimitive(PrimitiveType.Quad);
                tile.name = "Snowfield tile " + layer;
                tile.transform.SetParent(transform, false);
                tile.transform.localPosition = new Vector3(shape.X, shape.Y, -layer * 0.01f);
                tile.transform.localScale = new Vector3(shape.Width, shape.Height, 1);
                Destroy(tile.GetComponent<Collider>());
                var renderer = tile.GetComponent<Renderer>();
                renderer.sharedMaterial = material;
                ColorUtility.TryParseHtmlString(shape.Color, out var color);
                var properties = new MaterialPropertyBlock();
                properties.SetColor("_Color", color);
                renderer.SetPropertyBlock(properties);
                layer++;
            }
            foreach (var site in Snowfield.GenerateResources(seed))
            {
                var tile = GameObject.CreatePrimitive(PrimitiveType.Quad);
                tile.name = site.IsWood ? "Wood resource" : "Coal resource";
                tile.transform.SetParent(transform, false);
                tile.transform.localPosition = new Vector3(site.X, site.Y, -layer++ * 0.01f);
                tile.transform.localScale = new Vector3(2, 2, 1);
                Destroy(tile.GetComponent<Collider>());
                var renderer = tile.GetComponent<Renderer>();
                renderer.sharedMaterial = material;
                var properties = new MaterialPropertyBlock();
                ColorUtility.TryParseHtmlString(site.IsWood ? "#385d50" : "#48545a", out var color);
                properties.SetColor("_Color", color);
                renderer.SetPropertyBlock(properties);
            }
            var cameraObject = new GameObject("Snowfield camera");
            cameraObject.transform.SetParent(transform, false);
            cameraObject.transform.position = new Vector3(0, 0, -10);
            view = cameraObject.AddComponent<Camera>();
            view.orthographic = true;
            view.orthographicSize = Snowfield.InitialZoom;
            view.backgroundColor = new Color(0.32f, 0.42f, 0.45f);
            view.clearFlags = CameraClearFlags.SolidColor;
        }

        void Update()
        {
            if (view == null) return;
            view.orthographicSize = Snowfield.Zoom(view.orthographicSize, Input.mouseScrollDelta.y);
            var position = view.transform.position;
            float speed = view.orthographicSize * Time.unscaledDeltaTime;
            position.x += (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow) ? 1 : 0) * speed;
            position.x -= (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow) ? 1 : 0) * speed;
            position.y += (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow) ? 1 : 0) * speed;
            position.y -= (Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow) ? 1 : 0) * speed;
            if (Input.GetMouseButtonDown(0)) { dragStart = Input.mousePosition; dragging = true; }
            if (Input.GetMouseButtonUp(0)) dragging = false;
            if (dragging)
            {
                Vector3 delta = Input.mousePosition - dragStart;
                float unitsPerPixel = 2 * view.orthographicSize / Mathf.Max(1, Screen.height);
                position.x -= delta.x * unitsPerPixel;
                position.y -= delta.y * unitsPerPixel;
                dragStart = Input.mousePosition;
            }
            position.x = Snowfield.ClampCenter(position.x, Snowfield.Width, view.orthographicSize * view.aspect);
            position.y = Snowfield.ClampCenter(position.y, Snowfield.Height, view.orthographicSize);
            view.transform.position = position;
        }

        void OnDestroy() { if (material != null) Destroy(material); }
    }
}
