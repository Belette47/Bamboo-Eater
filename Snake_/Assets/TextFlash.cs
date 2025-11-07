using UnityEngine;
using TMPro;
using System.Collections;

public class TexteObjectif : MonoBehaviour
{
    public TextMeshProUGUI texte; // Ton texte
    private bool visible = false;
   
    void Start()
    {
        // Définir le texte selon le niveau
        switch (DataLevel.currentLevel) //switch permet de tester la valeur d une variable, ici pour regarder le niveau 
        {
            case 1:
                texte.text = "Mangez 10 bambous !"; 
                StartCoroutine(Clignot());
                break;
            case 2:
                texte.text = "Mangez 20 bambous !";
                StartCoroutine(Clignot());
                break;
            case 3:
                texte.text = "Mangez 30 bambous !";
                StartCoroutine(Clignot());
                break;
        }
    }

    public IEnumerator Clignot()      //
    {

        for (int i = 0; i < 10; i++)
        {
            if (visible)
            {
                texte.gameObject.SetActive(false);
                visible = false;
            }
            else
            {
                texte.gameObject.SetActive(true);
                visible = true;
            }

            yield return new WaitForSeconds(0.1f);

        }


    }
}
