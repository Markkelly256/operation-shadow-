using UnityEngine;

/// <summary>Creates a self-contained greybox FPS test arena at runtime.</summary>
public class ShadowStrikeDemo : MonoBehaviour
{
    public enum Biome { Urban, Desert, Jungle }
    public Biome environment = Biome.Urban;
    [Range(3, 16)] public int enemyCount = 8;
    public float arenaSize = 100f;

    void Start()
    {
        Application.targetFrameRate = 60;
        Screen.orientation = ScreenOrientation.LandscapeLeft;
        BuildEnvironment();
        BuildPlayer();
        BuildEnemies();
        new GameObject("Mobile HUD").AddComponent<ShadowStrikeHUD>();
    }

    Material Mat(Color color)
    {
        Shader shader = Shader.Find("Universal Render Pipeline/Lit");
        if (!shader) shader = Shader.Find("Standard");
        var material = new Material(shader);
        material.color = color;
        return material;
    }

    void Cube(string objectName, Vector3 position, Vector3 scale, Material material)
    {
        var obj = GameObject.CreatePrimitive(PrimitiveType.Cube);
        obj.name = objectName;
        obj.transform.position = position;
        obj.transform.localScale = scale;
        obj.GetComponent<Renderer>().material = material;
    }

    void BuildEnvironment()
    {
        Color groundColor = environment == Biome.Desert ? new Color(.62f, .48f, .29f) :
            environment == Biome.Jungle ? new Color(.16f, .29f, .13f) : new Color(.27f, .29f, .30f);
        Material ground = Mat(groundColor);
        Material wall = Mat(new Color(.28f, .31f, .29f));
        Material accent = Mat(environment == Biome.Desert ? new Color(.48f, .35f, .22f) :
            environment == Biome.Jungle ? new Color(.08f, .19f, .08f) : new Color(.35f, .36f, .38f));

        Cube("Arena Ground", new Vector3(0, -.6f, 0), new Vector3(arenaSize, 1, arenaSize), ground);
        Cube("North boundary", new Vector3(0, 2, arenaSize / 2), new Vector3(arenaSize, 4, 1), wall);
        Cube("South boundary", new Vector3(0, 2, -arenaSize / 2), new Vector3(arenaSize, 4, 1), wall);
        Cube("East boundary", new Vector3(arenaSize / 2, 2, 0), new Vector3(1, 4, arenaSize), wall);
        Cube("West boundary", new Vector3(-arenaSize / 2, 2, 0), new Vector3(1, 4, arenaSize), wall);

        Random.InitState(1200 + (int)environment);
        for (int i = 0; i < 28; i++)
        {
            float x = Random.Range(-arenaSize * .42f, arenaSize * .42f);
            float z = Random.Range(-arenaSize * .42f, arenaSize * .42f);
            if (new Vector2(x, z).magnitude < 13f) continue;

            if (environment == Biome.Urban)
            {
                float height = Random.Range(3f, 10f);
                Cube("Urban building", new Vector3(x, height / 2f, z),
                    new Vector3(Random.Range(5f, 10f), height, Random.Range(5f, 9f)), accent);
            }
            else
            {
                Cube("Cover block", new Vector3(x, Random.Range(.7f, 1.5f), z),
                    new Vector3(Random.Range(2f, 5f), Random.Range(1.4f, 3f), Random.Range(2f, 5f)), accent);
                if (environment == Biome.Jungle)
                {
                    var trunk = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                    trunk.transform.position = new Vector3(x, 2.5f, z);
                    trunk.transform.localScale = new Vector3(.45f, 2.5f, .45f);
                    trunk.GetComponent<Renderer>().material = Mat(new Color(.22f, .14f, .07f));
                    var crown = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                    crown.transform.position = new Vector3(x, 5.5f, z);
                    crown.transform.localScale = Vector3.one * 4.5f;
                    crown.GetComponent<Renderer>().material = Mat(new Color(.08f, .25f, .07f));
                }
            }
        }

        RenderSettings.ambientLight = new Color(.55f, .55f, .55f);
        var sun = new GameObject("Sun").AddComponent<Light>();
        sun.type = LightType.Directional;
        sun.intensity = 1.15f;
        sun.transform.rotation = Quaternion.Euler(50, -30, 0);
    }

    void BuildPlayer()
    {
        var player = new GameObject("Player");
        player.transform.position = new Vector3(0, 1, 0);
        var controller = player.AddComponent<CharacterController>();
        controller.height = 1.8f;
        controller.radius = .35f;
        controller.center = new Vector3(0, .9f, 0);

        var cameraObject = new GameObject("Player Camera");
        cameraObject.transform.SetParent(player.transform);
        cameraObject.transform.localPosition = new Vector3(0, 1.55f, 0);
        var camera = cameraObject.AddComponent<Camera>();
        camera.fieldOfView = 78f;
        camera.nearClipPlane = .05f;
        cameraObject.AddComponent<AudioListener>();
        var fps = player.AddComponent<ShadowStrikePlayer>();
        fps.cameraTransform = cameraObject.transform;
        fps.viewCamera = camera;
    }

    void BuildEnemies()
    {
        Transform player = GameObject.Find("Player").transform;
        for (int i = 0; i < enemyCount; i++)
        {
            float angle = i * Mathf.PI * 2f / enemyCount;
            var enemy = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            enemy.name = "Enemy Bot";
            enemy.transform.position = new Vector3(Mathf.Cos(angle) * 30f, 1f, Mathf.Sin(angle) * 30f);
            enemy.GetComponent<Renderer>().material = Mat(new Color(.38f, .12f, .10f));
            enemy.AddComponent<ShadowStrikeEnemy>().player = player;
        }
    }
}
