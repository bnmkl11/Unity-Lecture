using System.Collections;
using UnityEngine;

public class Timer : MonoBehaviour
{
    // 코루틴을 저장할 수 있다!!!!!!!!!!!
    private Coroutine coroutine;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            if (coroutine != null)
            {
                StopCoroutine(coroutine);
            }

            coroutine = null;
        }
    }

    private void Start()
    {
        Debug.Log("Start 실행.");
    }

    private void Awake()
    {
        // 코루틴을 호출실행.
        // TimerCoroutine(); 이렇게 실행하는것이 아니다!! 코루틴은!!
        GameManager.Instance.Init();
        Debug.Log("Awake 실행.");
    }

    public void StartTimer()
    {
        // 비활성화 될때는 처리 안된게 만들자!!
        if (gameObject.activeSelf == false)
            return;

        coroutine = StartCoroutine(TimerCoroutine());
    }

    // 기본적인 코루틴 메소드.
    IEnumerator TimerCoroutine()
    {
        Debug.Log("3");
        // 1초 지연을 둬서 1초뒤에 해야함!!!
        yield return new WaitForSeconds(1f);
        Debug.Log("2");
        // 1초가 지난 뒤에 1이나와야함!
        yield return new WaitForSeconds(1f);
        Debug.Log("1");
    }
}
