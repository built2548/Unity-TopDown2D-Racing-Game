using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class TopDownCarController : MonoBehaviour
{
  [Header("Car Settings")]
public float driftFactor = 0.95f;
public float accelerationFactor = 30.0f;
public float turnFactor = 3.5f;
public float maxSpeed = 20;

    float accelerationInput = 0;
    float steeringInput = 0;
    float rotationAngle = 0;
    float velocityVsUp = 0;


    Rigidbody2D carRigidbody2D;
    void Awake()
    {
        carRigidbody2D = GetComponent<Rigidbody2D>();
    }
    // Start is called before the first frame update
    void Start()
    {
        // Initialization code here
        rotationAngle = carRigidbody2D.rotation;
    }

    //update is called once per frame
    void Update()
    {
        // Update code here
    }

    //Frame-rate independent physics update
    void FixedUpdate()
    {
        ApplyEngineForce();
        killOrthogonalVelocity();
        ApplySteering();
    }
    void ApplyEngineForce()
    {
        //calculate how much "forward" we are going in terms of the cars up direction
        velocityVsUp = Vector2.Dot(transform.up, carRigidbody2D.linearVelocity);
        //Limit so we cannot go faster than the max speed in the forward direction
        if (velocityVsUp > maxSpeed && accelerationInput > 0)
            return;
        //Limit so we cannot go faster than half the max speed in reverse
        if (velocityVsUp < -maxSpeed * 0.5f && accelerationInput < 0)
            return;
        //Limit so we cannot go faster in any direction while accelerating
        if (carRigidbody2D.linearVelocity.sqrMagnitude > maxSpeed * maxSpeed && accelerationInput > 0)
            return;

        if (accelerationInput == 0)
            carRigidbody2D.linearDamping = Mathf.Lerp(carRigidbody2D.linearDamping, 3.0f, Time.fixedDeltaTime * 3);
        else
            carRigidbody2D.linearDamping = 0;
        //Create a force for the engine
        Vector2 engineForceVector = transform.up * accelerationInput * accelerationFactor;
        //Apply the force and push the car forward
        carRigidbody2D.AddForce(engineForceVector, ForceMode2D.Force);
    }
    void ApplySteering()
    {
        //limit the car's ability to turn when moving slowly
        float minSpeedBeforeAllowTurningFactor = (carRigidbody2D.linearVelocity.magnitude / 8);
        minSpeedBeforeAllowTurningFactor = Mathf.Clamp01(minSpeedBeforeAllowTurningFactor);
        //Update the rotation angle based on the steering input
        rotationAngle -= steeringInput * turnFactor * minSpeedBeforeAllowTurningFactor;
        //Apply the rotation to the car
        carRigidbody2D.MoveRotation(rotationAngle);
    }



    void killOrthogonalVelocity()
    {
        Vector2 forwardVelocity = transform.up * Vector2.Dot(carRigidbody2D.linearVelocity, transform.up);
        Vector2 rightVelocity = transform.right * Vector2.Dot(carRigidbody2D.linearVelocity, transform.right);

        carRigidbody2D.linearVelocity = forwardVelocity + rightVelocity * driftFactor;
    }

    //Return how much the car is sliding sideways
    float GetLateralVelocity()
    {
        return Vector2.Dot(transform.right, carRigidbody2D.linearVelocity);
    }
    public bool IsTireScreeching(out float lateralVelocity, out bool isBraking)
    {
        lateralVelocity = GetLateralVelocity();
        isBraking = false;
        //check if we are moving forward and the player is trying to brake
        if (accelerationInput < 0 && velocityVsUp > 5.0f)
        {
            isBraking = true;
            return true;
        }

        if (Mathf.Abs(lateralVelocity) > 4.0f)
            return true;

        return false;

    }
    public void SetInputVector(Vector2 inputVector)
    {
        steeringInput = inputVector.x;
        accelerationInput = inputVector.y;
    }
       public float GetVelocityMagnitude()
    {
        return carRigidbody2D.linearVelocity.magnitude;
    }

}
