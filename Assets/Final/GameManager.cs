using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    // 버튼에 연결할 함수
    public void StartGame()
    {
        // 게임 시작 시 필요한 작업을 수행
        Debug.Log("게임이 시작되었습니다!");

        // 예를 들어, 다른 씬으로 전환할 수 있습니다.
        SceneManager.LoadScene("FINAL");
    }
}
