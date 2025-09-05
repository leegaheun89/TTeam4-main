using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class OVR_04_Pinch : MonoBehaviour
{
    // https://developer.oculus.com/documentation/unity/unity-tutorial-basic-hand-tracking/

    public Camera sceneCamera;
    public OVRHand leftHand;
    public OVRHand rightHand;
    public OVRSkeleton skeleton;

    private Vector3 targetPosition;
    private Quaternion targetRotation;
    private float step;
    private bool isLeftIndexFingerPinching, isRightIndexFingerPinching;

    private LineRenderer line;
    private Transform p0;
    private Transform p1;
    private Transform p2;

    private Transform handIndexTipTransform;
    public GameObject MyCube;

    void Start()
    {
        MyCube.transform.position = sceneCamera.transform.position + sceneCamera.transform.forward * 1.0f;
        line = MyCube.GetComponent<LineRenderer>();
    }

    void Update()
    {
        step = 5.0f * Time.deltaTime;

        if (leftHand.IsTracked)
        {
            isLeftIndexFingerPinching = leftHand.GetFingerIsPinching(OVRHand.HandFinger.Index);

            if (isLeftIndexFingerPinching)
            {
                line.enabled = true;

                pinchCube();

                // New lines added below this point
                foreach (var b in skeleton.Bones)
                {
                    if (b.Id == OVRSkeleton.BoneId.Hand_IndexTip)
                    {
                        handIndexTipTransform = b.Transform;
                        break;
                    }
                }

                p0 = MyCube.transform;
                p2 = handIndexTipTransform;
                p1 = sceneCamera.transform;
                p1.position += sceneCamera.transform.forward * 0.3f;

                DrawCurve(p0.position, p1.position, p2.position);
                // New lines added above this point
            }
            else
            {
                line.enabled = false;
            }
        }

        if (rightHand.IsTracked)
        {
            isRightIndexFingerPinching = rightHand.GetFingerIsPinching(OVRHand.HandFinger.Index);

            if (isRightIndexFingerPinching)
            {
                Rigidbody rb = MyCube.GetComponent<Rigidbody>();
                rb.velocity = Vector3.zero;
                rb.angularVelocity = Vector3.zero;
            }

        }
    }

    void pinchCube()
    {
        targetPosition = leftHand.transform.position - leftHand.transform.forward * 0.1f;
        targetRotation = Quaternion.LookRotation(MyCube.transform.position - leftHand.transform.position);

        MyCube.transform.position = Vector3.Lerp(MyCube.transform.position, targetPosition, step);
        MyCube.transform.rotation = Quaternion.Slerp(MyCube.transform.rotation, targetRotation, step);
    }

    void DrawCurve(Vector3 point_0, Vector3 point_1, Vector3 point_2)
    {
        line.positionCount = 200;
        Vector3 B = new Vector3(0, 0, 0);
        float t = 0f;

        for (int i = 0; i < line.positionCount; i++)
        {
            t += 0.005f;
            B = (1 - t) * (1 - t) * point_0 + 2 * (1 - t) * t * point_1 + t * t * point_2;
            line.SetPosition(i, B);
        }
    }
}
