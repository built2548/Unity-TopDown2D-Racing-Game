using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WheelParticleHandler : MonoBehaviour
{
    float particleEmissionRate = 0f;
    TopDownCarController topDownCarController;
    ParticleSystem particleSystemSmoke;
    ParticleSystem.EmissionModule particleSystemEmissionModule;

    void Awake()
    {
        //get top down car controller component from parent
        topDownCarController = GetComponentInParent<TopDownCarController>();
        //get particle system component
        particleSystemSmoke = GetComponent<ParticleSystem>();
        //get particle emission module
        particleSystemEmissionModule = particleSystemSmoke.emission;
        //set initial emission rate to 0
        particleSystemEmissionModule.rateOverTime = 0f;

    }
    void Start()
    {

    }

    void Update()
    {
        //Reduce particle emission rate over time
        particleEmissionRate = Mathf.Lerp(particleEmissionRate, 0f, Time.deltaTime * 5f);
        particleSystemEmissionModule.rateOverTime = particleEmissionRate;
        
        
        if (topDownCarController.IsTireScreeching(out float lateralVelocity, out bool isBraking))
        {
            //if the player is braking, set the emission rate to a high value
            if (isBraking)
                particleEmissionRate = 30f;
            //if the player is drifting, set the emission rate based on the lateral velocity
            else particleEmissionRate = Mathf.Abs(lateralVelocity) * 2f;


        }

    }
    
}
