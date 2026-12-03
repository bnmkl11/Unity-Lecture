using UnityEngine;


// 싱글톤 : 전역적으로 접근이 가능하고 딱 한개만 존재해야하는 오브젝트인 경우 쓰는 패턴.
public class GameManager : Singleton<GameManager>
{
    private int score;

    public void AddScore(int score)
    {
        this.score += score;
    }

    /// <summary>
    /// 플레이어가 이기면 실행되는 메소드.
    /// </summary>
    public void PlayerVictory()
    {
        Debug.Log($"Clear!!!!! 점수 : {score}");
    }
}
