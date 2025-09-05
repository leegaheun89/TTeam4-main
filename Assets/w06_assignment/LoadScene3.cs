using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;//이게 있어야 scene management 어쩌구 쓸 수 있음 

public class LoadScene3 : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (gameObject.name == "LoadScene5")
        {
            SceneManager.LoadScene("Scene1");
        }
        if (gameObject.name == "LoadScene4")
        {
            SceneManager.LoadScene("Scene2");
        }
    }
}