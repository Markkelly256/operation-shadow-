using UnityEngine;
using UnityEngine.SceneManagement;

public class ShadowStrikeEnvironmentMenu : MonoBehaviour
{
    public string urbanScene = "UrbanTest";
    public string desertScene = "DesertTest";
    public string jungleScene = "JungleTest";
    public void LoadUrban() { SceneManager.LoadScene(urbanScene); }
    public void LoadDesert() { SceneManager.LoadScene(desertScene); }
    public void LoadJungle() { SceneManager.LoadScene(jungleScene); }
}
