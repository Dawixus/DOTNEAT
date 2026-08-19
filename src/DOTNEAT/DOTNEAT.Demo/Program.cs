// #define XOR
// #define AND
// #define OR
#define BALANCE

using DOTNEAT.Config;
using DOTNEAT.Evolution;
using DOTNEAT.IO;
using DOTNEAT.Network;

namespace DOTNEAT.Demo;

public static class Program
{
    public static void Main(string[] args)
    {
        var config = NeatConfigLoader.Load("config.json");

        Population population = new(config);

        Genome best = population.Run(Fitness, 200);

        Console.WriteLine();
        Console.WriteLine($"Best fitness: {population.BestFitness()}");

        GenomeSerializer.Save(
            best,
            population.BestFitness(),
            "best_genome.json");

        Console.WriteLine("Genome exported to best_genome.json");
    }


    private static double Fitness(Genome genome)
    {
        NeuralNetwork network = new(genome);

#if BALANCE
        return BalanceFitness(network);
#else
        return ClassificationFitness(network);
#endif
    }


#if BALANCE
    private static double BalanceFitness(NeuralNetwork network)
    {
        double angle = 0.1;
        double velocity = 0;
        double fitness = 0;

        for (int step = 0; step < 500; step++)
        {
            var output = network.Activate(
            [
                angle,
                velocity
            ]);


            double force =
                output[0] > output[1]
                    ? -1
                    : 1;


            // Simple physics simulation
            velocity += force * 0.05;
            angle += velocity * 0.05;


            // Penalty for unstable states
            if (Math.Abs(angle) > 1.0)
            {
                break;
            }


            fitness++;
        }


        return fitness;
    }


#else

    private static double ClassificationFitness(
        NeuralNetwork network)
    {
        double fitness = 0;

        foreach (var sample in Samples)
        {
            var output = network.Activate(sample.Input);

            int prediction =
                output[0] > output[1]
                    ? 0
                    : 1;


            if (prediction == sample.Expected)
            {
                fitness++;
            }
        }

        return fitness;
    }


#if XOR

    private static readonly (double[] Input, int Expected)[] Samples =
    {
        ([0,0],0),
        ([0,1],1),
        ([1,0],1),
        ([1,1],0)
    };


#elif AND

    private static readonly (double[] Input, int Expected)[] Samples =
    {
        ([0,0],0),
        ([0,1],0),
        ([1,0],0),
        ([1,1],1)
    };


#elif OR

    private static readonly (double[] Input, int Expected)[] Samples =
    {
        ([0,0],0),
        ([0,1],1),
        ([1,0],1),
        ([1,1],1)
    };

#endif

#endif
}