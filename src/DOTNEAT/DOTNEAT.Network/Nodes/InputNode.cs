namespace DOTNEAT.Network.Nodes;

/// <summary>
/// Represents an input neuron of a neural network.
///
/// Input nodes do not perform any computation. They only store
/// values provided externally and forward them to connected neurons.
/// </summary>
public class InputNode(int id, double bias = 0) : Node(id, 0, bias)
{
    /// <summary>
    /// Returns the current input value.
    ///
    /// Input nodes do not apply an activation function because
    /// their value is directly provided by the network input.
    /// </summary>
    public override double Activate()
    {
        return Value;
    }
    
    public override InputNode Clone()
    {
        return new(Id, Bias)
        {
            Layer = Layer,
            Value = Value
        };
    }
}