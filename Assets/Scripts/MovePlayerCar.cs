// ----------- CAR TUTORIAL SAMPLE PROJECT, Andrew Gotow 2009  -----------------
// -------------------------- Addapted and Modified by RCB ---------------------------------

using TMPro;
using UnityEngine;
using UnityEngine.Serialization;

public class MovePlayerCar : MonoBehaviour
{
    public WheelCollider frontLeftCollider;
    public WheelCollider frontRightCollider;
    public float engineTorque = 600F;
    public float[] gearRatio = { 4.31F, 2.71F, 1.88F, 1.41F, 1.13F, 0.93F };
    public float maxEngineRPM = 3000F;
    public float minEngineRPM = 1000F;
    public float maxWheelAngle = 10;
    public GameObject frontLeftLight;
    public GameObject rearLeftLight;
    
    private int currentGear = 0;
    private float engineRPM;
    private Rigidbody rb;
    private bool isBreakActive;
    private bool isFrontLightActive;

    
    public void Start()
    {
	    rb = GetComponent<Rigidbody>();
	    var centerOfMass = rb.centerOfMass;
        centerOfMass = new Vector3(centerOfMass.x, -1.5F, centerOfMass.z);
        rb.centerOfMass = centerOfMass;
        
        frontLeftLight.SetActive(false);
        rearLeftLight.SetActive(false);
        isBreakActive = false;
        isFrontLightActive = false;
    }

    public void Update()
    {
	    rb.linearDamping = rb.linearVelocity.magnitude / 250F;
	    engineRPM = (frontLeftCollider.rpm + frontRightCollider.rpm) / 2 * gearRatio[currentGear];
        ShiftGears();

        float vertical = Input.GetAxis("Vertical");
        frontLeftCollider.motorTorque  = (engineTorque / gearRatio[currentGear]) * vertical;
        frontRightCollider.motorTorque = (engineTorque / gearRatio[currentGear]) * vertical;

        float horizontal = Input.GetAxis("Horizontal");
        frontLeftCollider.steerAngle  = maxWheelAngle * horizontal;
        frontRightCollider.steerAngle = maxWheelAngle * horizontal;
        
        if (Input.GetKeyDown(KeyCode.K))
        {
	        isFrontLightActive = !isFrontLightActive;
	        
        }
        
        if (Input.GetKeyDown(KeyCode.Space))
        {
	        isBreakActive = true;
	        rearLeftLight.SetActive(true);
        }
        
        if (Input.GetKeyUp(KeyCode.Space))
        {
	        isBreakActive = false;
	        rearLeftLight.SetActive(false);
	        frontLeftCollider.brakeTorque = 0;
	        frontRightCollider.brakeTorque = 0;
        }

        if (isBreakActive)
        {
	        frontLeftCollider.brakeTorque = 10000;
	        frontRightCollider.brakeTorque = 10000;  
        }
        
    }

    private void ShiftGears()
    {
	    if (engineRPM >= maxEngineRPM) 
	    {
		    var appropriateGear = currentGear;
		    for (var i = 0; i < gearRatio.Length; i++) 
		    {
			    if (frontLeftCollider.rpm * gearRatio[i] < maxEngineRPM) 
			    {
				    appropriateGear = i;
				    break;
			    }
		    }
		    currentGear = appropriateGear;
	    }

        if (engineRPM <= minEngineRPM)
        {
            var appropriateGear = currentGear;
            for (var j = gearRatio.Length - 1; j >= 0; j--)
            {
                if (frontLeftCollider.rpm * gearRatio[j] > minEngineRPM)
                {
                    appropriateGear = j;
                    break;
                }
            }
            currentGear = appropriateGear;
        }
    }
}
