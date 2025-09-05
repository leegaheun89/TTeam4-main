using UnityEngine;

public class ObjectMovement : MonoBehaviour
{
    private Vector3 initialPosition; // 초기 위치 저장용 변수
    private bool movingForward = true; // 물체가 현재 전진 중인지 여부
    private float moveDistance = 8000.0f; // 이동할 거리
    private float moveSpeed = 1000.0f; // 이동 속도

    void Start()
    {
        initialPosition = transform.position; // 초기 위치 저장
    }

    void Update()
    {
        if (movingForward)
        {
            // 물체를 z 방향으로 이동
            transform.Translate(Vector3.forward * moveSpeed * Time.deltaTime);

            // 이동한 거리가 moveDistance에 도달하면
            if (Vector3.Distance(initialPosition, transform.position) >= moveDistance)
            {
                transform.position = initialPosition; // 처음 위치로 이동
                movingForward = false; // 전진 중지
            }
        }
        else
        {
            // 다시 처음 위치로 되돌아가기 위해 초기 위치로 이동
            transform.position = initialPosition;
            movingForward = true; // 다시 전진 시작
        }
    }
}