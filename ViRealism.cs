using System;
using GTA;
using GTA.Native;

// Add-on for ViGraphics: heavier rain, wind, wet people and cars
public class ViRealism : Script
{
    public ViRealism()
    {
        Tick += OnTick;
        Aborted += (s, e) => Rain(-1f);
        Interval = 1500;
    }

    private void OnTick(object sender, EventArgs e)
    {
        Ped me = Game.Player.Character;
        if (me == null || !me.Exists()) return;

        // Follows whatever weather the game or ViGraphics has picked
        bool raining = Next("RAIN") || Next("THUNDER");
        Rain(raining ? 0.85f : -1f);   // -1 hands rain back to the game
        Function.Call(Hash.SET_WIND_SPEED, raining ? 10f : 2f);   // trees sway

        Person(me, raining);
        foreach (Ped p in World.GetNearbyPeds(me, 25f))
            if (p.Exists() && !p.IsDead && p.IsHuman) Person(p, raining);

        foreach (Vehicle v in World.GetNearbyVehicles(me, 30f))
        {
            if (!v.Exists()) continue;
            // Rain slowly washes cars so the paint shines
            if (raining && v.DirtLevel > 0f) v.DirtLevel = Math.Max(0f, v.DirtLevel - 0.5f);
        }
    }

    // Wet in the rain, sweaty after running
    private static void Person(Ped p, bool raining)
    {
        if (p.IsInVehicle()) return;
        if (raining) Function.Call(Hash.SET_PED_WETNESS_HEIGHT, p.Handle, 2f);
        Function.Call(Hash.SET_PED_SWEAT, p.Handle, p.IsSprinting ? 80f : 0f);
    }

    private static bool Next(string weather)
    {
        return Function.Call<bool>(Hash.IS_NEXT_WEATHER_TYPE, weather);
    }

    private static void Rain(float level)
    {
        Function.Call((Hash)0x643E26EA6E024D92, level);
    }
}

// Small see-through drops that slide down the screen in the rain
public class ViDrops : Script
{
    private readonly Random rng = new Random();
    private readonly float[] x = new float[18];
    private readonly float[] y = new float[18];
    private readonly float[] speed = new float[18];

    public ViDrops()
    {
        for (int i = 0; i < x.Length; i++) Reset(i, (float)rng.NextDouble());
        Tick += OnTick;
        Interval = 0;
    }

    private void Reset(int i, float top)
    {
        x[i] = (float)rng.NextDouble();
        y[i] = top;
        speed[i] = 0.02f + (float)rng.NextDouble() * 0.12f;
    }

    private void OnTick(object sender, EventArgs e)
    {
        Ped me = Game.Player.Character;
        if (me == null || !me.Exists()) return;
        if (!Function.Call<bool>(Hash.IS_NEXT_WEATHER_TYPE, "RAIN") &&
            !Function.Call<bool>(Hash.IS_NEXT_WEATHER_TYPE, "THUNDER")) return;
        if (Function.Call<int>(Hash.GET_INTERIOR_FROM_ENTITY, me.Handle) != 0) return;   // dry indoors

        for (int i = 0; i < x.Length; i++)
        {
            y[i] += speed[i] * Game.LastFrameTime;
            if (y[i] > 1f) Reset(i, 0f);

            Draw(x[i], y[i] - 0.012f, 0.0012f, 0.018f, 40);   // faint trail
            Draw(x[i], y[i], 0.0038f, 0.0095f, 70);           // the drop
            Draw(x[i] - 0.0007f, y[i] - 0.002f, 0.0011f, 0.0026f, 160);   // glint
        }
    }

    private static void Draw(float px, float py, float w, float h, int alpha)
    {
        Function.Call(Hash.DRAW_RECT, px, py, w, h, 215, 230, 245, alpha);
    }
}
