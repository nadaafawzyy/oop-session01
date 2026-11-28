//Part 01 : Theoretical Questions 

/*Question 1
 
a) DeliveryAddress (struct):
A separate copy of the data is created. Modifying the copied variable does not affect the original variable.

b) Customer (class):
The reference is copied. Both variables point to the same object, so modifying the object through one variable affects the other.
 */


/*Question 2
a) 
1.All fields are public, the data is accessible
2. anyone can control (change / know ) the data 

b) Improvements using private fields and public properties:
1.Make fields private to prevent direct access.
2.Use public properties to control how data is accessed and modified.
3. Add validation inside property setters to prevent invalid values.
 */

//Part 02 : Practical

using oop_session01;
void separator()
{
    Console.WriteLine("#############################");
}








//##### Question 1 ######

DeliveryAddress address01 = new DeliveryAddress("Cairo", "Tahrir Street", 15);
DeliveryAddress address02 = address01;
address02.City = "Alex";

Console.WriteLine($"Original Address: {address01.GetFullAddress()}");
Console.WriteLine($"Copied Address: {address02.GetFullAddress()}");
separator();





//##### Question 2 ######

//Shipment ship01 = new Shipment()
//{
//    Weight = 100,

//};
//Console.WriteLine(ship01.EstimatedCost);
//separator();





//##### Question 4 ######

//ship01.PrintShipment();
//separator();



//##### Question 5 ######

//DeliveryCenter center01 = new DeliveryCenter();
//center01.AddShipment(new Shipment("SH-100"));
//Console.WriteLine(center01[0]?.TrackingCode);
//Console.WriteLine(center01["SH-101"]?.TrackingCode);
//Console.WriteLine(center01[99] == null);
//separator();
//separator();
//separator();





//##### Question 6 ######
DeliveryCenter center02 = new DeliveryCenter();
for (int i = 1; i <= 3; i++)
{
    Console.WriteLine($"Enter Shipment {i} Data");

    Console.Write("Tracking Code: ");
    string trackingCode = Console.ReadLine() ?? "";

    Console.Write("Description: ");
    string description = Console.ReadLine() ?? "";

    Console.Write("Weight: ");
    int weight = int.Parse(Console.ReadLine() ?? "0");

    Console.Write("Delivery Fee: ");
    decimal fee = decimal.Parse(Console.ReadLine()  ?? "0");

    Console.Write("City: ");
    string city = Console.ReadLine() ?? "";

    Console.Write("Street: ");
    string street = Console.ReadLine() ?? "";

    Console.Write("Building Number: ");
    int building = int.Parse(Console.ReadLine() ?? "0");

    DeliveryAddress destination = new DeliveryAddress(city, street, building);
    Shipment newShipment = new Shipment(trackingCode, description, weight, fee, destination);

    if (center02.AddShipment(newShipment))
        Console.WriteLine("Shipment added successfully.");
    else
        Console.WriteLine("Delivery center is full.");
    separator();


}
Console.WriteLine("--- All Shipments ---");
for (int i = 0; i < 3; i++)
{
    center02[i]?.PrintShipment();
    separator();
}

Console.Write("Enter a tracking code to search: ");
string searchCode = Console.ReadLine() ?? "";

Shipment? foundShipment = center02[searchCode];

if (foundShipment != null)
    Console.WriteLine($"Shipment found: {foundShipment.TrackingCode} - {foundShipment.Description}");
else
    Console.WriteLine("Shipment not found.");