namespace Builder_Pattern
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var apartment = new PropertyBuilder()
                .SetAddress("Nasr City")
                .SetArea(150)
                .SetPrice(3000000)
                .SetBedrooms(3)
                .SetBathrooms(2)
                .AddGarage()
                .Build();

            var villa = new PropertyBuilder()
                .SetAddress("New Cairo")
                .SetArea(400)
                .SetPrice(10000000)
                .SetBedrooms(5)
                .SetBathrooms(4)
                .AddGarage()
                .AddGarden()
                .AddSwimmingPool()
                .Build();

            Console.WriteLine(apartment);
            Console.WriteLine(villa);
        }
    }
}