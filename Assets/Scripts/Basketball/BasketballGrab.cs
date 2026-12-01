using UnityEngine; using UnityEngine.XR;

public class BasketballGrab : MonoBehaviour { public Transform hand; public float grabDistance = 0.2f; public float throwMultiplier = 1.5f;

private Rigidbody ball;
private bool isGrabbed;
private Vector3 previousPosition;
private Vector3 handVelocity;

void Start()
{
    ball = GetComponent<Rigidbody>();
}

void Update()
{
    if (hand == null || ball == null) return;

    InputDevice device = InputDevices.GetDeviceAtXRNode(
        hand.name.ToLower().Contains("left")
            ? XRNode.LeftHand
            : XRNode.RightHand
    );

    bool gripPressed;
    if (!device.TryGetFeatureValue(
        CommonUsages.gripButton, out gripPressed))
        return;

    if (gripPressed && !isGrabbed &&
        Vector3.Distance(hand.position, transform.position) <= grabDistance)
    {
        Grab();
    }

    if (!gripPressed && isGrabbed)
    {
        Release();
    }

    if (isGrabbed)
    {
        handVelocity = (hand.position - previousPosition) / Time.deltaTime;
        ball.position = hand.position;
        previousPosition = hand.position;
    }
}

void Grab()
{
    isGrabbed = true;
    ball.isKinematic = true;
    previousPosition = hand.position;
    ball.position = hand.position;
}

void Release()
{
    isGrabbed = false;
    ball.isKinematic = false;
    ball.linearVelocity = handVelocity * throwMultiplier;
}


}
