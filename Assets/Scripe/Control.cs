using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Control: MonoBehaviour
{
    public float moveSpeed = 10.0f; // Adjust the speed as needed
    public float rotationSpeed = 100.0f; // Adjust the rotation speed as needed

    // Update is called once per frame
    void Update()
    {
        // Check if the up keyboard key is pressed
        if (Input.GetKey(KeyCode.UpArrow))
        {
            // Move the GameObject forward
            transform.Translate(Vector3.forward * moveSpeed * Time.deltaTime);
        }

        if (Input.GetKey(KeyCode.DownArrow))
        {
            // Move the GameObject back
            transform.Translate(Vector3.back * moveSpeed * Time.deltaTime);
        }

        if (Input.GetKey(KeyCode.LeftArrow))
        {
            // Rotate the GameObject to the left
            transform.Rotate(Vector3.up, -rotationSpeed * Time.deltaTime);
        }

        if (Input.GetKey(KeyCode.RightArrow))
        {
            // Rotate the GameObject to the Right
            transform.Rotate(Vector3.up, rotationSpeed * Time.deltaTime);
        }
    }
}
