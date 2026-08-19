namespace DOTNEAT.Evolution.Mutations;

using Config;
using Network;

/// <summary>
/// Performs weight mutations on connection genes.
/// </summary>
public static class WeightMutation
{
    /// <summary>
    /// Mutates the weight of each connection gene.
    ///
    /// Each connection has a probability of being mutated. A mutation
    /// either replaces the weight with a newly initialized value or
    /// perturbs the existing weight by adding random noise. The final
    /// weight is clamped to the configured range.
    /// </summary>
    /// <param name="genome">
    /// Genome whose connection weights will be mutated.
    /// </param>
    /// <param name="config">
    /// Genome mutation configuration.
    /// </param>
    public static void Mutate(Genome genome, DefaultGenome config)
    {
        foreach(var connection in genome.Connections)
        {
            if(Random.Shared.NextDouble() > config.weight_mutate_rate)
            {
                continue;
            }
            
            if(Random.Shared.NextDouble() < config.weight_replace_rate)
            {
                // Replace weight completely
                connection.Weight = config.WeightInitializer(config.weight_init_mean, config.weight_init_stdev);
            }
            else
            {
                // Slightly modify existing weight
                connection.Weight += config.WeightInitializer(0, config.weight_mutate_power);
            }
            
            connection.Weight = Math.Clamp(connection.Weight, config.weight_min_value, config.weight_max_value);
        }
    }
}