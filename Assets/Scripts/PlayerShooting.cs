using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerShooting : MonoBehaviour
{
    [Header("발사 설정")]
    public GameObject bulletPrefab;
    public Transform firePoint;

    [Header("공격 설정")]
    public int attackDamage = 1;

    [Header("공격속도 설정")]
    public float fireInterval = 0.4f;
    public float minFireInterval = 0.1f;

    [Header("발사 효과음")]
    public AudioClip shootSound;

    [Range(0f, 1f)]
    public float shootVolume = 0.4f;

    [Header("조작 상태")]
    public bool canShoot = true;

    private float fireTimer = 0f;
    private Camera mainCamera;

    void Awake()
    {
        mainCamera = Camera.main;
    }

    void Update()
    {
        if (Time.timeScale == 0f || !canShoot)
            return;

        if (Mouse.current == null)
            return;

        if (mainCamera == null)
            return;

        fireTimer -= Time.deltaTime;

        if (Mouse.current.leftButton.isPressed &&
            fireTimer <= 0f)
        {
            Shoot();
            fireTimer = fireInterval;
        }
    }

    void Shoot()
    {
        if (bulletPrefab == null || firePoint == null)
            return;

        Vector2 mouseScreenPosition =
            Mouse.current.position.ReadValue();

        Vector3 mouseWorldPosition =
            mainCamera.ScreenToWorldPoint(mouseScreenPosition);

        Vector2 direction =
            ((Vector2)mouseWorldPosition -
            (Vector2)firePoint.position).normalized;

        GameObject bulletObject = Instantiate(
            bulletPrefab,
            firePoint.position,
            Quaternion.identity
        );

        PlayerBullet bullet =
            bulletObject.GetComponent<PlayerBullet>();

        if (bullet != null)
        {
            bullet.damage = attackDamage;
            bullet.SetDirection(direction);
        }

        if (shootSound != null)
        {
            AudioSource.PlayClipAtPoint(
                shootSound,
                firePoint.position,
                shootVolume
            );
        }
    }

    public void SetShootingEnabled(bool enabled)
    {
        canShoot = enabled;
    }

    public void IncreaseDamage(int amount)
    {
        attackDamage += amount;
    }

    public void IncreaseFireRate(float amount)
    {
        fireInterval -= amount;

        fireInterval = Mathf.Max(
            minFireInterval,
            fireInterval
        );
    }
}