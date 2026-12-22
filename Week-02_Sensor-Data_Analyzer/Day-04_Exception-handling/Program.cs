/*static void ValidateMotorSpeed(double rpm)
{
    if(rpm < 0 || rpm > 5000)
    {
        throw new ArgumentOutOfRangeException(
            nameof(rpm),
            "Rpm value must be between 0 and 5000"
        );
    }

    else
    {
        Console.WriteLine($"speed entered is: {rpm}");
    }
}

try// i will be using to test if my method works i.e to check or catch compile time and run time errors
{
    ValidateMotorSpeed(-300);

}

catch(ArgumentOutOfRangeException ex)
{
    Console.WriteLine($"validation: {ex.Message} ");
}

catch(Exception ex)
{
    Console.WriteLine($"Unexpected error: {ex.Message}");
}


// ex-2 : safe division

static double SafeDivision(double numeartor, double denominator)
{
    if(denominator == 0)
    {
        throw new DivideByZeroException("denominator cannot be zero.");
        
    }

    double result = numeartor / denominator;

    if(!double.IsFinite(result))
    {
        throw new ArgumentOutOfRangeException(
            nameof(result),
            "Error cannot process an infinity value "
        );
    }

    return result;


}

try
{

    Console.WriteLine($"the output is : {SafeDivision(1, 3)}");
}

catch (DivideByZeroException ex)
{
    Console.WriteLine($"{ex.Message}");
}

catch(Exception ex)
{
    Console.WriteLine($"Unexpected error : {ex.Message}");
}


//ex-3: array protection 

double[] sensorReading = {12.5, 14.2, 15.8, 13.4};

try
{
    validation(sensorReading);
}

catch(IndexOutOfRangeException ex)
{
    Console.WriteLine(ex.Message);
}


static void validation(double[] reading)
{
    int count = reading.Length;

    Console.WriteLine($"No. of readings stored: {count}");

    
    while(true)
    {
        Console.Write("enter an index value to display a reading :");
        
        bool convert = int.TryParse(Console.ReadLine(), out int value);

        if(convert)
        {
            if(value > 0 && value < count - 1)
            {
                Console.WriteLine($"the value at stored at index{value} : {reading[value]}");
                break;
            }

            else
            {
                throw  new IndexOutOfRangeException ("ahh cheeky boy: the index no dey!!!!!");
            }
        }

        else
        {
            Console.WriteLine($"please enter an integer: ");
        }
    }
}
*/


using System;
using System.Collections.Generic;

class Program
{
    static List<double> readings = new List<double>();

    static void Main()
    {
        bool running = true;

        while (running)
        {
            Console.WriteLine("\n=== ROBUST SENSOR DATA MANAGER ===");
            Console.WriteLine("1. Add temperature reading");
            Console.WriteLine("2. Display readings");
            Console.WriteLine("3. Calculate average");
            Console.WriteLine("4. Calculate resistance");
            Console.WriteLine("5. Remove a sensor reading");
            Console.WriteLine("6. Exit");


            Console.Write("Select an option: ");

            string? choice = Console.ReadLine();

            try
            {
                switch (choice)
                {
                    case "1":
                        AddReading();
                        break;

                    case "2":
                        DisplayReadings();
                        break;

                    case "3":
                        CalculateAverage();
                        break;

                    case "4":
                        CalculateResistance();
                        break;

                    case "5":
                    RemoveSensorReading();
                    break;
                    
                    
                    case "6":
                        running = false;
                        Console.WriteLine("Application closed.");
                        break;

                    default:
                        Console.WriteLine("Invalid menu option.");
                        break;
                }
            }
            catch (ArgumentOutOfRangeException ex)
            {
                Console.WriteLine($"Validation error: {ex.Message}");
            }
            catch(IndexOutOfRangeException ex)
            {
                Console.WriteLine($"Validation error: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Unexpected error: {ex.Message}");
            }
        }
    }

    static double ReadNumber(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);

            string? input = Console.ReadLine();

            if (double.TryParse(input, out double value)
                && double.IsFinite(value))
            {
                return value;
            }

            Console.WriteLine("Invalid input. Enter a finite number.");
        }
    }

    static void AddReading()
    {
        double temperature = ReadNumber(
            "Enter temperature in Celsius: "
        );

        ValidateTemperature(temperature);

        readings.Add(temperature);

        Console.WriteLine("Temperature reading saved.");
    }

    static void ValidateTemperature(double temperature)
    {
        if (temperature < -50 || temperature > 150)
        {
            throw new ArgumentOutOfRangeException(
                nameof(temperature),
                "Temperature must be between -50 and 150 Celsius."
            );
        }
    }

    static void DisplayReadings()
    {
        if (readings.Count == 0)
        {
            Console.WriteLine("No readings available.");
            return;
        }

        Console.WriteLine("\nSaved temperature readings:");

        for (int i = 0; i < readings.Count; i++)
        {
            Console.WriteLine(
                $"Reading {i + 1}: {readings[i]} °C"
            );
        }
    }

    static void CalculateAverage()
    {
        if (readings.Count == 0)
        {
            Console.WriteLine("No readings available.");
            return;
        }

        double total = 0;

        foreach (double reading in readings)
        {
            total += reading;
        }

        double average = total / readings.Count;

        Console.WriteLine($"Average: {average:F2} °C");
    }

    static void CalculateResistance()
    {
        double voltage = ReadNumber("Enter voltage (V): ");
        double current = ReadNumber("Enter current (A): ");

        if (current == 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(current),
                "Current must not be zero."
            );
        }

        double resistance = voltage / current;

        if (!double.IsFinite(resistance))
        {
            Console.WriteLine("Resistance calculation produced an invalid result.");
            return;
        }

        Console.WriteLine($"Resistance: {resistance:F2} Ohms");
    }

    static void RemoveSensorReading()
    {
        int index = Convert.ToInt32(ReadNumber("Enter an integr:"));

        if(readings.Count == 0)
        {
            Console.WriteLine("List is empty");
        }

        //to validate we can use the inbuilt function

        if(index > 0 && index < readings.Count -1)
        {
            double sub = readings[index];
            readings.RemoveAt(index);
            Console.WriteLine($"the reading {sub} that was stored at index {index} has been removed");
        }

        else
        {
            throw new IndexOutOfRangeException("value entered is bigger than list size");
        }
    }
}
