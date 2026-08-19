using System.Text.Json;
using DOTNEAT.Core;

namespace DOTNEAT.Config;

public static class NeatConfigLoader
{
    /// <summary>
    /// Loads a NEAT configuration from a JSON file and initializes
    /// all runtime components required during evolution.
    /// </summary>
    /// <param name="filename">
    /// Path to the JSON configuration file.
    /// </param>
    /// <returns>
    /// Fully initialized NEAT configuration.
    /// </returns>
    public static NeatConfig Load(string filename)
    {
        var json = File.ReadAllText(filename);

        var config =
            JsonSerializer.Deserialize<NeatConfig>(json)
            ?? throw new InvalidOperationException(
                "Cannot deserialize NEAT configuration.");

        InitializeRuntime(config);

        return config;
    }


    /// <summary>
    /// Resolves runtime delegates defined in the configuration.
    /// 
    /// JSON files can only store method names as strings,
    /// therefore activation functions and random distributions
    /// are resolved into executable delegates after loading.
    /// </summary>
    /// <param name="config">
    /// Loaded NEAT configuration.
    /// </param>
    private static void InitializeRuntime(NeatConfig config)
    {
        var genome = config.DefaultGenome;
        
        // Resolve activation function used by neurons.
        genome.Activation =
            ReflectionResolver.Resolve<Func<double, double>>(
                typeof(ActivationFunctions),
                genome.activation_default);


        // Resolve bias initialization distribution.
        genome.BiasInitializer =
            ReflectionResolver.Resolve<Func<double, double, double>>(
                typeof(RandomDistributions),
                genome.bias_init_type);


        // Resolve weight initialization distribution.
        genome.WeightInitializer =
            ReflectionResolver.Resolve<Func<double, double, double>>(
                typeof(RandomDistributions),
                genome.weight_init_type);
    }
}