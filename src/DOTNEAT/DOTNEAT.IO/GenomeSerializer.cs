using System.Text.Json;
using DOTNEAT.Config;
using DOTNEAT.Network;
using DOTNEAT.Network.Nodes;

namespace DOTNEAT.IO;

/// <summary>
/// Provides JSON serialization for genomes.
/// Runtime delegates are restored from the supplied configuration.
/// </summary>
public static class GenomeSerializer
{
    public static void Save(Genome genome, double fitness, string file)
    {
        var model = new GenomeModel
        {
            Fitness = fitness,

            Inputs = genome.InputNodes
                .Select(x => new InputNodeModel
                {
                    Id = x.Id,
                    Bias = x.Bias
                })
                .ToList(),

            Hidden = genome.HiddenNodes
                .Select(x => new HiddenNodeModel
                {
                    Id = x.Id,
                    Layer = x.Layer,
                    Bias = x.Bias
                })
                .ToList(),

            Outputs = genome.OutputNodes
                .Select(x => new OutputNodeModel
                {
                    Id = x.Id,
                    Layer = x.Layer,
                    Bias = x.Bias
                })
                .ToList(),

            Connections = genome.Connections
                .Select(x => new ConnectionModel
                {
                    From = x.From.Id,
                    To = x.To.Id,
                    Weight = x.Weight,
                    Enabled = x.Enabled,
                    Innovation = x.Innovation
                })
                .ToList()
        };

        var json = JsonSerializer.Serialize(
            model,
            new JsonSerializerOptions
            {
                WriteIndented = true
            });

        File.WriteAllText(file, json);
    }

    public static Genome Load(
        string file,
        NeatConfig config)
    {
        var json = File.ReadAllText(file);

        var model =
            JsonSerializer.Deserialize<GenomeModel>(json)
            ?? throw new InvalidOperationException();

        Genome genome = new();

        Dictionary<int, Node> nodes = [];

        foreach (var input in model.Inputs)
        {
            var node = new InputNode(input.Id, input.Bias);

            genome.InputNodes.Add(node);
            nodes[node.Id] = node;
        }

        foreach (var hidden in model.Hidden)
        {
            var node = new HiddenNode(
                hidden.Id,
                hidden.Layer,
                config.DefaultGenome.Activation,
                hidden.Bias);

            genome.HiddenNodes.Add(node);
            nodes[node.Id] = node;
        }

        foreach (var output in model.Outputs)
        {
            var node = new OutputNode(
                output.Id,
                output.Layer,
                config.DefaultGenome.Activation,
                output.Bias);

            genome.OutputNodes.Add(node);
            nodes[node.Id] = node;
        }

        foreach (var connection in model.Connections)
        {
            genome.Connections.Add(
                new Connection
                {
                    From = nodes[connection.From],
                    To = nodes[connection.To],
                    Weight = connection.Weight,
                    Enabled = connection.Enabled,
                    Innovation = connection.Innovation
                });
        }

        return genome;
    }
}

public class GenomeModel
{
    public double Fitness { get; set; }

    public List<InputNodeModel> Inputs { get; set; } = [];

    public List<HiddenNodeModel> Hidden { get; set; } = [];

    public List<OutputNodeModel> Outputs { get; set; } = [];

    public List<ConnectionModel> Connections { get; set; } = [];
}

public class InputNodeModel
{
    public int Id { get; set; }

    public double Bias { get; set; }
}

public class HiddenNodeModel
{
    public int Id { get; set; }

    public int Layer { get; set; }

    public double Bias { get; set; }
}

public class OutputNodeModel
{
    public int Id { get; set; }

    public int Layer { get; set; }

    public double Bias { get; set; }
}

public class ConnectionModel
{
    public int From { get; set; }

    public int To { get; set; }

    public double Weight { get; set; }

    public bool Enabled { get; set; }

    public int Innovation { get; set; }
}