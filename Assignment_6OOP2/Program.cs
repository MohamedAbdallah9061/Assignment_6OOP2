namespace Assignment_6OOP2
{
    internal class Program
    {
        public struct DelliveryAddress
        {
            public string City { get; set; }
            public string Street { get; set; }
            public int BuildingNumber { get; set; }
            public DelliveryAddress(string city, string street, int buildingNumber)
            {
                this.City = city;
                this.Street = street;
                this.BuildingNumber = buildingNumber;
            }
            public String GetFullAddress()
            {
                return $"{BuildingNumber} {Street}, {City}";
            }

        }
        public class Customer
        {
            public string? Name;
        }

        public struct Shipment
        {
            //public string Description;
            //public double weight;
            //public decimal deliveryFee;

            // Any code outside the struct can directly access and modify these fields.
            //This allows invalid values, such as negative weight and negative delivery fees.
            //No control over how data is modified
            #region Q2
            private string? description;
            private double weight;
            private double deliveryFee;

            private string? trackingCode;

            private DelliveryAddress Destination;
            public string? TrackingCode
            {
                get { return trackingCode; }
                private set
                {
                    if (!string.IsNullOrWhiteSpace(value))
                        trackingCode = value;
                }
            }
            public string? Description
            {
                get { return description; }
                set
                {
                    if (!string.IsNullOrWhiteSpace(value))
                        description = value;
                }
            }

            public double Weight
            {
                get { return weight; }
                set
                {
                    if (value > 0)
                        weight = value;
                }
            }

            public double DeliveryFee
            {
                get { return deliveryFee; }
                private set
                {
                    if (value >= 0)
                        deliveryFee = value;
                }
            }
            public double EstimatedCost
            {
                get { return DeliveryFee + (Weight * 5); }
            }

            public override string ToString()
            {
                return $"Description: {Description}, Weight: {Weight}, Delivery Fee: {DeliveryFee}";
            }
            #endregion 
        
            public Shipment(string trackingCode)
            {
                this.TrackingCode = trackingCode;
                this.description = "Unknown";
                this.weight = 1;
                this.deliveryFee = 50;
                this.Destination = default;
            }
            public Shipment(string trackingCode, string description, double weight, double deliveryFee, DelliveryAddress address)
            {
                this.TrackingCode = trackingCode;
                this.Description = description;
                this.Weight = weight;
                this.DeliveryFee = deliveryFee;
                this.Destination = address;
            }

            public void updateDeliveryFee(double newFee)
            {
                if (newFee > 0)
                    DeliveryFee = newFee;
            }
            public void printShipmentDetails()
            {
                Console.WriteLine($"Tracking Code: {TrackingCode}");
                Console.WriteLine($"Description: {Description}");
                Console.WriteLine($"Weight: {Weight}");
                Console.WriteLine($"Delivery Fee: {DeliveryFee}");
                Console.WriteLine($"Estimated Cost: {EstimatedCost}");
                Console.WriteLine($"Destination: {Destination.GetFullAddress()}");
            }

        }

       
        static void Main(string[] args)
        {
            #region  Q1
            DelliveryAddress address = new DelliveryAddress();
            address.City = "New York";
            address.Street = "5th Avenue";
            DelliveryAddress address2 = address;
            address2.City = "Chicago";
            Console.WriteLine($"Address 1: {address.City}, {address.Street}");
            Console.WriteLine($"Address 2: {address2.City}, {address2.Street}");
            // address2 is a copy of address, so changing address2 does not affect address because structs are value types.
            Customer c = new Customer();
            Customer c2 = c;
            c2.Name = "John";
            Console.WriteLine($"Customer 1: {c.Name}");
            Console.WriteLine($"Customer 2: {c2.Name}");
            //c2 is a reference to the same object as c, so changing c2 also changes c because classes are reference types.

            #endregion

            #region Q2
            Shipment sh = new Shipment();
            //sh.DeliveryFee = 10.5m;
            sh.Description = "Electronics";
            sh.Weight = 2.5;
            Console.WriteLine(sh);



            #endregion

            #region Q3
            DelliveryAddress d1 = new DelliveryAddress("Los Angeles", "Sunset Blvd", 123);
            DelliveryAddress d2 = d1;
            Console.WriteLine(d1.GetFullAddress());
            d2.City = "San Francisco";
            d2.Street = "Market Street";
            d2.BuildingNumber = 2;
            Console.WriteLine(d2.GetFullAddress());
            #endregion      

            #region practical question

            Console.WriteLine("Enter the number of shipments to add (max 10):");
            int count = Convert.ToInt32(Console.ReadLine());
            //DeliveryCenter center = new DeliveryCenter(count);
            while (count > 0)
            {
                Console.WriteLine("Enter shipment details:");
                Console.Write("Tracking Code: ");
                string trackingCode = Console.ReadLine() ?? "";
                Console.Write("Description: ");
                string description = Console.ReadLine() ?? "";
                Console.Write("Weight: ");
                double weight = Convert.ToDouble(Console.ReadLine());
                Console.Write("Delivery Fee: ");
                double deliveryFee = Convert.ToDouble(Console.ReadLine());
                Console.Write("Destination City: ");
                string city = Console.ReadLine() ?? "";
                Console.Write("Destination Street: ");
                string street = Console.ReadLine() ?? "";
                Console.Write("Destination Building Number: ");
                int buildingNumber = Convert.ToInt32(Console.ReadLine());

                DelliveryAddress address1 = new DelliveryAddress(city, street, buildingNumber);
                Shipment shipment = new Shipment(trackingCode, description, weight, deliveryFee, address1);
                Console.WriteLine("Shipment added successfully.");



            }

         
            #endregion


        }
    }
}
