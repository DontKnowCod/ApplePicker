using UnityEngine;

public class BasketController : MonoBehaviour
{
    public float speed = 10f;
    public float xMin = -7f;
    public float xMax = 7f;

    void Update()
    {
        float h = Input.GetAxis("Horizontal");
        Vector3 pos = transform.position;
        pos.x += h * speed * Time.deltaTime;
        pos.x = Mathf.Clamp(pos.x, xMin, xMax);
        transform.position = pos;
    }
}
