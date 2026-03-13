//using System.Numerics;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem;


public class PlayerMovement : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    
    [SerializeField] float controlSpeed = 30f;
    [SerializeField] float xClampRange = 5f; //3
    [SerializeField] float yClampRange = 5f; //6
    
    [SerializeField] float controlRollFactor = 20f; //11
    [SerializeField] float controlPitchFactor = 15f; //16
    [SerializeField] float rotationSpeed = 10f; //14

    Vector2 movement;
    
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        ProcessMovement();
        ProcessRotation(); //8
    }

 

    public void OnMove(InputValue value)
    {
        //Debug.Log(value.Get<Vector2>());
        movement = value.Get<Vector2>();
    }   
    
    void ProcessMovement()
    {
        float xOffset = movement.x * controlSpeed * Time.deltaTime;
        float xPos = transform.localPosition.x + xOffset; //1
        float clampedXPos = Mathf.Clamp(xPos,-xClampRange, xClampRange); //2
        
        float yOffset = movement.y * controlSpeed * Time.deltaTime;
        float yPos = transform.localPosition.y + yOffset; //4
        float clampedYPos = Mathf.Clamp(yPos,-yClampRange,yClampRange); //5

        //transform.localPosition = new Vector3(transform.localPosition.x + xOffset, transform.localPosition.y + yOffset, 0f);
        //transform.localPosition = new Vector3(xPos, yPos, 0f);
        transform.localPosition = new Vector3(clampedXPos,clampedYPos,0f); //7
    }

    void ProcessRotation() //9
    {
        float roll = -controlRollFactor * movement.x; //17
        float pitch = -controlPitchFactor * movement.y; //18
        
        //Quaternion targetRotation = Quaternion.Euler(0f,0f,-controlRollFactor * movement.x);//12
        Quaternion targetRotation = Quaternion.Euler(pitch,0f,roll); //19
        //transform.localRotation = Quaternion.Euler(0f, 0f, controlRollFactor); //10
        //transform.localRotation = targetRotation; //13
        transform.localRotation = Quaternion.Lerp(transform.localRotation,targetRotation,rotationSpeed * Time.deltaTime); //15
    }


}
