using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class TNAirPlane : MonoBehaviour
{
    public TMP_Text Text;

    public float thrust = 0f;
    public float minspeed = 500f;
    public float topspeed = 200f;
    public float maxSpeedIncrement = 500f;
    public float defaultLift = 1f;
    public float flapSpeed = 2f;
    public Slider thrustSlider;

    public GameObject leftWingFlap;
    public GameObject rightWingFlap;

    public GameObject tailFlap1;
    public GameObject tailFlap2;
    public GameObject tailFlap3;

    public GameObject[] propellers;

    float goingUp, rotateRight, slideRight, dynamicLift;
    bool isSpeedingUp;

    float speedIncrement = 5f;
    float previousSpeedIncrement;

    Rigidbody rb;

    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        goingUp = 0f;
        rotateRight = 0f;

        thrustSlider.onValueChanged.AddListener(delegate {
            ValueChangeCheck();
        });


    }

    void FixedUpdate()
    {
        if (isSpeedingUp)
            thrust += speedIncrement * Time.deltaTime;
        else
            thrust -= 0.5f * Time.deltaTime;

        thrust = Mathf.Clamp(thrust, minspeed, thrustSlider.value * topspeed);

        transform.Translate(0, 0, thrust * Time.deltaTime);
        transform.Rotate(dynamicLift, 0, 0);

        //Down
        if (OVRInput.Get(OVRInput.Button.One) || goingUp > 0f)
        {
            transform.Rotate(.5f * thrustSlider.value, 0, 0);
        }
        //Up
        if (OVRInput.Get(OVRInput.Button.Two) || goingUp < 0f)
        {
            transform.Rotate(-.5f * thrustSlider.value, 0, 0);
        }
        //RotateLeft
        if (OVRInput.Get(OVRInput.Button.PrimaryIndexTrigger) || rotateRight < 0f)
        {
            transform.Rotate(0, 0, .5f * thrustSlider.value);
        }
        //RotateRight
        if (OVRInput.Get(OVRInput.Button.SecondaryIndexTrigger) || rotateRight > 0f)
        {
            transform.Rotate(0, 0, -.5f * thrustSlider.value);
        }
        //SlideLeft
        if (OVRInput.Get(OVRInput.Button.PrimaryThumbstickLeft) || slideRight < 0f)
        {
            transform.Rotate(0, -.5f * thrustSlider.value, 0);
        }
        //SlideRight
        if (OVRInput.Get(OVRInput.Button.PrimaryThumbstickRight) || slideRight > 0f)
        {
            transform.Rotate(0, .5f * thrustSlider.value, 0);
        }

      

        //Flips
        //Down
        if (OVRInput.Get(OVRInput.Button.One) || goingUp > 0f)
        {
            if (leftWingFlap.transform.localEulerAngles.x > 315 || leftWingFlap.transform.localEulerAngles.x < 180)
                leftWingFlap.transform.Rotate(-flapSpeed, 0, 0);
            if (rightWingFlap.transform.localEulerAngles.x > 315 || rightWingFlap.transform.localEulerAngles.x < 180)
                rightWingFlap.transform.Rotate(-flapSpeed, 0, 0);

            if (tailFlap2.transform.localEulerAngles.x > 315 || tailFlap2.transform.localEulerAngles.x < 180)
                tailFlap2.transform.Rotate(-flapSpeed, 0, 0);
            if (tailFlap3.transform.localEulerAngles.x > 315 || tailFlap3.transform.localEulerAngles.x < 180)
                tailFlap3.transform.Rotate(-flapSpeed, 0, 0);
        }
        //Up
        else if (OVRInput.Get(OVRInput.Button.Two) || goingUp < 0f)
        {
            if (leftWingFlap.transform.localEulerAngles.x < 45 || leftWingFlap.transform.localEulerAngles.x > 180)
                leftWingFlap.transform.Rotate(flapSpeed, 0, 0);
            if (rightWingFlap.transform.localEulerAngles.x < 45 || rightWingFlap.transform.localEulerAngles.x > 180)
                rightWingFlap.transform.Rotate(flapSpeed, 0, 0);

            if (tailFlap2.transform.localEulerAngles.x < 45 || tailFlap2.transform.localEulerAngles.x > 180)
                tailFlap2.transform.Rotate(flapSpeed, 0, 0);
            if (tailFlap3.transform.localEulerAngles.x < 45 || tailFlap3.transform.localEulerAngles.x > 180)
                tailFlap3.transform.Rotate(flapSpeed, 0, 0);
        }
        //RotateLeft
        else if (OVRInput.Get(OVRInput.Button.PrimaryIndexTrigger) || rotateRight < 0f)
        {
            if (leftWingFlap.transform.localEulerAngles.x < 45 || leftWingFlap.transform.localEulerAngles.x > 180)
                leftWingFlap.transform.Rotate(flapSpeed, 0, 0);
            if (rightWingFlap.transform.localEulerAngles.x > 315 || rightWingFlap.transform.localEulerAngles.x < 180)
                rightWingFlap.transform.Rotate(-flapSpeed, 0, 0);

            transform.Rotate(0, 0, .5f * thrustSlider.value);
        }
        //RotateRight
        else if (OVRInput.Get(OVRInput.Button.SecondaryIndexTrigger) || rotateRight > 0f)
        {
            if (leftWingFlap.transform.localEulerAngles.x > 315 || leftWingFlap.transform.localEulerAngles.x < 180)
                leftWingFlap.transform.Rotate(-flapSpeed, 0, 0);
            if (rightWingFlap.transform.localEulerAngles.x < 45 || rightWingFlap.transform.localEulerAngles.x > 180)
                rightWingFlap.transform.Rotate(flapSpeed, 0, 0);
        }
        //SlideLeft
        else if (OVRInput.Get(OVRInput.Button.PrimaryThumbstickLeft) || slideRight < 0f)
        {

            if (tailFlap1.transform.localEulerAngles.y < 45 || tailFlap1.transform.localEulerAngles.y > 180)
                tailFlap1.transform.Rotate(0, flapSpeed, 0);
        }
        //SlideRight
        else if (OVRInput.Get(OVRInput.Button.PrimaryThumbstickRight) || slideRight > 0f)
        {
            if (tailFlap1.transform.localEulerAngles.y > 315 || tailFlap1.transform.localEulerAngles.y < 180)
                tailFlap1.transform.Rotate(0, -flapSpeed, 0);
        }
        else
        {
            if (leftWingFlap.transform.localRotation.x < 0)
            {
                leftWingFlap.transform.Rotate(flapSpeed, 0, 0);
            }
            if (rightWingFlap.transform.localRotation.x < 0)
            {
                rightWingFlap.transform.Rotate(flapSpeed, 0, 0);
            }
            if (leftWingFlap.transform.localRotation.x > 0)
            {
                leftWingFlap.transform.Rotate(-flapSpeed, 0, 0);
            }
            if (rightWingFlap.transform.localRotation.x > 0)
            {
                rightWingFlap.transform.Rotate(-flapSpeed, 0, 0);
            }

            if (tailFlap1.transform.localRotation.y > 0)
            {
                tailFlap1.transform.Rotate(0, -flapSpeed, 0);
            }
            if (tailFlap1.transform.localRotation.y < 0)
            {
                tailFlap1.transform.Rotate(0, flapSpeed, 0);
            }

            if (tailFlap2.transform.localRotation.x < 0)
            {
                tailFlap2.transform.Rotate(flapSpeed, 0, 0);
            }
            if (tailFlap2.transform.localRotation.x > 0)
            {
                tailFlap2.transform.Rotate(-flapSpeed, 0, 0);
            }

            if (tailFlap3.transform.localRotation.x < 0)
            {
                tailFlap3.transform.Rotate(flapSpeed, 0, 0);
            }
            if (tailFlap3.transform.localRotation.x > 0)
            {
                tailFlap3.transform.Rotate(-flapSpeed, 0, 0);
            }
        }

        //Propeller rotation
        for (int i = 0; i < propellers.Length; i++)
        {
            propellers[i].transform.Rotate(0, 0, (thrust * 10f) + 3f);
        }


    }

    public void GoUpDown(float v)
    {
        goingUp = v;
    }

    public void GoLeftRight(float v)
    {
        rotateRight = v;
    }

    public void SlideLeftRight(float v)
    {
        slideRight = v;
    }

    public void ValueChangeCheck()
    {
        speedIncrement = thrustSlider.value * maxSpeedIncrement;
        if (speedIncrement > previousSpeedIncrement)
            isSpeedingUp = true;
        else if (speedIncrement < previousSpeedIncrement)
            isSpeedingUp = false;
        previousSpeedIncrement = speedIncrement;
        dynamicLift = thrustSlider.value * defaultLift;
    }

    void OnTriggerEnter(Collider col)
    {
        if (col.tag == "Runway")
            minspeed = 0f;
    }

    void OnTriggerExit(Collider col)
    {
        if (col.tag == "Runway")
            minspeed = 7.5f;
    }


}
