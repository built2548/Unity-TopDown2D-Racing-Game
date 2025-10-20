using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CarSfxHandler : MonoBehaviour
{
    [Header("Audio Sources")]
    public AudioSource tireScreechingAudioSource;
    public AudioSource engineAudioSource;
    public AudioSource carHitAudioSource;

    float desiredEnginePitch = 0.5f;
    float tireScreechPitch = 0.5f;

    TopDownCarController topDowncarController;

    void Awake()
    {
        topDowncarController = GetComponent<TopDownCarController>();
    }

    void Start()
    {

    }
    void Update()
    {
        UpdateEngineSFX();
        UpdateTireScreechingSFX();

    }

    void UpdateEngineSFX()
    {
        //Handle engine SFX here
        float velocityMagnitude = topDowncarController.GetVelocityMagnitude();

        //Increase volume as speed increases
        float desiredEngineVolume = velocityMagnitude * 0.05f;
        //But keep a minimum level so it's always audible
        desiredEngineVolume = Mathf.Clamp(desiredEngineVolume, 0.2f, 1.0f);

        engineAudioSource.volume = Mathf.Lerp(engineAudioSource.volume, desiredEngineVolume, Time.deltaTime * 10f);
        //To add more variation, we can also increase the pitch as speed increases
        desiredEnginePitch = velocityMagnitude * 0.2f;
        desiredEnginePitch = Mathf.Clamp(desiredEnginePitch, 0.5f, 2.0f);
        engineAudioSource.pitch = Mathf.Lerp(engineAudioSource.pitch, desiredEnginePitch, Time.deltaTime * 1.5f);
    }
    void UpdateTireScreechingSFX()
    {
        //Handle tire screeching SFX here
        if (topDowncarController.IsTireScreeching(out float lateralVelocity, out bool isBraking))
        {
            //If the car is Braking we want tire screeching to be louder
            if (isBraking)
            {
                tireScreechingAudioSource.volume = Mathf.Lerp(tireScreechingAudioSource.volume, 1.0f, Time.deltaTime * 10f);
                tireScreechPitch = Mathf.Lerp(tireScreechPitch, 0.5f, Time.deltaTime * 10);
            }
            else
            {
                //If we are not braking we still want to play this screeching sound if the player is drifting
                tireScreechingAudioSource.volume = Mathf.Abs(lateralVelocity) * 0.05f;
                tireScreechPitch = Mathf.Abs(lateralVelocity) * 0.1f;
            }
        }
        //Fade out the sound if we are not screeching
        else tireScreechingAudioSource.volume = Mathf.Lerp(tireScreechingAudioSource.volume, 0.0f, Time.deltaTime * 10f);
    }
    void OnCollisionEnter2D(Collision2D collision2D)
    {
        float relativeVelocity = collision2D.relativeVelocity.magnitude;
        float volume = relativeVelocity * 0.1f;

        carHitAudioSource.pitch = Random.Range(0.95f, 1.5f);
        carHitAudioSource.volume = volume;
        if (!carHitAudioSource.isPlaying)
            carHitAudioSource.Play();
    }
}
