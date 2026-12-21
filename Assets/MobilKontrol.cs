using UnityEngine;
using UnityEngine.InputSystem;

public class MobilKontrol : MonoBehaviour
{
    public float kecepatan = 8f;

    void Update()
    {
        float jalanX = 0f;
        float jalanY = 0f;

        if (Keyboard.current != null)
        {
            if (Keyboard.current.rightArrowKey.isPressed || Keyboard.current.dKey.isPressed)
            {
                jalanX = 1f;
            }
            if (Keyboard.current.leftArrowKey.isPressed || Keyboard.current.aKey.isPressed)
            {
                jalanX = -1f;
            }
            if (Keyboard.current.upArrowKey.isPressed || Keyboard.current.wKey.isPressed)
            {
                jalanY = 1f;
            }
            if (Keyboard.current.downArrowKey.isPressed || Keyboard.current.sKey.isPressed)
            {
                jalanY = -1f;
            }
        }

        Vector3 gerak = new Vector3(jalanX, jalanY, 0);
        transform.Translate(gerak * kecepatan * Time.deltaTime);

        // Kalau sudah keluar kanan, muncul lagi dari kiri - jadi FULL!
        if (transform.position.x > 10f)
        {
            transform.position = new Vector3(-10f, transform.position.y, 0);
        }
        if (transform.position.x < -10f)
        {
            transform.position = new Vector3(10f, transform.position.y, 0);
        }
    }
}