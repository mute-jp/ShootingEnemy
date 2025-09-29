using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bullet : MonoBehaviour
{
    private int damage;
    private float lifetime = 3f;

    public void SetDamage(int dmg)
    {
        damage = dmg;
    }

    public void SetLifetime(float time)
    {
        lifetime = time;
        Destroy(gameObject, lifetime); // destroy after X seconds
    }

    void OnCollisionEnter(Collision collision)
    {
        // Check if target has Health script
        Health health = collision.gameObject.GetComponent<Health>();
        if (health != null)
        {
            health.TakeDamage(damage);
        }

        Destroy(gameObject); // destroy bullet on impact
    }
}

