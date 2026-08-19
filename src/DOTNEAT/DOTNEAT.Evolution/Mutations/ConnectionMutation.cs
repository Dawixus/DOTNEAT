using DOTNEAT.Config;
using DOTNEAT.Core;
using DOTNEAT.Network.Nodes;
using DOTNEAT.Network;

namespace DOTNEAT.Evolution.Mutations;

/// <summary>
/// Performs structural mutations on connection genes.
/// </summary>
public static class ConnectionMutation
{
    /// <summary>
    /// Adds a new connection between two compatible nodes.
    ///
    /// If the selected connection already exists, it is simply
    /// re-enabled instead of creating a duplicate gene.
    /// </summary>
    /// <param name="genome">
    /// Genome to mutate.
    /// </param>
    /// <param name="config">
    /// Genome mutation configuration.
    /// </param>
    public static void AddConnection(Genome genome, DefaultGenome config)
    {
        var nodes = genome.InputNodes
            .Cast<Node>()
            .Concat(genome.HiddenNodes)
            .Concat(genome.OutputNodes)
            .ToList();

        if (nodes.Count < 2)
            return;

        for (int i = 0; i < 50; i++)
        {
            var from = nodes[Random.Shared.Next(nodes.Count)];
            var to = nodes[Random.Shared.Next(nodes.Count)];

            if (from == to)
                continue;

            if (config.feed_forward &&
                to.Layer <= from.Layer)
                continue;

            int innovation = InnovationGenerator.Instance.GetInnovation(
                from.Id,
                to.Id);

            if (genome.HasConnectionInnovation(innovation))
                return;

            genome.Connections.Add(new Connection
            {
                From = from,
                To = to,
                Weight = config.WeightInitializer(
                    config.weight_init_mean,
                    config.weight_init_stdev),

                Enabled = config.enabled_default,
                Innovation = innovation
            });

            return;
        }
    }    
    /// <summary>
    /// Randomly disables one enabled connection.
    ///
    /// Connection genes are preserved in the genome history
    /// and are only marked as disabled.
    /// </summary>
    /// <param name="genome">
    /// Genome to mutate.
    /// </param>    
    public static void RemoveConnection(Genome genome)
    {
        var enabledConnections = genome.Connections.Where(x => x.Enabled).ToList();

        if (enabledConnections.Count == 0)
            return;

        foreach (var connection in enabledConnections.OrderBy(_ => Random.Shared.Next()))
        {
            connection.Enabled = false;

            if (IsValid(genome))
            {
                return;
            }

            connection.Enabled = true;
        }
    }


    private static bool IsValid(Genome genome)
    {
        foreach (var input in genome.InputNodes)
        {
            if (!HasOutgoingConnection(genome, input))
            {
                return false;
            }
        }

        foreach (var output in genome.OutputNodes)
        {
            if (!HasIncomingConnection(genome, output))
            {
                return false;
            }
        }

        return true;
    }


    private static bool HasOutgoingConnection(Genome genome, Node node)
    {
        return genome.Connections.Any(x => x.Enabled && x.From.Id == node.Id);
    }


    private static bool HasIncomingConnection(Genome genome, Node node)
    {
        return genome.Connections.Any(x => x.Enabled && x.To.Id == node.Id);
    }
}