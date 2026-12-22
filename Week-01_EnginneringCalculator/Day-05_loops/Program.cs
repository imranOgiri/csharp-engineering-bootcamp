List<double> temperatures = new List<double>();

bool running = true;

while (running)
{
    Console.WriteLine("\n==============================");
    Console.WriteLine("  SENSOR MONITORING SYSTEM");
    Console.WriteLine("==============================");

    Console.WriteLine("1. Add Temperature Reading");
    Console.WriteLine("2. Display All Readings");
    Console.WriteLine("3. Calculate Average");
    Console.WriteLine("4. Check Temperature");
    Console.WriteLine("5. Exit");

    Console.Write("Select an option: ");

    string? input = Console.ReadLine();

    switch (input)
    {
        case "1":

            Console.Write("Enter temperature: ");

            if (double.TryParse(Console.ReadLine(), out double temperature))
            {
                temperatures.Add(temperature);

                Console.WriteLine("Reading recorded.");
            }
            else
            {
                Console.WriteLine("Invalid temperature.");
            }

            break;

        case "2":

            if (temperatures.Count == 0)
            {
                Console.WriteLine("No readings available.");
                break;
            }

            foreach (double reading in temperatures)
            {
                Console.WriteLine($"{reading:F2} °C");
            }

            break;

        case "3":

            if (temperatures.Count == 0)
            {
                Console.WriteLine("No readings available.");
                break;
            }

            double total = 0;

            foreach (double reading in temperatures)
            {
                total += reading;
            }

            double average = total / temperatures.Count;

            Console.WriteLine($"Average: {average:F2} °C");

            break;

        case "4":

            Console.Write("Enter temperature threshold: ");

            if (double.TryParse(Console.ReadLine(), out double threshold))
            {
                if (temperatures.Count == 0)
                {
                    Console.WriteLine("No readings available.");
                    break;
                }

                foreach (double reading in temperatures)
                {
                    if (reading > threshold)
                    {
                        Console.WriteLine($"WARNING: {reading:F2} °C exceeds threshold.");
                    }
                }
            }
            else
            {
                Console.WriteLine("Invalid threshold.");
            }

            break;

        case "5":

            running = false;

            Console.WriteLine("Monitoring system closed.");

            break;

        default:

            Console.WriteLine("Invalid selection.");

            break;
    }
}