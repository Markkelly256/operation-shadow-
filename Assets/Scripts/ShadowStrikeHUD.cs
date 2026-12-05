using UnityEngine;

public class ShadowStrikeHUD : MonoBehaviour
{
    public static ShadowStrikeHUD Instance;
    ShadowStrikePlayer player;
    int kills;
    GUIStyle title, small, button;

    void Awake() { Instance = this; }
    void Start() { player = FindObjectOfType<ShadowStrikePlayer>(); }
    public void AddKill() { kills++; }

    void OnGUI()
    {
        if (!player) return;
        float scale = Mathf.Clamp(Screen.height / 800f, .75f, 1.5f);
        title = new GUIStyle(GUI.skin.label) { fontSize = Mathf.RoundToInt(24 * scale), fontStyle = FontStyle.Bold, normal = { textColor = Color.white } };
        small = new GUIStyle(title) { fontSize = Mathf.RoundToInt(17 * scale) };
        button = new GUIStyle(GUI.skin.button) { fontSize = Mathf.RoundToInt(20 * scale), fontStyle = FontStyle.Bold };

        GUI.Label(new Rect(20, 15, 400, 40), "OPERATION: SHADOW STRIKE", title);
        GUI.Label(new Rect(20, 55, 300, 35), "HP " + Mathf.CeilToInt(player.health) + "     KILLS " + kills, small);
        GUI.Label(new Rect(Screen.width - 210, 20, 190, 35), "AMMO " + player.Ammo, small);

        float width = Screen.width, height = Screen.height;
        if (GUI.Button(new Rect(width - 155, height - 125, 130, 90), "FIRE", button)) player.Shoot();
        if (GUI.Button(new Rect(width - 290, height - 95, 120, 60), "RELOAD", button)) player.Reload();
        if (GUI.Button(new Rect(20, height - 115, 150, 75), "SPRINT", button)) player.SetSprint(true);
        if (GUI.Button(new Rect(20, height - 35, 150, 30), "STOP SPRINT", small)) player.SetSprint(false);
        GUI.Label(new Rect(width * .38f, height - 55, 300, 35), "Move: left side  |  Look: swipe right side", small);
        GUI.Label(new Rect(width * .38f, height - 30, 300, 30), "PC test: WASD + mouse + left click + R", small);
    }
}
