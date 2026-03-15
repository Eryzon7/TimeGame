using UnityEngine;
using System;

public class TimeManager : MonoBehaviour
{
    public static TimeManager Instance;

    public TimePeriod currentTime = TimePeriod.Present;

    public static event Action<TimePeriod> OnTimeChanged;

    void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    public void ChangeTime(TimePeriod newTime)
    {
        currentTime = newTime;

        OnTimeChanged?.Invoke(newTime);

        Debug.Log("Time changed to: " + currentTime);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Alpha1))
            ChangeTime(TimePeriod.Past);

        if (Input.GetKeyDown(KeyCode.Alpha2))
            ChangeTime(TimePeriod.Present);

        if (Input.GetKeyDown(KeyCode.Alpha3))
            ChangeTime(TimePeriod.Future);
    }
}