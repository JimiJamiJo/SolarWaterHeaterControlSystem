using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

public class WaterHeater
{
    public double CurrentTemperature { get; private set; }

    public event EventHandler<TemperatureChangedEventArgs>? TemperatureChanged;
    public event EventHandler? TargetReached;

    public void StartBoiler(double targetTemp)
    {
        CurrentTemperature = 20; 

        while (true)
        {
            CurrentTemperature += 2;

            OnTemperatureChanged(
                new TemperatureChangedEventArgs(CurrentTemperature, DateTime.Now)
            );

            if (CurrentTemperature >= targetTemp)
            {
                OnTargetReached();
                break;
            }

            Thread.Sleep(500);
        }
    }

    protected virtual void OnTemperatureChanged(TemperatureChangedEventArgs e)
    {
        TemperatureChanged?.Invoke(this, e);
    }

    protected virtual void OnTargetReached()
    {
        TargetReached?.Invoke(this, EventArgs.Empty);
    }
}
