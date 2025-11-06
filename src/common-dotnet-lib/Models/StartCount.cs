using System;
using Microsoft.AspNetCore.Mvc;

namespace common_dotnet_lib.Models;

public class StartCount
{
    [FromQuery]
    public int Start { get; set; }

    [FromQuery]
    public int Count { get; set; }
}
