using DOTNEAT.Config;
using DOTNEAT.Evolution.Mutations;
using DOTNEAT.Network;
using DOTNEAT.Network.Nodes;
using Xunit;

namespace DOTNEAT.Tests;

public class MutationTest
{
    private static DefaultGenome Config()
    {
        return new DefaultGenome
        {
            bias_init_mean = 0,
            bias_init_stdev = 1,

            bias_mutate_power = 1,
            bias_mutate_rate = 1,
            bias_replace_rate = 1,

            bias_min_value = -10,
            bias_max_value = 10,

            weight_init_mean = 0,
            weight_init_stdev = 1,

            weight_mutate_power = 1,
            weight_mutate_rate = 1,
            weight_replace_rate = 1,

            weight_min_value = -10,
            weight_max_value = 10,

            conn_add_prob = 1,

            enabled_default = true,

            Activation = x => x,

            BiasInitializer = (mean, std) => 1,
            WeightInitializer = (mean, std) => 1
        };
    }

    private static Genome CreateGenome()
    {
        var genome = new Genome();

        var input = new InputNode(0);
        var hidden = new HiddenNode(1, 1, x => x, 0);
        var output = new OutputNode(2, 2, x => x, 0);

        genome.InputNodes.Add(input);
        genome.HiddenNodes.Add(hidden);
        genome.OutputNodes.Add(output);

        genome.Connections.Add(new Connection
        {
            From = input,
            To = hidden,
            Weight = 1,
            Enabled = true,
            Innovation = 1
        });

        genome.Connections.Add(new Connection
        {
            From = hidden,
            To = output,
            Weight = 1,
            Enabled = true,
            Innovation = 2
        });

        return genome;
    }

    // -------------------------
    // Bias mutation
    // -------------------------

    [Fact]
    public void BiasMutation_ShouldReplaceBias()
    {
        var genome = CreateGenome();
        var config = Config();

        genome.HiddenNodes[0].Bias = 5;

        BiasMutation.Mutate(genome, config);

        Assert.NotEqual(5, genome.HiddenNodes[0].Bias);
    }

    [Fact]
    public void BiasMutation_ShouldNotChangeInputBias()
    {
        var genome = CreateGenome();
        var config = Config();

        BiasMutation.Mutate(genome, config);

        Assert.Equal(0, genome.InputNodes[0].Bias);
    }

    [Fact]
    public void BiasMutation_ShouldClampBias()
    {
        var genome = CreateGenome();
        var config = Config();

        config.BiasInitializer = (a, b) => 100;

        BiasMutation.Mutate(genome, config);

        Assert.InRange(genome.HiddenNodes[0].Bias, -10, 10);
    }

    // -------------------------
    // Weight mutation
    // -------------------------

    
    [Fact]
    public void WeightMutation_ShouldReplaceWeight()
    {
        var genome = CreateGenome();
        var config = Config();

        genome.Connections[0].Weight = 5;

        WeightMutation.Mutate(genome, config);

        Assert.NotEqual(5, genome.Connections[0].Weight);
    }

    [Fact]
    public void WeightMutation_ShouldClampWeight()
    {
        var genome = CreateGenome();
        var config = Config();

        config.WeightInitializer = (a, b) => 100;

        WeightMutation.Mutate(genome, config);

        Assert.InRange(genome.Connections[0].Weight, -10, 10);
    }

    // -------------------------
    // Node mutation
    // -------------------------

    [Fact]
    public void AddNode_ShouldCreateHiddenNode()
    {
        var genome = CreateGenome();
        var config = Config();

        int before = genome.HiddenNodes.Count;

        NodeMutation.AddNode(genome, config);

        Assert.Equal(before + 1, genome.HiddenNodes.Count);
    }

    [Fact]
    public void AddNode_ShouldDisableOldConnection()
    {
        var genome = CreateGenome();
        var config = Config();

        NodeMutation.AddNode(genome, config);

        Assert.Contains(genome.Connections, x => !x.Enabled);
    }

    [Fact]
    public void AddNode_ShouldCreateTwoNewConnections()
    {
        var genome = CreateGenome();
        var config = Config();

        int before = genome.Connections.Count;

        NodeMutation.AddNode(genome, config);

        Assert.Equal(before + 2, genome.Connections.Count);
    }

    [Fact]
    public void RemoveNode_ShouldRemoveHiddenNode()
    {
        var genome = CreateGenome();

        NodeMutation.RemoveNode(genome);

        Assert.Empty(genome.HiddenNodes);
    }

    // -------------------------
    // Connection mutation
    // -------------------------

    [Fact]
    public void RemoveConnection_ShouldDisableConnection()
    {
        var genome = CreateGenome();

        ConnectionMutation.RemoveConnection(genome);

        Assert.Contains(genome.Connections, x => !x.Enabled);
    }

    [Fact]
    public void RemoveConnection_ShouldNotDeleteConnection()
    {
        var genome = CreateGenome();

        int count = genome.Connections.Count;

        ConnectionMutation.RemoveConnection(genome);

        Assert.Equal(count, genome.Connections.Count);
    }
}