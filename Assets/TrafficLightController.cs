using UnityEngine;

public class TrafficLightController : MonoBehaviour
{
    [Header("Traffic Light Materials")]
    public Renderer redLight;
    public Renderer yellowLight;
    public Renderer greenLight;

    [Header("Light Timings")]
    public float redDuration = 5f;
    public float yellowDuration = 2f;
    public float greenDuration = 5f;

    // This tells other scripts what color is active
    public static string currentLight = "red";

    private float timer = 0f;

    void Start()
    {
        SetLight("red"); // Start with red
    }

    void Update()
    {
        timer += Time.deltaTime;

        if (currentLight == "red" && timer >= redDuration)
        {
            SetLight("green");
        }
        else if (currentLight == "green" && timer >= greenDuration)
        {
            SetLight("yellow");
        }
        else if (currentLight == "yellow" && timer >= yellowDuration)
        {
            SetLight("red");
        }
    }

    void SetLight(string color)
    {
        currentLight = color;
        timer = 0f;

        // Turn OFF all lights first
        redLight.material.color = Color.black;
        yellowLight.material.color = Color.black;
        greenLight.material.color = Color.black;

        // Turn ON the correct light
        if (color == "red")
            redLight.material.color = Color.red;
        else if (color == "yellow")
            yellowLight.material.color = Color.yellow;
        else if (color == "green")
            greenLight.material.color = Color.green;
    }
}