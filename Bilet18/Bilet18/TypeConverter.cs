using System;
using System.Collections.Generic;
using System.Text;

namespace Bilet18;

public class TypeConverter
{
    public int ConvertToInt(object value)
    {
        int? result = value as int?;

        if (result == null)
        {
            throw new InvalidTypeException(
                $"Неможливо привести значення типу '{value?.GetType().Name ?? "null"}' до типу int.");
        }

        return result.Value;
    }
}
