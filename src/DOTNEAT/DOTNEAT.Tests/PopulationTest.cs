using DOTNEAT.Config;
using DOTNEAT.Evolution;
using DOTNEAT.Network;
using Xunit;

namespace DOTNEAT.Tests;

public class PopulationTest
{
    private static NeatConfig CreateConfig()
    {
        return new NeatConfig
        {
            NEAT = new NEAT
            {
                pop_size = 20,
                fitness_threshold = 100,
                no_fitness_termination = false
            },

            DefaultGenome = new DefaultGenome
            {
                num_inputs = 2,
                num_hidden = 0,
                num_outputs = 1,

                initial_connection = "full",

                enabled_default = true,

                Activation = x => x,

                BiasInitializer = (a, b) => 0,
                WeightInitializer = (a, b) => 1,

                node_add_prob = 0,
                node_delete_prob = 0,

                conn_add_prob = 0,
                conn_delete_prob = 0,

                bias_mutate_rate = 0,
                weight_mutate_rate = 0
            },

            DefaultReproduction = new DefaultReproduction
            {
                elitism = 2,
            }
        };
    }

    [Fact]
    public void Constructor_ShouldCreateCorrectPopulationSize()
    {
        var config = CreateConfig();
        Population population = new(config);

        Assert.Equal(20, population.Individuals.Count);
    }

    [Fact]
    public void Constructor_ShouldCreateDifferentGenomes()
    {
        var config = CreateConfig();
        Population population = new(config);

        var first = population.Individuals[0].Genome;
        var second = population.Individuals[1].Genome;

        Assert.NotSame(first, second);
    }

    [Fact]
    public void Evaluate_ShouldStoreFitness()
    {
        var config = CreateConfig();
        Population population = new(config);

        population.Evaluate(genome => 10);

        Assert.All(population.Individuals, individual => 
            Assert.Equal(10, individual.Fitness));
    }
    
    [Fact]
    public void BestFitness_ShouldReturnMaximumFitness()
    {
        var config = CreateConfig();
        Population population = new(config);

        population.Evaluate(genome => 50);

        Assert.Equal(50, population.BestFitness());
    }

    [Fact]
    public void NextGeneration_ShouldKeepPopulationSize()
    {
        var config = CreateConfig();
        Population population = new(config);

        population.Evaluate(genome => 1);
        population.NextGeneration();

        Assert.Equal(20, population.Individuals.Count);
    }

    [Fact]
    public void Run_ShouldReturnBestGenome()
    {
        var config = CreateConfig();
        Population population = new(config);

        Genome best = population.Run(genome => 10, 5);

        Assert.NotNull(best);
    }
}