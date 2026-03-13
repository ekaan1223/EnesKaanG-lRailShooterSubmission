using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class Fire : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    
    bool isFiring = false;
    

    [SerializeField] ParticleSystem[] particles;
    [SerializeField] RectTransform crosshair;
    [SerializeField] Transform targetPoint;
    [SerializeField] float targetDistance = 200f;
    // Update is called once per frame


    private void Start()
    {
        Cursor.visible = false;

    }
    void Update()
    {
        ProcessFire();
        MoveCrosshair();
        FireDirection();
        aimFire();
    }

    void OnFire(InputValue value)
    {
        //Debug.Log("Fire");
        isFiring = value.isPressed;
    }

    void ProcessFire()
    {
        //ParticleSystem.EmissionModule emissionModule = particle.GetComponent<ParticleSystem>().emission;
        //emissionModule.enabled = isFiring;

        foreach(var particle in particles)
        {
            ParticleSystem.EmissionModule emissionModule = particle.GetComponent<ParticleSystem>().emission;
            emissionModule.enabled = isFiring;
        }

    } 


    void MoveCrosshair()
    {
        crosshair.position = Input.mousePosition;
    }

    void aimFire()
    {
        Vector3 targetPosition = new Vector3(Input.mousePosition.x, Input.mousePosition.y, targetDistance);
        targetPoint.position = Camera.main.ScreenToWorldPoint(targetPosition);
    }


    void FireDirection()
    {
        foreach (ParticleSystem particle in particles)
        {
          Vector3 particleDirection = targetPoint.position - this.transform.position;
          Quaternion particlesLookAt = Quaternion.LookRotation(particleDirection);
            particle.transform.rotation = particlesLookAt;
        }
        
    }


    
}
