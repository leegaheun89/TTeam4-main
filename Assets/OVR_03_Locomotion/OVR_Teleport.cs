using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// https://youtu.be/twgu-qYm5Z4?si=gZ5o_RuRXp73scDC
public class OVR_Teleport : MonoBehaviour
{
    public int rayLength = 10; // ray가 도달하는 거리
    public float delay = 0.001f; // ray가 표시되는 시간
    bool aboutToTeleport = false;
    Vector3 teleportPos = new Vector3(); // teleport target
    public GameObject pointer;
    public Material lineMat;
    public GameObject Player;

    void Start()
    {
        pointer.SetActive(false);
    }

    void Update()
    {
        RaycastHit hit;

        if (OVRInput.Get(OVRInput.Button.One))
        {
            if (Physics.Raycast(transform.position, transform.forward, out hit, rayLength * 10))
            {
                if (hit.collider.gameObject.tag == "TeleportArea")
                {
                    aboutToTeleport = true;
                    teleportPos = hit.point;

                    GameObject myLine = new GameObject();
                    myLine.transform.position = transform.position;
                    myLine.AddComponent<LineRenderer>();

                    LineRenderer lr = myLine.GetComponent<LineRenderer>();
                    lr.material = lineMat;
                    lr.startWidth = 0.01f;
                    lr.endWidth = 0.01f;
                    lr.SetPosition(0, transform.position);
                    lr.SetPosition(1, hit.point);
                    GameObject.Destroy(myLine, delay);

                    pointer.SetActive(true);
                    pointer.transform.position = hit.point;
                }
                else
                {
                    aboutToTeleport = false;
                    //Vector3 v1 = transform.position;
                    //v1 = transform.TransformPoint(Vector3.forward * rayLength);

                    GameObject myLine = new GameObject();
                    myLine.transform.position = transform.position;
                    myLine.AddComponent<LineRenderer>();

                    LineRenderer lr = myLine.GetComponent<LineRenderer>();
                    lr.startColor = new Color(0.2f, 0, 1);
                    lr.endColor = new Color(1, 0, 0);
                    lr.startWidth = 0.01f;
                    lr.endWidth = 0.01f;
                    lr.SetPosition(0, transform.position);
                    lr.SetPosition(1, hit.point);
                    GameObject.Destroy(myLine, delay);

                    pointer.SetActive(false);
                }
            }
        }

        if(OVRInput.GetUp(OVRInput.Button.One) && aboutToTeleport == true)
        {
            aboutToTeleport = false;
            Player.transform.position = teleportPos;
        }
    }
}
