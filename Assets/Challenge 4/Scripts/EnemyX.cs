using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyX : MonoBehaviour
{
    private Rigidbody enemyRb;
    private GameObject playerGoal;
    private float speed;

    [System.Obsolete]
    void Start()
    {
        enemyRb = GetComponent<Rigidbody>();

        // Set a slower base speed
        speed = SpawnManagerX.enemySpeed;  // make sure this starts low in SpawnManagerX, e.g., 5f

        playerGoal = GameObject.Find("Player Goal");

        enemyRb.useGravity = true;
        enemyRb.drag = 0.1f;
        enemyRb.angularDrag = 0.05f;
    }

    void Update()
    {
        if (SpawnManagerX.isPaused)
            return;

        if (playerGoal != null)
        {
            Vector3 moveDirection = (playerGoal.transform.position - transform.position).normalized;

            // Apply smaller force toward goal
            enemyRb.AddForce(moveDirection * speed, ForceMode.Force);

            // Apply torque to roll
            Vector3 torque = Vector3.Cross(Vector3.up, moveDirection) * speed * 0.5f;
            enemyRb.AddTorque(torque, ForceMode.Force);
        }
    }

    private void OnCollisionEnter(Collision other)
    {
        if (other.gameObject.name == "Enemy Goal" || other.gameObject.name == "Player Goal")
        {
            Destroy(gameObject);
        }
    }
}
