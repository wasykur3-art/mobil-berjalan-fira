using UnityEngine;

public class MobilMusuh : MonoBehaviour
{
    public float kecepatan = 3f;

    void Update()
    {
        // Musuh jalan ke kiri terus (kayak balapan)
        transform.Translate(Vector2.left * kecepatan * Time.deltaTime);

        // Kalau sudah sampai ujung kiri, muncul lagi di ujung kanan
        if (transform.position.x < -9.5f)
        {
            float yAcak = Random.Range(-2f, 2f);
            transform.position = new Vector3(9.5f, yAcak, 0);
        }
    }
}