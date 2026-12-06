using NUnit.Framework;
using UnityEngine;
using System.Collections.Generic;

public class ExhibitionDamageManager : MonoBehaviour
{
    [SerializeField] private float afterStartDelay = 10f;
    [SerializeField] private float breakChanceTimer = 30f;

    [SerializeField] private float breakChance = 0.9f;
    [SerializeField] private int maxBrokenExhibits = 6;



    private float timer;
    private bool initialTimePassed;


    private void Update()
    {
        if (Zegar.Instance != null && !Zegar.Instance.CanExhibitsBreak)
        {
            return;
        }
        timer += Time.deltaTime;

        if (!initialTimePassed)
        {
            if (timer >= afterStartDelay)
            {
                initialTimePassed = true;
                timer = 0f;
                RollToDamageRandomExhibit();
            }
            return;
        } 

        if (timer >= breakChanceTimer)
        {
            timer = 0f;
            RollToDamageRandomExhibit();
        }


    }


    private void RollToDamageRandomExhibit()
    {
        if (Random.value > breakChance)
        {
            return;
        }

        Exhibit[] allExhibits = FindObjectsByType<Exhibit>(FindObjectsSortMode.None);
        List<Exhibit> undamagedExhibits = new List<Exhibit>();
        int brokenCount = 0;

        foreach (Exhibit exhibit in allExhibits)
        {
            if (exhibit.ExhibitIsBroken)
            {
                brokenCount++;
            }
            else
            {
                undamagedExhibits.Add(exhibit);
            }
        }
        Debug.Log($"{allExhibits.Length},{brokenCount},{maxBrokenExhibits},{Zegar.Instance?.CanExhibitsBreak}");
        if (brokenCount >= maxBrokenExhibits || undamagedExhibits.Count == 0)
        {
            return;
        }

        int randomIndex = Random.Range(0, undamagedExhibits.Count);
        undamagedExhibits[randomIndex].BreakExhibit();


    }

}

