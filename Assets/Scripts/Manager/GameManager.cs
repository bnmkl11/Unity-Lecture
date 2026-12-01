using UnityEngine;


// 싱글톤 : 전역적으로 접근이 가능하고 딱 한개만 존재해야하는 오브젝트인 경우 쓰는 패턴.
public class GameManager : MonoBehaviour
{
    private static GameManager instance;

    private int score;

    public static GameManager Instance
    {
        get
        {
            // 즉 자기자신이 만들어지지 않은 경우. 새로 만들어야한다!!!
            if (instance == null)
            {
                // 일단은 씬에서 자기 자신의 타입이 있는 오브젝트가 있는지 찾습니다.
                instance = FindAnyObjectByType<GameManager>();

                // 아... 내 클래스 타입의 오브젝트가 없는 경우...
                // 없으면 만들자!! 내 타입을 가진 오브젝트를!!!
                if (instance == null)
                {
                    // 이제 드디어 만든다!! 나자신을!!!
                    GameObject obj = new GameObject("GameManager");
                    instance = obj.AddComponent<GameManager>();
                }
            }

            return instance;
        }
    }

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
