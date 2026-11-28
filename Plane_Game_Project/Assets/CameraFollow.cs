using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [SerializeField] private Rigidbody targetRb;
    [SerializeField] private Vector3 offset = new Vector3(0f, 1f, 0f);
    [SerializeField] private float positionSmoothTime = 0.2f;
    [SerializeField] private float lookAheadDistance = 2f;
    [SerializeField] private float rotationSmoothSpeed = 25f;

    private Vector3 positionVelocity;
    private float currentDistance = 3;

    private void LateUpdate()
    {

        Vector3 desiredPosition =
            targetRb.position +
            targetRb.transform.right * offset.x +
            targetRb.transform.up * offset.y -
            targetRb.transform.forward * currentDistance;

        transform.position = Vector3.SmoothDamp(
            transform.position,
            desiredPosition,
            ref positionVelocity,
            positionSmoothTime
        );

        Vector3 lookDirection = targetRb.linearVelocity.sqrMagnitude > 4f
            ? targetRb.linearVelocity.normalized
            : targetRb.transform.forward;

        Vector3 lookPoint =
            targetRb.position +
            lookDirection * lookAheadDistance +
            targetRb.transform.up * offset.y;

        Vector3 direction = lookPoint - transform.position;

        if (direction.sqrMagnitude > 0.001f)
        {
            Quaternion desiredRotation =
                Quaternion.LookRotation(direction, targetRb.transform.up);

            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                desiredRotation,
                rotationSmoothSpeed * Time.deltaTime
            );
        }
    }
}