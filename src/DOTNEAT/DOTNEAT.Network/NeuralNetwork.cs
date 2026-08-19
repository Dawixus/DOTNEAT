using DOTNEAT.Network.Nodes;

namespace DOTNEAT.Network;

/// <summary>
/// Runtime representation of a neural network created from a genome.
///
/// The network uses the structure stored in the genome but does not
/// modify the evolutionary representation. It is responsible only
/// for forward propagation of input values.
/// </summary>
public class NeuralNetwork
{
    private readonly List<InputNode> _inputs;
    private readonly List<HiddenNode> _hidden;
    private readonly List<OutputNode> _outputs;
    private readonly List<Connection> _connections;

    /// <summary>
    /// Creates a runnable neural network from a genome.
    ///
    /// Only enabled connections are used during evaluation.
    /// Nodes are ordered according to their layer to ensure
    /// correct feed-forward execution.
    /// </summary>
    public NeuralNetwork(Genome genome)
    {
        _inputs = genome.InputNodes;

        _hidden = genome.HiddenNodes
            .OrderBy(x => x.Layer)
            .ToList();

        _outputs = genome.OutputNodes;

        _connections = genome.Connections
            .Where(x => x.Enabled)
            .ToList();
    }

    /// <summary>
    /// Activates the network using the provided input values.
    ///
    /// Values are propagated through hidden layers first and then
    /// through output neurons. The resulting output neuron values
    /// are returned.
    /// </summary>
    public double[] Activate(double[] inputs)
    {
        if (inputs.Length != _inputs.Count)
        {
            throw new ArgumentException("Input count does not match network input count.");
        }

        // Assign external values to input neurons.
        for (int i = 0; i < inputs.Length; i++)
        {
            _inputs[i].Value = inputs[i];
        }

        // Process hidden neurons.
        foreach (var node in _hidden)
        {
            CalculateNode(node);
        }

        // Process output neurons.
        foreach (var node in _outputs)
        {
            CalculateNode(node);
        }

        return _outputs.Select(x => x.Value).ToArray();
    }

    /// <summary>
    /// Calculates a single neuron's activation value.
    /// The node receives weighted values from all incoming
    /// enabled connections, adds its bias and applies its
    /// activation function.
    /// </summary>
    private void CalculateNode(Node node)
    {
        double sum = node.Bias;

        foreach (var connection in _connections.Where(x => x.To == node))
        {
            sum += connection.From.Value * connection.Weight;
        }

        node.Value = sum;
        node.Activate();
    }
}