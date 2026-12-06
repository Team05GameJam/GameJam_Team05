using System;
using UnityEngine;
using TMPro;



public class Zegar : MonoBehaviour
{

    [SerializeField] private TMP_Text zegar;
    [SerializeField] private float timeSpeed = 2.0f; //predkosc czasu w grze, Edytuj w interface Sceny. funckja Zegar
    [SerializeField] private int startHour = 22;
    [SerializeField] private int startMinute = 40;

    private float time;
    private int previousHour;

    
    public event Action<int> OnHourChanged;


    void Start()
    {
        time = startHour * 3600f + startMinute * 60f;
        previousHour = startHour;
        UpdateClock();
        
        FindFirstObjectByType<EnemyManager>().SetClock(this);
    }

    void Update()
    {
        // Debug.Log(time);
        time +=timeSpeed*Time.deltaTime;
        UpdateClock();
    }

    void UpdateClock()
    {
        int hour = Mathf.FloorToInt(time / 3600f);
        if (hour != previousHour)
        {
            OnHourChanged?.Invoke(hour - previousHour);
            previousHour = hour;
        }
        int minutes = Mathf.FloorToInt((time-hour * 3600f)/60f);


        string clocktext=string.Format("{0:00}:{1:00}",hour, minutes);
        zegar.text = clocktext;

        if(time> 86400)
        {
            time = 0;
        }

    }
    public void AddMinutes(int minutes)
    {
        time += minutes * 60f;
        UpdateClock();
    }

    public void AddHours(int hours)
    {
        time += hours * 3600f;
        UpdateClock();
    }

}
