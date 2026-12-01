using UnityEngine;

public class PlayerScoreController : MonoBehaviour
{
    // 코인 먹기용 점수 스코어.
    private int score;

    public int Score
    {
        get
        {
            return score;
        }
    }

    /// <summary>
    ///  점수를 증가시켜주는 메소드.
    /// </summary>
    /// <param name="score"></param>
    public void AddScore(int score)
    {
        this.score += score;
    }
}
