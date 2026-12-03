using System;
using NaughtyAttributes;
using UnityEngine;

public class PhysicsCollider : MonoBehaviour
{
    [SerializeField] private ColliderType shape;
    [ShowIf("IsSphere")] [SerializeField] private float radius;
    [ShowIf("IsBox")] [SerializeField] private Vector2 scale;
    [SerializeField] private bool usePhysics;
    [ShowIf("UsePhysics")] [SerializeField] private float friction;

    private Vector3 _velocity;

    private bool UsePhysics() { return usePhysics;}
    private bool IsSphere() { return shape == ColliderType.Sphere; }
    private bool IsBox() { return shape == ColliderType.Box; }

    private void Start()
    {
        PhysicsManager.Instance.RegisterCollider(this);
    }

    private ColliderType GetShape() { return shape;}
    private float GetRadius() { return radius;}
    private Vector2 GetScale() { return scale;}

    private Vector3 GetVelocity() { return _velocity;}
    
    public void AddForce(Vector3 direction , float force) { _velocity += force * direction; }
    public void AddForce(Vector3 velocity) { _velocity += velocity; }

    public void SetVelocity(Vector3 velocity) { _velocity = velocity; }
    public bool IsMoving() { return _velocity != Vector3.zero; }

    public void UpdatePhysics()
    {
        Debug.Log("updatephysics");
        transform.position += _velocity;
    }
    
}

public enum ColliderType
{
    Sphere,
    Box
}
