using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class SlidingDoor : MonoBehaviour
{
    [Header("Door Movement Settings")]

    public Vector3 movementDirection = Vector3.right;

    public float openDistance = 4f;

    public float openSpeed = 2f;

    private Rigidbody rb;

    private Vector3 closedPosition;

    private Vector3 openPosition;

    private bool isOpening = false;

    private bool isOpen = false;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();

        rb.isKinematic = true;
        rb.useGravity = false;
        rb.interpolation = RigidbodyInterpolation.Interpolate;

        closedPosition = rb.position;

        movementDirection = movementDirection.normalized;

        openPosition = closedPosition + movementDirection * openDistance;
    }

    public void OpenDoor()
    {
        if (isOpening || isOpen)
            return;

        isOpening = true;

        Debug.Log("Sliding Door Opening!");
    }

    private void FixedUpdate()
    {
        if (!isOpening)
            return;

        Vector3 newPosition = Vector3.MoveTowards(
            rb.position,
            openPosition,
            openSpeed * Time.fixedDeltaTime
        );

        rb.MovePosition(newPosition);

        if (Vector3.Distance(rb.position, openPosition) < 0.01f)
        {
            rb.MovePosition(openPosition);

            isOpening = false;
            isOpen = true;

            Debug.Log("Door Fully Open!");
        }
    }
}