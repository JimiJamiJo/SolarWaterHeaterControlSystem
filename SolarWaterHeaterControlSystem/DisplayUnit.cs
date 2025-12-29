using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

public class DisplayUnit
{
    public void OnTemperatureChanged(object? sender, TemperatureChangedEventArgs e)
    {
        Console.WriteLine(
            $"[Display] Current Temperature: {e.CurrentTemperature:F1} at {e.MeasuredAt:HH:mm:ss}"
        );
    }
}

