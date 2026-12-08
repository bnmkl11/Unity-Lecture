using System.Collections;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [SerializeField]
    private GameObject enemyPrefab;

    [SerializeField]
    private float spawnInterval = 5.0f;

    [SerializeField]
    private float radius = 10f;

    // 현재 생성된 적의 수를 담아둘 변수.
    private int spawnCount = 0;

    // 상수화해서 6마리의 값.
    private const int spawnMaxCount = 6;

    private void Start()
    {
        StartCoroutine(SpawnCoroutine());

        // 코루틴 멈추는 범위는 요 클래스 내부입니다!!!!
        StopAllCoroutines();
    }

    // 서버 와 클라이언트.
    // 클라이언트 - 서버
    // 데이터를 주고받아요. 
    // 서버는 클라이언트한테 유저 정보를 전달해주는데
    // 클라이언트는 서버가 주는 데이터가 오는 것을 기달려야 됨!!.
    // 서버의 응답을 기다릴때도 코루틴을 활용!!!!
    // 서버와 연결하는 코드를 코루틴!!!! 

    // 연출에솓 많이 씀!!!
    
    IEnumerator SpawnCoroutine()
    {
        while (true)
        {
            // 최대 수 만큼 생성했으니 코루틴을 깨부시는 코드를 작성해야죠.
            if (spawnCount >= spawnMaxCount)
            {
                yield break;
            }

            yield return new WaitForSeconds(spawnInterval);
            Spawn();
        }
    }

    // 적을 만드는 메소드 작성 완료!!.
    void Spawn()
    {
        float x = Random.Range(-radius, radius);
        float z = Random.Range(-radius, radius);

        Vector3 spawnPos = transform.position + new Vector3(x, 0, z);

        Instantiate(enemyPrefab, spawnPos, Quaternion.identity);
        spawnCount++;
    }


}
