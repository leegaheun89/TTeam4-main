using UnityEngine;
using UnityEngine.UI;

public class ScoreUI : MonoBehaviour
{
    public Text scoreText; // UI Text 오브젝트를 연결할 변수
    private int score = 0; // 게임 점수

    private void Start()
    {
        // 초기화할 때 점수 표시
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

    // 게임에서 호출하여 점수를 증가시키는 함수
    public void IncreaseScore(int amount)
    {
        score += amount;
        UpdateScoreText();
    }

    // 게임에서 호출하여 점수를 감소시키는 함수
    public void DecreaseScore(int amount)
    {
        score -= amount;
        if (score < 0)
        {
            score = 0; // 음수 점수 방지
        }
        UpdateScoreText();
    }
}