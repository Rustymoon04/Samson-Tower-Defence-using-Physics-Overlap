using UnityEngine;

public class SamplePhysics : MonoBehaviour
{
    public float radius = 5f;
    public float damage = 25f;
    public float scanInterval = 2.5f;

    private Transform currentTarget;

    void Start()
    {
        InvokeRepeating(nameof(ScanForEnemies), 5f, scanInterval);
    }

    void ScanForEnemies()
    {
        Collider[] hits = Physics.OverlapSphere(transform.position, radius);

        float nearestDistance = Mathf.Infinity;
        Transform nearestEnemy = null;

        foreach (Collider hit in hits)
        {
            if (hit.CompareTag("Enemy"))
            {
                float dist = Vector3.Distance(transform.position, hit.transform.position);

                if (dist < nearestDistance)
                {
                    nearestDistance = dist;
                    nearestEnemy = hit.transform;
                }
            }
        }


        if (nearestEnemy != currentTarget)
        {
            currentTarget = nearestEnemy;
        }

        AttackTarget();
    }

    void AttackTarget()
    {
        if (currentTarget == null) return;

        float dist = Vector3.Distance(transform.position, currentTarget.position);

        if (dist > radius)
        {
            currentTarget = null;
            return;
        }

        Enemy enemy = currentTarget.GetComponent<Enemy>();
        if (enemy != null)
        {
            enemy.TakeDamage(damage);
            Debug.Log("Attacking: " + currentTarget.name);

            MeshRenderer mesh = currentTarget.GetComponent<MeshRenderer>();
            if (mesh != null)
                mesh.material.color = Color.red;
        }
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.black;
        Gizmos.DrawWireSphere(transform.position, radius);
    }
}
