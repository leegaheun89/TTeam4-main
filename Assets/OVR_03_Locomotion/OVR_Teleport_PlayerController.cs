using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// https://youtu.be/twgu-qYm5Z4?si=gZ5o_RuRXp73scDC
public class OVR_Teleport_PlayerController : MonoBehaviour
{
    public int rayLength = 10; // ray가 도달하는 거리
    public float delay = 0.1f; // ray가 표시되는 시간
    bool aboutToTeleport = false;
    bool hasTeleported = false;
    Vector3 teleportPos = new Vector3(); // teleport target
    public GameObject pointer;
    public Material lineMat;
    public GameObject Player;

    float timer = 0;

    void Start()
    {
        pointer.SetActive(false);
    }

    void Update()
    {
        //if (hasTeleported)
        //{
        //    Player.GetComponent<CharacterController>().enabled = true;
        //    Player.GetComponent<OVRPlayerController>().enabled = true;
        //    RaycastHit hit;
        //    if (Physics.Raycast(Player.transform.position, Vector3.down, out hit, 3f))
        //    {
        //        Player.transform.position = hit.point + Vector3.up;
        //    }
        //    Player.GetComponent<OVRPlayerController>().GravityModifier = 0.379f;
        //    hasTeleported = false;
        //}

        if (OVRInput.Get(OVRInput.Button.One))
        {
            RaycastHit hit;

            if (Physics.Raycast(transform.position, transform.forward, out hit, rayLength))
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

        if (OVRInput.GetUp(OVRInput.Button.One) && aboutToTeleport == true)
        {
            aboutToTeleport = false;
            Player.GetComponent<CharacterController>().enabled = false;
            //Player.GetComponent<OVRPlayerController>().GravityModifier = 0;
            Player.GetComponent<OVRPlayerController>().enabled = false;
            Player.transform.position = teleportPos + Vector3.up;
            hasTeleported = true;

            Player.GetComponent<CharacterController>().enabled = true;
            //Player.GetComponent<OVRPlayerController>().GravityModifier = 0;
            Player.GetComponent<OVRPlayerController>().enabled = true;
        }
    }
}
