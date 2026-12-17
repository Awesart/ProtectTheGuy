using UnityEngine;

public class Weapon : MonoBehaviour
{
    [SerializeField] WeaponSO weaponSO;
    [SerializeField] Vector2ChannelSO mouseDirSO;
    [SerializeField] Vector2ChannelSO mousePosSO;
    [SerializeField] GameObject projectile;
    [SerializeField] Transform bulletTransform;
    [SerializeField] PlayerController playerController;


    float attackCooldown;
    public float shotRecoil;
    bool flipped;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //Cooldown time between shots. 
        attackCooldown = 1 / weaponSO.fireRate;
        shotRecoil = weaponSO.recoil;
    }

    // Update is called once per frame
    void Update()
    {


        Vector3 direction = (Vector3)mousePosSO.vector - transform.position;
        direction.z = 0;

        Debug.DrawLine((Vector3)(mousePosSO.vector), transform.position, Color.rebeccaPurple);

        float Angle = Mathf.Atan2(direction.normalized.y, direction.normalized.x) * Mathf.Rad2Deg;

        transform.rotation = Quaternion.AngleAxis(Angle - 90, Vector3.forward);
    }

    public void Attack()
    {
        if (attackCooldown < 0)
        {
            //Reset Cooldown after we reach below 0
            attackCooldown = 1 / weaponSO.fireRate;
        }

        attackCooldown -= Time.deltaTime;
    }

    private void Shoot()
    {
        Instantiate(projectile, bulletTransform.position, bulletTransform.rotation);
    }

}
