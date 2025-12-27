using Task2;

Dog dog = new Dog();
System.Console.Write("Enter dog name: ");
string? name = Console.ReadLine();
dog.Name = name!;
string getName = dog.GetName();
System.Console.WriteLine(getName);
dog.Eat();