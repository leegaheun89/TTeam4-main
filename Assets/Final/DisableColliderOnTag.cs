using UnityEngine;

public class DisableColliderOnTag : MonoBehaviour
{
    public string disabledTag = "ghost"; // Collider가 작동하지 않아야 할 물체의 태그

    private void OnCollisionEnter(Collision collision)
    {
        // 충돌한 물체의 태그가 일치하면 자신의 Collider를 비활성화
        if (collision.gameObject.CompareTag(disabledTag))
        {
            DisableCollider();
        }
    }

    private void DisableCollider()
    {
        // 자신의 Collider를 비활성화
        Collider collider = GetComponent<Collider>();
        if (collider != null)
        {
            collider.enabled = false;
        }
    }
}