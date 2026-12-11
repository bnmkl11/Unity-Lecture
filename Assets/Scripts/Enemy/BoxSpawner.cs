using System.Collections;
using System.Net.NetworkInformation;
using UnityEngine;

public class BoxSpawner : MonoBehaviour
{
    private GameObject boxPrefab;

    [SerializeField]
    private Transform playerTransform;

    [SerializeField]
    private float spawnHeight = 20f;

    [SerializeField]
    private float range = 5f;

    private void Start()
    {
        // 인스펙터 상에서 셋팅해서 쓰는게 아닌.
        // 경로상에 있는 프리팹을 불러오는 방법.
        // 리소스 : 텍스처, 적에 대한 정보값 Hp, 이동속도 정보라든가,
        // 프리펩, 이미지, 사운드, 3d 모델링.
        // 로컬(지역) : 내 컴퓨터에 있는.
        // 게임유저 로컬은 저희 휴대폰.
        // 로컬에 있는 리소스를 불러올때 쓴다!!!

        // Resources 폴더에 있는 Enemy라는 리소스를 가져오겠다!!!
        boxPrefab = Resources.Load<GameObject>("Prefabs/Enemy"); 
        StartCoroutine(SpawnRoutine());
    }

    IEnumerator SpawnRoutine()
    {
        while (true)
        {
            SpawnBox();
            float spawnTime = Random.Range(0.5f, 1.0f);
            yield return new WaitForSeconds(spawnTime);
        }
    }

    void SpawnBox()
    {
        float x = Random.Range(-range, range);
        Vector3 spawnPos = new Vector3(x, spawnHeight, playerTransform.position.z);
        Instantiate(boxPrefab, spawnPos, Quaternion.identity);
    }

}
