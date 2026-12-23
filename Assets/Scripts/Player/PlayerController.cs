using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [SerializeField]
    private float speed;
    private Rigidbody rb;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = this.GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        Vector2 movement = InputSystem.actions["move"].ReadValue<Vector2>();

        Move(movement.x, movement.y);
    }

    private void Move(float inputX, float inputZ)
    {
        if (inputX == 0 && inputZ == 0)
        {
            return;
        }

        float normalizedSpeed = speed * Time.deltaTime;
        Vector3 pushDirection = new Vector3(inputX * normalizedSpeed, 0, inputZ * normalizedSpeed);

        rb.AddForce(pushDirection);
    }
}
