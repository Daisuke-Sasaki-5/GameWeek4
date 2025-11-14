using System;
using UnityEngine;

public class Ball : MonoBehaviour
{
    [SerializeField] private float speed = 5;
    private Rigidbody rb;
    private bool isLaunched = false;
    [SerializeField] private Transform player; // プレイヤー板
    private Vector3 offset; // プレイヤーとの距離

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.useGravity = false;
        rb.velocity = Vector3.zero;
        rb.freezeRotation = true;

        offset = transform.position - player.position;

        // 壁やブロックとの反射を物理エンジンに任せる
        rb.collisionDetectionMode = CollisionDetectionMode.Continuous;
        rb.constraints = RigidbodyConstraints.FreezePositionZ;
    }

    void Update()
    {
        if(!isLaunched)
        {
            // プレイヤーに追従
            transform.position = player.position + offset;

            if (Input.GetKeyDown(KeyCode.Space))
            {
                isLaunched = true;
                LaunchBall();
            }
        }

        // スピード維持
        if(isLaunched && rb.angularVelocity.magnitude < speed * 0.9f)
        {
            rb.velocity = rb.velocity.normalized * speed;
        }
    }

    private void LaunchBall()
    {
        // ランダム斜め方向
        float angle = UnityEngine.Random.Range(-45f, 45f);

        Vector3 dir = new Vector3(Mathf.Sin(angle * Mathf.Deg2Rad), 1f, 0).normalized;
        rb.AddForce(dir * speed, ForceMode.Impulse);
    }

    private void OnCollisionEnter(Collision collision)
    {
        if(collision.gameObject.CompareTag("Player"))
        {
            float offsetX = transform.position.x - collision.transform.position.x;
            Vector3 dir = new Vector3(offsetX,1f,0).normalized;
            rb.velocity = dir * speed;
        }
        else
        {
            Vector3 v = rb.velocity.normalized;
            if(Mathf.Abs(v.y) < 0.2f)
            {
                v.y = Mathf.Sign(v.y) * 0.3f;
                rb.velocity = v.normalized * speed;
            }
        }
    }
}
