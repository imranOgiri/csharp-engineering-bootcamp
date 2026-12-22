// now we talikh=g about methods baby!!!!!!!!!!

/*
    So what i understand with methods are they are basically the same,
    just with little difference between them but they basically do almost the same thing
    that is why they are used interchangably..

    methods : a method is a named code block designed to perform a particuklar task.
        you can use can call it whenever you need that task performed(you see just like a Function!)


    for method definition :
    static void calTemp()
    {
        Console.WriteLine("Hello Everyone !!!!!!!");
    }

    for medthod declaration/ calling
    calTemp();
*/


// creating a method that displays a partiular user information

static void DisplayStudentInformation()
{
    Console.Write("Enter your name : ");
    string? name = Console.ReadLine();

    Console.Write("Enter your dicipline : ");
    string? discipline = Console.ReadLine();

    Console.Write("Enter your university: ");
    string? university = Console.ReadLine();

    Console.Write("Enter your graduation year:");
    string? year = Console.ReadLine();

    int.TryParse(year, out int Year);

    Console.WriteLine("==================================");
    Console.WriteLine("          User info");
    Console.WriteLine("===================================");


    Console.WriteLine($"Name : {name}");
    Console.WriteLine($"Discipline : {discipline}");
    Console.WriteLine($"University attended : {university}");
    Console.WriteLine($"year of graduation : {Year}");
}

DisplayStudentInformation();


//exercise-2 : mathematical methods

static double area(double length, double width )
{
    return length * width;
}

static double volume(double length, double width, double height)
{
    return length * width * height;
}

static double density(double mass, double volume)
{
    return mass / volume;
}

static void displayValue(string mesurement, double value, string unit)
{
    Console.WriteLine($"{mesurement} : {value:F2}{unit}\n");
}

double Area = area(5,5);
displayValue("Area", Area, "m^2");

double Volume = volume(5,6,7);
displayValue("Volume", Volume, "m^3");

double Density = density(5, 2);
displayValue("density", Density, "kg/m^3");


// Exercise-3 : methods to perform simple engineering calculation
static void voltage(double current , double resistance)
{
    if(current !=0 && resistance !=0)
    {
         Console.WriteLine($"the resulting voltage is: {current * resistance:F2}v");
    }

    else
    {
        Console.WriteLine("Invalid : cannot divide by zero");
    }
}

static void current(double voltage, double resistance)
{
    if(voltage != 0 && resistance != 0)
    {
        Console.WriteLine($"the resulting current value is :{voltage / resistance:F2}A");
    }

    else
    {
        Console.WriteLine("Invalid input: cannot divide by zero");
    }
}

static void resistance(double voltage, double current)
{
    if(voltage != 0 && current != 0)
    {
        Console.WriteLine($"the resistance value is : {voltage / current:F2}ohms");
    }

    else
    {
        Console.WriteLine("Invalid input: cannot divide by zero");
    }
}

static void power(double voltage, double current)
{
    if(voltage != 0 && current != 0)
    {
        Console.WriteLine($"power: {voltage / current:F2}W");
    }

    else
    {
        Console.WriteLine("Invalid input : cannot divide by zero");
    }
}

voltage(0.52, 250);
current(5,220);
resistance(5,0.005);
power(240,0.354);

// Exercise-4 : method overloading(creating two methods to better understand method overloading)








// exercise-5 : voltage between 10 and 14

static bool isVoltageWithinRange(double voltage)
{
    if(voltage >= 10 && voltage <= 14)
    {
        return true;
    }

    else
    {
        return false;
    }
}

bool verdict = isVoltageWithinRange(9);
Console.WriteLine($"{verdict}");
