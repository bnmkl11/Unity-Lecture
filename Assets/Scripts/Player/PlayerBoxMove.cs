using UnityEngine;

public class PlayerBoxMove : MonoBehaviour
{
    [SerializeField]
    private float moveSpeed = 5f;

    private void Start()
    {
        UIManager.Instance.UIMainProprety.UpdatePlayerName(gameObject.name);
    }

    private void Update()
    {
        float h = Input.GetAxis("Horizontal");
        transform.Translate(Vector3.right * h * moveSpeed * Time.deltaTime);
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Enemy"))
        {
            Debug.Log("¸Â¾ÒÀ½!!");
            UIManager.Instance.ShowPopup("Game Over!!!!");
            gameObject.SetActive(false);
        }
    }
}
