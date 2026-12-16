using UnityEngine;

public class Weapon : MonoBehaviour
{
    [SerializeField] WeaponSO weaponSO;
    [SerializeField] GameObject projectile;
    [SerializeField] Transform bulletTransform;

    float shotCooldown;
    public float shotRecoil;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //Cooldown time between shots. 
        shotCooldown = 1 / weaponSO.fireRate;
        shotRecoil = weaponSO.recoil;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void Shoot()
    {
        if (shotCooldown < 0)
        {
            //Reset Cooldown after we reach below 0
            shotCooldown = 1 / weaponSO.fireRate;
            Instantiate(projectile, bulletTransform.position, bulletTransform.rotation);
        }

        shotCooldown -= Time.deltaTime;
    }

}
