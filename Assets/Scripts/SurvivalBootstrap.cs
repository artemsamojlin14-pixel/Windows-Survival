using UnityEngine;

public static class SurvivalBootstrap
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void CreatePrototype()
    {
        if (Object.FindObjectOfType<SurvivalPlayer>() != null) return;

        var ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
        ground.name = "Forest Ground";
        ground.transform.localScale = new Vector3(12f, 1f, 12f);
        ground.GetComponent<Renderer>().material = MakeMaterial(new Color(0.20f, 0.29f, 0.16f));

        var lightObject = new GameObject("Sun");
        var sun = lightObject.AddComponent<Light>();
        sun.type = LightType.Directional;
        sun.intensity = 1.15f;
        lightObject.transform.rotation = Quaternion.Euler(48f, -32f, 0f);
        RenderSettings.ambientLight = new Color(0.42f, 0.46f, 0.40f);
        RenderSettings.fog = true;
        RenderSettings.fogColor = new Color(0.48f, 0.55f, 0.48f);
        RenderSettings.fogMode = FogMode.Exponential;
        RenderSettings.fogDensity = 0.009f;

        var player = new GameObject("Player");
        player.transform.position = new Vector3(0f, 1.2f, 0f);
        var controller = player.AddComponent<CharacterController>();
        controller.height = 1.8f;
        controller.radius = 0.35f;
        player.AddComponent<SurvivalPlayer>();

        var cameraObject = new GameObject("Player Camera");
        cameraObject.transform.SetParent(player.transform);
        cameraObject.transform.localPosition = new Vector3(0f, 0.65f, 0f);
        cameraObject.tag = "MainCamera";
        cameraObject.AddComponent<Camera>();
        cameraObject.AddComponent<AudioListener>();

        var random = new System.Random(81427);
        for (int i = 0; i < 145; i++)
        {
            float x = (float)(random.NextDouble() * 110f - 55f);
            float z = (float)(random.NextDouble() * 110f - 55f);
            if (new Vector2(x, z).magnitude < 7f) continue;
            CreateTree(new Vector3(x, 0f, z), random);
        }

        for (int i = 0; i < 34; i++)
        {
            float x = (float)(random.NextDouble() * 90f - 45f);
            float z = (float)(random.NextDouble() * 90f - 45f);
            if (new Vector2(x, z).magnitude < 5f) continue;
            CreateResource(new Vector3(x, 0.35f, z), i % 2 == 0 ? "Stone" : "Branches",
                i % 2 == 0 ? PrimitiveType.Sphere : PrimitiveType.Cylinder);
        }
    }

    private static void CreateTree(Vector3 position, System.Random random)
    {
        float height = 3.5f + (float)random.NextDouble() * 3f;
        var trunk = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        trunk.name = "Pine Trunk";
        trunk.transform.position = position + Vector3.up * (height * 0.32f);
        trunk.transform.localScale = new Vector3(0.28f, height * 0.32f, 0.28f);
        trunk.GetComponent<Renderer>().material = MakeMaterial(new Color(0.25f, 0.15f, 0.08f));

        for (int layer = 0; layer < 3; layer++)
        {
            var crown = new GameObject("Pine Needles");
            var filter = crown.AddComponent<MeshFilter>();
            var renderer = crown.AddComponent<MeshRenderer>();
            filter.sharedMesh = BuildCone();
            float scale = 1.8f - layer * 0.38f;
            crown.transform.position = position + Vector3.up * (height * (0.48f + layer * 0.19f));
            crown.transform.localScale = new Vector3(scale, height * 0.34f, scale);
            renderer.material = MakeMaterial(
                new Color(0.07f + layer * 0.025f, 0.19f + layer * 0.025f, 0.11f));
        }
    }

    private static void CreateResource(Vector3 position, string resourceName, PrimitiveType shape)
    {
        var item = GameObject.CreatePrimitive(shape);
        item.name = resourceName + " (E to collect)";
        item.transform.position = position;
        item.transform.localScale = shape == PrimitiveType.Sphere
            ? new Vector3(0.65f, 0.42f, 0.55f)
            : new Vector3(0.22f, 0.45f, 0.22f);
        item.GetComponent<Renderer>().material = MakeMaterial(
            resourceName == "Stone" ? new Color(0.38f, 0.40f, 0.39f) : new Color(0.40f, 0.24f, 0.11f));
        var pickup = item.AddComponent<ResourcePickup>();
        pickup.resourceName = resourceName;
    }

    private static Mesh BuildCone()
    {
        const int sides = 10;
        var vertices = new Vector3[sides + 2];
        var triangles = new int[sides * 6];
        vertices[0] = new Vector3(0f, 1f, 0f);
        vertices[1] = Vector3.zero;
        for (int i = 0; i < sides; i++)
        {
            float angle = i * Mathf.PI * 2f / sides;
            vertices[i + 2] = new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle));
            int t = i * 6;
            int a = i + 2;
            int b = (i + 1) % sides + 2;
            triangles[t] = 0; triangles[t + 1] = b; triangles[t + 2] = a;
            triangles[t + 3] = 1; triangles[t + 4] = a; triangles[t + 5] = b;
        }
        var mesh = new Mesh();
        mesh.vertices = vertices;
        mesh.triangles = triangles;
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();
        return mesh;
    }

    private static Material MakeMaterial(Color color)
    {
        Shader shader = Shader.Find("Standard");
        if (shader == null) shader = Shader.Find("Universal Render Pipeline/Lit");
        var material = new Material(shader);
        material.color = color;
        return material;
    }
}

public class SurvivalPlayer : MonoBehaviour
{
    public float walkSpeed = 4.5f;
    public float lookSensitivity = 2.2f;
    private CharacterController motor;
    private Transform view;
    private float pitch;
    private float verticalSpeed;
    private int stones;
    private int branches;

    private void Start()
    {
        motor = GetComponent<CharacterController>();
        view = GetComponentInChildren<Camera>().transform;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
        if (Input.GetMouseButtonDown(0) && Cursor.lockState != CursorLockMode.Locked)
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        if (Cursor.lockState == CursorLockMode.Locked)
        {
            float yaw = Input.GetAxis("Mouse X") * lookSensitivity;
            pitch -= Input.GetAxis("Mouse Y") * lookSensitivity;
            pitch = Mathf.Clamp(pitch, -82f, 82f);
            transform.Rotate(Vector3.up * yaw);
            view.localRotation = Quaternion.Euler(pitch, 0f, 0f);
        }

        float x = Input.GetAxisRaw("Horizontal");
        float z = Input.GetAxisRaw("Vertical");
        Vector3 move = (transform.right * x + transform.forward * z).normalized * walkSpeed;
        if (motor.isGrounded && verticalSpeed < 0f) verticalSpeed = -2f;
        verticalSpeed += Physics.gravity.y * Time.deltaTime;
        move.y = verticalSpeed;
        motor.Move(move * Time.deltaTime);

        if (Input.GetKeyDown(KeyCode.E)) Collect();
    }

    private void Collect()
    {
        if (Physics.Raycast(view.position, view.forward, out RaycastHit hit, 2.8f))
        {
            var pickup = hit.collider.GetComponent<ResourcePickup>();
            if (pickup == null) return;
            if (pickup.resourceName == "Stone") stones++;
            else branches++;
            Debug.Log("Collected: " + pickup.resourceName +
                      " | Stones: " + stones + " | Branches: " + branches);
            Destroy(pickup.gameObject);
        }
    }
}

public class ResourcePickup : MonoBehaviour
{
    public string resourceName = "Stone";
}
