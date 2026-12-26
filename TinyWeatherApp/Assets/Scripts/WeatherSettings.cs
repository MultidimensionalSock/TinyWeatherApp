using System; 
using Structures;
using UnityEngine;
using System.Collections.Generic; 

[CreateAssetMenu(fileName = "WeatherSettings", menuName = "Scriptable Objects/WeatherSettings")]
public class WeatherSettings : ScriptableObject
{
     [SerializeField] public List<WeatherState> weatherState = new List<WeatherState>();
}

[Serializable]
public class WeatherState
{
    public WeatherOptions weather;
    public WMOCode weatherCode; 
    
    [Header("Weather Settings")] 
    public Vector4 weatherDirection; 
    [Range(-1f,1f)] public float slopeThreshold;
    [Range(0f,1f)] public float coverageAmount;
    [Range(0.05f,30f)] public float patchSize;
    [Range(0f,2f)] public float warpStrength;
    [Range(0f,1f)] public float edgeNoise;
    [Range(0.005f,0.4f)] public float edgeSoftness;
    [Range(0f,1f)] public float weatherOpacity; 
    
    [Header("Snow Overrides")]
    public Color snowColor;
    public Color snowShadowTint;
    [Range(0f,0.6f)] public float snowEdgeDarkness;
    [Range(0f,1f)] public float snowSparkle; 
    
    [Header("Rain Overrides")]
    public Color puddleTintColor; 
    [Range(0f,0.85f)] public float puddleDarkening;
    [Range(0f,4f)] public float puddleSpecularBoost;
    [Range(0f,1.5f)] public float wetSheenFresnel; 
    [Range(0f,2f)] public float reflectionStrength;
    [Range(0f,1f)] public float puddleSmoothness;
    [Range(0f,0.3f)] public float puddleDistortion;
}

public enum WeatherOptions
{
    None,
    Snow,
    Rain
}
