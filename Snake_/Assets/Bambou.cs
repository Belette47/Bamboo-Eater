using UnityEngine;

public class Bambou : MonoBehaviour
{
    public Collider2D zoneSpawn; // Zone où le bambou peut spawn (un grand collider)
    public LayerMask wallLayer;  // Pour éviter de spawn dans un mur

    void Start()
    {
        Respawn();
    }

    private void OnTriggerEnter2D(Collider2D other)  //Quand le snake touche le bambou il y a un choc
    {
        if (other.CompareTag("Snake"))
        {
            Respawn();
        }

        // Si c'est un mur qui bouge (objet avec MovingWalls)
        if (other.CompareTag("Wall"))
        {
            Respawn();
        }   

        if (other.GetComponent<SnakeCorps>())
        {
            Respawn();
        }   
    }

    public void Respawn()
    {
        Bounds bounds = zoneSpawn.bounds;
        Vector2 newPos;
        int maxTries = 300;
        int attempts = 0;

        do
        {
            // Position aléatoire DANS LA ZONE
            float x = Mathf.Round(Random.Range(bounds.min.x, bounds.max.x));
            float y = Mathf.Round(Random.Range(bounds.min.y, bounds.max.y));
            newPos = new Vector2(x, y);
            attempts++;

            // On recommence si la position tombe sur un mur
        } while (Physics2D.OverlapBox(newPos, Vector2.one * 0.8f, 0f, wallLayer) && attempts < maxTries);

        


        transform.position = newPos;
    }
}
