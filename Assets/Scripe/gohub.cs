using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class gohub : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }

    private void OnTriggerEnter(Collider other)
    {
        //print($"trigger occurred with: {other.gameObject.name}, {other.gameObject.tag}");
        if (other.gameObject.tag == "gohub")
        {
           // print("gohub hit");
            SceneManager.LoadScene("Hub");
        }
    }
}
