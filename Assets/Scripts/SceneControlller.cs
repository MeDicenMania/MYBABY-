using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneControlller : MonoBehaviour
{
    public static SceneControlller instance;

    

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }
    public void LoadScene(string SceneName)
    {
        
        
        SceneManager.LoadSceneAsync(SceneName);
    }
}
