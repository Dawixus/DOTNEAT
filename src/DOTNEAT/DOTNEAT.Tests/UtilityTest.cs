using System.Text.Json;
using DOTNEAT.Config;
using DOTNEAT.Core;
using Xunit;

namespace DOTNEAT.Tests;

public class UtilityTest
{
    [Fact]
    public void InnovationGenerator_ShouldReturnSameInnovationForSameConnection()
    {
        var generator = InnovationGenerator.Instance;

        int first = generator.GetInnovation(1, 2);
        int second = generator.GetInnovation(1, 2);

        Assert.Equal(first, second);
    }
    
    [Fact]
    public void InnovationGenerator_ShouldReturnDifferentInnovationsForDifferentConnections()
    {
        var generator = InnovationGenerator.Instance;

        int first = generator.GetInnovation(1, 2);
        int second = generator.GetInnovation(2, 3);

        Assert.NotEqual(first, second);
    }
    
    [Fact]
    public void ReflectionResolver_ShouldResolveMethod()
    {
        var result = ReflectionResolver.Resolve<Func<double, double>>(
            typeof(ActivationFunctions),
            "Sigmoid");

        Assert.NotNull(result);
    }
    
    [Fact]
    public void Sigmoid_ShouldReturnCorrectValue()
    {
        double result = ActivationFunctions.Sigmoid(0);

        Assert.Equal(0.5, result, 5);
    }

    [Fact]
    public void Linear_ShouldReturnSameValue()
    {
        double result = ActivationFunctions.Linear(5);

        Assert.Equal(5, result);
    }

    [Fact]
    public void GaussianInitializer_ShouldReturnValue()
    {
        double result = RandomDistributions.Gaussian(0, 1);

        Assert.True(double.IsFinite(result));
    }

    [Fact]
    public void ConfigLoader_ShouldLoadJson()
    {
        string json = """
        {
          "NEAT": {
            "fitness_criterion": "max",
            "fitness_threshold": 10,
            "pop_size": 5,
            "reset_on_extinction": false,
            "no_fitness_termination": false
          },
          "DefaultGenome": {
            "num_inputs": 2,
            "num_outputs": 1,
            "num_hidden": 0
          }
        }
        """;

        var config = JsonSerializer.Deserialize<NeatConfig>(json);

        Assert.NotNull(config);
        Assert.Equal(5, config!.NEAT.pop_size);
    }
}