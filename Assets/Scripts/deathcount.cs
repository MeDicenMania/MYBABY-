using UnityEngine;
using TMPro;

public class DeathCounter : MonoBehaviour
{
    public static int Deaths = 0;
    private static DeathCounter instance;

    [SerializeField] private TextMeshProUGUI deathsText;

    void Awake()
    {
        instance = this;
    }

    void Start()
    {
        UpdateText();
    }

    public static void AddDeath()
    {
        Deaths++;

        if (instance != null)
            instance.UpdateText();
    }

    public void UpdateText()
    {
        if (deathsText != null)
            deathsText.text = "Muertes: " + Deaths;
    }
}