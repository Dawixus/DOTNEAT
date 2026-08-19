namespace DOTNEAT.Core;

public static class RandomDistributions
{
    private static readonly Random Rng = new Random();

    /// <summary>
    /// Generates a value sampled from a Gaussian (normal) distribution
    /// using the Box–Muller transform.
    /// </summary>
    /// <param name="mean">Center of the distribution.</param>
    /// <param name="stdDev">Standard deviation (spread).</param>
    /// <returns>A normally distributed random value.</returns>
    public static double Gaussian(double mean = 0, double stdDev = 1)
    {
        double u1 = 1.0 - Rng.NextDouble();
        double u2 = 1.0 - Rng.NextDouble();
        double z = Math.Sqrt(-2.0 * Math.Log(u1)) * Math.Cos(2.0 * Math.PI * u2);

        return mean + z * stdDev;
    }

    /// <summary>
    /// Generates a uniformly distributed random value within a given range.
    /// </summary>
    /// <param name="min">Lower bound (inclusive).</param>
    /// <param name="max">Upper bound (exclusive).</param>
    /// <returns>A uniformly distributed random value.</returns>
    public static double Uniform(double min = -1, double max = 1)
    {
        return min + Rng.NextDouble() * (max - min);
    }
    

    /// <summary>
    /// Generates a value from a Cauchy distribution (heavy-tailed).
    /// </summary>
    /// <param name="median">Central location of the distribution.</param>
    /// <param name="scale">Controls spread of the distribution.</param>
    /// <returns>A Cauchy-distributed random value.</returns>
    public static double Cauchy(double median = 0, double scale = 1)
    {
        double u = Rng.NextDouble() - 0.5;
        return median + scale * Math.Tan(Math.PI * u);
    }

    /// <summary>
    /// Generates a value from a Laplace distribution.
    /// </summary>
    /// <param name="mean">Center of the distribution.</param>
    /// <param name="b">Scale parameter controlling variance.</param>
    /// <returns>A Laplace-distributed random value.</returns>
    public static double Laplace(double mean = 0, double b = 1)
    {
        double u = Rng.NextDouble() - 0.5;
        return mean - b * Math.Sign(u) * Math.Log(1 - 2 * Math.Abs(u));
    }
}