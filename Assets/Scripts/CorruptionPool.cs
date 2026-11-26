using UnityEngine;

public class CorruptionPool : MonoBehaviour
{
    [Header("오염 지대 설정")]
    public float lifeTime = 4f;

    [Header("피해 설정")]
    public int damage = 1;
    public int corruptionAmount = 10;

    void Start()
    {
        Destroy(gameObject, lifeTime);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        PlayerHealth playerHealth =
            other.GetComponentInParent<PlayerHealth>();

        if (playerHealth == null)
            return;

        PlayerCorruption playerCorruption =
            playerHealth.GetComponent<PlayerCorruption>();

        // 오염 지대에 닿는 순간 체력 감소
        playerHealth.TakeDamage(damage);

        // 오염 지대에 닿는 순간 오염도 증가
        if (playerCorruption != null)
        {
            playerCorruption.AddCorruption(corruptionAmount);
        }
    }
}