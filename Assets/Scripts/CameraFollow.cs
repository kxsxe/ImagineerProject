using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [Header("추적 대상")]
    public Transform target;

    [Header("카메라 설정")]
    public float smoothSpeed = 5f;

    private CameraShake cameraShake;
    private Vector3 followPosition;

    void Start()
    {
        cameraShake = GetComponent<CameraShake>();
        followPosition = transform.position;
    }

    void LateUpdate()
    {
        if (target == null)
            return;

        Vector3 targetPosition = new Vector3(
            target.position.x,
            target.position.y,
            followPosition.z
        );

        followPosition = Vector3.Lerp(
            followPosition,
            targetPosition,
            smoothSpeed * Time.deltaTime
        );

        Vector3 shakeOffset = Vector3.zero;

        if (cameraShake != null)
            shakeOffset = cameraShake.GetShakeOffset();

        transform.position = followPosition + shakeOffset;
    }
}