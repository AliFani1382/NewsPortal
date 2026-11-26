using NewsPortal.Application.Common.Helpers;

namespace NewsPortal.Application.Tests.Services.Slug;

public class SlugHelperTests
{
    [Theory]
    [InlineData("  Hello   World  ", "hello-world")]
    [InlineData("a_b - c", "ab-c")]
    [InlineData("Breaking: News!", "breaking-news")]
    [InlineData("", "")]
    [InlineData(null, "")]
    public void GenerateSlug_ProducesExpectedSlug(string? input, string expected)
    {
        Assert.Equal(expected, SlugHelper.GenerateSlug(input));
    }

    [Fact]
    public void GenerateSlug_NormalizesArabicVariantsOfPersianLetters()
    {
        // ي -> ی  and  ك -> ک
        Assert.Equal("کتابی", SlugHelper.GenerateSlug("كتابي"));
    }

    [Fact]
    public void GenerateSlug_KeepsPersianWordsSeparatedByDash()
    {
        Assert.Equal("اخبار-ورزشی", SlugHelper.GenerateSlug("اخبار ورزشی"));
    }
}
