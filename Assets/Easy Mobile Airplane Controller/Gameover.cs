using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class planeexplode : MonoBehaviour
{

    private float countdownTimer = 1f; // 카운트다운 시간
    private bool gameStarted = false;






    // Start is called before the first frame update
    void Start()
    {

        Time.timeScale = 0f; // 게임 시작 전에 게임을 멈춤
        UpdateCountdownText(); // 초기 카운트다운 텍스트 설정

    }

    // Update is called once per frame
    void Update()
    {
        if (!gameStarted)
        {
            countdownTimer -= Time.unscaledDeltaTime; // 실제 시간을 사용하여 카운트다운 감소

            if (countdownTimer <= 0f)
            {
                countdownTimer = 1f;
                StartGame(); // 게임 시작 함수 호출
            }

            UpdateCountdownText(); // 카운트다운 텍스트 업데이트
        }
    }



    void UpdateCountdownText()
    {
        int seconds = Mathf.CeilToInt(countdownTimer);
    
    }

    void StartGame()
    {
        gameStarted = true;
        Time.timeScale = 1f; // 게임 시작 시간 스케일을 원래대로 돌려놓음

        // 게임 시작하는 로직을 이곳에 추가
    }





    private void OnCollisionEnter(UnityEngine.Collision collision)
    {
        {
            print("Game Over");



            StartCoroutine(ReloadSceneAfterDelay(1f)); // 씬을 재로드하는 함수 호출




        }




        




        IEnumerator ReloadSceneAfterDelay(float delay)
        {
            yield return new WaitForSeconds(delay); // 지정한 시간 동안 대기
            Time.timeScale = 1f; // 게임 일시 정지

            int currentSceneIndex = SceneManager.GetActiveScene().buildIndex; // 현재 씬의 인덱스 가져오기
            SceneManager.LoadScene(currentSceneIndex); // 현재 씬 다시 로드
        }





    }
}
