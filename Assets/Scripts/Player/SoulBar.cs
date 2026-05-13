using UnityEngine;
using UnityEngine.UI;

public class SoulBar : MonoBehaviour
{
    public Slider slider;

    public void SetMaxSoul(int soul)
    {
        slider.maxValue = soul;
    }

    public void SetSoul(int soul)
    {
        slider.value = soul;
    }
}