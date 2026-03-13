using Unity.Mathematics;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;

public class Move : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    
    [SerializeField] float speed = 10f; 

    [SerializeField] float xClampRange = 35f;
    [SerializeField] float yClampRange = 35f;

    [SerializeField] float controlRotation = 45f;
    [SerializeField] float controlPitch = 10f;
    [SerializeField] float rotationSpeed = 5f;

    Vector2 movement;
    
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        ProcessMove();
        ProcessRotation();
    }

    void ProcessMove()
    {
        float xOffset = movement.x * speed * Time.deltaTime;
        float yOffset = movement.y * speed * Time.deltaTime;

        float xPos = transform.localPosition.x + xOffset;
        float xClampedPos = Mathf.Clamp(xPos,-xClampRange,xClampRange);

        float yPos = transform.localPosition.y + yOffset;
        float yClampedPos = Mathf.Clamp(yPos, -yClampRange, yClampRange);

        transform.localPosition = new Vector3(xClampedPos,yClampedPos, 0f);
    }

    void ProcessRotation()
    {
        //transform.localRotation = Quaternion.Euler(0f,0f,-controlRotation * movement.x);
        float roll = -controlRotation * movement.x;
        float pitch = -controlPitch * movement.y;

        Quaternion targetRotation = Quaternion.Euler(pitch,0f,roll);

        transform.localRotation = Quaternion.Lerp(transform.localRotation,targetRotation,rotationSpeed * Time.deltaTime);

    }

    public void OnMove(InputValue value)
    {
        //Debug.Log(value.Get<Vector2>());
        movement = value.Get<Vector2>();
        
    }
}
