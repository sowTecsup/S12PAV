using System;
using UnityEngine;

public class EventoDeInteres : MonoBehaviour
{
    public static Action OnLevelUp;
    void Start()
    {
        
    }

    public void OnPlayerLevelUp()
    {
        OnLevelUp?.Invoke();
    }
    

}
