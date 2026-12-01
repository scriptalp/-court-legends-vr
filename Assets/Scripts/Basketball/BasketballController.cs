using UnityEngine;

[RequireComponent(typeof(Rigidbody))] [RequireComponent(typeof(SphereCollider))] public class BasketballController : MonoBehaviour { [Header("Basketball Physics")] public float ballMass = 0.62f; public float bounce = 0.78f;

private Rigidbody rb;

void Awake()
{
    rb = GetComponent<Rigidbody>();

    rb.mass = ballMass;
    rb.drag = 0.02f;
    rb.angularDrag = 0.05f;
    rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
    rb.interpolation = RigidbodyInterpolation.Interpolate;

    PhysicsMaterial material = new PhysicsMaterial("BasketballMaterial");
    material.bounciness = bounce;
    material.dynamicFriction = 0.7f;
    material.staticFriction = 0.7f;
    material.bounceCombine = PhysicMaterialCombine.Maximum;

    GetComponent<SphereCollider>().material = material;
}

public void ThrowBall(Vector3 direction, float force)
{
    rb.isKinematic = false;
    rb.AddForce(direction.normalized * force, ForceMode.Impulse);
}

public void ResetBall(Vector3 position)
{
    rb.linearVelocity = Vector3.zero;
    rb.angularVelocity = Vector3.zero;
    rb.position = position;
}


                                                                                                                                   }
