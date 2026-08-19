using DOTNEAT.Config;
using Xunit;

namespace DOTNEAT.Tests;

public class ConfigTest
{
    [Fact]
    public void Load_InvalidJson_ShouldThrow()
    {
      Assert.ThrowsAny<Exception>(() =>
        NeatConfigLoader.Load("invalid"));
    }
}