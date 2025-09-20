using System;
using System.Collections.Generic;


public abstract class Display
{
    public abstract void Update(float temperature);
}


public class Weather
{
    private List<Display> observers = new List<Display>();
    private float temperature;

    public void Register(Display observer)
    {
        observers.Add(observer);
    }

    public void Remove(Display observer)
    {
        observers.Remove(observer);
    }

    public void Notification()
    {
        foreach (var observer in observers)
        {
            observer.Update(temperature);
        }
    }

    public void SetTemperature(float newTemp)
    {
        Console.WriteLine($"\nWeather station: temperature changed to {newTemp}°C");
        temperature = newTemp;
        Notification();
    }
}


public class WindowDisplay : Display
{
    public override void Update(float temperature)
    {
        Console.WriteLine($"WindowDisplay temperature updated: {temperature}°C");
    }
}


public class PhoneDisplay : Display
{
    public override void Update(float temperature)
    {
        Console.WriteLine($"PhoneDisplay temperature updated: {temperature}°C");
    }
}


public class Program
{
    public static void Main(string[] args)
    {
        Weather weatherStation = new Weather();

        Display phone = new PhoneDisplay();
        Display window = new WindowDisplay();

        weatherStation.Register(phone);
        weatherStation.Register(window);

        weatherStation.SetTemperature(25.5f);
        weatherStation.SetTemperature(30.2f);

        weatherStation.Remove(phone);

        weatherStation.SetTemperature(18.9f);
    }
}
