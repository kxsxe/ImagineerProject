using UnityEngine;

public class DamageItem : MonoBehaviour
{
    [Header("아이템 설정")]
    public int damageIncrease = 1;

    private bool collected = false;

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collected)
            return;

        if (!collision.CompareTag("Player"))
            return;

        PlayerShooting playerShooting =
            collision.GetComponent<PlayerShooting>();

        if (playerShooting == null)
        {
            Debug.LogError(
                "Player에서 PlayerShooting을 찾지 못했습니다."
            );

            return;
        }

        collected = true;

        playerShooting.IncreaseDamage(damageIncrease);

        Debug.Log(
            "공격력 아이템 획득! 공격력 +"
            + damageIncrease
        );

        Destroy(gameObject);
    }
}