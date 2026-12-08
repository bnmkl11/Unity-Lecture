using UnityEngine;

public class PlayerTest : MonoBehaviour
{
    private float timer = 3.0f;
    private float elapesdTime = 0.0f;

    [SerializeField]
    private Rigidbody rb;

    // Update is called once per frame
    void Update()
    {
        elapesdTime += Time.deltaTime;
        if (elapesdTime  > timer)
        {
            rb.AddForce(Vector3.up * 500f, ForceMode.Force);
            elapesdTime = 0.0f;
        }
    }
}
