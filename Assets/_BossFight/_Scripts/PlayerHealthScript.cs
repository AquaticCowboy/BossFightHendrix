using UnityEngine;

public class PlayerHealthScript : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.tag == "EnemyDamage")
            Debug.Log("hit");
    }
}
