using UnityEngine;
public class CameraFollow : MonoBehaviour
{
    public Rigidbody TargetRb;
    public Vector3 Offset = new Vector3(0f, 1f, 0f);
    public float PositionSmoothTime = 0.2f;
    public float RotationSmoothSpeed = 25f;
    private Vector3 positionVelocity;

    private void LateUpdate()
    {
        Vector3 wantedPosition = TargetRb.position + TargetRb.transform.right * Offset.x + TargetRb.transform.up * Offset.y - TargetRb.transform.forward * 3;//distance

        transform.position = Vector3.SmoothDamp(
            transform.position, wantedPosition,
            ref positionVelocity, PositionSmoothTime
        );

        Vector3 lookDirection = TargetRb.linearVelocity.sqrMagnitude > 4f? TargetRb.linearVelocity.normalized: TargetRb.transform.forward;
        Vector3 lookPoint = TargetRb.position + lookDirection + TargetRb.transform.up * Offset.y;
        Vector3 direction = lookPoint - transform.position;

        if (direction.sqrMagnitude > 0.001f)
        {
            Quaternion wantedRotation = Quaternion.LookRotation(direction, TargetRb.transform.up);

            transform.rotation = Quaternion.Slerp(
                transform.rotation, wantedRotation,
                RotationSmoothSpeed * Time.deltaTime
            );
        }
    }
}