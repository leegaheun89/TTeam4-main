using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class light1 : MonoBehaviour
{
    public GameObject myLight;
    // Start is called before the first frame update

    private void OnTriggerEnter(Collider other)
    {
        myLight.SetActive(true);
    }

   
}
