using DOTNEAT.Evolution;
using DOTNEAT.Network;
using DOTNEAT.Network.Nodes;

namespace DOTNEAT.Tests;

public class CrossoverTest
{
    private static Genome CreateParent(double weight, int innovation)
    {
        var genome = new Genome();

        var input = new InputNode(0);
        var output = new OutputNode(1, 1, x => x, 0);

        genome.InputNodes.Add(input);
        genome.OutputNodes.Add(output);

        genome.Connections.Add(new Connection
        {
            From = input,
            To = output,
            Weight = weight,
            Enabled = true,
            Innovation = innovation
        });

        return genome;
    }

    [Fact]
    public void CreateOffspring_ShouldContainConnectionGenes()
    {
        var parent1 = CreateParent(1, 1);
        var parent2 = CreateParent(2, 2);

        Genome child = Crossover.CreateOffspring(parent1, parent2);

        Assert.NotEmpty(child.Connections);
    }

    [Fact]
    public void CreateOffspring_ShouldKeepInnovationNumbers()
    {
        var parent1 = CreateParent(1, 10);
        var parent2 = CreateParent(2, 20);

        Genome child = Crossover.CreateOffspring(parent1, parent2);

        Assert.All(child.Connections, connection => 
            Assert.Contains(connection.Innovation, new[] { 10, 20 }));
    }

    [Fact]
    public void CreateOffspring_ShouldCopyNodes()
    {
        var parent1 = CreateParent(1, 1);
        var parent2 = CreateParent(1, 1);

        Genome child = Crossover.CreateOffspring(parent1, parent2);

        Assert.Single(child.InputNodes);
        Assert.Single(child.OutputNodes);
    }
    
    [Fact]
    public void CreateOffspring_ShouldCloneConnection()
    {
        var parent1 = CreateParent(5, 1);
        var parent2 = CreateParent(5, 1);

        Genome child = Crossover.CreateOffspring(parent1, parent2);

        Assert.NotSame(parent1.Connections[0], child.Connections[0]);
        Assert.Equal(5, child.Connections[0].Weight);
    }
}