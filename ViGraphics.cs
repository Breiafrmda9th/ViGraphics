using System;
using GTA;
using GTA.Native;

// Standalone look mod: colours by time of day, changing weather, clean shiny cars.
public class ViGraphics : Script
{
    // edit these to taste. Strength: 0 = off, 1 = full
    static readonly string[] Filters = { "NG_filmic19", "NG_filmic05", "NG_filmic01", "NG_filmic05" }; // night, morning, day, sunset
    static readonly float[] Strengths = { 0.6f, 0.8f, 0.8f, 0.9f };
    static readonly string[] Weathers = { "EXTRASUNNY", "CLEAR", "EXTRASUNNY", "CLOUDS", "RAIN", "CLEARING" }; // rain gives wet roads

    int weather, nextWeather, nextCars, lastPart = -1;

    public ViGraphics()
    {
        Interval = 1000;
        Tick += OnTick;
        Aborted += (s, e) =>
        {
            Function.Call(Hash.CLEAR_TIMECYCLE_MODIFIER);
            Function.Call(Hash.CLEAR_WEATHER_TYPE_PERSIST);
        };
    }

    void OnTick(object sender, EventArgs e)
    {
        int hour = Function.Call<int>(Hash.GET_CLOCK_HOURS);
        int part = hour < 6 || hour >= 20 ? 0 : hour < 10 ? 1 : hour < 17 ? 2 : 3;
        if (part != lastPart)
        {
            lastPart = part;
            Function.Call(Hash.SET_TIMECYCLE_MODIFIER, Filters[part]);
            Function.Call(Hash.SET_TIMECYCLE_MODIFIER_STRENGTH, Strengths[part]);
        }

        if (Game.GameTime > nextWeather)     // new weather every 6 minutes, blended in
        {
            Function.Call(Hash.SET_WEATHER_TYPE_OVERTIME_PERSIST, Weathers[weather], 30f);
            weather = (weather + 1) % Weathers.Length;
            nextWeather = Game.GameTime + 360000;
        }

        if (Game.GameTime > nextCars)
        {
            nextCars = Game.GameTime + 5000;
            Vehicle v = Game.Player.Character.CurrentVehicle;
            if (v != null) Function.Call(Hash.SET_VEHICLE_DIRT_LEVEL, v, 0f);
        }
    }
}
