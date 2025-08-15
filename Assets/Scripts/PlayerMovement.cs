using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float moveSpeed = 10f; // hareket hýzý
    public float rotationSpeed = 100f; // sað-sol dönme hýzý

    void Update()
    {
        // Dikey hareket (ileri-geri) W-S ile
        float moveInput = Input.GetAxis("Vertical"); // W = 1, S = -1
        transform.Translate(Vector3.forward * moveInput * moveSpeed * Time.deltaTime);

        // Yatay dönüþ (sað-sol) A-D ile
        float rotationInput = Input.GetAxis("Horizontal"); // A = -1, D = 1
        transform.Rotate(Vector3.up * rotationInput * rotationSpeed * Time.deltaTime);
    }
}

