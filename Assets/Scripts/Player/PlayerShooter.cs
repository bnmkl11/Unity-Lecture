using UnityEngine;

public class PlayerShooter : MonoBehaviour
{
    private float rayDistance = 1000f;

    private void Update()
    {
        // 마우스 왼쪽버튼을 누를때 발동되는 메소드를 if 문에 쓴다.
        if (Input.GetMouseButtonDown(0))
        {
            Shoot();
        }
    }

    // 레이를 쏘는 메소드 따로 만듦.
    void Shoot()
    {
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        RaycastHit hit;
        if (Physics.Raycast(ray, out hit))
        {
            // 레이캐스트에 맞는 오브젝트가 존재한다 라는 뜻.
            if (hit.collider.CompareTag("Target"))
            {
                Enemy enemy = hit.collider.GetComponent<Enemy>();
                if (enemy != null)
                {
                    GameManager.Instance.AddScore(enemy.Score);
                }

                Destroy(hit.collider.gameObject);
            }
        }
    }
}
