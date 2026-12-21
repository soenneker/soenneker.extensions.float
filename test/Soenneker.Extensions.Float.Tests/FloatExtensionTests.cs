using Soenneker.Tests.Unit;

namespace Soenneker.Extensions.Float.Tests;

public class FloatExtensionTests : UnitTest
{
    [Test]
    public void Default()
    {

    }

    [Test]
    public void Currency_rounding_matches_decimal_conversion_near_precision_limits()
    {
        foreach (float value in new[] { -9_999_999f, 0f, 1.125f, 1.375f, 9_999_999f, 10_000_001f, 16_777_216f })
        {
            if (value.ToCurrency() != decimal.Round(System.Convert.ToDecimal(value), 2, System.MidpointRounding.ToEven))
                throw new System.InvalidOperationException();
        }
    }
}
