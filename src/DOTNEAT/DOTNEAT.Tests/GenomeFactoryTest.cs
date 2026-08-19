using DOTNEAT.Config;
using DOTNEAT.Network;
using Xunit;

namespace DOTNEAT.Tests;

public class GenomeFactoryTest
{
    private static NeatConfig CreateConfig(int inputs = 2, int hidden = 0, int outputs = 2, string connection = "full")
    {
        return new NeatConfig
        {
            NEAT = new NEAT
            {
                fitness_threshold = 4,
                pop_size = 10
            },

            DefaultGenome = new DefaultGenome
            {
                activation_default = "Sigmoid",
                Activation = x => 1 / (1 + Math.Exp(-x)),

                bias_init_mean = 0,
                bias_init_stdev = 1,
                BiasInitializer = (mean, stdev) => 0,

                weight_init_mean = 0,
                weight_init_stdev = 1,
                WeightInitializer = (mean, stdev) => 1,

                enabled_default = true,

                initial_connection = connection,

                num_inputs = inputs,
                num_hidden = hidden,
                num_outputs = outputs
            }
        };
    }


    [Fact]
    public void Create_ShouldCreateCorrectNumberOfInputNodes()
    {
        var config = CreateConfig(inputs: 3);
        var factory = new GenomeFactory(config);
        Genome genome = factory.Create();
        Assert.Equal(3, genome.InputNodes.Count);
    }


    [Fact]
    public void Create_ShouldCreateCorrectNumberOfHiddenNodes()
    {
        var config = CreateConfig(hidden: 4);
        var factory = new GenomeFactory(config);
        Genome genome = factory.Create();
        Assert.Equal(4, genome.HiddenNodes.Count);
    }


    [Fact]
    public void Create_ShouldCreateCorrectNumberOfOutputNodes()
    {
        var config = CreateConfig(outputs: 5);
        var factory = new GenomeFactory(config);
        Genome genome = factory.Create();
        Assert.Equal(5, genome.OutputNodes.Count);
    }


    [Fact]
    public void Create_InputNodesShouldHaveZeroBias()
    {
        var config = CreateConfig();
        var factory = new GenomeFactory(config);
        Genome genome = factory.Create();
        Assert.All(genome.InputNodes, node => Assert.Equal(0, node.Bias));
    }


    [Fact]
    public void Create_HiddenAndOutputNodesShouldHaveActivation()
    {
        var config = CreateConfig(hidden: 2);
        var factory = new GenomeFactory(config);
        Genome genome = factory.Create();
        Assert.All(genome.HiddenNodes, node => Assert.NotNull(node.Activation));
        Assert.All(genome.OutputNodes, node => Assert.NotNull(node.Activation));
    }


    [Fact]
    public void Create_WithFullConnection_ShouldCreateAllConnections()
    {
        var config = CreateConfig(inputs: 2, hidden: 3, outputs: 2, connection: "full");
        var factory = new GenomeFactory(config);
        Genome genome = factory.Create();
        int expected = (2 * 3) + (3 * 2);
        Assert.Equal(expected, genome.Connections.Count);
    }


    [Fact]
    public void Create_WithNoConnection_ShouldCreateNoConnections()
    {
        var config = CreateConfig(connection: "none");
        var factory = new GenomeFactory(config);
        Genome genome = factory.Create();
        Assert.Empty(genome.Connections);
    }


    [Fact]
    public void Create_AllConnectionsShouldBeEnabledByDefault()
    {
        var config = CreateConfig();
        var factory = new GenomeFactory(config);
        Genome genome = factory.Create();
        Assert.All(genome.Connections, connection => Assert.True(connection.Enabled));
    }


    [Fact]
    public void Create_NodeIdsShouldBeUnique()
    {
        var config = CreateConfig(inputs: 3, hidden: 2, outputs: 2);
        var factory = new GenomeFactory(config);
        Genome genome = factory.Create();
        var ids =
            genome.InputNodes.Select(x => x.Id).Concat(genome.HiddenNodes.Select(x => x.Id)).Concat(
                    genome.OutputNodes.Select(x => x.Id)).ToList();
        
        Assert.Equal(ids.Count, ids.Distinct().Count());
    }


    [Fact]
    public void Create_InnovationNumbersShouldBeUnique()
    {
        var config = CreateConfig(inputs: 2, hidden: 2, outputs: 2);
        var factory = new GenomeFactory(config);
        Genome genome = factory.Create();
        var innovations = genome.Connections.Select(x => x.Innovation).ToList();
        
        Assert.Equal(innovations.Count, innovations.Distinct().Count());
    }
}