// GameTimeManager.cs
using UnityEngine;

public enum TimeOfDay { Dia, Noche }

public class GameTimeManager : MonoBehaviour
{
    public static GameTimeManager instance;

    public int currentDay = 1;
    public TimeOfDay currentTime = TimeOfDay.Dia;

    private void Awake()
    {
        if (instance == null) { instance = this; } else { Destroy(gameObject); }
    }

    public void EndDay()
    {
        currentDay++;
        currentTime = TimeOfDay.Dia;
        Debug.Log("Comienza el Día " + currentDay);
    }
}