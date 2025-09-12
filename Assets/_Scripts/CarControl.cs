using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class CarControl : MonoBehaviour
{
    [Header("Car Properties")] public float motorTorque = 2000f;
    [SerializeField] private float brakeTorque = 2000f;
    [SerializeField] private float maxSpeed = 20f;
    [SerializeField] private float steeringRange = 30f;
    [SerializeField] private float steeringRangeAtMaxSpeed = 10f;
    [SerializeField] private float centreOfGravityOffset = -1f;

    [SerializeField] private float[] gearRatio = { 4.31F, 2.71F, 1.88F, 1.41F, 1.13F, 0.93F };
    [SerializeField] private float maxEngineRPM = 3000F;
    [SerializeField] private float minEngineRPM = 1000F;

    [SerializeField] private GameObject frontLight;
    [SerializeField] private GameObject rearLight;

    private int currentGear = 0;
    private float _engineRPM;
    private WheelControl[] wheels;
    private Rigidbody _rigidBody;
    private CarInputActions carControls; // Reference to the new input system
    private WheelControl[] motorizedWheels;
    private bool isFrontLightActive = false;

    public Rigidbody RigidBody => _rigidBody;
    public float EngineRPM => _engineRPM;
    public float CurrentGear => currentGear;

    void Awake()
    {
        carControls = new CarInputActions(); // Initialize Input Actions
    }

    void OnEnable()
    {
        carControls.Enable();
    }

    void OnDisable()
    {
        carControls.Disable();
    }

    // Start is called before the first frame update
    void Start()
    {
        _rigidBody = GetComponent<Rigidbody>();

        // Adjust center of mass to improve stability and prevent rolling
        Vector3 centerOfMass = _rigidBody.centerOfMass;
        centerOfMass.y += centreOfGravityOffset;
        _rigidBody.centerOfMass = centerOfMass;

        // Get all wheel components attached to the car
        wheels = GetComponentsInChildren<WheelControl>();


        motorizedWheels = wheels.Where(x => x.Motorized == true).ToArray();

        // engineRPM = (motorizedWheels[0].WheelCollider.rpm + motorizedWheels[1].WheelCollider.rpm) / 2 *
        //             gearRatio[currentGear];
        // ShiftGears(wheel);
        isFrontLightActive = false;
        frontLight.SetActive(isFrontLightActive);
    }

    // FixedUpdate is called at a fixed time interval
    void FixedUpdate()
    {
        if (Input.GetKeyDown(KeyCode.F))
        {
            isFrontLightActive = !isFrontLightActive;
            frontLight.SetActive(isFrontLightActive);
        }

        
        if (motorizedWheels.Length > 0)
        {
            // Calcula a média do RPM de TODAS as rodas motorizadas de forma segura.
            float averageRpm = motorizedWheels.Average(w => w.WheelCollider.rpm);
            _engineRPM = averageRpm * gearRatio[currentGear];
        }
        ShiftGears();
        
        
        // Read the Vector2 input from the new Input System
        Vector2 inputVector = carControls.Car.Movement.ReadValue<Vector2>();


        bool breakInput = carControls.Car.Break.IsPressed();

        // Get player input for acceleration and steering
        float vInput = inputVector.y; // Forward/backward input
        float hInput = inputVector.x; // Steering input

        // Calculate current speed along the car's forward axis
        float forwardSpeed = Vector3.Dot(transform.forward, _rigidBody.linearVelocity);
        float speedFactor = Mathf.InverseLerp(0, maxSpeed, Mathf.Abs(forwardSpeed)); // Normalized speed factor

        // Reduce motor torque and steering at high speeds for better handling
        float currentMotorTorque = Mathf.Lerp(motorTorque, 0, speedFactor);
        float currentSteerRange = Mathf.Lerp(steeringRange, steeringRangeAtMaxSpeed, speedFactor);

        // Determine if the player is accelerating or trying to reverse
        bool isAccelerating = Mathf.Sign(vInput) == Mathf.Sign(forwardSpeed);


   

        foreach (var wheel in wheels)
        {
            // Apply steering to wheels that support steering
            if (wheel.Steerable)
            {
                wheel.WheelCollider.steerAngle = hInput * currentSteerRange;
            }

            if (breakInput == true)
            {
                wheel.WheelCollider.brakeTorque = brakeTorque;
                if (rearLight != null)
                {
                    rearLight.SetActive(true);
                }
            }
            else
            {
                if (rearLight != null)
                {
                    rearLight.SetActive(false);
                }

                if (isAccelerating)
                {
                    // Apply torque to motorized wheels
                    if (wheel.Steerable)
                    {
                        wheel.WheelCollider.motorTorque =
                            (motorTorque / gearRatio[currentGear]) * vInput; // vInput * currentMotorTorque;
                    }

                    // Release brakes when accelerating
                    wheel.WheelCollider.brakeTorque = 0f;
                }
                else
                {
                    // Apply brakes when reversing direction
                    wheel.WheelCollider.motorTorque = 0f;
                    wheel.WheelCollider.brakeTorque = Mathf.Abs(vInput) * brakeTorque;
                }
            }
        }
    }


    private void ShiftGears()
    {
        if (_engineRPM >= maxEngineRPM)
        {
            var appropriateGear = currentGear;
            for (var i = 0; i < gearRatio.Length; i++)
            {
                if (_engineRPM * gearRatio[i] < maxEngineRPM)
                {
                    appropriateGear = i;
                    break;
                }
            }

            currentGear = appropriateGear;
        }

        if (_engineRPM <= minEngineRPM)
        {
            var appropriateGear = currentGear;
            for (var j = gearRatio.Length - 1; j >= 0; j--)
            {
                if (_engineRPM * gearRatio[j] > minEngineRPM)
                {
                    appropriateGear = j;
                    break;
                }
            }

            currentGear = appropriateGear;
        }
    }
}