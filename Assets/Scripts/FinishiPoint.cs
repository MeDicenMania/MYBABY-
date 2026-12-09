using UnityEngine;

public class FinishiPoint : MonoBehaviour
{
    [SerializeField] string sceneName;
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            SceneControlller.instance.LoadScene(sceneName);
        }
    }
}
