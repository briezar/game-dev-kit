using System;

public static class RandomExtensions
{
    public static float NextFloat(this Random random) => (float)random.NextDouble();

    public static double Range(this Random random, double min, double max) => random.NextDouble() * (max - min) + min;
    public static float Range(this Random random, float min, float max) => random.NextFloat() * (max - min) + min;
    public static int Range(this Random random, int min, int max) => random.Next(min, max);
}