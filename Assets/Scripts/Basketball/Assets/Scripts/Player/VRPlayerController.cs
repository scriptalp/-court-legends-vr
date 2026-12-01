[Header("Player Settings")]
public float movementSpeed = 2f;
public float rotationSpeed = 60f;

[Header("Movement")]
public bool enableMovement = true;

void Update()
{
    if (!enableMovement) return;

    HandleMovement();
    HandleRotation();
}

void HandleMovement()
{
    float forward = Input.GetAxis("Vertical");
    float sideways = Input.GetAxis("Horizontal");

    Vector3 direction =
        headset.forward * forward +
        headset.right * sideways;

    direction.y = 0f;

    if (direction.sqrMagnitude > 1f)
        direction.Normalize();

    transform.position +=
        direction * movementSpeed * Time.deltaTime;
}

void HandleRotation()
{
    float rotation = Input.GetAxis("Mouse X");

    transform.Rotate(
        Vector3.up,
        rotation * rotationSpeed * Time.deltaTime
    );
}
