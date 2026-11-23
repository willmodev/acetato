using Acetato.Application.Startup;
using FluentAssertions;
using Xunit;

namespace Acetato.Application.Tests;

/// <summary>Cómo se abrió Acetato (HU-37): a mano o escondido al iniciar Windows.</summary>
public sealed class LaunchArgumentsTests
{
    [Fact]
    public void Without_arguments_opens_normally()
    {
        LaunchArguments.Parse([]).Should().Be(LaunchMode.Normal);
    }

    [Fact]
    public void Null_arguments_open_normally()
    {
        LaunchArguments.Parse(null).Should().Be(LaunchMode.Normal);
    }

    [Theory]
    [InlineData("--background")]
    [InlineData("--BACKGROUND")]
    [InlineData(" --background ")]
    public void Background_argument_opens_hidden(string argument)
    {
        LaunchArguments.Parse([argument]).Should().Be(LaunchMode.Background);
    }

    [Fact]
    public void Finds_the_background_argument_among_others()
    {
        LaunchArguments.Parse(["--otro", "--background"]).Should().Be(LaunchMode.Background);
    }

    [Theory]
    [InlineData("background")]
    [InlineData("--background-no")]
    [InlineData("-b")]
    public void Other_arguments_open_normally(string argument)
    {
        LaunchArguments.Parse([argument]).Should().Be(LaunchMode.Normal);
    }
}
