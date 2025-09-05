using UnityEngine;

public class ResetObjectXYZ : MonoBehaviour
{
    private Vector3 initialPosition; // 오브젝트의 초기 위치를 저장할 변수

    private void Start()
    {
        initialPosition = transform.position; // 시작 시 초기 위치 저장
    }

    private void OnCollisionEnter(Collision collision)
    {
        // 만약 충돌한 오브젝트의 태그가 "Player"라면 초기 위치로 되돌립니다.
        if (collision.gameObject.CompareTag("Over"))
        {
            ResetToInitialPosition();
        }
    }

    // 오브젝트의 x, y, z 값을 초기 위치로 되돌리는 함수
    private void ResetToInitialPosition()
    {
        transform.position = initialPosition; // 오브젝트를 초기 위치로 이동시킵니다.
        // 여기서 필요한 경우 다른 초기화 동작을 수행할 수 있습니다.
    }
}