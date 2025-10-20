using UnityEngine;
using System.Collections;
using System.Collections.Generic;  
using System;
using UnityEngine.UI;
public class CarLapCounter : MonoBehaviour
{
    public Text carPositionText;
    int passedCheckPointNumber = 0;
    float timeAtLastCheckPoint = 0f;
    int numberOfPassedCheckPoints = 0;
    int lapsCompleted = 0;
    const int lapsToComplete = 2;
    bool isRaceCompleted = false;
    int carPosition = 0;
    bool isHideUIDelayRunning = false;
    float hideUIDelayTime;

    public event Action<CarLapCounter> OnPassCheckPoint;
    public void SetCarPosition(int position)
    {
        carPosition = position;
    }
    public int GetNumberOfPassedCheckPoints()
    {
        return numberOfPassedCheckPoints;
    }
    public float GetTimeAtLastCheckPoint()
    {
        return timeAtLastCheckPoint;
    }
    IEnumerator ShowPositionCO(float delayUntilHidePosition)
    {
        hideUIDelayTime += delayUntilHidePosition;
        carPositionText.text = carPosition.ToString();
        carPositionText.gameObject.SetActive(true);
        if (!isHideUIDelayRunning)
        {
            isHideUIDelayRunning = true;
            yield return new WaitForSeconds(hideUIDelayTime);
            carPositionText.gameObject.SetActive(false);

            isHideUIDelayRunning = false;
        }
        
        
    }

    void OnTriggerEnter2D(Collider2D collider2D)
    {
        if (collider2D.CompareTag("CheckPoint"))
        {
            //once a car has completed the race we don't need to process any more checkpoints
            if (isRaceCompleted)
                return;

            CheckPoint checkPoint = collider2D.GetComponent<CheckPoint>();
            //Make sure checkpoints are passed in the correct order
            if (passedCheckPointNumber + 1 == checkPoint.checkPointNumber)
            {
                passedCheckPointNumber = checkPoint.checkPointNumber;

                numberOfPassedCheckPoints++;
                //store the time at checkpoint
                timeAtLastCheckPoint = Time.time;

                if (checkPoint.isFinishLine)
                {
                    passedCheckPointNumber = 0;
                    lapsCompleted++;

                    if (lapsCompleted >= lapsToComplete)
                        isRaceCompleted = true;
                }

                //Invoke the passed checkpoint event
                OnPassCheckPoint?.Invoke(this);

                if (isRaceCompleted)
                    StartCoroutine(ShowPositionCO(100));
                else
                    StartCoroutine(ShowPositionCO(1.5f));
            }
        }
    }
}
