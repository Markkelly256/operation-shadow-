using UnityEngine;

public class ShadowStrikeEnemy : MonoBehaviour
{
    public Transform player;
    public float health = 100f, speed = 2.4f, attackDistance = 13f, detectionDistance = 42f;
    float attackTimer;

    public void Damage(float amount)
    {
        health -= amount;
        if (health <= 0f)
        {
            if (ShadowStrikeHUD.Instance) ShadowStrikeHUD.Instance.AddKill();
            Destroy(gameObject);
        }
    }

    void Update()
    {
        if (!player) return;
        Vector3 delta = player.position - transform.position;
        delta.y = 0f;
        float distance = delta.magnitude;

        if (distance < detectionDistance && distance > attackDistance)
            transform.position += delta.normalized * speed * Time.deltaTime;

        if (distance < attackDistance)
        {
            if (delta.sqrMagnitude > .01f)
                transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(delta), Time.deltaTime * 4f);
            attackTimer -= Time.deltaTime;
            if (attackTimer <= 0f)
            {
                attackTimer = 1.35f;
                var target = player.GetComponent<ShadowStrikePlayer>();
                if (target) target.TakeDamage(7f);
            }
        }
    }
}
