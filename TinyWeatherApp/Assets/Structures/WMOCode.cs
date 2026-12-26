using System.ComponentModel;

namespace Structures
{
    public enum WMOCode
    {
        [Description("Clear Sky")]
        ClearSky = 0,
        [Description("Mainly Clear")]
        MainlyClear = 1, 
        [Description("Partly Cloudy")]
        PartlyCloudy = 2, 
        [Description("Overcast")]
        Overcast = 3, 
        [Description("Fog")]
        Fog = 45, 
        [Description("Depositing Rime Fog")]
        DepositingRimeFog = 48, 
        [Description("Light Drizzle")]
        LightDrizzle = 51,
        [Description("Moderate Drizzle")]
        ModerateDrizzle = 53, 
        [Description("Dense Drizzle")]
        DenseDrizzle = 55, 
        [Description("Light Freezing Drizzle")]
        LightFreezingDrizzle = 56,
        [Description("Dense Freezing Drizzle")]
        DenseFreezingDrizzle = 57,
        [Description("Slight Rain")]
        SlightRain = 61, 
        [Description("Moderate Rain")]
        ModerateRain = 63, 
        [Description("Heavy Rain")]
        HeavyRain = 65, 
        [Description("Light Freezing Rain")]
        LightFreezingRain = 66,
        [Description("Heavy Freezing Rain")]
        HeavyFreezingRain = 67,
        [Description("Slight Snow Fall")]
        SlightSnowFall = 71, 
        [Description("Moderate Snow Fall")]
        ModerateSnowFall = 73,
        [Description("Heavy Snow Fall")]
        HeavySnowFall = 75,
        [Description("Snow Grains")]
        SnowGrains = 77, 
        [Description("Slight Rain Showers")]
        SlightRainShowers = 80, 
        [Description("Moderate Rain Showers")]
        ModerateRainShowers = 81, 
        [Description("Violent Rain Showers")]
        ViolentRainShowers = 82, 
        [Description("Slight Snow Showers")]
        SlightSnowShowers = 85, 
        [Description("Heavy Snow Showers")]
        HeavySnowShowers = 86,
        [Description("Thunder Storm")]
        ThunderStorm = 95
    }
}