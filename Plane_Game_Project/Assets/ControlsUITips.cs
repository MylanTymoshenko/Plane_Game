using System.Collections.Generic; // used for List<T>
using TMPro;
using UnityEngine;
using UnityEngine.UI; // used for UI elements such as Images or buttons, sliders etc.
public class ControlsUITips : MonoBehaviour
{
    public List<GameObject> TipsUI; // 0-S , 1-W, 2-Space , 3-Lctrl , 4-A , 5-D
    public Slider ThrottleSlider;
    public TextMeshProUGUI ThrottleText;
    private PlaneMovement plane;

    private void Awake()
    {
        plane = FindObjectOfType<PlaneMovement>();
    } 
    void UpdateThrottleSlider()
    {
        ThrottleSlider.value = plane.throttle;
        ThrottleText.text = "Throttle: " + (int)(plane.throttle) + "%";
    }
    void Update()
    {
        UpdateThrottleSlider();

        TipsUI[0].SetActive(Input.GetKey(KeyCode.S));
        TipsUI[1].SetActive(Input.GetKey(KeyCode.W));
        TipsUI[2].SetActive(Input.GetKey(KeyCode.Space));
        TipsUI[3].SetActive(Input.GetKey(KeyCode.LeftControl));
        TipsUI[4].SetActive(Input.GetKey(KeyCode.A));
        TipsUI[5].SetActive(Input.GetKey(KeyCode.D));
    }

    
}
