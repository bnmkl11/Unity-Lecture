using UnityEngine;

public class PlayerRigidbodyMove : MonoBehaviour
{
    [SerializeField]
    private Rigidbody rigidbody;
    private Vector3 dir;

    public float speed = 10;

    public float jumpPower = 10f;

    // 점프인지 아닌지 알 수 있는 불값 변수.
    private bool isJump = false;

    // 땅에 있는지 아닌지 변수.
    private bool isGround = false;

    private float yaw = 0;

    // 마우스의 움직임에 따라 유저의 회전스피드도 결정됨.
    private float mouseSpeed = 3f;

    // 유저의 시작 위치를 저장해서 넣는 곳.
    private Vector3 startPos;

    private void Start()
    {
        // 마우스의 커서를 어디에 둘지 정하는.
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        // 시작 위치를 셋팅!!!!!.
        startPos = transform.position;
    }


    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGround = true;
        }
    }

    private void OnCollisionExit(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGround = false;
        }
    }

    private void Update()
    {
        float h = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");

        yaw += Input.GetAxis("Mouse X") * mouseSpeed;
        transform.rotation = Quaternion.Euler(0, yaw, 0);


        dir = transform.right * h + transform.forward * v;

        // 땅에 붙어있고 스페이스 키를 누른 경우에만 작동.
        if (Input.GetKeyDown(KeyCode.Space) && isGround)
        {
            isJump = true;
        }
    }

    private void FixedUpdate()
    {
        // 매직넘버.
        Vector3 velocity = dir * speed;
        // y에 적용되고 속도를 유지하고 싶어서 y를 집어넣음.
        velocity.y = rigidbody.linearVelocity.y;
        //rigidbody.linearVelocity = velocity;
        rigidbody.AddForce(velocity, ForceMode.Force);

        if (isJump)
        {
            rigidbody.AddForce(Vector3.up * jumpPower, ForceMode.Impulse);
            isJump = false;
        }
    }

    /// <summary>
    /// 위치를 초기화하는 메소드.
    /// </summary>
    public void InitPosition()
    {
        transform.position = startPos;
        rigidbody.linearVelocity = Vector3.zero;
        rigidbody.angularVelocity = Vector3.zero;
    }
}
