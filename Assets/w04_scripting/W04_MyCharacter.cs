using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class W04_MyCharacter : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        print("안녕!!!");
    }

    // Update is called once per frame
    void Update()
    {
        // 위쪽 방향키를 누를 때
        if (Input.GetKey(KeyCode.UpArrow))
        {
            //print("위쪽 방향키를 눌렀어요");
            // 현재 위치를 이동 방향으로 이동
            transform.Translate(Vector3.forward * 5 * Time.deltaTime);
        }

        // 아래쪽 방향키를 누를 때
        if (Input.GetKey(KeyCode.DownArrow))
        {
            //print("아래쪽 방향키를 눌렀어요");
            // 현재 위치를 뒤로 이동 방향으로 이동
            transform.Translate(-Vector3.forward   * 5* Time.deltaTime);
        }
        if (Input.GetKey(KeyCode.LeftArrow))
        {
            //print("왼쪽 방향키를 눌렀어요");
            transform.Rotate(transform.up, -5);
        }
        if (Input.GetKey(KeyCode.RightArrow))
        {
            //print("오른쪽 방향키를 눌렀어요");
            transform.Rotate(transform.up, 5);
        }
    }
  
}
    
