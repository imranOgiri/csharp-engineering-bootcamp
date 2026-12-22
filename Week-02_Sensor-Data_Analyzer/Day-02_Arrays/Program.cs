// learning about arrays and multidimensional arrays
/*
    array declaration and initialization:
        double[] temp ={0.00, 0.01, 0.02,.....};

    An array is basically a data structure that stores mutiple values of the same data type
    under a single variable name.

    to declare alone you must give it a size and this is done as so:
    dataType[] arrayName = new dataType[arraySize];

    you can then seperately assign the values as so:
    arrayName[indexValue] = Value;


    or you can try this :
    int[] arrayName = new dataType[] {value 1, value2, value3,.........};

    you can also access array elements as so:

    dataype[] arrayName = {value1, value2, value3,.......};
    Console.WriteLine(arrayName[indexValue]);

    note: when using an array ist better to use "foreach" to process array elements



*/


//writing methods that use arrays to process values
// Ex-1 : motor speed analysis
using System.ComponentModel.DataAnnotations.Schema;
using System.Net;
using System.Runtime.CompilerServices;

int[] motorSpeeds = {1000, 1200, 1400, 1600, 1800, 2000};

/*
    writing methods that will cal.:
    1. Average motor speed
    2. Maximum motor speed
    3. Minimum motor speed
    4. Number of readings above 1500 rpm
*/

// Average Motor speed
static double Average(int[] readings)
{
    if (readings.Length == 0)
    {
        return 0;
    }

    double total = 0;

    foreach(double reading in readings)
    {
        total += reading;
    }

    return total / readings.Length;
}

// method for finding max. value

static double Maximum(int[] readings)
{
    if(readings.Length == 0)
    {
        return double.NaN;
    }

    double maximum = readings[0];

    foreach(double reading in readings)
    {
        if(reading > maximum)
        {
            maximum = reading;
        }
    }

    return maximum;
}

static double Minimum(int[] readings)
{
    if(readings.Length == 0)
    {
        return double.NaN;
    }

    double minimum = readings[0];

    foreach(double reading in readings)
    {
        if(reading < minimum)
        {
            minimum = reading;
        }
    }

    return minimum;
}

//int[] motorSpeeds = { 1000, 1200, 1400, 1600, 1800, 2000 };

static void display(int[] readings)
{
    Console.WriteLine("Temperature readings:");

    for(int i = 0; i < readings.Length; i++)
    {
        Console.WriteLine($"reading{i + 1}: {readings[i]:F2} C");
    }
}

static int thresHold(int[] readings)
{
    if(readings.Length == 0)
    {
        return 0;
    }

    int count = 0;
    foreach(int reading in readings)
    {
        if(reading > 1500)
        {
            count++;
        }
    }

    return count;
}

display(motorSpeeds);
double average = Average(motorSpeeds);
double max = Maximum(motorSpeeds);
double min = Minimum(motorSpeeds);
int Counting = thresHold(motorSpeeds);

Console.WriteLine($"the average of the {motorSpeeds.Length} motors : {average}RPM");
Console.WriteLine($"the maximum value is: {max}RPM");
Console.WriteLine($"the minimum value : {min}RPM");
Console.WriteLine($"No. of sensors that exceeded the threshold: {Counting}");

//Ex-2: voltage measurement

double[] voltageReadings = new double[10];
Console.WriteLine("Enter voltage readings: ");

for(int i = 0; i < voltageReadings.Length; i++)
{
    voltageReadings[i] = Convert.ToDouble(Console.ReadLine());

}

// Console.WriteLine($"the readings are : {voltageReadings[]}");

static void displayValues(double[] readings)
{
    Console.Write("the readings entered: ");
    for(int i = 0; i < readings.Length; i++)
    {
        if(i == readings.Length)
        {
            break;
        }
        else
        {
           Console.Write($"{readings[i]:F2}v, "); 
        }
    }
}

// the method that will count the voltage values under 10v
static void below(double[] readings)
{
    int count = 0;


    for(int i = 0; i < readings.Length; i++)
    {
        if(readings[i] < 10)
        {
            count++;
        }
    }

    Console.WriteLine($"\nNo. of values below 10 are: {count}");
}

static void above(double[] readings)
{
    int count = 0;

    for(int i = 0; i < readings.Length; i++)
    {
        if(readings[i] > 14)
        {
            count++;
        }
    }

    Console.WriteLine($"No. of readings above 14v: {count}");
}

static double average_2(double[] readings)
{
    if(readings.Length == 0)
    {
        return 0;
    }

    double total = 0;

    foreach(double reading in readings)
    {
        total += reading;
    }

    return total/ readings.Length;
}

displayValues(voltageReadings);
below(voltageReadings);
above(voltageReadings);

double avg = average_2(voltageReadings);
Console.WriteLine($"the average of the voltage readings is: {avg:F2}v");


// ex-3 creating array reversal
int[] numbers = {10, 20, 30, 40, 50};

static void reversal(int[] readings)
{
    for(int i = readings.Length - 1; i >= 0; i--)
    {
        Console.WriteLine($"{readings[i]}");
    }
}

reversal(numbers);


//ex-4 creating a 2d array

double[,] tempReading =
{
    {25.0, 26.0, 25.5, 30.0},
    {12.5, 13.0, 16.5, 15.0},
    {23.2, 27.0, 33.3, 19.0}
};
Console.WriteLine("\n");
showDArray(tempReading);

static void showDArray(double[,] readings)
{
    for(int row = 0; row < readings.GetLength(0); row++ )
    {
        for(int column = 0; column < readings.GetLength(1); column++)
        {
            if(column == readings.GetLength(1) - 1)
            {
                break;
            }
            else
            {
                Console.Write($"sensor_{column + 1}: {readings[row,column]}, ");
            }
        }
        Console.WriteLine("");
    }
}
// i made changes to this method insted of it being void i wanted to return a data type,
// for further use liek data manipulation so i was thinking of a way to return an array(i.e using array as the return type)
static double[] calAvg(double[,] reading)
{
    

    double[] average = new double[reading.GetLength(0)]; //this is the array that will be used as the return type

    for(int row = 0; row < reading.GetLength(0); row++)
    {
        double total = 0; // this rests the total when we move to a new row
        for(int column = 0; column < reading.GetLength(1); column++)
        {
            total += reading[row,column];
        }

        //Console.WriteLine($"average of sensor_{row + 1} reading: {total / reading.GetLength(1)}");
        average[row] = total / reading.GetLength(1);
        
    }

    return average;

}

double[] Avg_5 = calAvg(tempReading);// not: you can only store an array output/values inside an array
// printinh the array value(average of each sensor)

for(int i = 0; i < tempReading.GetLength(0); i++)
{
    Console.WriteLine($"average of sensor_{i}: {Avg_5[i]}");
}