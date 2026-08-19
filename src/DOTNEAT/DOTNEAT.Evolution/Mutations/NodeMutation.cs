using DOTNEAT.Config;
using DOTNEAT.Core;
using DOTNEAT.Network;

namespace DOTNEAT.Evolution.Mutations;

/// <summary>
/// Performs structural mutations that add or remove hidden neurons.
/// </summary>
public static class NodeMutation
{
    /// <summary>
    /// Splits an existing enabled connection by inserting a new hidden node.
    ///
    /// The original connection is disabled and replaced by two new
    /// connections preserving the original information flow.
    /// </summary>
    /// <param name="genome">
    /// Genome to mutate.
    /// </param>
    /// <param name="config">
    /// Genome mutation configuration.
    /// </param>
    public static void AddNode(Genome genome, DefaultGenome config)
    {
        var connections = genome.Connections.Where(x => x.Enabled).ToList();

        if (connections.Count == 0)
            return;

        var connection = connections[Random.Shared.Next(connections.Count)];
        connection.Enabled = false;

        var node = genome.AddHiddenNode(
            connection.From.Layer + 1,
            config.Activation,
            config.BiasInitializer(
                config.bias_init_mean,
                config.bias_init_stdev));


        int firstInnovation = InnovationGenerator.Instance.GetInnovation(
            connection.From.Id,
            node.Id);

        if (!genome.HasConnectionInnovation(firstInnovation))
        {
            genome.Connections.Add(new Connection
            {
                From = connection.From,
                To = node,
                Weight = 1.0,
                Enabled = true,
                Innovation = firstInnovation
            });
        }


        int secondInnovation = InnovationGenerator.Instance.GetInnovation(
            node.Id,
            connection.To.Id);

        if (!genome.HasConnectionInnovation(secondInnovation))
        {
            genome.Connections.Add(new Connection
            {
                From = node,
                To = connection.To,
                Weight = connection.Weight,
                Enabled = true,
                Innovation = secondInnovation
            });
        }
    }    
    /// <summary>
    /// Removes a randomly selected hidden node together with all
    /// incoming and outgoing connection genes.
    /// </summary>
    /// <param name="genome">
    /// Genome to mutate.
    /// </param>
    public static void RemoveNode(Genome genome)
    {
        if (genome.HiddenNodes.Count == 0)
            return;
        
        var node = genome.HiddenNodes[Random.Shared.Next(genome.HiddenNodes.Count)];
        genome.Connections.RemoveAll(x => x.From == node || x.To == node);
        genome.HiddenNodes.Remove(node);
    }
    
}