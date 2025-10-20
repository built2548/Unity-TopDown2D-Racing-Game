using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;
public class LeaderboardUIHandler : MonoBehaviour
{
    public GameObject leaderboardItemPrefab;
    SetLeaderboardItemInfo[] setLeaderboardItemInfo;
    void Awake()
    {
        VerticalLayoutGroup layoutGroup = GetComponentInChildren<VerticalLayoutGroup>();
        //Get all car lap counters in the scene
        CarLapCounter[] carLapCounterArray = FindObjectsOfType<CarLapCounter>();
        //Allocate array for leaderboard items
        setLeaderboardItemInfo = new SetLeaderboardItemInfo[carLapCounterArray.Length];
        //Create leaderboard items
        for (int i = 0; i < carLapCounterArray.Length; i++)
        {
            //set the position and driver name text for each leaderboard item
            GameObject leaderboardInfoGameObject = Instantiate(leaderboardItemPrefab, layoutGroup.transform);
            setLeaderboardItemInfo[i] = leaderboardInfoGameObject.GetComponent<SetLeaderboardItemInfo>();
            setLeaderboardItemInfo[i].SetPositionText($"{i + 1}");
        }
    }
    void Start()
    {

    }
    
    public void UpdateList(List<CarLapCounter> LapCounters)
    {
        //Create the leaderboard item
        for (int i = 0; i < LapCounters.Count; i++)
        {
            setLeaderboardItemInfo[i].SetDriverNameText(LapCounters[i].gameObject.name);
        }
    }
}
