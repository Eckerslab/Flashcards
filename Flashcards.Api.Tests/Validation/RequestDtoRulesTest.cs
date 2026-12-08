using System.ComponentModel.DataAnnotations;
using System.Reflection;
using Flashcards.Contracts.ModelDtos;
using Flashcards.Domain.Model;

namespace Flashcards.Api.Tests.Validation;

/// <summary>
///     Contains unit tests that keep the validation rules of the request DTOs consistent with the rules of the domain.
///     If the DTOs allowed more than the domain, invalid input would end in an exception and a 500 instead of a 400.
/// </summary>
public class RequestDtoRulesTest
{
    /// <summary>
    ///     Verifies that every text property of the request DTOs is required and has the same maximum length as the
    ///     domain entity it is passed to.
    /// </summary>
    /// <param name="dtoType">The type of the request DTO.</param>
    /// <param name="propertyName">The name of the text property.</param>
    /// <param name="expectedMaxLength">The maximum length that the domain allows.</param>
    [Theory]
    [InlineData(typeof(BoxRequestDto), nameof(BoxRequestDto.Name), Box.MaxNameLength)]
    [InlineData(typeof(CardRequestDto), nameof(CardRequestDto.Question), Card.MaxTextLength)]
    [InlineData(typeof(CardRequestDto), nameof(CardRequestDto.Answer), Card.MaxTextLength)]
    public void TextProperty_MatchesDomainRules(Type dtoType, string propertyName, int expectedMaxLength)
    {
        PropertyInfo property = dtoType.GetProperty(propertyName)
                                ?? throw new InvalidOperationException($"{dtoType.Name}.{propertyName} is missing.");

        RequiredAttribute? required = property.GetCustomAttribute<RequiredAttribute>();
        MaxLengthAttribute? maxLength = property.GetCustomAttribute<MaxLengthAttribute>();

        Assert.NotNull(required);
        Assert.False(required.AllowEmptyStrings);
        Assert.NotNull(maxLength);
        Assert.Equal(expectedMaxLength, maxLength.Length);
    }

    /// <summary>
    ///     Verifies that the required attribute rejects the same texts as the domain, including texts that only
    ///     contain white space.
    /// </summary>
    /// <param name="text">The text to validate.</param>
    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public void RequiredAttribute_RejectsEmptyOrWhiteSpaceText(string? text)
    {
        RequiredAttribute required = new();

        bool isValid = required.IsValid(text);

        Assert.False(isValid);
    }
}
