using System;
using System.ComponentModel;
using System.Reflection;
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
    
    public WMOCode RealWeatherCode { get; private set; }
    public WMOCode WeatherState { get; private set; }
    public String WeatherCodeName => stringValueOf(RealWeatherCode);
    public float Temperature { get; private set; }
    public float ApparentTemperature { get; private set; } 
    public float SnowDepth { get; private set; }
    public float CloudCover { get; private set; }
    
    public event System.Action WeatherUpdated; 

    public void SetSunriseData(DateTime sunrise, DateTime sunset)
    {
        Sunrise = sunrise;
        Sunset = sunset;
    }

    public void SetCurrentWeather(WMOCode wmoCode, float temperature, float apparentTemperature, float cloudCover, float snowDepth = 0.0f)
    {
        RealWeatherCode = wmoCode;
        WeatherState = GetNearestWeatherState(wmoCode);
        Temperature = temperature;
        ApparentTemperature = apparentTemperature;
        SnowDepth  = snowDepth;
        CloudCover = cloudCover;
        WeatherUpdated?.Invoke();
    }

    /// <summary>
    /// for weather states which appear similarly, this defines the actual weather state to use to control the scene
    /// e.g. Violent rain showers = heavy rain in states, WeatherState is then set as that to be used by environmental controllers
    /// </summary>

    private WMOCode GetNearestWeatherState(WMOCode wmoCode) => wmoCode switch
    {
        WMOCode.ClearSky or WMOCode.MainlyClear or WMOCode.PartlyCloudy or WMOCode.Overcast => WMOCode.ClearSky,
        WMOCode.Fog or WMOCode.DepositingRimeFog => WMOCode.Fog,
        WMOCode.LightDrizzle or WMOCode.LightFreezingDrizzle => WMOCode.LightDrizzle,
        WMOCode.DenseDrizzle or WMOCode.DenseFreezingDrizzle => WMOCode.DenseDrizzle,
        WMOCode.SlightRain or WMOCode.LightFreezingRain or WMOCode.SlightRainShowers => WMOCode.SlightRain,
        WMOCode.ModerateRain or WMOCode.ModerateRainShowers => WMOCode.ModerateRain,
        WMOCode.HeavyRain or WMOCode.HeavyFreezingRain or WMOCode.ViolentRainShowers => WMOCode.HeavyRain,
        WMOCode.SlightSnowFall or WMOCode.SlightSnowShowers or WMOCode.SnowGrains => WMOCode.SlightSnowFall,
        WMOCode.HeavySnowFall or WMOCode.HeavySnowShowers => WMOCode.HeavySnowFall,
        _ => wmoCode,
    };    
        
    
    private string stringValueOf(Enum value)
    {
        FieldInfo fi = value.GetType().GetField(value.ToString());
        DescriptionAttribute[] attributes = (DescriptionAttribute[]) fi.GetCustomAttributes( typeof(DescriptionAttribute), false);
        if (attributes.Length > 0)
        {
            return attributes[0].Description;
        }
        else
        {
            return value.ToString();
        }
    }
} 