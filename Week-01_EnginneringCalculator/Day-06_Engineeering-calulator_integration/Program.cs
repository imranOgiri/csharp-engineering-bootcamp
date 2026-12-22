using System.Runtime.InteropServices.Marshalling;

bool isRunning = true;

while (isRunning)
{
    Console.Clear();

    Console.WriteLine("===============================");
    Console.WriteLine("     ENGINEERING CALCULATOR");
    Console.WriteLine("===============================");

    Console.WriteLine("1. Calculate Voltage");
    Console.WriteLine("2. Calculate Current");
    Console.WriteLine("3. Calculate Resistance");
    Console.WriteLine("4. Calculate Electrical Power");
    Console.WriteLine("5. Calculate Mechanical Force");
    Console.WriteLine("6. Calculate Average");
    Console.WriteLine("7. Temperature converter(celsius to fahrenheit)");
    Console.WriteLine("8. Calculate Kinetic energy calculator");
    Console.WriteLine("9. calculate frequency");
    Console.WriteLine("10. History");
    Console.WriteLine("11. Exit");

    Console.Write("\nSelect an option: ");

    string? choice = Console.ReadLine();

    switch (choice)
    {
        case "1":
        {
            Console.WriteLine("Voltage calculation selected.");
            Console.Write("Enter Current Value: ");
            if (double.TryParse(Console.ReadLine(), out double current))
            {
                Console.Write("Enter Resistor/Resistance value: ");
                if(double.TryParse(Console.ReadLine(), out double resistance))
                {
                    Double voltage = current * resistance;
                    Console.WriteLine($"the output Voltage : {voltage:F2}V");
                }

                else
                {
                    Console.WriteLine("Invalid resistance value");
                }
            }

            else
            {
                Console.WriteLine("Invalid current value");
            }
            break;
        }


        case "2":
        {
            Console.WriteLine("Current calculation selected.");
            Console.Write("Enter Voltage value:");
            if (double.TryParse(Console.ReadLine(),out double voltage))
            {
                Console.Write("Enter Resistor/Resistance value: ");
                if(double.TryParse(Console.ReadLine(),out double resistance))
                {
                    double current = voltage / resistance;
                    Console.WriteLine($"the output current is: {current:F2}A");
                }

                else
                    {
                        Console.WriteLine("invalid resistance value");     
                    }
            }
                else
                {
                    Console.WriteLine("invalid voltage value");
                }
            break;
        }

        case "3":
            {
                Console.WriteLine("Resistance calculation selected.");
                Console.Write("Enter Voltage value: ");
                if(double.TryParse(Console.ReadLine(), out double voltage))
                {
                    Console.Write("Enter current value : ");
                    if(double.TryParse(Console.ReadLine(),out double current))
                    {
                        double resistance = voltage / current;
                        Console.WriteLine($"the resitance value is : {resistance:F2}");
                    }

                    else
                    {
                        Console.WriteLine("Invalid Current value");
                    }
                }

                else
                {
                    Console.WriteLine("Invalid voltage input");
                }
                break;
            }

        case "4":
            {
                Console.WriteLine("Power calculation selected.");
                Console.Write("Enter the voltage value : ");
                if(double.TryParse(Console.ReadLine(),out double voltage))
                {
                    Console.Write("Enter current value: ");
                    if(double.TryParse(Console.ReadLine(), out double current))
                    {
                        double power = voltage * current;
                        Console.WriteLine($"the expected power output is : {power:F2}W");
                    }

                    else
                    {
                        Console.WriteLine("Invalid current input");
                    }
                }

                else
                {
                    Console.WriteLine("Invalid voltage input");
                }
                break;
            }

        case "5":
            {
                Console.WriteLine("Force calculation selected.");
                Console.Write("Enter the mass of the body/object : ");
                if(double.TryParse(Console.ReadLine(), out double mass))
                {
                    Console.Write("Enter object/body acceleration: ");
                    if(double.TryParse(Console.ReadLine(),out double acceleration))
                    {
                        double force = mass * acceleration;
                        Console.WriteLine($"the force produced/required : {force}");
                    }

                    else
                    {
                        Console.WriteLine("Invalid acceleration");
                    }
                }

                else
                {
                    Console.WriteLine("Invalid mass input");
                }
                break;
            }

        case "6":
            {
                Console.WriteLine("Average calculation selected.");

                Console.Write("How many sensors readings?: ");
                if(double.TryParse(Console.ReadLine(),out double count ) && count > 0)
                {
                    double total = 0;
                    for(int i = 1; i <= 5; i++)
                    {
                        Console.Write($"Enter value of sensor{i}: ");
                        if(double.TryParse(Console.ReadLine(), out double sensor))
                        {
                            total += sensor;
                        }

                        else
                        {
                            Console.WriteLine("Invalid sensor value");
                            i--;
                        }
                    }

                    double avg = total/ count;

                    Console.WriteLine($" Average Measuremnt : {avg:F2}");
                }
                else
                {
                    Console.WriteLine("Enter a valid positive number of measurement");

                }
                break;
            }
        case "7":
            {
                Console.Clear();
                Console.WriteLine("======Temp converter=====");
                Console.Write("Enter temperature reading(c): ");
                if(double.TryParse(Console.ReadLine(), out double celcius))
                {
                    double fahrenheit = (9/5 *celcius) + 32;
                    Console.WriteLine($"the resulting Fahrenheit value is: {fahrenheit}");
                }

                else
                {
                    Console.WriteLine("Invalid temperature input");
                }
                break;
            }

            case "8":
            {
                Console.WriteLine("======kinetic Energy calculator==========");
                Console.Write("Enter the mass value: ");
                if(double.TryParse(Console.ReadLine(),out double mass))
                {
                    Console.WriteLine("Enter the speed/velocity of the body/object/particle: ");
                    if(double.TryParse(Console.ReadLine(),out double velocity))
                    {
                        double KE= (1/2 * mass * velocity * velocity);
                        Console.WriteLine($"the kinetic energy is : {KE}");
                    }

                    else
                    {
                        Console.WriteLine("Invalid velocity input");
                    }

                }

                else
                {
                    Console.WriteLine("Invalid mass input");
                }

                break;
            }

        case "11":
            isRunning = false;
            Console.WriteLine("Calculator closed.");
            break;

        default:
            Console.WriteLine("Invalid selection.");
            break;
    }

    if (isRunning)
    {
        Console.WriteLine("\nPress Enter to continue...");
        Console.ReadLine();
    }
}