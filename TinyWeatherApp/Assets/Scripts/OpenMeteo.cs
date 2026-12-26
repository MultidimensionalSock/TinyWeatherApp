using System;
using System.Collections; 
using Newtonsoft.Json.Linq;
using Structures;
using UnityEngine;
using UnityEngine.Networking;
/// <summary>
/// Class that gets data from OpenMeteo and updates Weather Data
/// If this class is not in the scene Weather Data will use whatever is in its values already
/// Remove this object for testing purposes where live data is not wanted. 
/// </summary>
public class OpenMeteo : MonoBehaviour
{
    private float _latitude;
    private float _longitude;
    public float testLatitude;
    public float testLongitude;
    public DateTime lastUpdatedWeather; 
    public DateTime lastUpdatedDate;
    private bool _startUpdate = false;
     
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _latitude = testLatitude;
        _longitude = testLongitude;
        /* if (PlayerPrefs.HasKey("latitude") || PlayerPrefs.HasKey("longitude"))
        {
            _latitude = PlayerPrefs.GetFloat("latitude", 0);
            _longitude = PlayerPrefs.GetFloat("longitude", 0);
        }
        else
        {
            _latitude = testLatitude;
            _longitude = testLongitude;
        } */

        StartCoroutine(GetSunriseAndSunset());
        StartCoroutine(GetHourlyWeather());  
    }
 
    void Update()
    {
        
        if (!_startUpdate)
        {
            return; 
        }
        
        if (lastUpdatedDate.DayOfYear != DateTime.Now.DayOfYear)
        {
            StartCoroutine(GetSunriseAndSunset());
        }

        DateTime compare = lastUpdatedWeather;
        if (compare.AddMinutes(60) < DateTime.Now)
        {
            StartCoroutine(GetHourlyWeather());
        }
        
    }
 
    IEnumerator GetHourlyWeather()
    {
        string URI = "https://api.open-meteo.com/v1/forecast?latitude=" + _latitude + 
                     "&longitude="+ _longitude+
                     "&hourly=temperature_2m,snow_depth,weather_code,apparent_temperature,cloud_cover&forecast_hours=1";
        
        UnityWebRequest www = UnityWebRequest.Get(URI);
        Debug.Log(URI);
        yield return www.SendWebRequest();
        if (www.result != UnityWebRequest.Result.Success)
        {
            Debug.Log(www.error);
            yield break;
        }
        
        string text = www.downloadHandler.text;
        var data = JObject.Parse(text);
        Debug.Log(text); 
        
        lastUpdatedWeather =  DateTime.Parse(data.SelectToken("hourly.time", true).ToObject<string[]>()[0], null, System.Globalization.DateTimeStyles.RoundtripKind);
        WMOCode weathercode = (WMOCode)data.SelectToken("hourly.weather_code", true).ToObject<int[]>()[0];
        float temperature = data.SelectToken("hourly.temperature_2m", true).ToObject<float[]>()[0];
        float apt_temperature = data.SelectToken("hourly.apparent_temperature", true).ToObject<float[]>()[0]; 
        float cloudCover = data.SelectToken("hourly.cloud_cover", true).ToObject<float[]>()[0]; 
        float snowDepth = data.SelectToken("hourly.snow_depth", true).ToObject<float[]>()[0]; 
        WeatherData.Instance.SetCurrentWeather(weathercode, temperature, apt_temperature, cloudCover, snowDepth);
        _startUpdate =  true;
    } 

    IEnumerator GetSunriseAndSunset()
    {
        string URI = "https://api.open-meteo.com/v1/forecast?latitude=" + _latitude + 
                     "&longitude="+ _longitude+
                     "&daily=sunrise,sunset&forecast_days=1";  
        Debug.Log(URI);
        UnityWebRequest www = UnityWebRequest.Get(URI);
        yield return www.SendWebRequest();
        if (www.result != UnityWebRequest.Result.Success)
        {
            Debug.Log(www.error);
            yield break;
        }
        
        string text = www.downloadHandler.text;
        var data = JObject.Parse(text);
        Debug.Log(text);
        //iso8601 
        DateTime sunrise = DateTime.Parse(data.SelectToken("daily.sunrise", true).ToObject<string[]>()[0], null, System.Globalization.DateTimeStyles.RoundtripKind);
        DateTime sunset = DateTime.Parse(data.SelectToken("daily.sunset", true).ToObject<string[]>()[0], null, System.Globalization.DateTimeStyles.RoundtripKind); 
        WeatherData.Instance.SetSunriseData(sunrise, sunset);
        lastUpdatedDate =  DateTime.Now; 
        
    } 
}
