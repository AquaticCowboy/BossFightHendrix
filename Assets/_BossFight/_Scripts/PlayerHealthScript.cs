using UnityEngine;

public class PlayerHealthScript : MonoBehaviour
{
    int Health = 30;
    private void OnTriggerEnter(Collider other)
    {
        if (other.tag == "EnemyDamage")
        {
            Health -= 5;

            if (Health <= 0)
            {
                Die();
            }
        }
    }

    void Die()
    {
        Debug.Log("you are dead");
    }
}
