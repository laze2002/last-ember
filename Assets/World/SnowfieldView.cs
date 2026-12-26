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
        Transform survivor, leftLeg, rightLeg, leftArm, rightArm;
        PathPoint[] route = System.Array.Empty<PathPoint>();
        int waypoint;
        float walkTime;

        Transform Part(Transform parent, string name, Vector3 position, Vector3 scale, string hex)
        {
            var part = GameObject.CreatePrimitive(PrimitiveType.Quad);
            part.name = name;
            part.transform.SetParent(parent, false);
            part.transform.localPosition = position;
            part.transform.localScale = scale;
            Destroy(part.GetComponent<Collider>());
            part.GetComponent<Renderer>().sharedMaterial = material;
            var properties = new MaterialPropertyBlock();
            ColorUtility.TryParseHtmlString(hex, out var color);
            properties.SetColor("_Color", color);
            part.GetComponent<Renderer>().SetPropertyBlock(properties);
            return part.transform;
        }

        void CreateSurvivor()
        {
            survivor = new GameObject("Survivor").transform;
            survivor.SetParent(transform, false);
            survivor.localPosition = new Vector3(-1, 1, -1);
            leftLeg = Part(survivor, "Left leg", new Vector3(-0.4f, -0.8f, 0), new Vector3(0.55f, 1.2f, 1), "#344b53");
            rightLeg = Part(survivor, "Right leg", new Vector3(0.4f, -0.8f, 0), new Vector3(0.55f, 1.2f, 1), "#344b53");
            leftArm = Part(survivor, "Left arm", new Vector3(-0.85f, 0.25f, -0.01f), new Vector3(0.45f, 1.2f, 1), "#a45f49");
            rightArm = Part(survivor, "Right arm", new Vector3(0.85f, 0.25f, -0.01f), new Vector3(0.45f, 1.2f, 1), "#a45f49");
            Part(survivor, "Coat", new Vector3(0, 0.25f, -0.02f), new Vector3(1.3f, 1.6f, 1), "#bd8062");
            Part(survivor, "Head", new Vector3(0, 1.45f, -0.03f), new Vector3(0.9f, 0.9f, 1), "#ecd7bd");
        }

        void MoveSurvivor()
        {
            if (Input.GetMouseButtonDown(1))
            {
                var target = view.ScreenToWorldPoint(Input.mousePosition);
                route = Pathfinder.Find(survivor.localPosition.x, survivor.localPosition.y, target.x, target.y, seed);
                waypoint = 0;
            }
            bool moving = waypoint < route.Length;
            float remaining = 6 * Time.deltaTime;
            while (waypoint < route.Length && remaining > 0)
            {
                var p = route[waypoint];
                var target = new Vector3(p.X, p.Y, survivor.localPosition.z);
                float distance = Vector3.Distance(survivor.localPosition, target);
                survivor.localPosition = Vector3.MoveTowards(survivor.localPosition, target, remaining);
                if (distance > remaining) break;
                remaining -= distance;
                waypoint++;
            }
            moving = moving && Time.deltaTime > 0;
            if (moving) walkTime += Time.deltaTime * 10;
            float swing = moving ? Mathf.Sin(walkTime) * 25 : 0;
            leftLeg.localRotation = Quaternion.Euler(0, 0, swing);
            rightLeg.localRotation = Quaternion.Euler(0, 0, -swing);
            leftArm.localRotation = Quaternion.Euler(0, 0, -swing);
            rightArm.localRotation = Quaternion.Euler(0, 0, swing);
        }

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
            CreateSurvivor();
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
            MoveSurvivor();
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
