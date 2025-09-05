using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class character1 : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        //아래 방향키를 누를 때
        if(Input.GetKey(KeyCode.DownArrow))
        {
            //뒤로
            transform.Translate(Vector3.forward * 20 * Time.deltaTime);
        }

        //위쪽 방향키
        if (Input.GetKey(KeyCode.UpArrow))
        {
            //앞으로
            transform.Translate(-Vector3.forward * 20 * Time.deltaTime);
        }
        if(Input.GetKey(KeyCode.LeftArrow))
        {
            //왼쪽 방향키
            transform.Rotate(transform.up, - 1);
        }
        if(Input.GetKey(KeyCode.RightArrow))
        {//오른쪽 
            transform.Rotate(transform.up, 1);
        }
        
    }
}
