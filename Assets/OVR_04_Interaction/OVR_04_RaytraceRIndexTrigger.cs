using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class OVR_04_RaytraceRIndexTrigger : MonoBehaviour
{
    public int rayLength = 100; // ray가 도달하는 거리
    public Material lineMat;
    public GameObject Controller;
    bool isAiming = false;
    public TMP_Text Text;
    string AimedObject = "";

    void Start()
    {
        
    }

    void Update()
    {
        RaycastHit hit;

        if (OVRInput.Get(OVRInput.RawButton.RIndexTrigger))
        {
            if (Physics.Raycast(Controller.transform.position, Controller.transform.forward, out hit, rayLength))
            {
                Text.text = hit.collider.gameObject.name;
                AimedObject = hit.collider.gameObject.name;
                isAiming = true;

                GameObject myLine = new GameObject();
                myLine.transform.position = Controller.transform.position;
                myLine.AddComponent<LineRenderer>();

                LineRenderer lr = myLine.GetComponent<LineRenderer>();
                lr.material = lineMat;
                lr.startWidth = 0.01f;
                lr.endWidth = 0.01f;
                lr.SetPosition(0, Controller.transform.position);
                lr.SetPosition(1, hit.point);
                GameObject.Destroy(myLine, 0.01f);
            }
        }

        if (OVRInput.GetUp(OVRInput.RawButton.RIndexTrigger) && isAiming == true)
        {
            isAiming = false;
            Text.text = "";

            if (AimedObject == "Cube")
            {
                SceneManager.LoadScene("OVR_04B_RaytraceRIndexTrigger");
            }
            else if(AimedObject == "Capsule")
            {
                SceneManager.LoadScene("OVR_04_RaytraceRIndexTrigger");
            }
        }
    }
}
