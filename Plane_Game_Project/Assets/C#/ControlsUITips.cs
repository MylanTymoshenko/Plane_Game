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

    [Space(20)] // adds space between fields in the inspector

    public TextMeshProUGUI HUDText;
    private Rigidbody planeRb;
    private void Awake()
    {   
        plane = FindObjectOfType<PlaneMovement>();
        planeRb = plane.GetComponent<Rigidbody>();
        checkpointsManager = FindObjectOfType<CheckpointsManager>();
    } 
    void UpdateThrottleSlider()
    {
        ThrottleSlider.value = plane.throttle;
        ThrottleText.text = "Throttle: " + (int)(plane.throttle) + "%";
    }
    void Update()
    {
        UpdateHUD();
        UpdateThrottleSlider();

        TipsUI[0].SetActive(Input.GetKey(KeyCode.S));
        TipsUI[1].SetActive(Input.GetKey(KeyCode.W));
        TipsUI[2].SetActive(Input.GetKey(KeyCode.Space));
        TipsUI[3].SetActive(Input.GetKey(KeyCode.LeftControl));
        TipsUI[4].SetActive(Input.GetKey(KeyCode.A));
        TipsUI[5].SetActive(Input.GetKey(KeyCode.D));
    }
    private CheckpointsManager checkpointsManager;
    void UpdateHUD()
    {
        float speedKmh = planeRb.linearVelocity.magnitude * 3.6f;

        int minutes = Mathf.FloorToInt(checkpointsManager.Timer / 60f);
        int seconds = Mathf.FloorToInt(checkpointsManager.Timer % 60f);

        HUDText.text = "Speed: " + (int)speedKmh + " km/h\n" + "Time: " + minutes.ToString("00") + ":" + seconds.ToString("00");
    }

}
