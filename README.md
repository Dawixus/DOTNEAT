# 1 Introduction

DOTNEAT is a software framework for evolving artificial neural networks using the NEAT (NeuroEvolution of Augmenting Topologies) algorithm.

The application automatically searches for suitable neural network structures and parameters through an evolutionary process. Instead of manually designing the architecture of a neural network, users define the problem objective and allow the algorithm to discover an appropriate solution.

DOTNEAT provides functionality for:

* creating populations of neural networks,
* evolving networks through selection, crossover, and mutation,
* evaluating networks using custom fitness functions,
* monitoring evolutionary progress,
* storing evolved network structures,
* loading previously generated results.

The main goal of the application is to simplify experimentation with neuroevolution by providing a configurable and modular implementation of the NEAT algorithm.

# 2 System Requirements

Before running DOTNEAT, the system must meet several requirements to ensure correct execution of the application.

## 2.1 Software Requirements

DOTNEAT requires the following software:

* **.NET 10 SDK or later**
* Operating system supporting .NET applications:

  * Windows
  * Linux
  * macOS

The .NET SDK is required to compile and run the application.

The application does not require any external database or additional runtime services.

---

## 2.2 Input Requirements

DOTNEAT requires a valid configuration file containing evolutionary parameters.

The configuration defines:

* population size,
* network topology,
* mutation probabilities,
* initialization parameters,
* reproduction settings,
* termination conditions.

The configuration file must be provided in JSON format.

Example:

```json
{
  "NEAT": {
    "pop_size": 150,
    "fitness_threshold": 100
  }
}
```

- Alternatively, the configuration can be created and modified directly in C# by instantiating and configuring the corresponding classes (`NeatConfig`, `DefaultGenome`, and `DefaultReproduction`) without using a JSON file.
---

# 3 Installation and Setup

DOTNEAT requires the **.NET 10 SDK** or newer.

After downloading the project, build it using:

```bash
dotnet build
```

The application can be started with:

```bash
dotnet run
```

Before running the application, a valid `config.json` file must be provided.

The project consists of several main modules:

* **Config** – configuration loading and settings
* **IO** - Genome JSON serialization
* **Evolution** – NEAT evolution process
* **Network** – neural network execution
* **Core** – shared utilities
* **Tests** – automated tests

---

# 4 Configuration File

DOTNEAT uses a JSON configuration file to define the behavior of the evolutionary algorithm.

The configuration contains:

* population size,
* fitness threshold,
* network topology,
* mutation probabilities,
* reproduction settings.

Example:

```json
{
  "NEAT": {
    "pop_size": 150,
    "fitness_threshold": 100
  }
}
```

Important parameters:

| Parameter           | Description                        |
| ------------------- | ---------------------------------- |
| `pop_size`          | Number of genomes in population    |
| `fitness_threshold` | Target fitness value               |
| `num_inputs`        | Number of input neurons            |
| `num_outputs`       | Number of output neurons           |
| `node_add_prob`     | Probability of adding a neuron     |
| `conn_add_prob`     | Probability of adding a connection |

The configuration allows changing experiments without modifying source code.

---

# 5 Running Evolution

DOTNEAT evolution is started programmatically by creating a configuration,
initializing a population, providing a fitness function, and running the
evolution process.

The basic workflow consists of:

1. Loading or creating a `NeatConfig` configuration or creating and setting NEAT config object.
2. Creating a `Population` instance.
3. Defining a custom fitness function.
4. Running the evolution for a specified number of generations.
5. Exporting or using the best evolved genome.

Example:

```csharp
var config = NeatConfigLoader.Load("config.json");

Population population = new(config);

Genome best = population.Run(Fitness, 500);

Console.WriteLine($"Best fitness: {population.BestFitness()}");

GenomeSerializer.Save(
    best,
    population.BestFitness(),
    "best_genome.json");
```

Example fitness function:

```csharp
private static double Fitness(Genome genome)
{
NeuralNetwork network = new(genome);

    return Evaluate(network);
}
```
During evolution, DOTNEAT repeatedly creates new generations by applying:

fitness evaluation,
selection of better genomes,
crossover,
mutation.

The evolution process stops when:

the configured fitness threshold is reached,
or the maximum number of generations is exceeded.

The returned Genome represents the best solution discovered during evolution
and can be serialized or directly converted into a neural network.

# 6 Monitoring Evolution Progress

During evolution, DOTNEAT provides information about the current state of the algorithm.

The monitored values include:

* **Generation number** – current evolutionary iteration.
* **Best fitness** – highest fitness achieved by any genome.
* **Average fitness** – average performance of the whole population.

These values help determine whether the population is improving over time.

Example output:

```
Generation: 25
Best fitness: 98.54
Average fitness: 72.31
```

A continuously increasing fitness value indicates successful evolution.

---

# 7 Fitness Function Definition

The fitness function defines how well a neural network solves a given task.

Each genome is converted into a neural network and evaluated. The returned value represents the quality of the solution.

Higher fitness values mean better solutions.

Example:

```csharp
double Fitness(Genome genome)
{
    NeuralNetwork network = new(genome);

    return Evaluate(network);
}
```

The fitness function is problem-specific and must be created by the user.

Examples of possible tasks:

* classification,
* optimization,
* game behavior,
* control systems.

---

# 8 Exporting and Loading Results

After evolution finishes, the best genome can be saved for later use.

The exported data contains:

* neurons,
* connections,
* weights,
* biases,
* innovation numbers,
* network structure.

Saved genomes can be loaded again without running evolution from the beginning.
---


