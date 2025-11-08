using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class Snake : MonoBehaviour
{
    int score = 0; // Nombre de bambou mangés
    Vector2 dir;

   

    [SerializeField] GameObject gameOverImage;
    [SerializeField] GameObject winImage;
    [SerializeField] Transform segmentPrefab;
    [SerializeField] TMP_Text scoreFinal;

    [SerializeField] private float moveSpeed = 1f; // vitesse par défaut

    [SerializeField] private Sprite normalHeadSprite;
    [SerializeField] private Sprite eatHeadSprite;
    [SerializeField] private Sprite dangerHeadSprite;

    [SerializeField] Sprite tailSprite;
    [SerializeField] private Sprite[] bodySprites; // mets tous tes sprites ici dans l'inspecteur


    public List<Transform> segments = new List<Transform>();

    bool canDie = true; // Empêche la mort juste après avoir mangé

    void Start()
    {
        Time.timeScale = 0.2f;

       

        SetSpeedByLevel();
        dir = Vector2.right;
        segments.Add(transform);
    }
    void Update()
    { // Contrôle du snake
        if (Input.GetKeyDown(KeyCode.UpArrow) && dir != Vector2.down)
        {
            dir = Vector2.up;
            transform.rotation = Quaternion.Euler(0, 0, 90);
        }

        else if (Input.GetKeyDown(KeyCode.DownArrow) && dir != Vector2.up)
        {
            dir = Vector2.down;
            transform.rotation = Quaternion.Euler(0, 0, -90);
        }

        else if (Input.GetKeyDown(KeyCode.LeftArrow) && dir != Vector2.right)
        {
            dir = Vector2.left;
            transform.rotation = Quaternion.Euler(0, 0, 180);
        }

        else if (Input.GetKeyDown(KeyCode.RightArrow) && dir != Vector2.left)
        {
            dir = Vector2.right;
            transform.rotation = Quaternion.Euler(0, 0, 0);
        }
        CheckDanger();
    }
    private void FixedUpdate()
    {
        Vector2 prevPosition = transform.position;
        float x = transform.position.x + dir.x * moveSpeed;
        float y = transform.position.y + dir.y * moveSpeed;
        transform.position = new Vector2(x, y);
        Vector2 previousPos = prevPosition;

        // 🔹 Déplacement + rotation des segments
        for (int i = 1; i < segments.Count; i++)
        {
            Vector2 temp = segments[i].position;
            segments[i].position = previousPos;
            previousPos = temp;

            // 🔹 Calcul de la direction entre ce segment et le précédent
            Vector2 direction = (segments[i - 1].position - segments[i].position).normalized;

            float angle = 0f;
            if (direction == Vector2.up) angle = 90f;
            else if (direction == Vector2.down) angle = -90f;
            else if (direction == Vector2.left) angle = 180f;
            else if (direction == Vector2.right) angle = 0f;

            // 🔹 On applique la rotation
            segments[i].rotation = Quaternion.Euler(0, 0, angle);
        }

        // 🔹 Vérifie si la tête touche son corps
        if (canDie)
        {
            for (int i = 1; i < segments.Count; i++)
            {
                if (Vector2.Distance(transform.position, segments[i].position) < 0.1f)
                {
                    GameOver();
                    break;
                }
            }
        }
    }

    private void OnCollisionEnter2D(Collision2D collision) // Collision avec les murs
    {
        if (collision.gameObject.CompareTag("Wall"))
        {
            Debug.Log("Game Over !"); GameOver();
        }
    }
    // Collision avec un bambou
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.GetComponent<Bambou>())
        {
            score++;
            Grow();
            other.GetComponent<Bambou>().Respawn();

            StartCoroutine(ChangeHeadTemporarily());

            int scoreNeeded = 10; // par défaut niveau 1
            if (DataLevel.currentLevel == 2) scoreNeeded = 15;
            else if (DataLevel.currentLevel == 3) scoreNeeded = 20;

            if (score >= scoreNeeded)
            {
                Victoire();
            }
        }
    }

    void Grow()
    {
        canDie = false;
        Invoke("EnableDeath", 0.3f);

        // Instancier le nouveau segment à la position du dernier
        Transform tailEnd = segments[segments.Count - 1];
        Vector2 spawnOffset = -dir;
        Vector2 newSegmentPos = new Vector2(
            Mathf.Round(tailEnd.position.x + spawnOffset.x),
            Mathf.Round(tailEnd.position.y + spawnOffset.y)
        );

        Transform newSegment = Instantiate(segmentPrefab, newSegmentPos, Quaternion.identity);

        // Ajouter le nouveau segment à la liste
        segments.Add(newSegment);

        // 🔹 Tous les segments intermédiaires sauf le dernier
        for (int i = 1; i < segments.Count - 1; i++)
        {
            SpriteRenderer sr = segments[i].GetComponent<SpriteRenderer>();
            if (sr != null && bodySprites.Length > 0)
            {
                int randomIndex = Random.Range(0, bodySprites.Length);
                sr.sprite = bodySprites[randomIndex];
            }
        }

        // 🔹 Mettre le sprite de queue sur le dernier segment
        SpriteRenderer tailSR = segments[segments.Count - 1].GetComponent<SpriteRenderer>();
        if (tailSR != null)
        {
            tailSR.sprite = tailSprite;
        }
    }



    void EnableDeath()
    {
        canDie = true;
    }

    void GameOver()
    {
        Time.timeScale = 0f;
        gameOverImage.SetActive(true);

        if (scoreFinal != null) scoreFinal.text = " " + score; // Calcule du score final
    }

    void Victoire()
    {
        Time.timeScale = 0f;
        winImage.SetActive(true);

        // Débloque le niveau suivant
        int current = DataLevel.currentLevel;
        int unlocked = PlayerPrefs.GetInt("niveauDeverrouille", 1);

        if (current >= unlocked)
        {
            PlayerPrefs.SetInt("niveauDeverrouille", current + 1);
            PlayerPrefs.Save();
        }
    }
    private void SetSpeedByLevel()   //Idée Abandonné
    {
        if (DataLevel.currentLevel == 1)
            moveSpeed = 1f;
        else if (DataLevel.currentLevel == 2)
            moveSpeed = 1f;
        else if (DataLevel.currentLevel == 3)
            moveSpeed = 1f;
    }

    private IEnumerator ChangeHeadTemporarily()
    {
        SpriteRenderer headRenderer = GetComponent<SpriteRenderer>();
        if (headRenderer == null || eatHeadSprite == null || normalHeadSprite == null)
            yield break;

        headRenderer.sprite = eatHeadSprite; // change la tête
        yield return new WaitForSecondsRealtime(1f); // 1 secondes réelles, peu importe le timeScale
        headRenderer.sprite = normalHeadSprite; // remet la tête normale
    }
    private void CheckDanger()
    {
        if (GetComponent<SpriteRenderer>().sprite == eatHeadSprite) return;

        SpriteRenderer headRenderer = GetComponent<SpriteRenderer>();
        if (headRenderer == null) return;

        float dangerDistance = 1.5f; // distance pour "sentir" le mur
        float noseOffset = 0.5f;     // offset depuis le pivot
        LayerMask wallMask = LayerMask.GetMask("Wall");

        // directions à tester : avant, droite, gauche
        Vector2[] directions = new Vector2[]
        {
        dir,                                         // devant
        new Vector2(dir.y, -dir.x),                 // droite
        new Vector2(-dir.y, dir.x)                  // gauche
        };

        bool danger = false;

        foreach (Vector2 checkDir in directions)
        {
            Vector2 nosePos = (Vector2)transform.position + checkDir * noseOffset;
            RaycastHit2D hit = Physics2D.Raycast(nosePos, checkDir, dangerDistance, wallMask);
            Debug.DrawRay(nosePos, checkDir * dangerDistance, Color.red);
            if (hit.collider != null)
            {
                danger = true;
                break;
            }
        }

        // appliquer le sprite en conséquence
        headRenderer.sprite = danger ? dangerHeadSprite : normalHeadSprite;
    }


}