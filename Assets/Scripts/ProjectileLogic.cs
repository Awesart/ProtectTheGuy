using Unity.VisualScripting;
using UnityEngine;

public class ProjectileLogic : MonoBehaviour
{
    [SerializeField] Vector2ChannelSO mouseDirVectorSO;
    [SerializeField] float destroyTime = 1.5f, bulletSpeed = 2f;

    Vector2 displacement;
    Vector2 dir;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        dir = mouseDirVectorSO.vector.normalized;
    }

    // Update is called once per frame
    void Update()
    {
        displacement.x = Time.deltaTime * dir.x * bulletSpeed;

        displacement.y = Time.deltaTime * dir.y * bulletSpeed;

        transform.Translate(displacement);

        if (destroyTime <= 0)
        {
            Destroy(gameObject);
        }

        destroyTime -= Time.deltaTime;
    }
}
