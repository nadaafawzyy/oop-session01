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


using DocumentFormat.OpenXml.Bibliography;

DeliveryAddress address01 = new DeliveryAddress
{
    City = "alex",
    Street="sharawy",
    BuildingNumber=50
};

DeliveryAddress address02 = new DeliveryAddress
{
    City = "Cairo",
    Street = "Tahrir Street",
    BuildingNumber = 15
};



struct DeliveryAddress
{
    public string City { get; set; }
    public string Street { get; set; }
    public int BuildingNumber { get; set; }

    public DeliveryAddress(string city, string street, int buildingNumber)
    {
        City = city;
        Street = street;
        BuildingNumber = buildingNumber;
    }
    public string GetFullAddress()
    {
        return ($"the Address: {BuildingNumber},{Street},{City}");
    }
}