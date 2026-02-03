
using UnityEngine;
using UnityEngine.UI;

public class WorldHealthBar : MonoBehaviour
{
    public Health targetHealth;
    public Slider slider;

    void Start()
    {
        slider.maxValue = targetHealth.maxHP;
        slider.value = targetHealth.currentHP;
        targetHealth.OnHPChanged += UpdateSlider;
    }

    void UpdateSlider(float current, float max)
    {
        slider.value = current;
    }
}
