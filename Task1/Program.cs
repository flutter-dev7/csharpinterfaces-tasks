using Task1.Interfaces;
using Task1.Services;

IVehicle vehicle = new Car(0);
System.Console.WriteLine("Enter count fuel for refuel: ");
int fuel = Convert.ToInt32(Console.ReadLine());
vehicle.Refuel(fuel);
vehicle.Drive();