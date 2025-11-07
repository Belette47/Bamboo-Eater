using UnityEngine;
using UnityEngine.SceneManagement;

public class Dead : MonoBehaviour
{
    public void Replay()
    {
        SceneManager.LoadScene("Game");
     }

    public void Menu()
    {

        SceneManager.LoadScene("Main Menu");

    }

}
    
