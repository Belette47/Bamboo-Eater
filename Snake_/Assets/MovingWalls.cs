using UnityEngine;

public class MovingWalls : MonoBehaviour
{
    [Header("Réglages du mouvement")]
    public float moveSpeed;  // vitesse à laquelle les murs avancent
    public float minDistance;  // distance minimale entre les murs (pour éviter qu'ils se superposent)
    public float maxDistance;    // Distance maximale entre les murs



    // Les références vers tes 4 murs
    public Transform topWall;
    public Transform bottomWall;
    public Transform leftWall;
    public Transform rightWall;

    private void Start()
    {
        moveSpeed = 0.5f;

        // Ajuster selon le niveau sélectionné
        if (DataLevel.currentLevel == 1)
            moveSpeed = 1f;  // lent
        else if (DataLevel.currentLevel == 2)
            moveSpeed = 2.5f;  // moyen
        else if (DataLevel.currentLevel == 3)
            moveSpeed = 4f;  // rapide
    }

    void Update()
    {
        // On rapproche le mur du haut vers le bas
        if (Vector2.Distance(topWall.position, bottomWall.position) > minDistance)
        {
            topWall.position += Vector3.down * moveSpeed * Time.deltaTime;
            bottomWall.position += Vector3.up * moveSpeed * Time.deltaTime;
        }

        // On rapproche les murs de gauche et de droite vers le centre
        if (Vector2.Distance(leftWall.position, rightWall.position) > minDistance)
        {
            leftWall.position += Vector3.right * moveSpeed * Time.deltaTime;
            rightWall.position += Vector3.left * moveSpeed * Time.deltaTime;
        }
    }

    public void ExpandWalls()
    {
        // Distance de recul des murs
        float expandAmount = 1f;


        if (DataLevel.currentLevel == 1)
            expandAmount = 1f;
        else if (DataLevel.currentLevel == 2)
            expandAmount = 1.5f;
        else if (DataLevel.currentLevel == 3)
            expandAmount = 2f;



        // Les murs reculent dans leur direction respective
        topWall.position += Vector3.up * expandAmount;
        bottomWall.position += Vector3.down * expandAmount;
        leftWall.position += Vector3.left * expandAmount;
        rightWall.position += Vector3.right * expandAmount;

        // Bloquer les murs à une coordonnée fixe
        topWall.position = new Vector3(topWall.position.x, Mathf.Min(topWall.position.y, 15.8f), topWall.position.z);
        bottomWall.position = new Vector3(bottomWall.position.x, Mathf.Max(bottomWall.position.y, -15.8f), bottomWall.position.z);
        leftWall.position = new Vector3(Mathf.Max(leftWall.position.x, -23.7f), leftWall.position.y, leftWall.position.z);
        rightWall.position = new Vector3(Mathf.Min(rightWall.position.x, 23.6f), rightWall.position.y, rightWall.position.z);

    }
}
    

