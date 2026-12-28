using System.Globalization;
using System.Text.Json;

public class CultureTests
{
    [Fact]
    public void DecimalSeparatorDoesNotChangeShortReference()
    {
        var previous = CultureInfo.CurrentCulture;
        try
        {
            CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("es-ES");
            var first = JsonSerializer.Serialize(Reference.Run(42, 10));
            CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("en-US");
            Assert.Equal(first, JsonSerializer.Serialize(Reference.Run(42, 10)));
        }
        finally
        {
            CultureInfo.CurrentCulture = previous;
        }
    }
}
