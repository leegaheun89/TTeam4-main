using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class OVR_Transform : MonoBehaviour
{
    public GameObject Player;
    public float moveSpeed = 10;
    public float rotSpeed = 100;

    void Update()
    {
        Quaternion headRotationFlat = Quaternion.Euler(0, Camera.main.transform.eulerAngles.y, 0);        

        if (OVRInput.Get(OVRInput.RawButton.RThumbstickUp))
        {
            //Player.transform.Translate(Player.transform.forward * moveSpeed * Time.deltaTime);
            Player.transform.Translate(headRotationFlat * Vector3.forward * moveSpeed * Time.deltaTime);
        }

        if (OVRInput.Get(OVRInput.RawButton.RThumbstickDown))
        {
            //Player.transform.Translate(-Player.transform.forward * moveSpeed * Time.deltaTime);
            Player.transform.Translate(headRotationFlat * (-Vector3.forward) * moveSpeed * Time.deltaTime);
        }

        if (OVRInput.Get(OVRInput.RawButton.RThumbstickLeft))
        {
            Player.transform.Rotate(-Vector3.up * rotSpeed * Time.deltaTime);
        }

        if (OVRInput.Get(OVRInput.RawButton.RThumbstickRight))
        {
            Player.transform.Rotate(Vector3.up * rotSpeed * Time.deltaTime);
        }

        //if (OVRInput.Get(OVRInput.RawButton.RThumbstickLeft))
        //{
        //    Player.transform.Rotate(-Vector3.up * rotSpeed * Time.deltaTime);
        //}

        //if (OVRInput.Get(OVRInput.RawButton.RThumbstickRight))
        //{
        //    Player.transform.Rotate(Vector3.up * rotSpeed * Time.deltaTime);
        //}
    }
}
