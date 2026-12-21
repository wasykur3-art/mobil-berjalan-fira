using UnityEngine;

public class MobilJalan : MonoBehaviour
{
    public float kecepatan = 2f;

    void Update()
    {
        // Jalan ke kanan
        transform.Translate(Vector2.right * kecepatan * Time.deltaTime);

        // Kalau sudah sampai ujung kanan, balik lagi ke kiri
        if (transform.position.x > 10)
        {
            transform.position = new Vector3(-10, transform.position.y, 0);
        }
    }
}