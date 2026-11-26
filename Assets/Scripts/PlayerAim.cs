using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerAim : MonoBehaviour
{
    private Camera mainCamera;
    private SpriteRenderer spriteRenderer;

    public Vector2 AimDirection { get; private set; } = Vector2.right;

    void Awake()
    {
        mainCamera = Camera.main;
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        if (Time.timeScale == 0f)
            return;

        if (Mouse.current == null || mainCamera == null)
            return;

        Vector2 mouseScreenPosition =
            Mouse.current.position.ReadValue();

        Vector3 mouseWorldPosition =
            mainCamera.ScreenToWorldPoint(mouseScreenPosition);

        Vector2 direction =
            (Vector2)mouseWorldPosition -
            (Vector2)transform.position;

        if (direction.sqrMagnitude <= 0.0001f)
            return;

        AimDirection = direction.normalized;

        if (spriteRenderer != null)
        {
            spriteRenderer.flipX = AimDirection.x < 0f;
        }
    }
}