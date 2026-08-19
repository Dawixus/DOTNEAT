# 1. Introduction

**DOTNEAT** is a C# library implementing the **NeuroEvolution of Augmenting Topologies (NEAT)** algorithm. Its purpose is to enable the automatic design and optimization of artificial neural networks through evolutionary computation. Unlike traditional neural network training methods, which optimize only connection weights while keeping the network topology fixed, the NEAT algorithm evolves both the connection weights and the network structure simultaneously.

# 2. Project Architecture

## 2.1 DOTNEAT.Config

The `DOTNEAT.Config` module is responsible for loading and managing the configuration of the NEAT algorithm. Configuration parameters are stored in an external JSON file and are deserialized into strongly typed configuration classes. During the loading process, runtime delegates, such as activation functions and random distribution generators, are resolved using reflection. This approach allows users to modify the behavior of the algorithm without recompiling the application.

The module contains the following main components:

* `NeatConfig` – root configuration class.
* `NeatConfigLoader` – loads the configuration file and initializes runtime delegates.
* Configuration classes describing genome, reproduction, species, and stagnation parameters.

## 2.2 DOTNEAT.Network

The `DOTNEAT.Network` module defines the representation of genomes and executable neural networks. It contains the implementation of neuron types, connection genes, genome creation, and feed-forward network evaluation.

The main classes include:

* `Genome` – represents a neural network genotype
* `InputNode`, `HiddenNode`, and `OutputNode` – represent different neuron types deriving from class Node.
* `Connection` – represents weighted connections between neurons.
* `GenomeFactory` – creates the initial population of genomes according to the configuration.
* `NeuralNetwork` – evaluates a genome as a feed-forward neural network.

## 2.3 DOTNEAT.Evolution

The `DOTNEAT.Evolution` module implements the evolutionary process. It manages the population, evaluates fitness values, selects parents, performs crossover, applies mutations, and generates new populations.

The module consists of:

* `Population` – controls the complete evolutionary cycle.
* `Crossover` – creates offspring by combining two parent genomes.
* Mutation operators:

  * `BiasMutation`
  * `WeightMutation`
  * `ConnectionMutation`
  * `NodeMutation`

## 2.4 DOTNEAT.Core

The `DOTNEAT.Core` module provides shared utilities used throughout the library. These components are independent of the evolutionary algorithm itself and support common functionality.

Examples include:

* activation functions,
* random distribution generators,
* innovation number generator,
* reflection-based runtime resolver.

## 2.5 DOTNEAT.Demo

The `DOTNEAT.Demo` project demonstrates the practical usage of the library. It loads the configuration, creates a population, executes the evolutionary process, and evaluates the resulting neural network on a sample problem. The project serves both as an example application and as a reference for integrating the library into other software.

## 2.6 DOTNEAT.Tests

The `DOTNEAT.Tests` project contains unit tests verifying the correctness of the implemented functionality. The tests cover configuration loading, genome creation, mutation operators, crossover, population management, and utility classes. Automated testing helps ensure the correctness and stability of the implementation during future development.

## 2.7 DOTNEAT.IO

The `DOTNEAT.IO` module is responsible for importing and exporting data used by the library. Its primary purpose is to persist evolved genomes and restore them for later use without repeating the evolutionary process.

The module provides functionality for:

* exporting genomes to JSON format,
* importing previously saved genomes,
* serializing and deserializing network structures.


# 3 Configuration

The behavior of the DOTNEAT library is controlled through an external JSON configuration file. Configuration parameters are separated from the implementation logic, allowing users to modify the evolutionary process without changing the source code.

The configuration is loaded by the `NeatConfigLoader` class. The loader uses the `System.Text.Json` serializer to convert the JSON file into a strongly typed `NeatConfig` object. After deserialization, runtime delegates required by the evolutionary algorithm are initialized, including activation functions and random initialization methods.

The configuration consists of three main sections:

* `NEAT`
* `DefaultGenome`
* `DefaultReproduction`

## 3.1 NEAT Configuration

The `NEAT` section defines the global parameters of the evolutionary process.

| Parameter                | Description                                                                                                                  |
| ------------------------ | ---------------------------------------------------------------------------------------------------------------------------- |
| `fitness_threshold`      | Defines the fitness value required for successful termination of the evolution process.                                      |
| `pop_size`               | Defines the number of genomes contained in the population.                                                                   |
| `no_fitness_termination` | Determines whether evolution should ignore the fitness threshold and continue until the maximum generation limit is reached. |

Example:

```json
"NEAT": {
    "fitness_threshold": 100,
    "pop_size": 150,
    "no_fitness_termination": false
}
```

## 3.2 DefaultGenome Configuration

The `DefaultGenome` section defines parameters related to genome creation and mutation.

It contains information about:

* neural network topology,
* activation functions,
* node initialization,
* connection initialization,
* mutation probabilities.

### Network Structure

The following parameters define the initial topology:

| Parameter            | Description                                              |
| -------------------- | -------------------------------------------------------- |
| `num_inputs`         | Number of input neurons.                                 |
| `num_hidden`         | Number of hidden neurons created initially.              |
| `num_outputs`        | Number of output neurons.                                |
| `feed_forward`       | Enables feed-forward connection restrictions.            |
| `initial_connection` | Defines the initial connection strategy between neurons. |

Example:

```json
"num_inputs": 2,
"num_hidden": 0,
"num_outputs": 2,
"initial_connection": "full"
```

### Activation Function

The activation function is selected by name:

```json
"activation_default": "Sigmoid"
```

During configuration loading, the name is resolved into a runtime delegate:

```csharp
Func<double, double> Activation
```

This allows neurons to execute the selected activation function without requiring direct references in the configuration.

### Bias Initialization and Mutation

Bias parameters control initialization and mutation of neuron biases.

| Parameter           | Description                                          |
| ------------------- | ---------------------------------------------------- |
| `bias_init_type`    | Type of random distribution used for initialization. |
| `bias_init_mean`    | Mean value of the initial distribution.              |
| `bias_init_stdev`   | Standard deviation of the initial distribution.      |
| `bias_mutate_rate`  | Probability of changing an existing bias.            |
| `bias_replace_rate` | Probability of completely replacing the bias.        |
| `bias_mutate_power` | Strength of bias modification.                       |
| `bias_min_value`    | Minimum allowed bias value.                          |
| `bias_max_value`    | Maximum allowed bias value.                          |

### Connection Weight Initialization and Mutation

Connection weights use similar parameters:

| Parameter             | Description                                                 |
| --------------------- | ----------------------------------------------------------- |
| `weight_init_type`    | Type of random distribution used for weight initialization. |
| `weight_init_mean`    | Mean value of initial weights.                              |
| `weight_init_stdev`   | Standard deviation of initial weights.                      |
| `weight_mutate_rate`  | Probability of modifying a weight.                          |
| `weight_replace_rate` | Probability of replacing a weight completely.               |
| `weight_mutate_power` | Mutation strength.                                          |
| `weight_min_value`    | Minimum allowed weight value.                               |
| `weight_max_value`    | Maximum allowed weight value.                               |

### Structural Mutations

The topology of the neural network can evolve through node and connection mutations.

| Parameter          | Description                                      |
| ------------------ | ------------------------------------------------ |
| `node_add_prob`    | Probability of adding a new hidden node.         |
| `node_delete_prob` | Probability of removing a hidden node.           |
| `conn_add_prob`    | Probability of adding a new connection.          |
| `conn_delete_prob` | Probability of disabling an existing connection. |

## 3.3 DefaultReproduction Configuration

The `DefaultReproduction` section controls the creation of new generations.

Currently it contains the elitism parameter:

| Parameter | Description                                                       |
| --------- | ----------------------------------------------------------------- |
| `elitism` | Number of best genomes copied unchanged into the next generation. |

Example:

```json
"DefaultReproduction": {
    "elitism": 2
}
```

## 3.4 Runtime Initialization

Some configuration values cannot be stored directly in JSON, such as delegates representing executable functions. These values are initialized after loading.

The following runtime objects are created:

```csharp
Func<double, double> Activation

Func<double, double, double> BiasInitializer

Func<double, double, double> WeightInitializer
```

The initialization process allows the JSON configuration to remain simple while keeping the implementation flexible and extensible.

## 3.5 Configuration Usage

A configuration is loaded using:

```csharp
NeatConfig config = NeatConfigLoader.Load("config.json");
```

After loading, the configuration object is passed to the evolutionary components:

```csharp
Population population = new Population(config);
```

The population then uses the provided parameters for genome creation, mutation, and reproduction.

# 5 Neural Network

The `DOTNEAT.Network` module provides the implementation of executable neural networks created from evolved genomes. In the NEAT algorithm, the genome represents the genetic description of a neural network, while the `NeuralNetwork` class provides the functionality required to execute the network and calculate outputs for given inputs.

The network uses a feed-forward architecture, where information flows from input neurons through hidden neurons to output neurons. The topology of the network is not fixed and can change during evolution through structural mutations.

## 5.1 Genome Representation

The neural network structure is stored inside the `Genome` class. A genome contains three groups of nodes and a collection of connections:

* input nodes,
* hidden nodes,
* output nodes,
* connection genes.

Each connection gene defines a directed connection between two neurons and contains:

* source node,
* target node,
* connection weight,
* enabled state,
* innovation number.

The innovation number is used during crossover to identify equivalent connection genes between parent genomes.

The genome itself does not perform calculations. It only stores the genetic information required to construct an executable neural network.

## 5.2 Node Types

The implementation contains three different neuron types.

### Input Node

`InputNode` represents the input layer of the neural network. Input neurons do not modify their values using an activation function. Their purpose is only to store external input values that are propagated through the network.

Example:

```csharp
input.Value = externalInput;
```

Input nodes always belong to layer `0`.

### Hidden Node

`HiddenNode` represents intermediate processing neurons. Hidden neurons calculate their output by applying an activation function to the accumulated input value and bias.

The calculation is:

[
output = f(value + bias)
]

where:

* `f` is the selected activation function,
* `value` is the weighted sum of incoming connections,
* `bias` is the neuron bias.

Hidden nodes can be added or removed during evolution, allowing the topology of the network to grow or simplify.

### Output Node

`OutputNode` represents the final layer of the neural network. Output neurons work similarly to hidden neurons by applying an activation function to the calculated input value.

The values produced by output neurons represent the final result of the neural network evaluation.

## 5.3 GenomeFactory

The `GenomeFactory` class is responsible for creating initial genomes according to the loaded configuration.

During creation, the factory performs the following operations:

1. Creates input neurons.
2. Creates hidden neurons if configured.
3. Creates output neurons.
4. Creates initial connection genes.

The initial topology depends on the `initial_connection` parameter.

For example, when using:

```json
"initial_connection": "full"
```

all neurons in one layer are connected to all neurons in the following layer.

If no hidden layer exists, input neurons are connected directly to output neurons.

## 5.4 Neural Network Execution

The `NeuralNetwork` class converts a genome into an executable feed-forward network.

The main execution method is:

```csharp
double[] Activate(double[] inputs)
```

The activation process consists of several steps:

1. Input values are assigned to input neurons.
2. Hidden neurons are evaluated according to their layer order.
3. Output neurons are evaluated.
4. Output values are returned.

For every neuron, the weighted sum of incoming connections is calculated:

[
sum = bias + \sum(input \times weight)
]

The resulting value is then passed through the neuron's activation function.

## 5.5 Activation Functions

Activation functions define the behavior of individual neurons. They introduce non-linearity into the neural network, allowing it to approximate complex functions.

The selected activation function is loaded from the configuration file and resolved during configuration initialization.

Examples of possible activation functions include:

* Sigmoid,
* Tanh,
* ReLU,
* Linear.

Because activation functions are stored as delegates, additional functions can be added without modifying the neural network implementation.

## 5.6 Feed-Forward Processing

The current implementation supports feed-forward networks. Connections are restricted so that information flows only from lower layers to higher layers.

This restriction prevents cyclic dependencies and allows deterministic evaluation of the network.

The processing order is:

```
Input Layer
     |
     v
Hidden Layer
     |
     v
Output Layer
```

The feed-forward approach provides a simple and efficient execution model while remaining compatible with NEAT topology evolution.

## 5.7 Network Evolution

Unlike traditional neural networks, the structure of a DOTNEAT network is not manually defined. During evolution, mutations can:

* add new connections,
* remove connections,
* insert hidden neurons,
* remove hidden neurons.

This allows the algorithm to discover suitable network architectures automatically based on the provided fitness function.

# 6 Evolution Process

The `DOTNEAT.Evolution` module implements the evolutionary process responsible for improving neural network genomes over multiple generations. The evolution follows the main principles of the NEAT algorithm: population evaluation, selection, reproduction, crossover, and mutation.

Each generation represents one complete cycle where genomes are evaluated according to their performance, new offspring are created, and the population is replaced by the next generation.

## 6.1 Population Management

The `Population` class is the main controller of the evolutionary process.

A population contains a collection of genomes together with their evaluated fitness values:

```csharp
List<(Genome Genome, double Fitness)>
```

Fitness is intentionally stored outside the genome because it is not a property of the neural network structure. The same genome can be evaluated using different tasks or environments, producing different fitness values.

The population is responsible for:

* creating the initial population,
* evaluating genomes,
* selecting parents,
* generating offspring,
* applying mutations,
* tracking generations.

## 6.2 Initial Population Creation

When a new population is created, the `GenomeFactory` generates the initial genomes according to the configuration.

The number of created genomes is defined by:

```json
"pop_size": 150
```

Each genome starts with the same basic topology defined in the configuration, but connection weights and biases are initialized randomly.

This creates genetic diversity before the first generation begins.

## 6.3 Fitness Evaluation

Fitness evaluation measures how well a genome solves the target problem.

The population accepts a user-defined fitness function:

```csharp
Func<Genome, double> fitness
```

The function creates a neural network from the genome, evaluates its behavior, and returns a numerical score.

Example:

```csharp
double fitness = EvaluateNetwork(genome);
```

The implementation supports parallel fitness evaluation using `Parallel.For`, allowing multiple genomes to be evaluated simultaneously.

This is useful because fitness calculation is usually the most computationally expensive part of evolution.

## 6.4 Selection

After evaluation, genomes are sorted according to their fitness values.

The best-performing genomes have a higher probability of being selected as parents.

The current implementation uses tournament selection.

During tournament selection:

1. Several random genomes are chosen.
2. Their fitness values are compared.
3. The genome with the highest fitness is selected.

Tournament selection maintains genetic diversity while still favoring better solutions.

## 6.5 Elitism

Elitism preserves the best genomes from the current generation.

The number of preserved genomes is controlled by:

```json
"elitism": 2
```

Elite genomes are copied directly into the next generation without crossover or mutation.

This prevents losing already discovered solutions due to random genetic changes.

## 6.6 Crossover

The `Crossover` class combines two parent genomes to create a new child genome.

The fitter parent is considered the primary parent.

During crossover:

* matching connection genes are randomly inherited,
* disabled genes have a chance to remain disabled,
* genes existing only in the fitter parent are preserved.

Innovation numbers are used to identify equivalent genes between parents.

The crossover process allows useful structures discovered by different genomes to be combined.

## 6.7 Mutation

After crossover, offspring genomes are modified using mutation operators.

The implementation contains four mutation categories:

### Weight Mutation

Changes connection weights to explore different numerical behaviors.

Possible operations:

* replace the weight completely,
* slightly modify the existing value.

### Bias Mutation

Modifies neuron biases.

Possible operations:

* replace the bias,
* apply a small random adjustment.

### Connection Mutation

Changes network topology by:

* adding new connections,
* disabling existing connections.

### Node Mutation

Changes network complexity by:

* inserting new hidden neurons,
* removing hidden neurons.

When adding a node, an existing connection is split:

```
Before:

A --------> B


After:

A ----> New Node ----> B
```

The original connection is disabled and replaced by two new connections.

## 6.8 Generation Cycle

The complete evolutionary cycle is executed as follows:

1. Evaluate all genomes.
2. Display population statistics.
3. Check termination conditions.
4. Sort genomes by fitness.
5. Preserve elite genomes.
6. Select parents.
7. Create offspring using crossover.
8. Mutate offspring.
9. Replace the old population.
10. Increase generation counter.

The process repeats until either:

* the fitness threshold is reached,
* the maximum generation limit is reached.

## 6.9 Progress Monitoring

During execution, the population reports real-time information through the console.

Displayed statistics include:

* current generation number,
* best fitness value,
* average population fitness.

Example output:

```
Generation 25 | Best: 97.5421 | Average: 65.2314
```

This provides immediate feedback about the progress and convergence of the evolutionary process.

## 6.10 Parallel Evolution Support

Fitness evaluation can be executed in parallel because genomes are independent during evaluation.

The current implementation uses:

```csharp
Parallel.For(...)
```

# 7 Mutation System

The `DOTNEAT.Evolution.Mutations` module implements genetic mutations that modify genomes during the evolutionary process. Mutations introduce new genetic variations and allow the population to explore different neural network structures and behaviors.

In NEAT, mutations are not limited to changing numerical parameters. The algorithm can also modify the topology of the neural network by adding or removing neurons and connections.

Mutation operations are applied after crossover when creating a new generation.

## 7.1 Mutation Overview

The mutation process is controlled by parameters stored in the `DefaultGenome` configuration section.

The main mutation categories are:

* weight mutation,
* bias mutation,
* connection mutation,
* node mutation.

Each mutation type has its own probability that determines how frequently it occurs.

Example:

```json
{
    "node_add_prob": 0.02,
    "conn_add_prob": 0.5,
    "weight_mutate_rate": 0.8
}
```

## 7.2 Weight Mutation

The `WeightMutation` class modifies connection weights.

Weights determine the influence of one neuron on another. Changing weights allows existing network structures to adapt their behavior.

For every connection, the mutation process checks:

```csharp
Random.Shared.NextDouble() < weight_mutate_rate
```

If mutation occurs, one of two operations is performed.

### Weight Replacement

The existing weight is completely replaced with a new randomly generated value.

```csharp
connection.Weight =
    config.WeightInitializer(...);
```

This creates a larger genetic change.

### Weight Modification

The current weight is slightly adjusted using a random value.

Mathematically:

[
weight = weight + mutation
]

This allows gradual optimization of network parameters.

After mutation, weights are limited to the configured range:

[
weight_{min} \leq weight \leq weight_{max}
]

## 7.3 Bias Mutation

The `BiasMutation` class modifies biases of hidden and output neurons.

Bias values influence neuron activation and allow neurons to shift their activation threshold.

The mutation process works similarly to weight mutation.

Possible operations:

### Bias Replacement

The bias is replaced with a newly generated random value.

### Bias Modification

A small random value is added to the current bias:

[
bias = bias + mutation
]

The final value is clamped to the allowed range.

Input neurons are excluded because they only represent external input values and do not perform computation.

## 7.4 Connection Mutation

The `ConnectionMutation` class changes the structure of the neural network by adding or disabling connections.

### Adding Connections

A new connection is created between two randomly selected neurons.

Before adding a connection, the algorithm checks:

* source and target are different neurons,
* feed-forward restrictions are respected,
* the connection does not already exist.

A new connection receives:

* a new innovation number,
* a randomly initialized weight,
* the default enabled state.

Example:

```
Neuron A -----> Neuron B
```

becomes:

```
Neuron A -----> Neuron B
       new connection
```

### Removing Connections

Connections are not physically deleted immediately. Instead, they are disabled:

```csharp
connection.Enabled = false;
```

This preserves historical information required by the NEAT crossover algorithm.

## 7.5 Node Mutation

The `NodeMutation` class modifies the topology of the network by adding or removing hidden neurons.

## Adding a Node

When a node is added, an existing enabled connection is selected and split.

Original connection:

```
Input ----------------> Output
```

After mutation:

```
Input ----> Hidden Node ----> Output
```

The original connection is disabled.

Two new connections are created:

1. Source node to the new hidden node.
2. New hidden node to the original target node.

The first connection receives weight:

[
weight = 1.0
]

The second connection inherits the original connection weight.

This allows the new topology to initially behave similarly to the previous network.

## Removing a Node

A randomly selected hidden neuron is removed.

The process:

1. Remove all connections connected to the neuron.
2. Remove the neuron from the genome.

Input and output neurons cannot be removed.

## 7.6 Innovation Numbers

Every new structural mutation receives a unique innovation number.

Innovation numbers are generated by:

```csharp
InnovationGenerator.Instance.Next()
```

They are used during crossover to determine whether two genes represent the same historical mutation.

This allows NEAT to correctly align genes between parent genomes.

## 7.7 Mutation Sequence

During reproduction, mutations are applied in the following order:

1. Add hidden node.
2. Remove hidden node.
3. Add connection.
4. Remove connection.
5. Mutate neuron biases.
6. Mutate connection weights.

The order ensures that both structural and numerical changes can occur in every generation.

## 7.8 Purpose of Mutation

The mutation system provides exploration capabilities for evolution.

Small mutations improve existing solutions, while structural mutations allow the algorithm to discover completely new neural architectures.

Together with selection and crossover, mutation enables the population to gradually evolve increasingly effective neural networks.

# 8 Crossover and Genetic Recombination

The `DOTNEAT.Evolution.Crossover` module implements the genetic recombination process used to create new offspring from existing genomes.

Crossover combines the genetic information of two parent genomes and creates a new child genome. This allows useful structures discovered by different individuals to be merged into a single neural network.

The implementation follows the main principles of the NEAT algorithm, where connection genes are aligned using innovation numbers.

## 8.1 Crossover Purpose

During evolution, different genomes may discover different useful network structures.

For example:

* one genome may have optimized connection weights,
* another genome may have developed additional hidden neurons.

Crossover allows these improvements to be combined.

The general process is:

1. Select two parent genomes.
2. Compare their connection genes.
3. Select inherited genes.
4. Create a new child genome.

The fitter parent is always considered the primary parent.

## 8.2 Parent Selection

The `Population` class selects two parents using tournament selection.

Before crossover, the parents are compared:

```csharp
if (parent2.Fitness > parent1.Fitness)
{
    swap(parent1, parent2);
}
```

The fitter genome becomes the first parent.

This guarantees that important genetic information from the better solution is preserved.

## 8.3 Gene Alignment

Connection genes are stored using innovation numbers.

Example:

Parent 1:

```
Innovation | Connection
-----------------------
1          | A -> B
2          | B -> C
5          | C -> D
```

Parent 2:

```
Innovation | Connection
-----------------------
1          | A -> B
3          | A -> C
5          | C -> D
```

The crossover algorithm compares genes with the same innovation number.

Genes are classified as:

* matching genes,
* disjoint genes,
* excess genes.

## 8.4 Matching Genes

Matching genes exist in both parent genomes with the same innovation number.

Example:

```
Parent 1:
Innovation 10

Parent 2:
Innovation 10
```

The child randomly inherits one of the two versions.

The inherited properties include:

* source neuron,
* target neuron,
* weight,
* enabled state.

This allows useful variations from both parents to survive.

## 8.5 Disabled Genes

If a matching gene is disabled in at least one parent, the child has a probability of inheriting the disabled state.

Implementation:

```csharp
if (!gene1.Enabled || !gene2.Enabled)
{
    gene.Enabled = Random.Shared.NextDouble() >= 0.75;
}
```

This prevents removed connections from immediately returning while still allowing genetic recovery.

## 8.6 Disjoint and Excess Genes

Genes that exist only in one parent are classified as either disjoint or excess genes.

Because the first parent is the fitter parent, unique genes from the first parent are always inherited.

Example:

Parent 1:

```
1
2
3
4
```

Parent 2:

```
1
2
```

Genes:

```
3,4 -> inherited from fitter parent
```

This preserves evolutionary improvements discovered by successful individuals.

## 8.7 Child Genome Creation

The child genome is initially empty.

During crossover:

1. A connection gene is selected.
2. Required nodes are copied into the child.
3. The connection is added.

Only nodes required by inherited connections are added.

This avoids unnecessary unused neurons.

## 8.8 Node Cloning

Nodes are copied instead of sharing references with parent genomes.

The cloning process creates independent objects containing:

* node ID,
* layer,
* bias,
* activation function,
* current value.

This prevents modifications of offspring genomes from affecting parent genomes.

## 8.9 Connection Cloning

Connections are also copied into new objects.

Copied properties:

* source node,
* target node,
* weight,
* enabled state,
* innovation number.

The innovation number remains unchanged because it represents the historical origin of the connection.

## 8.10 Result of Crossover

The output of crossover is a new genome containing a combination of genetic information from both parents.

The resulting child:

* keeps useful structures,
* introduces genetic diversity,
* can be further modified by mutation.

# 9 Persistence and Data Storage

The `DOTNEAT` application uses JSON-based persistence for storing algorithm configuration and exported evolutionary results.

Persistence allows experiments to be repeated with the same parameters and makes it possible to save successful neural network structures for later use.

The persistence system is divided into two main areas:

* configuration loading,
* genome and result exporting.

---

## 9.1 Configuration Storage

The NEAT algorithm parameters are stored in a JSON configuration file.

The default configuration file is:

```
config.json
```

The configuration contains all parameters required to initialize the evolutionary process.

Stored information includes:

* population size,
* fitness threshold,
* mutation probabilities,
* network topology parameters,
* initialization parameters,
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

The file is loaded using the `NeatConfigLoader` class.

---

## 9.2 Configuration Loading Process

The loading process consists of several steps:

1. Read JSON file from disk.
2. Deserialize JSON data into C# configuration objects.
3. Initialize runtime objects.
4. Return a ready-to-use configuration instance.

The loader uses:

```csharp
JsonSerializer.Deserialize<T>()
```

to convert JSON data into strongly typed C# classes.

---

## 9.3 Runtime Initialization

Some configuration values cannot be directly stored in JSON.

Examples:

* activation functions,
* random initialization functions.

These values are stored as string names:

```json
"activation_default": "Sigmoid"
```

After loading, the `NeatConfigLoader` resolves these names into executable delegates.

Example:

```csharp
genome.Activation =
    ReflectionResolver.Resolve<Func<double,double>>(...)
```

This allows the configuration file to remain simple while still supporting dynamic behavior.

---

## 9.4 Genome Export

After evolution finishes, the best discovered genome can be exported.

The exported genome contains:

* node information,
* connection information,
* topology structure,
* weights,
* biases,
* enabled states,
* innovation numbers.

Example exported structure:

```json
{
    "nodes": [],
    "connections": []
}
```

This allows the evolved neural network to be reused without running evolution again.

---

## 9.5 Result Persistence

The application can store final experiment results including:

* best genome,
* achieved fitness,
* generation number,
* network structure.

A saved result represents a complete evolutionary outcome.

This makes it possible to:

* compare experiments,
* reproduce results,
* load previously trained networks.
