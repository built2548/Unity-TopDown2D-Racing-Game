using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
public class PositionHandler : MonoBehaviour
{
    //other scripts
    LeaderboardUIHandler leaderboardUIHandler;

    public List<CarLapCounter> carLapCounters = new List<CarLapCounter>();
    // Start is called before the first frame update
    private void Awake()
    {
        //Get all Car lap counters in the scene.
        CarLapCounter[] carLapCountersArray = FindObjectsOfType<CarLapCounter>();
        //Store the lap counters in a list
        carLapCounters = carLapCountersArray.ToList<CarLapCounter>();
        //Hook up the passed checkpoint event
        foreach (CarLapCounter lapCounter in carLapCounters)
            lapCounter.OnPassCheckPoint += OnPassCheckPoint;
        //Get the leaderboard UI handler
        leaderboardUIHandler = FindObjectOfType<LeaderboardUIHandler>();
    }
    
    void Start()
    {
        leaderboardUIHandler.UpdateList(carLapCounters);
    }

    void OnPassCheckPoint(CarLapCounter carLapCounter)
    {
        //sort the car positions first based on how many checkpoints they have passed, more is always better. Then sort on time where time is better
        carLapCounters = carLapCounters.OrderByDescending(s => s.GetNumberOfPassedCheckPoints()).ThenBy(s => s.GetTimeAtLastCheckPoint()).ToList<CarLapCounter>();
        //Get the position of a specific car
        int carPosition = carLapCounters.IndexOf(carLapCounter) + 1;
        //Tell the lap counter its position
        carLapCounter.SetCarPosition(carPosition);
        //Update the leaderboard UI
        leaderboardUIHandler.UpdateList(carLapCounters);
    }
    
        
        

}
