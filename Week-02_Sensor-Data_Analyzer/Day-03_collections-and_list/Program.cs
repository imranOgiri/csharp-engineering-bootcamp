// we learning baout lists today
/*
    So lists are part of what we call a collection . they are like methods the behave liek arrays...(that is how i understand them)
    so A Collection is an object that stores and manages group of related data(You see just like an array)

    to delcare/create a list

    List<dataType> variableName = new List<double>();

    or a shorter version:
    List<dataType> variableName = new()


*/


using System.Runtime.CompilerServices;

List<double> motorSpeeds = new List<double>();

motorSpeeds.Add(1000);
motorSpeeds.Add(3000);

Console.WriteLine(motorSpeeds.Count);


//List<double> MotorCollection = new();


//ex-1 : creating a list that stores motor speeds

List<int> values = new();

Console.WriteLine("=========================");
Console.WriteLine(" Motor Speed Collection");
Console.WriteLine("=========================");
Console.WriteLine("1. Add motorspeed");
Console.WriteLine("2. Display all the speeds");
Console.WriteLine("3. Calculate average speed");
Console.WriteLine("4. find maximum spped");
Console.WriteLine("5. minimum speeds");
Console.WriteLine("6. No. of motors above 1500");
Console.WriteLine("7. exit");

string ? choice = Console.ReadLine();

bool consent = true;
while (consent)
{
    switch(choice)
    {
        case "1":
        {
            if(int.TryParse(Console.ReadLine(),out int read))
            {
                values.Add(read);
                Console.WriteLine("reading added sucessfully");
            }

            else
            {
                Console.WriteLine("invalid input");
            }
            break;
        }
    

        case "2":
            {
                DisplayAllSpeed(values);
                break;
            }
        

        case "3":
            {
                double Avg = AverageSpeed(values);
                Console.WriteLine($"the avrage is : {Avg}");
                break;
            }
        

        case "4":
            {
                int maximum = MaximumSpeed(values);
                Console.WriteLine($"the maximum speed is: {maximum}");
                break;
            }
        

        case "5":
            {
                int minimum = MinimumSpeed(values);
                Console.WriteLine($"the minimum speed is : {minimum}");
                break;
            }
        

        case "6":
            {
                Counting(values);
                break;
            }
        

        case "7":
            {
                consent = false;
                break;
            }

        default:
            {
                Console.WriteLine("invalid menu selection");
                break;
            }
    }
}
// method that returns the a List of all the readings
static void DisplayAllSpeed(List<int> readings)
{
    for(int i = 0; i < readings.Count; i++)
    {
        if(i == readings.Count - 1)
        {
            break;
        }

        else
        {
            Console.Write($"motor speeds are: {readings[i]}, ");
        }
    }
}

// Method that calculates average speed of the List

static double AverageSpeed(List<int> readings)
{
    int total = 0;
    for(int i = 0; i < readings.Count; i++)
    {
        int j = readings[i];
        if(j > 0)
        {
            total += j;
        }

        else
        {
            Console.WriteLine($"invalid input");
            break;
        }
    }

    double avg = Convert.ToDouble(total / readings.Count);

    return avg;
}

// method to find the maximum speed
static int MaximumSpeed(List<int> readings)
{
    int max = readings[0];
    for(int i = 0; i < readings.Count; i++)
    {
        if(readings[i] > readings[i - 1])
        {
            max = readings[i];
        }
    }

    return max;
}

static int  MinimumSpeed(List<int> readings)
{
    int min = readings[0];
    foreach(int reading in readings)
    {
        if(reading < min)
        {
            min = reading;
        }
    }

    return min;
}

// method to count motors operating above 1500 RPM
static void Counting(List<int> readings)
{
    int count = 0;
    foreach(int reading in readings)
    {
        if(reading > 1500)
        {
            count++;
        }
    }

    Console.WriteLine($"No. of motors operating above threshold: {count}");
}


// ex-2 : remove abnormal measurements 

List<double> voltageReadings = new()
{
    12.0, 11.8, 15.5, 12.5, 9.0, 12.5
};

static List<double> removal(List<double> readings)
{
    List<double> check = new();

    for(int i = 0; i < readings.Count; i++)
    {
        if(readings[i] < 10 || readings[i] > 14)
        {
            readings.RemoveAt(i);
        }
    }

    check = readings;
    return check;

}

List<double> proccessed = new();
proccessed = removal(voltageReadings);

for(int i = 0; i < proccessed.Count; i++)
{
    Console.WriteLine($"{proccessed[i]}");
}

// ex-3: a methos that searches for a value in a list if it exists

static bool ContainsReading(List<double> readings, double target)
{
    bool verdict = false;
    // how do i used the Contains() function now?
    foreach(int reading in readings)
    {
        if(readings.Contains(target) == true)
        {
            verdict = readings.Contains(target);
            break;
        }

    }

    return verdict;
    
}

List<double> SensorValues = new ()
{
    12.0, 11.8, 15.5, 12.2, 9.0, 12.5
};


bool verdict = ContainsReading(SensorValues, 11.8);
Console.WriteLine($"verdict: {verdict} ");

// ex-4 : calculate the total energy

// Ex-5: Sensor statistics

Console.WriteLine($"========================");
Console.WriteLine($"  Sensor Statistics");
Console.WriteLine("==========================");

List<double> TempMeasurements = new()
{
    12.0, 12.5, 14.5, 13.0, 13.6, 15.2, 30.5, 34.0, 27.0, 15.6, 25.0, 20.0, 55.0, 45.2, 20.6, 19.5, 100.0, 17.0, 6.65, 10
};

double avg_2 = average(TempMeasurements);
Console.WriteLine($" the average of the 20 temp readings: {avg_2}");

double Mxm = mxm(TempMeasurements);
Console.WriteLine($"the maximum reading detected : {Mxm}");


double Mum = mim(TempMeasurements);
Console.WriteLine($"the minimum value recorded : {Mum}");


Above_30(TempMeasurements);
Below_20(TempMeasurements);

double range = Range(TempMeasurements);

Console.WriteLine($"the range is : {range}");


static double average(List<double> readings)
{
    if(readings.Count == 0)
    {
        return double.NaN;
    }

    double total = 0;
    foreach(int reading in readings)
    {
        total += reading;
    }

    return total/ readings.Count;

}

static double mxm (List<double> readings)
{
    double maximum = readings[0];

    foreach(int reading in readings)
    {
        if(reading > maximum)
        {
            maximum = reading;
        }
    }

    return maximum;
}

static double mim (List<double> readings)
{
    double minimum = readings[0];

    foreach(int reading in readings)
    {
        if(reading < minimum)
        {
            minimum = reading;
        }
    }

    return minimum;
}

static void Above_30(List<double> readings )
{
    int count = 0;
    for(int i = 0; i < readings[i]; i++)
    {
        if(readings[i] > 30)
        {
            count++;
        }
    }

    Console.WriteLine($"No. of values above 30 degrees(celcius): {count}");
}



static void Below_20(List<double> readings)
{
    int count = 0;

    for(int i = 0; i < readings[i]; i++)
    {
        if(readings[i] <  20)
        {
            count++;
        }
    }

    Console.WriteLine($"No. of values below 20 degrees: {count}");


}




static double Range(List<double> readings)
{
    double range = mxm(readings) - mim(readings);

    return range;
}