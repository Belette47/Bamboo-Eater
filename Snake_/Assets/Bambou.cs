using UnityEngine;

public class Bambou : MonoBehaviour
{
    public Collider2D zoneSpawn; // Zone où le bambou peut spawn (un grand collider)
    public LayerMask obstacleLayer;  // Pour éviter de spawn dans un mur

    void Start()
    {
        Respawn();
    }

    private void OnTriggerEnter2D(Collider2D other)  //Quand le snake touche le bambou il y a un choc
    {
        if (other.CompareTag("Snake") || other.CompareTag("Wall") || other.CompareTag("Graine") || other.GetComponent<SnakeCorps>())
        {
            Respawn();
        }
    }

    public void Respawn()
    {
        Bounds bounds = zoneSpawn.bounds;
        Vector2 newPos;
        int maxTries = 500;
        int attempts = 0;
        float checkSize = 1f;

        do
        {
            // Position aléatoire DANS LA ZONE
            float x = Mathf.Round(Random.Range(bounds.min.x, bounds.max.x));
            float y = Mathf.Round(Random.Range(bounds.min.y, bounds.max.y));
            newPos = new Vector2(x, y);
            attempts++;

            // On recommence si la position tombe sur un mur
        } while (Physics2D.OverlapBox(newPos, Vector2.one * checkSize, 0f, obstacleLayer) && attempts < maxTries);

        


        transform.position = newPos;
    }
}
