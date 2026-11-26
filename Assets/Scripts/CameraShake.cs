using System.Collections;
using UnityEngine;

public class CameraShake : MonoBehaviour
{
    [Header("화면 흔들림 설정")]
    public float shakeDuration = 0.15f;
    public float shakeStrength = 0.15f;

    private Vector3 shakeOffset;
    private Coroutine shakeCoroutine;

    public Vector3 GetShakeOffset()
    {
        return shakeOffset;
    }

    public void Shake()
    {
        if (shakeCoroutine != null)
            StopCoroutine(shakeCoroutine);

        shakeCoroutine = StartCoroutine(ShakeRoutine());
    }

    IEnumerator ShakeRoutine()
    {
        float elapsed = 0f;
        shakeOffset = Vector3.zero;

        while (elapsed < shakeDuration)
        {
            shakeOffset = new Vector3(
                Random.Range(-shakeStrength, shakeStrength),
                Random.Range(-shakeStrength, shakeStrength),
                0f
            );

            elapsed += Time.deltaTime;
            yield return null;
        }

        shakeOffset = Vector3.zero;
        shakeCoroutine = null;
    }

    void OnDisable()
    {
        shakeOffset = Vector3.zero;
    }
}