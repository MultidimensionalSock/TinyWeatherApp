using System;
using Structures;

public class WeatherData
{ 
    public static WeatherData Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = new WeatherData();
            }
            return _instance;
        } 
    } 
    private static WeatherData _instance;
    
    public DateTime Sunrise { get; private set; } 
    public DateTime Sunset { get; private set; } 
    
    public WMOCode WeatherCode { get; private set; }
    public float Temperature { get; private set; }
    public float ApparentTemperature { get; private set; } 
    
    public event System.Action WeatherUpdated;

    public void SetSunriseData(DateTime sunrise, DateTime sunset)
    {
        Sunrise = sunrise;
        Sunset = sunset;
    }

    public void SetCurrentWeather(WMOCode wmoCode, float temperature, float apparentTemperature)
    {
        WeatherCode = wmoCode;
        Temperature = temperature;
        ApparentTemperature = apparentTemperature;
        WeatherUpdated?.Invoke();
    }
} 