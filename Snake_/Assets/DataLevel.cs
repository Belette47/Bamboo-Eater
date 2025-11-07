using UnityEngine;

public class DataLevel : MonoBehaviour
{
    public static int currentLevel = 1; // 1 par défaut

    void Awake()
    {
        DontDestroyOnLoad(gameObject); // Garde cet objet entre les scènes
    }
}

