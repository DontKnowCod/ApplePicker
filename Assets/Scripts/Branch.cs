using UnityEngine;

public class Branch : MonoBehaviour
{
    public float destroyY = -6f;

    void Update()
    {
        if (transform.position.y < destroyY)
            Destroy(gameObject);
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Basket"))
        {
            if (GameController.Instance != null) GameController.Instance.GameOver();
            Destroy(gameObject);
        }
    }
}
