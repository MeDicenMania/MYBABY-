using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneChanger : MonoBehaviour
{
    void Start()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }
    public void SceneChangePlay()
    {
        SceneManager.LoadScene("Main Menu");
        
    }
    public void SceneChangePlay2()
    {
        SceneManager.LoadScene("arte level 0");

    }
    public void Quit()
    {
        Application.Quit();
    }
}
