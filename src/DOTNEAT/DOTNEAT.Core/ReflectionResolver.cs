namespace DOTNEAT.Core;

using System.Reflection;

/// <summary>
/// This resolver allows methods to be selected by name from configuration
/// files and converted into strongly typed delegates.
/// </summary>
public static class ReflectionResolver
{
    /// <typeparam name="TDelegate">
    /// Delegate type expected from the resolved method.
    /// </typeparam>
    ///
    /// <param name="type">
    /// Type containing the static method.
    /// </param>
    ///
    /// <param name="methodName">
    /// Name of the method to resolve.
    /// </param>
    ///
    /// <returns>
    /// Delegate pointing to the resolved method.
    /// </returns>
    ///
    /// <exception cref="InvalidOperationException">
    /// Thrown when the method does not exist or cannot be converted
    /// to the requested delegate type.
    /// </exception>
    public static TDelegate Resolve<TDelegate>(Type type, string methodName) where TDelegate : Delegate
    {
        MethodInfo? method = type.GetMethod(methodName, BindingFlags.Public | BindingFlags.Static);
        
        if (method == null)
        {
            throw new InvalidOperationException($"Method '{methodName}' was not found in '{type.Name}'.");
        }
        try
        {
            return (TDelegate)method.CreateDelegate(typeof(TDelegate));
        }
        catch(Exception ex)
        {
            throw new InvalidOperationException($"Method '{methodName}' has incompatible signature.", ex);
        }
    }
}