using System;
using System.Collections.Generic;
using System.Text;

namespace Bilet19;

public class Session
{
    public static int Count = 0;
    public string UserName { get; set; }

    public Session(string userName = "Гість")
    {
        UserName = userName;
        Count++;
    }
}
