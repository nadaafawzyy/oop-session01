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

Shipment ship01 = new Shipment()
{
    Weight = 100,

};
Console.WriteLine(ship01.EstimatedCost);
separator();





//##### Question 4 ######

ship01.PrintShipment();
separator();



//##### Question 5 ######

DeliveryCenter center = new DeliveryCenter();
center.AddShipment(new Shipment("SH-101"));
Console.WriteLine(center[0]?.TrackingCode);
Console.WriteLine(center["SH-101"]?.TrackingCode);
Console.WriteLine(center[99] == null);
separator();
separator();





//##### Question 6 ######

