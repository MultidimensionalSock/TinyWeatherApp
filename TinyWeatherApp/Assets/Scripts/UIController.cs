using System;
using TMPro;
using UnityEngine;

public class UIController : MonoBehaviour
{
    private TextMeshProUGUI weatherText;
    [SerializeField] GameObject WeatherTextObject;
    private TextMeshProUGUI TemperatureText;
    [SerializeField] GameObject TemperatureTextObject;
    private TextMeshProUGUI ApparentTemperatureText;
    [SerializeField] GameObject ApparentTemperatureTextObject;
    private TextMeshProUGUI TimeText;
    [SerializeField] GameObject TimeTextObject;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        WeatherData.Instance.WeatherUpdated += UpdateUI;
        weatherText = WeatherTextObject.GetComponent<TextMeshProUGUI>();
        TemperatureText = TemperatureTextObject.GetComponent<TextMeshProUGUI>();
        ApparentTemperatureText = ApparentTemperatureTextObject.GetComponent<TextMeshProUGUI>();
        TimeText = TimeTextObject.GetComponent<TextMeshProUGUI>();
    } 
    
    void UpdateUI()
    { 
        weatherText.text = WeatherData.Instance.WeatherCode.ToString();
        TemperatureText.text = WeatherData.Instance.Temperature.ToString();
        ApparentTemperatureText.text = WeatherData.Instance.ApparentTemperature.ToString();
        TimeText.text = DateTime.Now.ToString("HH:mm:ss");
    }
}
