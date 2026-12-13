using System;
using System.Collections.Generic;
using System.Text;

namespace Bilet14;

public class Counter
{
    public static int Count { get; private set; } = 0;

    public Counter()
    {
        Count++;
    }
}
