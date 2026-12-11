using System;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    [SerializeField]
    private int score = 1;

    public int Score
    {
        get
        {
            if (isMoving)
            {
                return score * 2;
            }

            return score;
        }
    }

    [SerializeField]
    private bool isMoving = false;

    public bool IsMoving
    {
        get
        {
            return isMoving;
        }
    }

    private int hp = 5;

    public int Hp
    { 
        get
        {
            return hp;
        }
        set
        {
            hp = value;
            if (hp <= 0)
            {
                Destroy(gameObject);
            }
            else
            {
                Debug.Log($"{hp} 체력 만큼 남음");
            }
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            GameManager.Instance.AddScore(100);
            Destroy(gameObject);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player") == false)
            return;

        var player = other.GetComponent<PlayerRigidbodyMove>();
        if (player == null)
            return;

        player.InitPosition();
    }


}
