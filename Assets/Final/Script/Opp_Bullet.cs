using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Opp_Bullet : MonoBehaviour
{
    public Vector3 location;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        transform.Translate(Vector3.forward * 1f);
    }
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.transform.tag == "enemy")
            Destroy(gameObject);

    }
}
