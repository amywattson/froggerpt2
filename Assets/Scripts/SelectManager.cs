using UnityEngine;
using UnityEngine.SceneManagement;

public class SelectManager : MonoBehaviour
{
    public void Level1()
    {
        SceneManager.LoadScene("Stage1");
    }

    public void Level2()
    {
        SceneManager.LoadScene("Stage2");
    }

    public void Back()
    {
        SceneManager.LoadScene("MainMenu");
    }
}