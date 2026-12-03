using UnityEngine;

public class PlayerCursorMove : MonoBehaviour
{
    [SerializeField]
    private LayerMask groundLayer;

    private float rayDistance = 1000f;
    private Vector3 offset = Vector3.up * 0.5f;

    private float moveSpeed = 10f;

    // 마우스를 클릭해서 이동해야하는 목적지.
    private Vector3 destination;

    private void Start()
    {
        destination = transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        // 마우스의 왼쪽키를 누른경우.
        if (Input.GetMouseButtonDown(0))
        {
            // 스크린좌표상 마우스의 좌표값.
            Vector3 mousePosition = Input.mousePosition;
            // 마우스의 스크린 좌표값을 기준으로해서 레이 광선을 만든다. 
            Ray ray = Camera.main.ScreenPointToRay(mousePosition);
            bool isHit = Physics.Raycast(ray, out RaycastHit hit, rayDistance, groundLayer);
            if (isHit)
            {
                // 마우스를 눌러서 목적지만 저장.
                destination = hit.point + offset;
            }

            Debug.DrawRay(ray.origin, ray.direction * rayDistance, Color.magenta, 1f);


        }

        // 목적지를 향해서 계속 움직여야 하기 때문에. 여기에다가 코드를 만들겁니다.
        // 목적지로 향해 움직이는 기능을!!!
        transform.position = Vector3.MoveTowards(transform.position, destination,  moveSpeed * Time.deltaTime);
    }
}
