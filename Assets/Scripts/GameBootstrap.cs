using System.Collections.Generic;
using UnityEngine;

public class GameBootstrap : MonoBehaviour
{
    public static GameBootstrap Instance { get; private set; }
    public int EnemiesRemaining => enemies.Count;
    public int PlayerLives { get; private set; } = 3;
    public int PlayerHealth { get; private set; } = 3;
    public int Score { get; private set; }
    public int Level { get; private set; } = 1;

    private readonly List<EnemyTankAI> enemies = new List<EnemyTankAI>();
    private TankController player;
    private CameraFollow cameraFollow;
    private GUIStyle hudStyle;
    private GUIStyle titleStyle;
    private bool paused;
    private bool gameOver;
    private bool won;
    private bool started;
    private bool waveCleared;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void CreateGame()
    {
        if (FindObjectOfType<GameBootstrap>() == null)
            new GameObject("GameBootstrap").AddComponent<GameBootstrap>();
    }

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
    }

    private void Update()
    {
        if (!started) return;
        if (Input.GetKeyDown(KeyCode.Escape) && !gameOver && !waveCleared) paused = !paused;
        Time.timeScale = paused || gameOver || waveCleared ? 0f : 1f;
        if (gameOver && Input.GetKeyDown(KeyCode.R)) Restart();
        if (waveCleared && Input.GetKeyDown(KeyCode.Space)) NextLevel();
        if (!gameOver && player == null)
        {
            PlayerLives--;
            if (PlayerLives <= 0) { gameOver = true; won = false; }
            else
            {
                PlayerHealth = 3;
                player = CreateTank(new Vector3(0, 0.55f, -7), new Color(0.22f, 0.78f, 0.38f), true).GetComponent<TankController>();
                if (cameraFollow != null) cameraFollow.Target = player.transform;
                foreach (var enemy in enemies) enemy.Target = player.transform;
            }
        }
        if (!gameOver && !waveCleared && enemies.Count == 0) { waveCleared = true; won = true; }
    }

    private void BuildWorld()
    {
        RenderSettings.ambientLight = new Color(0.72f, 0.76f, 0.82f);
        var lightObject = new GameObject("Sun");
        var sun = lightObject.AddComponent<Light>();
        sun.type = LightType.Directional;
        sun.intensity = 1.25f;
        lightObject.transform.rotation = Quaternion.Euler(50, -35, 0);

        MakePrimitive(PrimitiveType.Plane, "Arena", new Vector3(0, 0, 0), new Vector3(2, 1, 2), new Color(0.28f, 0.43f, 0.24f));
        for (int x = -10; x <= 10; x++)
        {
            MakeBlock(new Vector3(x, 0.55f, -10), new Vector3(1, 1.1f, 1), new Color(0.55f, 0.34f, 0.2f));
            MakeBlock(new Vector3(x, 0.55f, 10), new Vector3(1, 1.1f, 1), new Color(0.55f, 0.34f, 0.2f));
        }
        for (int z = -9; z <= 9; z++)
        {
            MakeBlock(new Vector3(-10, 0.55f, z), new Vector3(1, 1.1f, 1), new Color(0.55f, 0.34f, 0.2f));
            MakeBlock(new Vector3(10, 0.55f, z), new Vector3(1, 1.1f, 1), new Color(0.55f, 0.34f, 0.2f));
        }

        Vector3[] wallPositions = {
            new Vector3(-4, .55f, -3), new Vector3(-3, .55f, -3), new Vector3(3, .55f, -3), new Vector3(4, .55f, -3),
            new Vector3(-4, .55f, 2), new Vector3(4, .55f, 2), new Vector3(-1, .55f, 5), new Vector3(0, .55f, 5), new Vector3(1, .55f, 5)
        };
        foreach (var p in wallPositions) MakeBlock(p, Vector3.one, new Color(0.68f, 0.42f, 0.23f));

        player = CreateTank(new Vector3(0, 0.55f, -7), new Color(0.22f, 0.78f, 0.38f), true).GetComponent<TankController>();
        SpawnEnemies();

        var cameraObject = new GameObject("Isometric Camera");
        cameraObject.tag = "MainCamera";
        var cam = cameraObject.AddComponent<Camera>();
        cam.orthographic = true;
        cam.orthographicSize = 13;
        cam.transform.position = new Vector3(0, 17, -18);
        cam.transform.rotation = Quaternion.Euler(42, 0, 0);
        cam.backgroundColor = new Color(0.08f, 0.1f, 0.12f);
        cam.clearFlags = CameraClearFlags.SolidColor;
        cameraFollow = cameraObject.AddComponent<CameraFollow>();
        cameraFollow.Target = player.transform;
    }

    private GameObject CreateTank(Vector3 position, Color color, bool isPlayer)
    {
        var root = new GameObject(isPlayer ? "Player Tank" : "Enemy Tank");
        root.transform.position = position;
        var body = MakePrimitive(PrimitiveType.Cube, "Armored Hull", position, new Vector3(1.15f, .48f, 1.5f), color);
        body.transform.SetParent(root.transform, true);
        body.transform.localPosition = new Vector3(0, 0, 0);
        var leftTrack = MakePrimitive(PrimitiveType.Cube, "Left Track", position, new Vector3(.24f,.42f,1.62f), new Color(.12f,.13f,.12f));
        leftTrack.transform.SetParent(root.transform, true); leftTrack.transform.localPosition = new Vector3(-.68f,-.03f,0);
        var rightTrack = MakePrimitive(PrimitiveType.Cube, "Right Track", position, new Vector3(.24f,.42f,1.62f), new Color(.12f,.13f,.12f));
        rightTrack.transform.SetParent(root.transform, true); rightTrack.transform.localPosition = new Vector3(.68f,-.03f,0);
        var turret = new GameObject("Rotating Turret");
        turret.transform.SetParent(root.transform, false);
        turret.transform.localPosition = new Vector3(0,.32f,0);
        var dome = MakePrimitive(PrimitiveType.Cylinder, "Turret", position, new Vector3(.72f,.22f,.72f), color);
        dome.transform.SetParent(turret.transform, false); dome.transform.localPosition = Vector3.zero;
        var barrel = MakePrimitive(PrimitiveType.Cube, "Cannon", position, new Vector3(.18f,.18f,.95f), new Color(.16f,.17f,.16f));
        barrel.transform.SetParent(turret.transform, false); barrel.transform.localPosition = new Vector3(0,0,.67f);
        var collider = root.AddComponent<BoxCollider>();
        collider.size = new Vector3(1.55f,.8f,1.8f);
        var motor = root.AddComponent<TankController>();
        motor.Turret = turret.transform;
        motor.IsPlayer = isPlayer;
        motor.BodyColor = color;
        return root;
    }

    private GameObject MakeBlock(Vector3 pos, Vector3 scale, Color color)
    {
        var obj = MakePrimitive(PrimitiveType.Cube, "Brick Wall", pos, scale, color);
        obj.AddComponent<WallBlock>();
        return obj;
    }

    private GameObject MakePrimitive(PrimitiveType type, string name, Vector3 pos, Vector3 scale, Color color)
    {
        var obj = GameObject.CreatePrimitive(type);
        obj.name = name;
        obj.transform.position = pos;
        obj.transform.localScale = scale;
        var renderer = obj.GetComponent<Renderer>();
        var shader = Shader.Find("Universal Render Pipeline/Lit");
        if (shader == null) shader = Shader.Find("Standard");
        renderer.material = new Material(shader);
        renderer.material.color = color;
        return obj;
    }

    public void EnemyDestroyed(EnemyTankAI enemy)
    {
        enemies.Remove(enemy);
        Score += enemy.ScoreValue;
        if (Random.value < .22f) SpawnPickup(enemy.transform.position);
    }

    private void SpawnEnemies()
    {
        int count = Mathf.Min(5 + (Level - 1) * 2, 15);
        Vector3[] pads = { new Vector3(-7,.55f,7), new Vector3(7,.55f,7), new Vector3(-7,.55f,0), new Vector3(7,.55f,0), new Vector3(0,.55f,8), new Vector3(-2,.55f,8), new Vector3(2,.55f,8) };
        for (int i = 0; i < count; i++)
        {
            Vector3 pos = pads[i % pads.Length];
            var enemy = CreateTank(pos, new Color(.78f,.22f,.18f), false);
            var ai = enemy.AddComponent<EnemyTankAI>();
            ai.Target = player.transform;
            int kind = Level >= 3 && i % 5 == 0 ? 2 : (Level >= 2 && i % 3 == 0 ? 1 : 0);
            ai.Configure(kind, Level);
            enemies.Add(ai);
        }
    }

    private void SpawnPickup(Vector3 position)
    {
        var pickup = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        pickup.name = "Supply Pickup";
        pickup.transform.position = position + Vector3.up * .35f;
        pickup.transform.localScale = Vector3.one * .48f;
        var shader = Shader.Find("Universal Render Pipeline/Lit");
        if (shader == null) shader = Shader.Find("Standard");
        pickup.GetComponent<Renderer>().material = new Material(shader);
        pickup.GetComponent<Renderer>().material.color = new Color(.2f,.85f,1f);
        Destroy(pickup.GetComponent<Collider>());
        pickup.AddComponent<SupplyPickup>();
    }

    public void CollectPickup()
    {
        PlayerHealth = Mathf.Min(3, PlayerHealth + 1);
        if (PlayerHealth == 3 && PlayerLives < 5) PlayerLives++;
        Score += 50;
        if (player != null) player.ApplySpeedBoost(5f);
    }

    private void StartGame()
    {
        started = true;
        Level = 1; Score = 0; PlayerLives = 3; PlayerHealth = 3;
        BuildWorld();
    }

    private void NextLevel()
    {
        Level++;
        waveCleared = false; won = false; paused = false;
        PlayerHealth = Mathf.Min(3, PlayerHealth + 1);
        player.transform.position = new Vector3(0,.55f,-7);
        SpawnEnemies();
        Time.timeScale = 1f;
    }

    public void PlayerHit()
    {
        PlayerHealth--;
        if (PlayerHealth <= 0 && player != null) { Destroy(player.gameObject); player = null; }
    }

    private void Restart()
    {
        Time.timeScale = 1f;
        paused = false; gameOver = false; won = false; waveCleared = false; Score = 0; PlayerLives = 3; PlayerHealth = 3; Level = 1;
        foreach (var enemy in FindObjectsOfType<EnemyTankAI>()) Destroy(enemy.gameObject);
        enemies.Clear();
        if (player != null) Destroy(player.gameObject);
        player = CreateTank(new Vector3(0,.55f,-7), new Color(.22f,.78f,.38f), true).GetComponent<TankController>();
        if (cameraFollow != null) cameraFollow.Target = player.transform;
        SpawnEnemies();
    }

    private void OnGUI()
    {
        if (hudStyle == null) { hudStyle = new GUIStyle(GUI.skin.label) { fontSize = 20, fontStyle = FontStyle.Bold, normal = { textColor = Color.white } }; titleStyle = new GUIStyle(hudStyle) { fontSize = 38, alignment = TextAnchor.MiddleCenter }; }
        if (!started) { GUI.Box(new Rect(Screen.width/2-220,Screen.height/2-150,440,300), GUIContent.none); GUI.Label(new Rect(Screen.width/2-200,Screen.height/2-120,400,60), "坦 克 大 战", titleStyle); if (GUI.Button(new Rect(Screen.width/2-100,Screen.height/2-25,200,50), "开始游戏")) StartGame(); GUI.Label(new Rect(Screen.width/2-180,Screen.height/2+45,360,60), "WASD 移动  鼠标瞄准\n左键射击  ESC 暂停", hudStyle); return; }
        GUI.Box(new Rect(14, 14, 420, 124), GUIContent.none);
        GUI.Label(new Rect(28, 22, 370, 30), $"坦克大战  第 {Level} 关  分数: {Score}", hudStyle);
        GUI.Label(new Rect(28, 55, 370, 30), $"生命: {PlayerLives}   装甲: {Mathf.Max(0,PlayerHealth)}   敌军: {enemies.Count}", hudStyle);
        GUI.Label(new Rect(14, Screen.height - 38, 700, 28), "WASD 移动  |  鼠标瞄准  |  左键开火  |  ESC 暂停", hudStyle);
        if (paused || gameOver || waveCleared)
        {
            GUI.Box(new Rect(Screen.width/2-210, Screen.height/2-100, 420, 200), "");
            GUI.Label(new Rect(Screen.width/2-190, Screen.height/2-78, 380, 55), paused ? "游戏暂停" : (gameOver ? "游戏结束" : "本关胜利！"), titleStyle);
            GUI.Label(new Rect(Screen.width/2-170, Screen.height/2-15, 340, 35), gameOver ? "按 R 重新开始" : "按 SPACE 进入下一关", hudStyle);
        }
    }
}
