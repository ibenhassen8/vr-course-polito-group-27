using UnityEngine;

public class CauldronShockwave : MonoBehaviour
{
    [Tooltip("Quanto forte la magia spinge gli oggetti vicini.")]
    [SerializeField] float force = 4f;
    [SerializeField] float radius = 2.5f;
    [SerializeField] float upwards = 0.6f;
    [Tooltip("Gli oggetti restano fermi (kinematic) finche' la magia non li colpisce.")]
    [SerializeField] Rigidbody[] bodies;

    void Awake()
    {
        foreach (var rb in bodies) if (rb != null) rb.isKinematic = true;
    }

    public void Trigger()
    {
        foreach (var rb in bodies)
        {
            if (rb == null) continue;
            rb.isKinematic = false;
            rb.WakeUp();
            rb.AddExplosionForce(force, transform.position, radius, upwards, ForceMode.Impulse);
            rb.AddTorque(Random.insideUnitSphere * force * 0.2f, ForceMode.Impulse);
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = new Color(1f, 0.6f, 0.2f, 0.5f);
        Gizmos.DrawWireSphere(transform.position, radius);
    }
}
