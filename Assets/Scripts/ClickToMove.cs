using UnityEngine;

// 카메라에서 마우스 위치로 레이를 쏴서,
// 레이가 맞은 위치로 오브젝트를 이동시키는 예제
public class ClickToMove : MonoBehaviour
{
    // 이동시킬 오브젝트 (Inspector에서 드래그해서 넣음)
    [SerializeField] private Transform target;

    // 레이의 최대 거리
    [SerializeField] private float rayDistance = 100f;

    // 바닥에 반쯤 묻히지 않도록 위로 띄울 높이 (기본 Cube는 높이가 1이라 0.5)
    [SerializeField] private float heightOffset = 0.5f;

    void Update()
    {
        // 마우스 왼쪽 버튼을 누른 프레임에만 실행
        if (Input.GetMouseButtonDown(0))
        {
            // Camera.ScreenPointToRay(화면 좌표)
            // 원리: 화면(2D)의 한 점을 받아서,
            //       카메라 위치에서 출발해 그 점을 지나 3D 공간 안쪽으로 뻗어 나가는 레이(시작점 + 방향)를 만들어 줌
            // Camera.main: 태그가 "MainCamera"인 카메라를 찾아 줌
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);

            // Debug.DrawRay(시작점, 방향 * 길이, 색, 표시 시간)
            // 원리: 레이를 Scene 뷰에 선으로 그려서 눈으로 확인하게 해 줌 (Game 뷰에는 안 보임)
            Debug.DrawRay(ray.origin, ray.direction * rayDistance, Color.red, 1f);

            // Physics.Raycast(레이, out 충돌 정보, 최대 거리)
            // 원리: 레이를 따라가다가 처음 만난 Collider가 있으면 true를 반환하고,
            //       맞은 지점·맞은 오브젝트 같은 정보를 hit에 담아 줌
            //       Collider가 없는 오브젝트는 맞지 않음
            RaycastHit hit;

            if (Physics.Raycast(ray, out hit, rayDistance))
            {
                // hit.point: 레이가 실제로 맞은 지점의 월드 좌표
                target.position = hit.point + Vector3.up * heightOffset;

                // 어떤 오브젝트에 맞았는지 Console에서 확인
                Debug.Log("맞은 오브젝트: " + hit.collider.name);
            }
        }
    }
}