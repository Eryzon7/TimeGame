using UnityEngine;

public class TimeReactiveObject : MonoBehaviour
{
    SpriteRenderer sr;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        UpdateColor(TimeManager.Instance.currentTime);
    }

    void OnEnable()
    {
        TimeManager.OnTimeChanged += UpdateColor;
    }

    void OnDisable()
    {
        TimeManager.OnTimeChanged -= UpdateColor;
    }

    void UpdateColor(TimePeriod time)
    {
        switch (time)
        {
            case TimePeriod.Past:
                sr.color = Color.green;
                break;

            case TimePeriod.Present:
                sr.color = Color.blue;
                break;

            case TimePeriod.Future:
                sr.color = Color.red;
                break;
        }
    }
}