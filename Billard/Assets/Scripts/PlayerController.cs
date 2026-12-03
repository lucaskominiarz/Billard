using System;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private float loadSpeed = 2f;
    [SerializeField] private float maxForce;
    [SerializeField] private PhysicsCollider playerBall;
    private float _shootForce;
    private float _actualTime;
    private void Update()
    {
        if (Input.GetKey(KeyCode.Space))
        {
            _actualTime += Time.deltaTime;
        }

        if (Input.GetKeyUp(KeyCode.Space))
        {
            
            float xForce = Camera.main.transform.forward.x + maxForce * 2 / _actualTime;
            float zForce = Camera.main.transform.forward.y + maxForce * 2 / _actualTime;
            playerBall.AddForce(new Vector3(xForce,0,zForce));
            _actualTime = 0;
        }
    }
}
