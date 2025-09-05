using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class light : MonoBehaviour
{
    public GameObject myLight;
    // Start is called before the first frame update

    private void OnTriggerEnter(Collider other)
    {
        myLight.SetActive(true);
    }

    private void OnTriggerExit(Collider other)
    {
        myLight.SetActive(false);
    }
}
