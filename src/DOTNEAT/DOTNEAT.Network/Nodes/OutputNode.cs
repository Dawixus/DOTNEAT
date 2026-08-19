namespace DOTNEAT.Network.Nodes;

/// <summary>
/// Represents an output neuron of a neural network.
/// 
/// Output nodes produce the final values returned by the network
/// after applying their activation function.
/// </summary>
public class OutputNode(int id, int layer, Func<double, double> activation,double bias = 0) : Node(id, layer, bias)
{
    /// <summary>
    /// Activation function applied before producing the final output.
    /// </summary>
    public Func<double, double> Activation { get; } = activation;

    /// <summary>
    /// Activates the output neuron.
    ///
    /// The accumulated input value is combined with the bias
    /// and passed through the activation function. The resulting
    /// value becomes the final output of the neuron.
    /// </summary>
    public override double Activate()
    {
        Value = Activation(Value + Bias);
        return Value;
    }
    
    public override OutputNode Clone()
    {
        return new(Id, Layer, Activation, Bias)
        {
            Value = Value
        };
    }
}