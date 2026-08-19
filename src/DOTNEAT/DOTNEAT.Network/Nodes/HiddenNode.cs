namespace DOTNEAT.Network.Nodes;

/// <summary>
/// Represents a hidden neuron inside a neural network.
/// 
/// Hidden nodes receive values from previous layers,
/// apply an activation function and store the resulting value.
/// </summary>
public class HiddenNode(int id, int layer, Func<double, double> activation, double bias = 0) : Node(id, layer, bias)
{
    /// <summary>
    /// Activation function applied when the node is evaluated.
    /// </summary>
    public Func<double, double> Activation { get; } = activation;

    /// <summary>
    /// Activates the neuron using its current input value.
    /// </summary>
    public override double Activate()
    {
        Value = Activation(Value + Bias);
        return Value;
    }
    
    public override HiddenNode Clone()
    {
        return new(Id, Layer, Activation, Bias)
        {
            Value = Value
        };
    }
}