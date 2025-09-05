using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class W06_Collison : MonoBehaviour
{
    public GameObject myParticle;
    // Start is called before the first frame update
    void Start()
    {
        print(gameObject.name);//이 스크립트를 컴포넌트로 갖고 있는 게임 오브젝트의 이름 출력
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void OnCollisionEnter(Collision collision) 
    {
        print("충돌 발생!");
        print(collision.gameObject.name);
        //gameObject.SetActive(false);
        print(myParticle.name);
        myParticle.SetActive(true);

    }

    void OnCollisonExit(Collision collision)
    {
        print("충돌 해제!");
        myParticle.SetActive(false);
    }

    void OnTriggerEnter(Collider other)
    {
        print("충돌!");
        myParticle.SetActive(true);

    }

    private void OnTriggerExit(Collider other)
    {
        myParticle.SetActive(false);
    }

}
