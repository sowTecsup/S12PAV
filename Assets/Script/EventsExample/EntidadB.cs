using UnityEngine;

public class EntidadB : MonoBehaviour
{
    // Start is called once b
    void Start()
    {
      /*  EventoDeInteres.OnLevelUp += InvocarFX;
        CharacterController.OnHit += InvocarFX;*/

    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void InvocarFX()
    {
        Debug.Log("Mostramos confeti");
    }
}
