using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class Snake : MonoBehaviour
{
    int score = 0; // Nombre de bambou mangés
    Vector2 dir;
    [SerializeField] GameObject gameOverImage;
    [SerializeField] GameObject winImage;
    [SerializeField] Transform segmentPrefab;
    [SerializeField] TMP_Text scoreFinal;
    public List<Transform> segments = new List<Transform>();

    bool canDie = true; // Empêche la mort juste après avoir mangé

    void Start()
    {
        Time.timeScale = 0.2f;
        dir = Vector2.right;
        segments.Add(transform);
    }

    void Update()
    {
        // Contrôle du snake
        if (Input.GetKeyDown(KeyCode.UpArrow) && dir != Vector2.down) dir = Vector2.up;
        else if (Input.GetKeyDown(KeyCode.DownArrow) && dir != Vector2.up) dir = Vector2.down;
        else if (Input.GetKeyDown(KeyCode.LeftArrow) && dir != Vector2.right) dir = Vector2.left;
        else if (Input.GetKeyDown(KeyCode.RightArrow) && dir != Vector2.left) dir = Vector2.right;
    }

    private void FixedUpdate()
    {
        Vector2 prevPosition = transform.position;

        float x = Mathf.Round(transform.position.x) + dir.x;
        float y = Mathf.Round(transform.position.y) + dir.y;
        transform.position = new Vector2(x, y);

        Vector2 previousPos = prevPosition;
        for (int i = 1; i < segments.Count; i++)
        {
            Vector2 temp = segments[i].position;
            segments[i].position = previousPos;
            previousPos = temp;
        }

        //  Vérifie si la tête touche sa queue
        if (canDie)
        {
            for (int i = 1; i < segments.Count; i++)
            {
                if (Vector2.Distance(transform.position, segments[i].position) < 0.1f)
                {
                    Debug.Log("Le serpent s'est mordu !");
                    GameOver();
                    break;
                }
            }
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        // Collision avec les murs
        if (collision.gameObject.CompareTag("Wall"))
        {
            Debug.Log("Game Over !");
            GameOver();
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        // Collision avec un bambou
        if (other.GetComponent<Bambou>())
        {
            score++;
            Grow();
            other.GetComponent<Bambou>().Respawn();

            if (score >= 10)
            {

                Victoire();

            }       



        }

    }

    void Grow()
    {
        // Empêche la mort pendant un court instant (évite la mort instantanée après avoir mangé)
        canDie = false;
        Invoke("EnableDeath", 0.3f);

        // On récupère le dernier segment de la queue
        Transform tailEnd = segments[segments.Count - 1];

        //  On calcule la direction inverse du mouvement actuel
        Vector2 spawnOffset = -dir;

        //  On calcule la position où le nouveau segment doit apparaître
        Vector2 newSegmentPos = new Vector2(
            Mathf.Round(tailEnd.position.x + spawnOffset.x),
            Mathf.Round(tailEnd.position.y + spawnOffset.y)
        );

        //  On instancie le segment à cette position
        Transform segment = Instantiate(segmentPrefab, newSegmentPos, Quaternion.identity);

        //  Et on l’ajoute à la liste
        segments.Add(segment);
    }

    void EnableDeath()
    {
        canDie = true;
    }

    void GameOver()
    {
        Time.timeScale = 0f;
        gameOverImage.SetActive(true);

        if (scoreFinal != null)
            scoreFinal.text = "Score final : " + score; // Calcule du score final 
    }
    void Victoire()
    {
        Time.timeScale = 0f;
        winImage.SetActive(true);

        //  Débloque le niveau suivant
        int current = DataLevel.currentLevel;
        int unlocked = PlayerPrefs.GetInt("niveauDeverrouille", 1);

        if (current >= unlocked)
        {
            PlayerPrefs.SetInt("niveauDeverrouille", current + 1);
            PlayerPrefs.Save();
        }


    }
}
