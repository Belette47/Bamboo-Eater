using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class MainMenuUI : MonoBehaviour
{
    [SerializeField] GameObject LevelChoice;

    [SerializeField] Button level1Button;
    [SerializeField] Button level2Button;
    [SerializeField] Button level3Button;


    private void Start()
    {
        Debug.Log("niveauDeverrouille (PlayerPrefs) = " + PlayerPrefs.GetInt("niveauDeverrouille", 1));

       

        // Récupère le niveau maximum débloqué (1 par défaut)
        int niveauDeverrouille = PlayerPrefs.GetInt("niveauDeverrouille", 1);

        // Active ou désactive les boutons selon la progression
        if (level1Button != null) level1Button.interactable = true;
        if (level2Button != null) level2Button.interactable = (niveauDeverrouille >= 2);
        if (level3Button != null) level3Button.interactable = (niveauDeverrouille >= 3);    
    }


    public void Play()
    {
        LevelChoice.SetActive(true);

    }

    public void Level1()
    {
        DataLevel.currentLevel = 1;
        SceneManager.LoadScene("Game");
    }
    public void Level2()
    {
        DataLevel.currentLevel = 2;
        SceneManager.LoadScene("Game");
    }
    public void Level3()
    {
        DataLevel.currentLevel = 3;
        SceneManager.LoadScene("Game");
    }

    public void NextLevel()

    {

        if (DataLevel.currentLevel >= 3) // dernier niveau atteint
        {
            SceneManager.LoadScene("Main Menu"); // retourne au menu
            return;
        }

        DataLevel.currentLevel++;
        SceneManager.LoadScene("Game");
    }


    public void Return()
    {
        LevelChoice.SetActive(false);
    }

    public void Menu()
    {

        SceneManager.LoadScene("Main Menu");

    }

    public void QuitGame()
    {
        
        Application.Quit();

    }
    


}
