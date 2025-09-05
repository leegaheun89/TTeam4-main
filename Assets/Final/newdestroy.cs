using UnityEngine;

public class newdestroy : MonoBehaviour
{
    public string targetObjectTag = "character"; // 특정 물체의 태그를 여기에 설정

    private void OnCollisionEnter(Collision collision)
    {
        // 충돌한 물체의 태그가 특정 물체의 태그와 일치하는지 확인
        if (collision.gameObject.CompareTag(targetObjectTag))
        {
            // 충돌한 물체가 특정 물체와 같다면 해당 물체를 파괴
            Destroy(gameObject);
        }
    }
}