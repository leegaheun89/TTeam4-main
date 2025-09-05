using UnityEngine;
using UnityEngine.UI;

public class ScoreManager : MonoBehaviour
{
    public Text scoreText; // UI Text 오브젝트를 연결할 변수
    private int score = 0; // 게임 점수

    private void Start()
    {
        // 초기화할 때 점수 표시
        UpdateScoreText();
    }

    private void OnTriggerEnter(Collider other)
    {
        // 특정 물체와 충돌하면 점수 증가 및 물체 제거
        if (other.CompareTag("character")) // 여기서 "TargetObject"는 특정 물체의 태그입니다.
        {
            IncreaseScore();
            Destroy(other.gameObject); // 충돌한 물체 제거
        }
    }

    private void IncreaseScore()
    {
        // 점수 증가 및 텍스트 갱신
        score++;
        UpdateScoreText();
    }

    private void UpdateScoreText()
    {
        // UI Text에 현재 점수를 표시
        if (scoreText != null)
        {
            scoreText.text = "Score: " + score;
        }
    }
}
