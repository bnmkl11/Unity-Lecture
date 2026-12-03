using UnityEngine;

public class PlayerCursorMove : MonoBehaviour
{
    [SerializeField]
    private LayerMask groundLayer;

    private float rayDistance = 1000f;
    private Vector3 offset = Vector3.up * 0.5f;

    // 마우스를 클릭해서 이동해야하는 목적지.
    private Vector3 destination;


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
            bool isHit = Physics.Raycast(ray, out RaycastHit hit, rayDistance);
            


            Debug.DrawRay(ray.origin, ray.direction * rayDistance, Color.magenta, 1f);
        }
    }
}
