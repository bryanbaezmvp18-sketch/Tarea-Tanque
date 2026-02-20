using UnityEngine;

public class EnemyAI : MonoBehaviour
{
    public Transform target;
    public float moveSpeed = 5f;
    public float turnSpeed = 180f;
    public float stopDistance = 6f;

    Rigidbody rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    void FixedUpdate()
    {
        if (target == null) return;

        Vector3 toTarget = target.position - transform.position;
        toTarget.y = 0f;

        float dist = toTarget.magnitude;
        if (dist <= stopDistance) return;

        // Rotación suave hacia el objetivo
        Quaternion desiredRot = Quaternion.LookRotation(toTarget.normalized, Vector3.up);
        Quaternion rot = Quaternion.RotateTowards(transform.rotation, desiredRot, turnSpeed * Time.fixedDeltaTime);
        rb.MoveRotation(rot);

        // Avanzar hacia delante
        Vector3 forwardMove = transform.forward * moveSpeed * Time.fixedDeltaTime;
        rb.MovePosition(rb.position + forwardMove);
    }
}
