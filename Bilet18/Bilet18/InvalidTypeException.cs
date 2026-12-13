using System;
using System.Collections.Generic;
using System.Text;

namespace Bilet18;

public class InvalidTypeException : Exception
{
    public InvalidTypeException(string message) : base(message)
    {
    }
}
