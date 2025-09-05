using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class W05_AudioControl2 : MonoBehaviour
{
    AudioSource audioSource;
    // Start is called before the first frame update
    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    void OnMouseDown()
    {
        if(audioSource.isPlaying)
        {
            Debug.Log("stop");
            audioSource.Stop();

        }
        else
        {
            Debug.Log("play");
            audioSource.Play();
        }
        //게임오브젝트를 클릭했을 때 
        Debug.Log("hello!");
    }
}
