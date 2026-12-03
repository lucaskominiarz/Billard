using System;
using System.Collections.Generic;
using UnityEngine;

public class PhysicsManager : MonoBehaviour
{
    public static PhysicsManager Instance;

    private List<PhysicsCollider> _sceneColliders = new List<PhysicsCollider>();
    
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(this);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void RegisterCollider(PhysicsCollider collider)
    {
        _sceneColliders.Add(collider);
    }

    private void FixedUpdate()
    {
        foreach (PhysicsCollider col in _sceneColliders)
        {
            if (col.IsMoving())
            {
                col.UpdatePhysics();
            }
        }
    }
}
