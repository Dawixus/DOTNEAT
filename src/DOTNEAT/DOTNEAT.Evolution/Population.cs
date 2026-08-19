using DOTNEAT.Config;
using DOTNEAT.Evolution.Mutations;
using DOTNEAT.Network;
using System.Diagnostics;

namespace DOTNEAT.Evolution;

/// <summary>
/// Represents a population of genomes evolving through generations.
///
/// The population is responsible for creating initial genomes,
/// evaluating fitness, selecting parents, creating offspring
/// and applying mutations.
/// 
/// Fitness values are stored separately from genomes because
/// a genome only represents the network structure and parameters.
/// </summary>
public class Population
{
    private readonly NeatConfig _config;
    private readonly GenomeFactory _factory;
    private readonly List<(Genome Genome, double Fitness)> _individuals = [];
    private readonly Stopwatch _timer = new();

    /// <summary>
    /// Current evolutionary generation.
    /// </summary>
    public int Generation { get; private set; }

    /// <summary>
    /// Read-only access to current population individuals
    /// and their evaluated fitness values.
    /// </summary>
    public IReadOnlyList<(Genome Genome, double Fitness)> Individuals => _individuals;

    /// <summary>
    /// Creates a new population and initializes genomes
    /// according to the provided NEAT configuration.
    /// </summary>
    public Population(NeatConfig config)
    {
        _config = config;
        _factory = new GenomeFactory(config);

        CreateInitialPopulation();
    }

    /// <summary>
    /// Creates the first generation of random genomes.
    /// </summary>
    private void CreateInitialPopulation()
    {
        for (int i = 0; i < _config.NEAT.pop_size; i++)
        {
            _individuals.Add((_factory.Create(), 0));
        }
    }

    /// <summary>
    /// Evaluates all genomes using the provided fitness function.
    ///
    /// Evaluation is performed in parallel because each genome
    /// can be evaluated independently.
    /// </summary>
    public void Evaluate(Func<Genome, double> fitness)
    {
        var results = new (Genome Genome, double Fitness)[_individuals.Count];

        Parallel.For(0, _individuals.Count, i =>
        {
            var genome = _individuals[i].Genome;
            results[i] = (genome, fitness(genome));
        });

        _individuals.Clear();
        _individuals.AddRange(results);
    }

    /// <summary>
    /// Returns the genome with the highest fitness value.
    /// </summary>
    public Genome Best()
    {
        if (_individuals.Count == 0)
            throw new InvalidOperationException("Population is empty.");

        return _individuals.MaxBy(x => x.Fitness).Genome;
    }

    /// <summary>
    /// Returns the best fitness value in the population.
    /// </summary>
    public double BestFitness()
    {
        if (_individuals.Count == 0)
            throw new InvalidOperationException("Population is empty.");

        return _individuals.Max(x => x.Fitness);
    }

    /// <summary>
    /// Calculates the average fitness of the population.
    /// </summary>
    public double AverageFitness()
    {
        if (_individuals.Count == 0)
            return 0;

        return _individuals.Average(x => x.Fitness);
    }

    /// <summary>
    /// Determines whether the evolutionary process has reached
    /// the configured fitness target.
    /// </summary>
    public bool Finished()
    {
        if (_config.NEAT.no_fitness_termination)
            return false;

        return BestFitness() >= _config.NEAT.fitness_threshold;
    }

    /// <summary>
    /// Runs evolution until the fitness target is reached
    /// or the maximum generation count is exceeded.
    /// </summary>
    public Genome Run(Func<Genome, double> fitness, int maxGenerations)
    {
        _timer.Start();
        while (Generation < maxGenerations)
        {
            Evaluate(fitness);
            PrintStatistics();
            if (Finished())
                break;
            NextGeneration();
        }
        return Best();
    }

    /// <summary>
    /// Creates the next generation.
    ///
    /// The population is sorted by fitness, elite genomes
    /// are preserved and the remaining individuals are created
    /// through crossover and mutation.
    /// </summary>
    public void NextGeneration()
    {
        _individuals.Sort((a, b) => b.Fitness.CompareTo(a.Fitness));

        List<(Genome Genome, double Fitness)> next = [];

        // Preserve the best performing genomes.
        foreach (var elite in Elite())
        {
            next.Add(elite);
        }

        // Fill the remaining population with offspring.
        while (next.Count < _config.NEAT.pop_size)
        {
            var parent1 = Tournament();
            var parent2 = Tournament();

            // Crossover expects the fitter parent first.
            if (parent2.Fitness > parent1.Fitness)
            {
                (parent1, parent2) = (parent2, parent1);
            }

            Genome child = Crossover.CreateOffspring(parent1.Genome, parent2.Genome);

            Mutate(child);

            next.Add((child, 0));
        }

        _individuals.Clear();
        _individuals.AddRange(next);

        Generation++;
    }

    /// <summary>
    /// Returns the genomes preserved without reproduction.
    /// </summary>
    private IEnumerable<(Genome Genome, double Fitness)> Elite()
    {
        return _individuals.Take(_config.DefaultReproduction.elitism);
    }

    /// <summary>
    /// Selects a parent using tournament selection.
    ///
    /// Several random individuals compete and the one with
    /// the highest fitness is selected.
    /// </summary>
    private (Genome Genome, double Fitness) Tournament(int size = 3)
    {
        var best = _individuals[Random.Shared.Next(_individuals.Count)];

        for (int i = 1; i < size; i++)
        {
            var candidate = _individuals[Random.Shared.Next(_individuals.Count)];

            if (candidate.Fitness > best.Fitness)
            {
                best = candidate;
            }
        }

        return best;
    }

    /// <summary>
    /// Applies all enabled mutation operators to a genome.
    ///
    /// Mutations can modify both network structure
    /// and numerical parameters.
    /// </summary>
    private void Mutate(Genome genome)
    {
        var cfg = _config.DefaultGenome;

        if (Random.Shared.NextDouble() < cfg.node_add_prob)
        {
            NodeMutation.AddNode(genome, cfg);
        }

        if (Random.Shared.NextDouble() < cfg.node_delete_prob)
        {
            NodeMutation.RemoveNode(genome);
        }

        if (Random.Shared.NextDouble() < cfg.conn_add_prob)
        {
            ConnectionMutation.AddConnection(genome, cfg);
        }

        if (Random.Shared.NextDouble() < cfg.conn_delete_prob)
        {
            ConnectionMutation.RemoveConnection(genome);
        }

        BiasMutation.Mutate(genome, cfg);
        WeightMutation.Mutate(genome, cfg);
    }
    
    private void PrintStatistics()
    {
        int bestNodes =
            Best().InputNodes.Count +
            Best().HiddenNodes.Count +
            Best().OutputNodes.Count;

        int bestConnections =
            Best().Connections.Count;


        Console.WriteLine(
            $"Generation: {Generation}");

        Console.WriteLine(
            $"Best fitness: {BestFitness():F4}");

        Console.WriteLine(
            $"Average fitness: {AverageFitness():F4}");

        Console.WriteLine(
            $"Population: {_individuals.Count}");

        Console.WriteLine(
            $"Best nodes: {bestNodes}");

        Console.WriteLine(
            $"Best connections: {bestConnections}");

        Console.WriteLine(
            $"Elapsed: {_timer.Elapsed}");

        Console.WriteLine(
            "----------------------------");
    }
}