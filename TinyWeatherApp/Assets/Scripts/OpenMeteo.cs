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
    public DateTime LastUpdatedWeather; 
    public DateTime LastUpdatedDate;
    private bool StartUpdate = false;
     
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
        StartCoroutine(GetCurrentWeather()); 
    }
 
    void Update()
    {
        
        if (!StartUpdate)
        {
            return; 
        }
        
        if (LastUpdatedDate.DayOfYear != DateTime.Now.DayOfYear)
        {
            StartCoroutine(GetSunriseAndSunset());
        }

        DateTime compare = LastUpdatedWeather;
        if (compare.AddMinutes(15) < DateTime.Now)
        {
            StartCoroutine(GetCurrentWeather());
        }
        
    }
 
    IEnumerator GetCurrentWeather()
    {
        string URI = "https://api.open-meteo.com/v1/forecast?latitude=" + _latitude + 
                     "&longitude="+ _longitude+
                     "&current=weather_code,temperature_2m,apparent_temperature";
        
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
        
        LastUpdatedWeather =  DateTime.Parse(data.SelectToken("current.time", true).ToObject<string>(), null, System.Globalization.DateTimeStyles.RoundtripKind);
        WMOCode weathercode = (WMOCode)data.SelectToken("current.weather_code", true).ToObject<int>();
        float temp = data.SelectToken("current.temperature_2m", true).ToObject<float>();
        float apt_temp = data.SelectToken("current.apparent_temperature", true).ToObject<float>(); 
        WeatherData.Instance.SetCurrentWeather(weathercode, temp, apt_temp);
        StartUpdate =  true;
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
        LastUpdatedDate =  DateTime.Now; 
        
    } 
}
