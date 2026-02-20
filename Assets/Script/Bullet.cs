using UnityEngine;

public class Bullet : MonoBehaviour
{
    [Header("Damage")]
    public int damage = 1;

    [Header("Lifetime")]
    public float lifeTime = 3f;

    private void Start()
    {
        Destroy(gameObject, lifeTime);
    }

    private void OnCollisionEnter(Collision collision)
    {
        // Log para verificar qué golpea
        Debug.Log("CHOQUE con: " + collision.gameObject.name);

        // Buscar Health en el objeto o en sus padres
        Health hp = collision.gameObject.GetComponentInParent<Health>();

        if (hp != null)
        {
            hp.TakeDamage(damage);
        }

        // Siempre destruir la bala al chocar
        Destroy(gameObject);
    }
}