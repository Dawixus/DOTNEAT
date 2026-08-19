using DOTNEAT.Config;
using DOTNEAT.Network;
using DOTNEAT.Network.Nodes;

namespace DOTNEAT.Evolution.Mutations;

/// <summary>
/// Performs bias mutations on hidden and output neurons.
/// </summary>
public static class BiasMutation
{
    ///  <summary>
    /// Mutates the bias of each hidden and output neuron.
    ///
    /// Each neuron has a probability of being mutated. A mutation
    /// either replaces the bias with a newly initialized value or
    /// perturbs the existing bias by adding random noise. The final
    /// value is clamped to the configured range.
    /// </summary>
    /// <param name="genome">
    /// Genome whose neuron biases will be mutated.
    /// </param>
    /// <param name="config">
    /// Genome mutation configuration.
    /// </param>
    public static void Mutate(Genome genome, DefaultGenome config)
    {
        foreach (var node in genome.HiddenNodes.Cast<Node>().Concat(genome.OutputNodes))
        {
            if (Random.Shared.NextDouble() > config.bias_mutate_rate)
            {
                continue;
            }
            
            if (Random.Shared.NextDouble() < config.bias_replace_rate)
            {
                node.Bias = config.BiasInitializer(config.bias_init_mean, config.bias_init_stdev);
            }
            else
            {
                node.Bias += config.BiasInitializer(0, config.bias_mutate_power);
            }
            node.Bias = Math.Clamp(node.Bias, config.bias_min_value, config.bias_max_value);
        }
    }
}