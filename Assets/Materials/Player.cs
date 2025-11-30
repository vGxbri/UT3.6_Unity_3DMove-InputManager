using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))] // Esto asegura que siempre haya un Rigidbody
public class Player : MonoBehaviour
{
    [Header("Configuración de Movimiento")]
    public float force = 30f;
    public float maxSpeed = 5f;
    public float upForce = 5f;

    [Header("Referencias")]
    private Rigidbody rb;
    private PlayerInput playerInput;
    private Vector2 input;

    private bool isGrounded;

    private void Start()
    {
        rb = GetComponent<Rigidbody>();
        playerInput = GetComponent<PlayerInput>();

        rb.constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;
    }

    private void Update()
    {
        input = playerInput.actions["Move"].ReadValue<Vector2>();

        isGrounded = Physics.Raycast(transform.position, Vector3.down, 1.1f);
    }

    private void FixedUpdate()
    {
        MovePlayer();
    }

    private void MovePlayer()
    {
        Vector3 movementDirection = new Vector3(input.x, 0, input.y);

        rb.AddForce(movementDirection * force, ForceMode.Acceleration);

        Vector3 flatVel = new Vector3(rb.velocity.x, 0, rb.velocity.z);
        if (flatVel.magnitude > maxSpeed)
        {
            Vector3 limitedVel = flatVel.normalized * maxSpeed;
            rb.velocity = new Vector3(limitedVel.x, rb.velocity.y, limitedVel.z);
        }
    }

    public void Jump(InputAction.CallbackContext callbackContext)
    {
        if (callbackContext.performed && isGrounded)
        {
            rb.velocity = new Vector3(rb.velocity.x, 0, rb.velocity.z);

            rb.AddForce(Vector3.up * upForce, ForceMode.Impulse);
        }
    }
}