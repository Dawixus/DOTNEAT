namespace DOTNEAT.Network.Nodes;

public abstract class Node
{
    public int Id { get; set; }
    public int Layer { get; set; }
    public double Value { get; set; }
    public double Bias { get; set; }
    
    protected Node(int id, int layer, double bias = 0)
    {
        Id = id;
        Layer = layer;
        Bias = bias;
    }
    
    public abstract double Activate();
    public abstract Node Clone();

}