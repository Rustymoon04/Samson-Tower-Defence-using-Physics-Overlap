using UnityEngine;

public class SampleTrigger : MonoBehaviour
{
    public float damage = 50f;

    public MeshRenderer enemyMesh;

    void Start()
    {
        SphereCollider sc = gameObject.AddComponent<SphereCollider>();
        sc.isTrigger = true;
        sc.radius = 5f;

        Destroy(gameObject, 1.5f);

        
    }

    private void OnTriggerEnter(Collider other)
    {
        enemyMesh = other.GetComponent<MeshRenderer>();
        enemyMesh.material.color = Color.red;
        Debug.Log("Damaged enemy: " + other.name);
    }
}
