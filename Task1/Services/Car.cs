using System;
using Task1.Interfaces;

namespace Task1.Services;

public class Car : IVehicle
{
    private int _refuel;
    public Car(int refuel)
    {
        _refuel = refuel;
    }
    public void Drive()
    {
        if(_refuel > 0)
        {
            System.Console.WriteLine("Driving");
        }
        else
        {
            System.Console.WriteLine("Not Driving");
        }
    }

    public bool Refuel(int refuel)
    {
        _refuel += refuel;
        return true;
    }
}
