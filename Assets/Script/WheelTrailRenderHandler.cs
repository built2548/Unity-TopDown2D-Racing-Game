using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class WheelTrailRenderHandler : MonoBehaviour
{
    TopDownCarController topDownCarController;
    TrailRenderer trailRenderer;


    //awake is called when the script instance is being loaded
    void Awake()
    {
        topDownCarController = GetComponentInParent<TopDownCarController>();
        trailRenderer = GetComponent<TrailRenderer>();
        //set trail to not emit at start
        trailRenderer.emitting = false;
    }

    void Start()
    {

    }

    void Update()
    {
        if (topDownCarController.IsTireScreeching(out float lateralVelocity, out bool isBraking))
            trailRenderer.emitting = true;
        else
            trailRenderer.emitting = false;
    }
}
