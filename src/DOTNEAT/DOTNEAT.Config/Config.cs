using System;

namespace DOTNEAT.Config;

public class NeatConfig
{
    public NEAT NEAT { get; init; }
    public DefaultGenome DefaultGenome { get; init; }
    public DefaultReproduction DefaultReproduction { get; init; }
}

public class NEAT
{
    public int fitness_threshold { get; set; }
    public int pop_size { get; set; } 
    public bool no_fitness_termination { get; set; }
}

public class DefaultGenome
{
    public string activation_default { get; set; }
    public string bias_init_type { get; set; }
    public string weight_init_type { get; set; }

    public Func<double, double> Activation { get; set; }
    public Func<double, double, double> BiasInitializer { get; set; }
    public Func<double, double, double> WeightInitializer { get; set; }
    
    public double activation_mutate_rate { get; set; }
    public double bias_init_mean { get; set; }
    public double bias_init_stdev { get; set; }
    public double bias_max_value { get; set; }
    public double bias_min_value { get; set; }
    public double bias_mutate_power { get; set; }
    public double bias_mutate_rate { get; set; }
    public double bias_replace_rate { get; set; }

    public double conn_add_prob { get; set; }
    public double conn_delete_prob { get; set; }

    public bool enabled_default { get; set; }
    public double enabled_mutate_rate { get; set; }

    public bool feed_forward { get; set; }
    public string initial_connection { get; set; }

    public double node_add_prob { get; set; }
    public double node_delete_prob { get; set; }

    public int num_hidden { get; set; }
    public int num_inputs { get; set; }
    public int num_outputs { get; set; }

    public double weight_init_mean { get; set; }
    public double weight_init_stdev { get; set; }
    public double weight_max_value { get; set; }
    public double weight_min_value { get; set; }
    public double weight_mutate_power { get; set; }
    public double weight_mutate_rate { get; set; }
    public double weight_replace_rate { get; set; }
}

public class DefaultReproduction
{
    public int elitism { get; set; }
}