using FluentAssertions;
using License.Domain.ValueObjects;

namespace License.Tests.Domain;

public class KeyTests
{
    [Fact]
    public void Create_WithoutParameter_ShouldGenerateKeyWithGuidValue()
    {
        // Act
        var key = Key.Create();

        // Assert
        key.Should().NotBeNull();
        key.Value.Should().NotBeNullOrEmpty();
        key.Value.Should().HaveLength(32); // GUID without dashes (N format)
        key.Value.Should().MatchRegex("^[A-F0-9]{32}$"); // Should be uppercase hexadecimal
    }

    [Fact]
    public void Create_WithStringParameter_ShouldCreateKeyWithSpecifiedValue()
    {
        // Arrange
        var expectedValue = "CUSTOM-KEY-VALUE-123";

        // Act
        var key = Key.Create(expectedValue);

        // Assert
        key.Should().NotBeNull();
        key.Value.Should().Be(expectedValue);
    }

    [Fact]
    public void Create_WithEmptyString_ShouldCreateKeyWithEmptyValue()
    {
        // Arrange
        var emptyValue = string.Empty;

        // Act
        var key = Key.Create(emptyValue);

        // Assert
        key.Should().NotBeNull();
        key.Value.Should().BeEmpty();
    }

    [Fact]
    public void Create_MultipleTimes_ShouldGenerateUniqueValues()
    {
        // Act
        var key1 = Key.Create();
        var key2 = Key.Create();
        var key3 = Key.Create();

        // Assert
        var values = new[] { key1.Value, key2.Value, key3.Value };
        values.Should().OnlyHaveUniqueItems();
    }

    [Fact]
    public void Create_MultipleTimes_ShouldHaveUniqueIds()
    {
        // Act
        var key1 = Key.Create();
        var key2 = Key.Create();
        var key3 = Key.Create();

        // Assert
        key1.Id.Should().NotBe(Guid.Empty);
        key2.Id.Should().NotBe(Guid.Empty);
        key3.Id.Should().NotBe(Guid.Empty);

        var ids = new[] { key1.Id, key2.Id, key3.Id };
        ids.Should().OnlyHaveUniqueItems();
    }

    [Fact]
    public void Create_WithString_ShouldHaveUniqueId()
    {
        // Arrange
        var value = "TEST-KEY";

        // Act
        var key = Key.Create(value);

        // Assert
        key.Id.Should().NotBe(Guid.Empty);
    }

    [Fact]
    public void Create_GeneratedKeys_ValueShouldBeUpperCase()
    {
        // Act
        var key = Key.Create();

        // Assert
        key.Value.Should()
            .Match(
                v => v.All(c => !char.IsLower(c)),
                "the value should not contain any lowercase characters"
            );
    }

    [Theory]
    [InlineData("ABC123DEF456")]
    [InlineData("my-custom-key")]
    [InlineData("LICENSE-KEY-2026")]
    [InlineData("12345")]
    public void Create_WithVariousStrings_ShouldPreserveOriginalValue(string inputValue)
    {
        // Act
        var key = Key.Create(inputValue);

        // Assert
        key.Value.Should().Be(inputValue);
    }

    [Fact]
    public void Keys_WithSameValue_ShouldHaveDifferentIds()
    {
        // Arrange
        var sameValue = "DUPLICATE-KEY";

        // Act
        var key1 = Key.Create(sameValue);
        var key2 = Key.Create(sameValue);

        // Assert
        key1.Value.Should().Be(key2.Value);
        key1.Id.Should().NotBe(key2.Id);
    }

    [Fact]
    public void Create_GeneratedKey_ShouldNotContainDashes()
    {
        // Act
        var key = Key.Create();

        // Assert
        key.Value.Should().NotContain("-");
    }

    [Fact]
    public void Create_GeneratedKey_ShouldContainOnlyHexCharacters()
    {
        // Act
        var key = Key.Create();

        // Assert
        key.Value.Should().MatchRegex("^[0-9A-F]+$");
    }
}
