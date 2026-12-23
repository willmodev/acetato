using Acetato.Infrastructure.Links;
using FluentAssertions;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace Acetato.Infrastructure.Tests;

/// <summary>Abrir páginas web (HU-40): solo direcciones https. No abre ningún navegador.</summary>
public sealed class ShellWebLinkLauncherTests
{
    [Theory]
    [InlineData("http://account.microsoft.com/services")]
    [InlineData("file:///C:/Windows/System32/cmd.exe")]
    public void Refuses_addresses_that_are_not_https(string address)
    {
        var launcher = new ShellWebLinkLauncher(NullLogger<ShellWebLinkLauncher>.Instance);

        var open = () => launcher.Open(new Uri(address));

        open.Should().Throw<ArgumentException>();
    }
}
