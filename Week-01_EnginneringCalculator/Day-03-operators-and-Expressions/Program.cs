Console.WriteLine("===========Exercise 1 ===========");
Console.WriteLine("||     simple arithemtic       ||");
Console.WriteLine("=================================");

int num1 = 20;
int num2 = 15;

Console.WriteLine(num1 + num2);
Console.WriteLine(num2 - num1);
Console.WriteLine(num1 *num2);
Console.WriteLine(num1 / num2);
Console.WriteLine(num1 % num2);

Console.WriteLine("=======mini-task-2======");
double V = 14.8;

Console.WriteLine($"inital battery voltage ={V} volts");

V -= 0.6;
Console.WriteLine($"afte voltage drop v ={V} volts");

Console.WriteLine("===checking motor temp===");

double motorTemp =75.0;

bool isTooHot = motorTemp > 80;
Console.WriteLine($"is the motor too hot : {isTooHot}");

Console.WriteLine("===== robotic arm condions");

double panel_A_Voltage = 18;
double panel_A_Current = 0.75;

double panel_B_Voltage = 30;
double panel_B_Current = 0.80;

Console.WriteLine($"data given for the two panels:\n panel_A : {panel_A_Voltage} volts, {panel_A_Current} amps\n panel_B : {panel_B_Voltage} volts, {panel_B_Current} amps");
double power_A = panel_A_Voltage * panel_A_Current;
double power_B = panel_B_Voltage * panel_B_Current;
Console.WriteLine($"poewer produced by panel_A = {power_A}w\npower produced by panel_b: {power_B}w\ncombined power out put: {power_A + power_B}w");


double voltage = 12.0;
double current = 2.5;

Console.WriteLine("======== task-1(electric power) ===========");

double power = voltage * current;
Console.WriteLine($"power(P)= {power} watts");


Console.WriteLine("=====task-3(motor speed adjustment)=====");
double initialSpeed = 1000;
double increasePercentage = 20;

double newSpeed = initialSpeed + (initialSpeed * increasePercentage/100);
Console.WriteLine($"New motor speed(after 20% increase) = {newSpeed}");

Console.WriteLine("=====task- (robot-joint-validation)=====");
double jointAngle = 85.5;

bool validAngle = jointAngle > 0 && jointAngle < 90;
Console.WriteLine(validAngle);
