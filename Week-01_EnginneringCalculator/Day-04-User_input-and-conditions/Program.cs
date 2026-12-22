Console.WriteLine("================================");
Console.WriteLine("      Enginerring Calcuator     ");
Console.WriteLine("================================");

Console.WriteLine("1.Calculate Electrical Power");
Console.WriteLine("2. Calculate Voltage");
Console.WriteLine("3. Calculate Resistance");
Console.WriteLine("4. Calculate motor power");
Console.WriteLine("5. check Motor Temperature");
Console.WriteLine("Exit\n");
Console.Write("Select an option(by number):");
string? input = Console.ReadLine();

if(int.TryParse(input ,out int choice))
{
    switch(choice)
    {
        case 1:
            Console.WriteLine("Electrical power calculation");
            Console.Write("Enter voltage(V) value: ");

            if(double.TryParse(Console.ReadLine(), out double voltage))
            {
                Console.Write("Enter Current(A):");

                if(double.TryParse(Console.ReadLine(), out double current))
                {
                    double power = voltage * current;

                    Console.WriteLine($"Electrical power: {power:F3} W");
                }
                else
                {
                    Console.WriteLine("Invalid current value");
                }

            }
            else
            {
                Console.WriteLine("invalid voltage value");
            }

            break;
        case 2:
            Console.WriteLine("Voltage calculation Selected");
            Console.Write("Enter current value:");
            if(double.TryParse(Console.ReadLine(), out double Current))
            {
                Console.Write("Enter Resitaor value(ohm):");

                if(double.TryParse(Console.ReadLine(), out double resistance))
                {
                    double Voltage = Current * resistance ;
                    Console.WriteLine($"voltage ={Voltage:F4}");
                }

                else
                {
                    Console.WriteLine("Invalid resistor Value");
                }
            }
                
            else
            {
                Console.WriteLine("invalid Current value");
            }
            break;

        case 3:
            Console.WriteLine("resistance calculation");
            Console.Write("enter voltage value: ");
            if(double.TryParse(Console.ReadLine(), out double Volt))
            {
                Console.Write("Enter current value: ");
                if(double.TryParse(Console.ReadLine(), out double Curr))
                {
                    double Resistance = Volt / Curr;
                    Console.WriteLine($"resistance = {Resistance}ohms");
                }
                else
                {
                    Console.WriteLine("invalid current value");
                }
            }
            else
                Console.WriteLine("invalid voltage value");
            break;

        case 4:
            Console.WriteLine("Motorpower calculation");
            Console.WriteLine("enter Torque value: ");
            if(double.TryParse(Console.ReadLine(), out double torque))
            {
                Console.WriteLine("is which speed mesure are you using?: ");
                Console.WriteLine("1. motor speed(RPM)\n2. anuglar velocity");
                if(int.TryParse(Console.ReadLine(), out int choice_2))
                {
                    switch(choice_2)
                    {
                        case 1:
                            Console.Write("enter the motor speed(N):");
                            if(double.TryParse(Console.ReadLine(), out double motorSpeed))
                            {
                                double angular_v1 = (2 * 3.14 * motorSpeed) / 60;

                                Console.WriteLine($"your converted value from RPM - w : {angular_v1}");
                                double motorPower = torque * angular_v1;

                                Console.WriteLine($"the resulting motor output is: {motorPower}");
                            }
                            else
                            {
                                Console.WriteLine("invalid input");
                            }
                            break;
                            
                        case 2:
                            Console.Write("Enter angular velocity value: ");
                            if(double.TryParse(Console.ReadLine(), out double angular_v2))
                            {
                                double power = torque * angular_v2;
                                Console.WriteLine($"resulting motor power is:{power}W");
                            }
                            else
                            {
                                Console.WriteLine("Invalid input");
                            }

                            break;

                        default:
                            Console.WriteLine("Error");
                            break;
                    }
                }
            }
            break;

        case 5:
            Console.WriteLine("checking of motor temp. limits");
            Console.WriteLine("Enter the motor Temperature: ");
            if(double.TryParse(Console.ReadLine(), out double userTemp))
            {
                if(userTemp > 0 && userTemp < 300)
                    Console.WriteLine("temp status: safe ");

                else
                    Console.WriteLine("temp status: danger");
            }

            break;

        case 6:
            Console.WriteLine("Exiting Calculator");
            break;

        default:
            Console.WriteLine("invlaid menu selection");
            break;

    }
}

else
{
    Console.WriteLine("please enter a valid numerical menu option");
}
