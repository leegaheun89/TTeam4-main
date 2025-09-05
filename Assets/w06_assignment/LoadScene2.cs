using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;//이게 있어야 scene management 어쩌구 쓸 수 있음 

public class LoadScene2 : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (gameObject.name == "LoadScene3")
        {
            SceneManager.LoadScene("Scene3");
        }
        if (gameObject.name == "LoadScene4")
        {
            SceneManager.LoadScene("Scene2");
        }
    }
}
