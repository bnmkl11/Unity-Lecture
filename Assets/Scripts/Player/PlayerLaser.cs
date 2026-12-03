using UnityEngine;

public class PlayerLaser : MonoBehaviour
{
    [SerializeField]
    private float maxDistance = 5f;

    private void Update()
    {
        RaycastHit hit;
        
        bool isHit = Physics.Raycast(transform.position, transform.forward, out hit, maxDistance);
        if (isHit == true)
        {
            // 레이캐스트가 맞았다!!!
            Debug.Log(" 맞았다!!! " + hit.collider.name);
        }

        Debug.DrawRay(transform.position, transform.forward * maxDistance, Color.red);
    }
}
