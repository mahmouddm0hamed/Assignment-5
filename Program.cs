#region Part01 

#region Q1
// a )When it is copied into another variable, a completely independent copy of the data is created. If the copy is modified, the original variable does not change, because each variable holds its own data.
// b )When it is copied into another variable, only the reference (the memory address) is copied, not the object itself. Both variables point to the same object in the heap, so if one variable modifies the object, the change is visible through the other variable as well.
#endregion
#region Q2
#region A
//1)No validation: Weight and DeliveryFee can be set to zero or negative values, which makes no sense for a shipment.
//2)Invalid text values: Description can be set to null, empty, or whitespace, and the class cannot stop it.
//3) Unrestricted access: every field is public, so any code outside the class can read and modify the data directly. There is no way to make a field read-only or limit who can change it (for example, the delivery fee should only be changed through a controlled method).

#endregion
#region B
//Making the fields private hides the data so it cannot be accessed or changed directly from outside the class. Public properties then act as controlled access points. The set accessor can validate the value before storing it (for example, accept Weight only if it is greater than 0, otherwise keep the previous valid value). We can also control access levels: a property with only a get is read-only, and a property with a private set can be changed only from inside the class. This protects the object from invalid data and makes the class easier to maintain.
#endregion
#endregion


#endregion
#region Part02
using System.Security.Principal;

DeliveryCenter deliveryCenter = new DeliveryCenter();
for (int i = 1; i <= 3; i++)
{
    Console.WriteLine($"Enter Shipment {i} Data");
    Console.Write("Tracking Code: ");
    string trackingCode = Console.ReadLine();
    // 
    Console.Write("Description: ");
    string description = Console.ReadLine();
    Console.Write("Weight: ");
    double weight = Convert.ToDouble( Console.ReadLine());
    Console.Write("Delivery Fee: ");
    decimal deliveryFee = Convert.ToDecimal(Console.ReadLine());
    Console.Write("City: ");
    string city = Console.ReadLine();
    Console.Write("Street: ");
    string street = Console.ReadLine();
    Console.Write("Building Number: ");
    int buildingNumber = int.Parse(Console.ReadLine());

    DeliveryAddress destination = new DeliveryAddress(city, street, buildingNumber);
    Shipment shipment = new Shipment(trackingCode, description, weight, deliveryFee, destination);

    if (deliveryCenter.AddShipment(shipment))
        Console.WriteLine("Shipment added successfully.");
    else
        Console.WriteLine("Delivery center is full.");

    Console.WriteLine();





}
Console.WriteLine("--- All Shipments ---");
for (int i = 1; i <= 3; i++)
{
    deliveryCenter[i]?.PrintShipment();
    Console.WriteLine();
}
Console.Write("Enter a tracking code to search: ");
string searchCode = Console.ReadLine();

Shipment? found = deliveryCenter[searchCode];
if (found != null)
    Console.WriteLine($"Shipment found: {found.TrackingCode} - {found.Description}");
else
    Console.WriteLine("Shipment not found.");


Console.WriteLine("---StructCopyTest---");
DeliveryAddress original = new DeliveryAddress("Cairo", "Tahrir Street", 15);
DeliveryAddress copy = original;
copy.street = "Makram Ebeid Street";
copy.buildingNumber = 20;

Console.WriteLine("Original Address: " + original.GetFullAddress());
Console.WriteLine("Copied Address: " + copy.GetFullAddress());

struct DeliveryAddress
{
     public string city,street;
     public  int buildingNumber;

   public  DeliveryAddress (string city ,string street , int buildingNumber) {
       this .city = city;
        this.street = street;
        this.buildingNumber = buildingNumber;
    }
    public string GetFullAddress()
    {
        return $"{buildingNumber} {street}, {city}";
    }


}
class Shipment
{
    
    private DeliveryAddress destination;
    private string trackingCode;
    private string description;
    private double weight;
    private decimal deliveryFee;
    public Shipment(string trackingCode, string description, double weight,
                  decimal deliveryFee, DeliveryAddress destination)
    {
        TrackingCode = trackingCode;
        Description = description;
        Weight = weight;
        DeliveryFee = deliveryFee;
        Destination = destination;
    }

    public Shipment(string trackingCode)
    : this(trackingCode, "Unknown", 1, 50, new DeliveryAddress("Unknown", "Unknown", 1))
    {
    }


    public DeliveryAddress Destination
    {
        set {
            destination = value;
        }
        get => destination;

    }


    public string TrackingCode
    {
        get => trackingCode;

      private   set
        {
            if (!string.IsNullOrWhiteSpace(value))
            {
                trackingCode = value;
            }


        }
    }
    public string Description
    {
        get =>description;

        set
        {
            if (!string.IsNullOrWhiteSpace(value))
                description = value;
        }

    }
    public double  Weight
    {
        get=> weight;
        set
        {
            if (value > 0)
            {
                weight = value;

            }
        }
    }

    public decimal DeliveryFee
    {
        get => deliveryFee;
     private   set
        {
            if (value > 0)
            {
                deliveryFee = value;

            }
        }
    }
    public decimal EstimatedCost
    {

        get
        {
            return DeliveryFee + (decimal)(Weight * 5);
        }
    }
    public void UpdateDeliveryFee(decimal newFee)
    {
        if (newFee > 0)
        {
            DeliveryFee = newFee;
        }

    }
   public void PrintShipment()
    {
        Console.WriteLine( $"TrackingCode: {TrackingCode} , Weight : {weight}Kg , Description: {Description} , Destination: {Destination.GetFullAddress()} , DeliveryFee: {DeliveryFee}EGP , EstimatedCost: {EstimatedCost} EGP");

    }

}
class DeliveryCenter {

    private Shipment?[] shipments = new Shipment[11];

    public Shipment? this[int index]
    {
        get {

            if (index <= 0 || index >= shipments.Length)
            {

                return null;
            }
            return shipments[index];

        }
        set {
            if (index >= 1 && index < shipments.Length)
                shipments[index] = value;
        }
    }
   public Shipment? this[string trackingCode]
    {


        get
        {

            foreach (Shipment? shipment in shipments)
            {
                if (shipment != null && shipment.TrackingCode == trackingCode)
                    return shipment;
            }

            return null;
        }
    }

        
       public  bool AddShipment(Shipment shipment)
    {



        for (int i = 1; i < shipments.Length; i++) {
            if (shipments[i] == null)
            {
                shipments[i] = shipment;
                return true;
            }
        }
        return false;
        

    }









}



#endregion
