using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class Boom : MonoBehaviour
{
    public GameObject particle;
    public Vector3 location;
    // Start is called before the first frame update
    void Start()
    {
        location = GameObject.Find("FPSController").transform.position;
       
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void OnCollisionEnter(Collision collision)
    {
        if(collision.transform.tag == "bullet") 
        { 
        Debug.Log(collision.transform.name);
        Instantiate(particle, this.transform.position, Quaternion.identity);
        Destroy(this.gameObject);
        }
    }
   
}