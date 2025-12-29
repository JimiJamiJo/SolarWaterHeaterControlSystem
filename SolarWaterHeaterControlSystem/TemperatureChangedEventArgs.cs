using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

public class TemperatureChangedEventArgs : EventArgs
{
    public double CurrentTemperature { get; }
    public DateTime MeasuredAt { get; }

    public TemperatureChangedEventArgs(double currentTemperature, DateTime measuredAt)
    {
        CurrentTemperature = currentTemperature;
        MeasuredAt = measuredAt;
    }
}

