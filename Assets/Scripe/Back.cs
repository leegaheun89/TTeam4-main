using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ResetCharacter : MonoBehaviour
{
    private Vector3 initialPosition; // 캐릭터의 초기 위치를 저장할 변수

    void Start()
    {
        initialPosition = transform.position; // 초기 위치를 저장
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("ObstacleTag")) // gameobject의 태그를 변경해야 함
        {
            ResetCharacterPosition(); // 충돌 감지 시 캐릭터 위치 초기화
        }
    }

    void ResetCharacterPosition()
    {
        transform.position = initialPosition; // 캐릭터 위치 초기화
    }
}