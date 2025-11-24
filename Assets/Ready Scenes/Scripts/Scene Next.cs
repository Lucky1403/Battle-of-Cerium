using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneNext : MonoBehaviour
{
    public void LoadScene2()
    {
        SceneManager.LoadScene("Scene 1 with Terrain");
    }
}
