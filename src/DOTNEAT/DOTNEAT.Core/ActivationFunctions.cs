namespace DOTNEAT.Core;

public static class ActivationFunctions
{
    /// <summary>
    /// Sigmoid activation function.
    /// Maps input values into the range (0, 1).
    /// </summary>
    public static double Sigmoid(double x)
    {
        return 1.0 / (1.0 + Math.Exp(-x));
    }

    /// <summary>
    /// Hyperbolic tangent (Tanh) activation function.
    /// Maps input values into the range (-1, 1), centered around zero.
    /// </summary>
    public static double Tanh(double x)
    {
        return Math.Tanh(x);
    }

    /// <summary>
    /// Rectified Linear Unit.
    /// Returns the input directly if it is positive; otherwise returns 0.
    /// </summary>
    public static double ReLU(double x)
    {
        return x > 0 ? x : 0;
    }

    /// <summary>
    /// Linear activation function.
    /// Returns the input value unchanged.
    /// </summary>
    public static double Linear(double x)
    {
        return x;
    }
}