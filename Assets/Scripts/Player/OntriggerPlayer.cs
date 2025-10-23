using UnityEngine;

public class OntriggerPlayer : VanMonoBeha
{
    [SerializeField] GameManager gameManager;
    const string Obstacle = "Obstacle";
    const string Scoring = "Scoring";

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.CompareTag(Obstacle))
        {
            this.gameManager.GameOver();
        }
        else if(collision.CompareTag(Scoring))
        {
            this.gameManager.IncreaseScore();
        }
    }
}
