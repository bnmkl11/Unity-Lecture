using UnityEngine;

public class Goal : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player") == false)
            return;

        var player = other.GetComponent<PlayerScoreController>();
        if (player == null)
            return;

        Debug.Log($"Clear!!!!! Á¡¼ö : {player.Score}");
    }
}
