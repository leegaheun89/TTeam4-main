using System.Collections;
using System.Collections.Generic;
using UnityEngine;

using UnityEngine;

public class MoveAndChangeDirection : MonoBehaviour
{
    public float moveSpeed = 5f; // 이동 속도

    private void Update()
    {
        // 현재 위치에서 현재 앞쪽 방향으로 이동
        transform.Translate(Vector3.forward * moveSpeed * Time.deltaTime);
    }

    private void OnCollisionEnter(Collision collision)
    {
        // 충돌이 감지되면 방향을 랜덤으로 변경
        ChangeDirection();
    }

    private void ChangeDirection()
    {
        // 현재 회전 각도를 얻어옴
        Vector3 currentRotation = transform.eulerAngles;

        // Y 축을 기준으로 90도 단위로 랜덤하게 회전
        float randomRotation = Random.Range(0, 4) * 90f;

        // 랜덤 회전을 현재 회전에 추가하여 방향 변경
        transform.eulerAngles = new Vector3(currentRotation.x, currentRotation.y + randomRotation, currentRotation.z);
    }
}