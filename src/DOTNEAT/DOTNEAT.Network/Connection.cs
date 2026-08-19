using DOTNEAT.Network.Nodes;

namespace DOTNEAT.Network;

public class Connection
{
    public required Node From { get; set; }
    public required Node To { get; set; }
    public required double Weight { get; set; }
    public bool Enabled { get; set; } = true;
    public required int Innovation { get; set; }
    
    public Connection Clone()
    {
        return new()
        {
            From = From,
            To = To,
            Weight = Weight,
            Enabled = Enabled,
            Innovation = Innovation
        };
    }
}