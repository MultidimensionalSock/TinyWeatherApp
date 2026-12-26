using System.Linq;
using Structures;
using UnityEngine;

public class ObjectWeatherController : MonoBehaviour
{ 
    [SerializeField] WeatherSettings weatherSettings;
    private WMOCode currentWeather;
    private Material material;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //get the correct material 
        Shader shader = Shader.Find("Weather/WeatherToon"); 
        material = GetComponent<MeshRenderer>().materials.FirstOrDefault(m => m.shader == shader);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    
    void SetWeatherState()
    {
        currentWeather = WeatherData.Instance.WeatherState;
        WeatherState shaderData = weatherSettings.weatherState.FirstOrDefault(t => t.weatherCode == currentWeather);
        if (shaderData == null)
        {
            Debug.Log("No weather state data found");
            return;
        }
        material.SetFloat("_WeatherMode", (float)shaderData.weather);
        //material.set
        
        //weatherSettings.weatherState.
        //weatherSettings.weatherState.Add(state);
    }
}
