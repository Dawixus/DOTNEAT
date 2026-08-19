using DOTNEAT.Config;
using DOTNEAT.Core;
using DOTNEAT.Network.Nodes;

namespace DOTNEAT.Network;

public class GenomeFactory
{
    private readonly DefaultGenome _genCfg;

    public GenomeFactory(NeatConfig config)
    {
        _genCfg = config.DefaultGenome;
    }

    public Genome Create()
    {
        Genome genome = new();

        CreateNodes(genome);
        CreateConnections(genome);

        return genome;
    }


    private void CreateNodes(Genome genome)
    {
        int outputLayer = _genCfg.num_hidden > 0 ? 2 : 1;

        for (int i = 0; i < _genCfg.num_inputs; i++)
        {
            genome.AddInputNode();
        }

        for (int i = 0; i < _genCfg.num_hidden; i++)
        {
            genome.AddHiddenNode(
                1,
                _genCfg.Activation,
                CreateBias());
        }

        for (int i = 0; i < _genCfg.num_outputs; i++)
        {
            genome.AddOutputNode(
                outputLayer,
                _genCfg.Activation,
                CreateBias());
        }
    }


    private double CreateBias()
    {
        return _genCfg.BiasInitializer(
            _genCfg.bias_init_mean,
            _genCfg.bias_init_stdev);
    }


    private void CreateConnections(Genome genome)
    {
        switch (_genCfg.initial_connection.ToLower())
        {
            case "full":
                CreateFullConnections(genome);
                break;

            case "none":
                break;

            default:
                throw new InvalidOperationException(
                    $"Unsupported connection type: {_genCfg.initial_connection}");
        }
    }


    private void CreateFullConnections(Genome genome)
    {
        if (genome.HiddenNodes.Count > 0)
        {
            genome.Connections.AddRange(
                Connect(genome.InputNodes, genome.HiddenNodes));

            genome.Connections.AddRange(
                Connect(genome.HiddenNodes, genome.OutputNodes));
        }
        else
        {
            genome.Connections.AddRange(
                Connect(genome.InputNodes, genome.OutputNodes));
        }
    }


    private List<Connection> Connect<TFrom, TTo>(
        List<TFrom> from,
        List<TTo> to)
        where TFrom : Node
        where TTo : Node
    {
        var connections = new List<Connection>(from.Count * to.Count);

        foreach (var source in from)
        {
            foreach (var target in to)
            {
                connections.Add(new Connection
                {
                    From = source,
                    To = target,
                    Weight = _genCfg.WeightInitializer(
                        _genCfg.weight_init_mean,
                        _genCfg.weight_init_stdev),
                    Enabled = _genCfg.enabled_default,
                    Innovation =
                        InnovationGenerator.Instance.GetInnovation(
                            source.Id,
                            target.Id)
                });
            }
        }

        return connections;
    }
}