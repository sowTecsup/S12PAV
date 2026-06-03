using UnityEngine;

public class EntidadA : MonoBehaviour
{
    //->UIMANAGER
    
    private void OnEnable()
    {
        EventoDeInteres.OnLevelUp += ShowCongratulationsUI;
    }
    private void OnDisable()
    {
        EventoDeInteres.OnLevelUp -= ShowCongratulationsUI;
    }
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void ShowCongratulationsUI()
    {
        Debug.Log("Feloicidades pasaste de ciclo!");
    
    }
}
