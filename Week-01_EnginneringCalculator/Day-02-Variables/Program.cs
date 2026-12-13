string roboName = "mark-i";
int joint = 3;
int payload_in_kg = 50;
double opVoltage = 60;
bool opCondition = true;
Console.WriteLine("===========Excersise_1(robot specs)==========");
Console.WriteLine($"robotname: {roboName}");
Console.WriteLine($"Maximum payload[{roboName}](kg) : {payload_in_kg}");
Console.WriteLine($"No. of joints : {joint}");
Console.WriteLine($"operational voltage : {opVoltage}");
Console.WriteLine($"{roboName} opcondition : {opCondition}");

Console.WriteLine("===============Exercise_2(power monitoring)==============");
double panelVoltage = 18.0;
double panelCurrent = 0.75;
double batteryVoltage = 14.8;
bool chargingStatus = true;
double solarPower;

Console.WriteLine("Lets calculate the electric power of a soler panel !!!!!!!!!!!!!!!");
solarPower = panelVoltage * panelCurrent;
Console.WriteLine("Data given : ");
Console.WriteLine($" panel_voltage = {panelVoltage}V\n Panel_Current = {panelCurrent}\n Maximum_battery-voltage = {batteryVoltage}V\n Battery_charging-status :{chargingStatus}\n");
Console.WriteLine("solapower(W)= solarvoltage(V) x solarCurrent(I)");
Console.WriteLine($"W = {panelVoltage} x {panelCurrent}");
Console.WriteLine($"W = {solarPower}W");