using UnityEngine;
using UnityEngine.SceneManagement;

public class RestartOnCollision : MonoBehaviour
{
    private void OnCollisionEnter(Collision collision)
    {
        // 충돌한 물체의 이름이 "character" 또는 "cube"인지 확인
        if (collision.gameObject.name == "character" || collision.gameObject.name == "ghost")
        {
            // 현재 씬을 다시 로드하여 게임을 재시작
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }
}