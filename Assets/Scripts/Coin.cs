using UnityEngine;

public class Coin : MonoBehaviour
{
    [SerializeField]
    private int score = 10;

    // 동전의 회전하는 스피드.
    public float turnSpeed = 90;

    private void Update()
    {
        transform.Rotate (Vector3.up * turnSpeed * Time.deltaTime, Space.World);
    }

    // 코인이 플레이어랑 닿으면 플레이어의 점수를 증가시켜준다.
    private void OnTriggerEnter(Collider other)
    {
        // 태그가 플레이어인 경우에만 통과시켜준다!!
        if (other.gameObject.CompareTag("Player") == false)
            return;

        GameManager.Instance.AddScore(score);

        Destroy(gameObject);
    }

}
