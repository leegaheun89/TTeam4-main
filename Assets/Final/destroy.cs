using UnityEngine;

public class DestroyOnCollision : MonoBehaviour
{
    public string targetObjectName = "OVRCameraRig"; // 특정 물체의 이름을 여기에 설정

    private void OnCollisionEnter(Collision collision)
    {
        // 충돌한 물체의 태그가 특정 물체의 태그와 일치하는지 확인
        if (collision.gameObject.CompareTag(targetObjectName))
        {
            // 충돌한 물체가 특정 물체와 같다면 해당 물체를 파괴
            Destroy(gameObject);
        }
    }
}