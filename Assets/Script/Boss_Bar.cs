using UnityEngine;
using UnityEngine.UI;

public class Boss_Bar : MonoBehaviour
{
    public Slider healthSlider;
    public Enemy_Health bossHealth;

    private void Start()
    {
        healthSlider.minValue = 0;
        healthSlider.maxValue = 1;
        healthSlider.value = 1;
    }

    private void Update()
    {
        healthSlider.value = (float)bossHealth.currentHealth / bossHealth.maxHealth;
    }
}