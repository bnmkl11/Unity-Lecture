using Unity.Properties;
using UnityEngine;


// 싱글톤 : 전역적으로 접근이 가능하고 딱 한개만 존재해야하는 오브젝트인 경우 쓰는 패턴.
public class GameManager : Singleton<GameManager>
{
    private int score;
    private Timer timer;

    private void Awake()
    {
        timer = GameObject.FindAnyObjectByType<Timer>();
        timer.gameObject.SetActive(false);
    }

    // 초기화 하는 메소드.
    public void Init()
    {
        
    }

    public void AddScore(int score)
    {
        this.score += score;
        Debug.Log($"지금 점수는 : {this.score}");
    }

    /// <summary>
    /// 플레이어가 이기면 실행되는 메소드.
    /// </summary>
    public void PlayerVictory()
    {
        Debug.Log($"Clear!!!!! 점수 : {score}");
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.G))
        {
            timer.StartTimer();
        }
    }
}
