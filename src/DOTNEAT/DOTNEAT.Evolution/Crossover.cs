using DOTNEAT.Network;
using DOTNEAT.Network.Nodes;

namespace DOTNEAT.Evolution;

/// <summary>
/// Performs crossover between two genomes.
/// The first parent is assumed to be the fitter parent.
/// Matching genes are inherited randomly.
/// Disjoint and excess genes are inherited only from the fitter parent.
/// </summary>
public static class Crossover
{
    /// <summary>
    /// Creates a new offspring genome by combining genes from two parent genomes.
    /// </summary>
    /// <param name="parent1">The fitter parent.</param>
    /// <param name="parent2">The less fit parent.</param>
    /// <returns>Newly created offspring genome.</returns>
    public static Genome CreateOffspring(Genome parent1, Genome parent2)
    {
        Genome child = new();

        // Input and output nodes must always be inherited.
        foreach (var node in parent1.InputNodes)
        {
            child.AddExistingNode(node);
        }

        foreach (var node in parent1.OutputNodes)
        {
            child.AddExistingNode(node);
        }

        var genes1 = parent1.Connections.ToDictionary(x => x.Innovation);
        var genes2 = parent2.Connections.ToDictionary(x => x.Innovation);

        foreach (var innovation in genes1.Keys.Union(genes2.Keys).Order())
        {
            Connection? gene = null;

            bool exists1 = genes1.TryGetValue(innovation, out var gene1);
            bool exists2 = genes2.TryGetValue(innovation, out var gene2);

            // Matching genes: randomly inherit from either parent
            if (exists1 && exists2)
            {
                gene = Random.Shared.NextDouble() < 0.5
                    ? gene1!.Clone()
                    : gene2!.Clone();

                // If either parent has disabled the gene, it has a chance to remain disabled.
                if (!gene1!.Enabled || !gene2!.Enabled)
                {
                    gene.Enabled = Random.Shared.NextDouble() >= 0.75;
                }
            }
            // Disjoint and excess genes are inherited only from the fitter parent.
            else if (exists1)
            {
                gene = gene1!.Clone();
            }

            if (gene == null)
            {
                continue;
            }

            // Hidden nodes are inherited only when required by a connection.
            if (gene.From is HiddenNode)
            {
                child.AddExistingNode(gene.From);
            }

            if (gene.To is HiddenNode)
            {
                child.AddExistingNode(gene.To);
            }

            // Replace parent node references with child node references.
            gene.From = child.GetNodeById(gene.From.Id);
            gene.To = child.GetNodeById(gene.To.Id);

            child.Connections.Add(gene);
        }
        return child;
    }
}