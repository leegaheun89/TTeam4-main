using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class OVR_02_ControllerPosition : MonoBehaviour
{
    // https://developer.oculus.com/documentation/unity/unity-ovrinput/
    // https://developer.oculus.com/documentation/unity/unity-tutorial-basic-controller-input/

    public Camera sceneCamera;          // ovr camera
    public Transform trackingSpace;
    private Vector3 targetPosition;     // target object position
    private Quaternion targetRotation;  // target object rotation
    private Vector3 targetVelocity;     // target object position
    private Vector3 targetAngulatVelocity;  // target object rotation
    private float step;                 // smooth animating
    public GameObject MyCube;           // object to control
    public TMP_Text Text;

    void Start()
    {
        MyCube.transform.position = sceneCamera.transform.position + sceneCamera.transform.forward * 3.0f;
    }

    void Update()
    {
        step = 5.0f * Time.deltaTime;

        // Touch Controller
        //targetPosition = OVRInput.GetLocalControllerPosition(OVRInput.Controller.RTouch) * 1f + Vector3.up * 2f + Vector3.forward * 1f;
        targetPosition = OVRInput.GetLocalControllerPosition(OVRInput.Controller.RTouch) + Vector3.up * 2f;
        targetRotation = OVRInput.GetLocalControllerRotation(OVRInput.Controller.RTouch);
        targetVelocity = OVRInput.GetLocalControllerVelocity(OVRInput.Controller.RTouch);
        targetAngulatVelocity = OVRInput.GetLocalControllerAngularVelocity(OVRInput.Controller.RTouch);

        Text.text = $"Pos: {targetPosition} \nRot: {targetRotation} \nVel: {targetVelocity} \nAngularVel: {targetAngulatVelocity}";

        centerCube();
    }

    void centerCube()
    {
        //targetPosition += sceneCamera.transform.position + sceneCamera.transform.forward * 3.0f;
        //targetRotation = Quaternion.LookRotation(MyCube.transform.position - sceneCamera.transform.position);

        //MyCube.transform.position = Vector3.Lerp(MyCube.transform.position, targetPosition, step);
        //MyCube.transform.rotation = Quaternion.Slerp(MyCube.transform.rotation, targetRotation, step);

        MyCube.transform.position = targetPosition;
        MyCube.transform.rotation = targetRotation;
    }
}
