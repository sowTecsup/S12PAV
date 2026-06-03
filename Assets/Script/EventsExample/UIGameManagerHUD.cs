using UnityEngine;
using UnityEngine.UI;

public class UIGameManagerHUD : MonoBehaviour
{
    public Slider slider;
    private void OnEnable()
    {
        CharacterController.OnHit += SetSlider;
    }
    private void OnDisable()
    {
        
    }
    void Start()
    {
      
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void SetSlider(int value)
    {
        slider.value = value;
    }
}
