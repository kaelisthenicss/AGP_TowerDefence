using UnityEngine;
using System.Collections;

public class TowerTargeting : MonoBehaviour
{
    public float radius = 6f;
    public float damage = 25f;
    public float checkInterval = 2.5f;

    private Transform currentTarget;
    private MeshRenderer currentTargetRenderer;

    void Start()
    {
        StartCoroutine(CheckForEnemies());
    }

    IEnumerator CheckForEnemies()
    {
        while (true)
        {
            FindNearestEnemy();
            yield return new WaitForSeconds(checkInterval);
        }
    }

    void FindNearestEnemy()
    {
        Collider[] hits = Physics.OverlapSphere(transform.position, radius);

        float nearestDistance = Mathf.Infinity;
        Transform nearestEnemy = null;
        MeshRenderer nearestRenderer = null;

        foreach (Collider hit in hits)
        {
            if (hit.CompareTag("Enemy"))
            {
                float distance = Vector3.Distance(transform.position, hit.transform.position);

                if (distance < nearestDistance)
                {
                    nearestDistance = distance;
                    nearestEnemy = hit.transform;
                    nearestRenderer = hit.GetComponent<MeshRenderer>();
                }
            }
        }

        if (nearestEnemy != currentTarget)
        {
            ResetCurrentTargetColor();

            currentTarget = nearestEnemy;
            currentTargetRenderer = nearestRenderer;

            if (currentTargetRenderer != null)
                currentTargetRenderer.material.color = Color.red;
        }
    }

    void Update()
    {
        if (currentTarget == null)
            return;

        if (!currentTarget.gameObject.activeInHierarchy)
        {
            ResetCurrentTargetColor();
            currentTarget = null;
            return;
        }

        float distance = Vector3.Distance(transform.position, currentTarget.position);

        if (distance > radius)
        {
            ResetCurrentTargetColor();
            currentTarget = null;
            return;
        }

        AttackTarget();
    }

    void AttackTarget()
    {
        EnemyHealth enemyHealth = currentTarget.GetComponent<EnemyHealth>();
        if (enemyHealth != null)
        {
            enemyHealth.TakeDamage(damage * Time.deltaTime);
        }
    }

    void ResetCurrentTargetColor()
    {
        if (currentTargetRenderer != null)
        {
            currentTargetRenderer.material.color = Color.white;
            currentTargetRenderer = null;
        }
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, radius);
    }
}
