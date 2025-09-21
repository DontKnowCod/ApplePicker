using UnityEngine;

public class Apple : MonoBehaviour
{
    public float destroyY = -6f;
    public int scoreValue = 1;

    void Update()
    {
        if (transform.position.y < destroyY)
        {
            if (GameController.Instance != null) GameController.Instance.LoseLife();
            Destroy(gameObject);
        }
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Basket"))
        {
            if (GameController.Instance != null) GameController.Instance.AddScore(scoreValue);
            Destroy(gameObject);
        }
    }
}
