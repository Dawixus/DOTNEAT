using DOTNEAT.Network.Nodes;

namespace DOTNEAT.Network;

public sealed class Genome
{
    private int _idHistory;

    public List<InputNode> InputNodes { get; } = [];
    public List<HiddenNode> HiddenNodes { get; } = [];
    public List<OutputNode> OutputNodes { get; } = [];

    public List<Connection> Connections { get; } = [];


    public InputNode AddInputNode(double bias = 0)
    {
        var node = new InputNode(_idHistory++, bias);
        InputNodes.Add(node);

        return node;
    }


    public HiddenNode AddHiddenNode(
        int layer,
        Func<double, double> activation,
        double bias)
    {
        var node = new HiddenNode(
            _idHistory++,
            layer,
            activation,
            bias);

        HiddenNodes.Add(node);

        return node;
    }


    public OutputNode AddOutputNode(
        int layer,
        Func<double, double> activation,
        double bias)
    {
        var node = new OutputNode(
            _idHistory++,
            layer,
            activation,
            bias);

        OutputNodes.Add(node);

        return node;
    }


    public void AddExistingNode(Node node)
    {
        switch (node)
        {
            case InputNode input:
                InputNodes.Add(input);
                break;

            case HiddenNode hidden:
                HiddenNodes.Add(hidden);
                break;

            case OutputNode output:
                OutputNodes.Add(output);
                break;
        }

        _idHistory = Math.Max(_idHistory, node.Id + 1);
    }
    

    public Node GetNodeById(int id)
    {
        return InputNodes.Cast<Node>()
            .Concat(HiddenNodes)
            .Concat(OutputNodes)
            .First(x => x.Id == id);
    }
    
    public bool HasConnectionInnovation(int innovation)
    {
        return Connections.Any(x => x.Innovation == innovation);
    }
}