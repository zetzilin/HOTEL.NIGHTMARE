using UnityEngine;

[DisallowMultipleComponent]
[RequireComponent(typeof(Camera))]
public sealed class PlayerCameraBob : MonoBehaviour
{
    [SerializeField, Min(0f)] private float cyclesPerMeter = 0.43f;
    [SerializeField, Min(0f)] private float verticalAmplitude = 0.016f;
    [SerializeField, Min(0f)] private float horizontalAmplitude = 0.006f;

    private CharacterController character;
    private Vector3 restingPosition;
    private float phase;

    private void OnEnable()
    {
        character = GetComponentInParent<CharacterController>();
        restingPosition = transform.localPosition;
        phase = 0f;
    }

    private void LateUpdate()
    {
        float deltaTime = Time.deltaTime;
        Vector3 targetPosition = restingPosition;

        if (character != null && character.isGrounded)
        {
            Vector3 velocity = character.velocity;
            float speed = new Vector2(velocity.x, velocity.z).magnitude;
            if (speed > 0.1f)
            {
                phase = Mathf.Repeat(phase + speed * cyclesPerMeter * deltaTime, 2f);
                float strength = Mathf.Clamp01(speed / 1.5f);
                float horizontal = Mathf.Sin(phase * Mathf.PI) * horizontalAmplitude;
                float vertical = Mathf.Sin(phase * 2f * Mathf.PI) * verticalAmplitude;
                targetPosition += new Vector3(horizontal, vertical, 0f) * strength;
            }
        }

        float blend = 1f - Mathf.Exp(-16f * deltaTime);
        transform.localPosition = Vector3.Lerp(transform.localPosition, targetPosition, blend);
    }

    private void OnDisable()
    {
        transform.localPosition = restingPosition;
    }
}
