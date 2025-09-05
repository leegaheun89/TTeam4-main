using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class hubmove : MonoBehaviour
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
        print($"trigger occurred with: {other.gameObject.name}, {other.gameObject.tag}");
        if (other.gameObject.tag == "gar")
        {
            print("gar hit");
            SceneManager.LoadScene("Space_01");
        }

        if (other.gameObject.tag == "test")
        {
            print("test hit");
            SceneManager.LoadScene("SampleScene");
        }

        if (other.gameObject.tag == "fight")
        {
            print("fight hit");
            SceneManager.LoadScene("New Scene");
        }

        if (other.gameObject.tag == "Man")
        {
            print("Man hit");
            SceneManager.LoadScene("FINAL");
        }


        if (other.gameObject.name == "uploads_files_3455318_arcade")
        {

            print("uploads_files_3455318_arcade");
            SceneManager.LoadScene("SampleScene");
        }

    }
}
