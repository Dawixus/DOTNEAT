namespace DOTNEAT.Core;

public sealed class InnovationGenerator
{
    /// <summary>
    /// Generates and stores NEAT innovation numbers.
    /// The same connection (same source and target node)
    /// always receives the same innovation number.
    /// </summary>
    private static readonly Lazy<InnovationGenerator> Inst = new(() => new InnovationGenerator());
    private readonly Lock _lock = new();
    private readonly Dictionary<(int From, int To), int> _history = [];
    private int _currentInnovationId;

    private InnovationGenerator()
    {
    }
    
    public static InnovationGenerator Instance => Inst.Value;
    
    public int GetInnovation(int from, int to)
    {
        lock (_lock)
        {
            var key = (from, to);
            if (_history.TryGetValue(key, out int innovation))
            {
                return innovation;
            }
            innovation = ++_currentInnovationId;
            _history[key] = innovation;
            return innovation;
        }
    }
}