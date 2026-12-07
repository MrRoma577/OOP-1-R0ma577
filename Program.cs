using System.Security.Cryptography.X509Certificates;

namespace GNet_cSharp_oop_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Part-1
            #region Question-1
            /* 
             * =================================
             * public struct DeliveryAddress{
             * 
             *  public string Street;
             *  public string City;
             *
             * }
             * =================================
             * public class Customer{
             * 
             *     public string Name;
             * 
             * }
             * =================================
             * a) What happens when a DeliveryAddress variable is copied into another variable and the copy is modified?
             * like this ===> DeliveryAddress addr1 = new DeliveryAddress();
             * =============> DeliveryAddress addr2 = addr1;
             * =============> addr2.Street = "123 Main St";
             * ====> the same addr1 is still at the same value, because struct is a value type, so when you copy it,
             * it creates a new instance of the struct and any changes made to the copy do not affect the original.
             * =========================================================================================================
             * b) What happens when a Customer variable is copied into another variable and one variable modifies the object?
             * ===> the variable will change so as it reference type when modify to the second variable <===
             * 
             */
            #endregion
            Console.WriteLine("------------------------------------------------------------");
            #region Question-2
            /*  public class Shipment
                {
                    public string Description;
                    public double Weight;
                    public decimal DeliveryFee;
                }
            ========================================================================================
            * a) Identify at least three problems with this design from an encapsulation perspective ? 
            * --------------------------------------------------------------------------
            * 1) - we can access it from outside .
            * 2) - we can modify it using [Shipment.Deliveryfee = 50] outside the class .
            * 3) - we can deliver code in here but i don,t know how ;) .
            *  
            * b) How can private fields and public properties improve this design?
            * --------------------------------------------------------------------------
            * ^) we can use access modifer as private in general to isolate the fields from any class to
            * it except one that,s has it ?! that,s related to private fields 
            * @) for pubic properties we can use setter and getter like this 
            * public double Weight{
            *    get{
            *       return _weight;
            *    } 
            *    set{
            *       if(_weight >= 0){
            *       _weight = value;
            *       }
            *    }
            * }
            * so in this example i can control my field as i want from being negative or 
            * can set my rules to it ! which achieve an encapsulation concept ###
            *
            */
            #endregion
            Console.WriteLine("------------------------------------------------------------");

            #endregion
            #region calling-1
            // ----------------------------- //
            // calling an object as struct //
            // DeliveryAddress deliverAddr1 = new DeliveryAddress();
            // string chk1 = deliverAddr1.GetFullAddress();
            // DeliveryAddress deliver2 = new DeliveryAddress("ena","trout",532);
            // string chk2 = deliver2.GetFullAddress();
            // deliver2 = deliverAddr1;
            // string chk3 = deliverAddr1.GetFullAddress();
            // Console.WriteLine(chk1);
            // Console.WriteLine(chk2);
            // Console.WriteLine(chk3);
            // which proves that struct is a value type and
            // when we copy it to another variable it will not change the original one
            #endregion
            #region calling-2
            DeliveryCenter center = new DeliveryCenter();

            while (true)
            {
                Console.WriteLine();
                Console.WriteLine("========== Smart Delivery Management ==========");
                Console.WriteLine("1) Add shipment");
                Console.WriteLine("2) Print all");
                Console.WriteLine("3) Search");
                Console.WriteLine("4) Struct copy test");   // your requirement (h)
                Console.WriteLine("0) Exit");
                Console.Write("Choice: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        AddShipmentFlow(center);
                        break;

                    case "2":
                        PrintAllShipments(center);
                        break;

                    case "3":
                        SearchShipmentFlow(center);
                        break;

                    case "4":
                        StructCopyTest();
                        break;

                    case "0":
                        Console.WriteLine("Goodbye!");
                        return;   // exits Main → program ends

                    default:
                        Console.WriteLine("Invalid choice, try again.");
                        break;
                }
            }
        }

        // ------------------------------------------------------------
        // (1) Read one shipment from the user and add it
        // ------------------------------------------------------------
        static void AddShipmentFlow(DeliveryCenter center)
        {
            Console.WriteLine("--- Enter Shipment Data ---");

            Console.Write("Tracking Code: ");
            string trackingCode = Console.ReadLine();
            if (string.Equals(trackingCode, "exit", StringComparison.OrdinalIgnoreCase))
                return;

            Console.Write("Description: ");
            string description = Console.ReadLine();

            Console.Write("Weight: ");
            if (!double.TryParse(Console.ReadLine(), out double weight))
            {
                Console.WriteLine("Invalid weight, using default 1.");
                weight = 1;
            }

            Console.Write("Delivery Fee: ");
            if (!decimal.TryParse(Console.ReadLine(), out decimal deliveryFee))
            {
                Console.WriteLine("Invalid fee, using default 50.");
                deliveryFee = 50;
            }

            Console.Write("City: ");
            string city = Console.ReadLine();

            Console.Write("Street: ");
            string street = Console.ReadLine();

            Console.Write("Building Number: ");
            if (!int.TryParse(Console.ReadLine(), out int buildingNumber))
                buildingNumber = 0;

            DeliveryAddress address = new DeliveryAddress(city, street, buildingNumber);
            Shipment shipment = new Shipment(trackingCode, description, weight, deliveryFee, address);

            if (center.AddShipment(shipment))
                Console.WriteLine("Shipment added successfully.");
            else
                Console.WriteLine("Delivery center is full (10 shipments max).");
        }

        // ------------------------------------------------------------
        // (2) Print all shipments via the integer indexer
        // ------------------------------------------------------------
        static void PrintAllShipments(DeliveryCenter center)
        {
            Console.WriteLine("--- All Shipments ---");

            bool any = false;
            for (int i = 0; i < 10; i++)
            {
                Shipment s = center[i];        // integer indexer
                if (s != null)
                {
                    s.PrintShipment();
                    any = true;
                }
            }

            if (!any)
                Console.WriteLine("No shipments yet.");
        }

        // ------------------------------------------------------------
        // (3) Search via the string indexer
        // ------------------------------------------------------------
        static void SearchShipmentFlow(DeliveryCenter center)
        {
            Console.Write("Enter a tracking code to search (or 'exit'): ");
            string code = Console.ReadLine();

            if (string.Equals(code, "exit", StringComparison.OrdinalIgnoreCase))
                return;

            Shipment found = center[code];     // string indexer
            if (found != null)
            {
                Console.WriteLine($"Shipment found: {found.TrackingCode} - {found.Description}");
                found.PrintShipment();
            }
            else
            {
                Console.WriteLine("Shipment not found.");
            }
        }

        // ------------------------------------------------------------
        // (h) Demonstrate the DeliveryAddress struct copy behavior
        // ------------------------------------------------------------
        static void StructCopyTest()
        {
            Console.WriteLine("--- Struct Copy Test ---");

            DeliveryAddress original = new DeliveryAddress("Cairo", "Tahrir Street", 15);
            Console.WriteLine($"Original Address: {original.GetFullAddress()}");

            DeliveryAddress copy = original;           // value copy
            copy.Street = "Makram Ebeid Street";       // only the copy changes
            copy.BuildingNumber = 20;

            Console.WriteLine($"Copied Address:   {copy.GetFullAddress()}");
            Console.WriteLine($"Original Again:   {original.GetFullAddress()}"); // unchanged



            #endregion
        }

        #region Part-2
        /*
         // we need to create a smart Delivery management system //
         ---------------------------------------------------------
        User Story: You are building a simple Smart Delivery Management System for a delivery company.
        The system manages shipment data, delivery addresses, prices, and shipment searching.
        Build it as a Console Application that reads data
        from the user and prints shipment information ? 
        ------------------------------------------------------------------------------------
        1] - Create a struct called DeliveryAddress :
           - type string City
           - type string street
           - type int BuildingNumber
           - constructor that initialize all data above 
           - method called GetFullAddress() that return string type of final address 
         */
        public struct DeliveryAddress
        {
            private string _city = "";
            private string _street = "";
            private int _buildingNumber;

            public string City
            {
                get => string.IsNullOrWhiteSpace(_city) ? "Hell city" : _city;
                set => _city = value;
            }

            public string Street
            {
                get => string.IsNullOrWhiteSpace(_street) ? "Unknown street" : _street;
                set => _street = value;
            }

            public int BuildingNumber
            {
                get => _buildingNumber < 0 ? 0 : _buildingNumber;
                set => _buildingNumber = value < 0 ? 0 : value;
            }

            public DeliveryAddress(string city, string street, int buildingNumber) : this()
            {
                City = city;
                Street = street;
                BuildingNumber = buildingNumber;
            }

            public string GetFullAddress()
                => $"{BuildingNumber} {Street}, {City}";
        }

        #endregion

        #region part2-shipment
        public class Shipment
        {
            // ---------- private backing fields ----------
            private string _trackingCode;      // read-only from outside
            private string _description;
            private double _weight;
            private decimal _deliveryFee;
            private DeliveryAddress _destination;

            // ---------- TrackingCode: read-only from outside ----------
            public string TrackingCode
            {
                get => _trackingCode;
                private set
                {
                    // rule: cannot be null / empty / whitespace
                    if (!string.IsNullOrWhiteSpace(value))
                        _trackingCode = value;
                    // else: keep previous valid value (on first ever set, default null is kept)
                }
            }

            // ---------- Description: read/write with validation ----------
            public string Description
            {
                get => _description;
                set
                {
                    if (!string.IsNullOrWhiteSpace(value))
                        _description = value;
                    // else: keep previous valid value
                }
            }

            // ---------- Weight: read/write with validation ----------
            public double Weight
            {
                get => _weight;
                set
                {
                    if (value > 0)
                        _weight = value;
                    // else: keep previous valid value
                }
            }

            // ---------- DeliveryFee: public getter, private setter ----------
            public decimal DeliveryFee
            {
                get => _deliveryFee;
                private set
                {
                    if (value > 0)
                        _deliveryFee = value;
                }
            }

            // ---------- Destination: public read/write ----------
            public DeliveryAddress Destination
            {
                get => _destination;
                set => _destination = value;
            }

            // ---------- EstimatedCost: calculated, NOT stored ----------
            public decimal EstimatedCost => DeliveryFee + ((decimal)Weight * 5m);

            // ---------- Constructor 1: only trackingCode ----------
            public Shipment(string trackingCode)
            {
                // Initialize with valid defaults first, then let the property validate input.
                _trackingCode = "UNKNOWN";   // safe placeholder so the field is never null
                _description = "Unknown";
                _weight = 1;
                _deliveryFee = 50;
                _destination = new DeliveryAddress("Cairo", "Unknown street", 0);

                TrackingCode = trackingCode;  // validated; invalid input keeps "UNKNOWN"
            }

            // ---------- Constructor 2: full data ----------
            public Shipment(string trackingCode, string description, double weight,
                            decimal deliveryFee, DeliveryAddress destination)
            {
                // seed valid values
                _trackingCode = "UNKNOWN";
                _description = "Unknown";
                _weight = 1;
                _deliveryFee = 50;
                _destination = new DeliveryAddress("Cairo", "Unknown street", 0);

                TrackingCode = trackingCode;   // validated
                Description = description;    // validated
                Weight = weight;         // validated
                DeliveryFee = deliveryFee;    // validated (private setter, but we're inside class)
                Destination = destination;
            }

            // ---------- Methods ----------
            public void UpdateDeliveryFee(decimal newFee)
            {
                if (newFee > 0)
                    DeliveryFee = newFee;   // private setter is accessible from inside the class
            }

            public void PrintShipment()
            {
                Console.WriteLine($"Tracking Code : {TrackingCode}");
                Console.WriteLine($"Description   : {Description}");
                Console.WriteLine($"Weight        : {Weight} KG");
                Console.WriteLine($"Delivery Fee  : {DeliveryFee} EGP");
                Console.WriteLine($"Destination   : {Destination.GetFullAddress()}");
                Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");
                Console.WriteLine("-----------------------------------");
            }
        }
        #endregion

        #region part2-center
        public class DeliveryCenter
        {
            private const int Capacity = 10;
            private readonly Shipment[] _shipments = new Shipment[Capacity];

            // ---------- integer indexer ----------
            public Shipment this[int index]
            {
                get
                {
                    if (index < 0 || index >= Capacity) return null;
                    return _shipments[index];
                }
                set
                {
                    if (index < 0 || index >= Capacity) return; // do nothing
                    _shipments[index] = value;
                }
            }

            // ---------- string indexer (by tracking code) ----------
            public Shipment this[string trackingCode]
            {
                get
                {
                    if (string.IsNullOrWhiteSpace(trackingCode)) return null;
                    foreach (var s in _shipments)
                    {
                        if (s != null &&
                            string.Equals(s.TrackingCode, trackingCode, StringComparison.OrdinalIgnoreCase))
                            return s;
                    }
                    return null;
                }
            }

            // ---------- AddShipment ----------
            public bool AddShipment(Shipment shipment)
            {
                if (shipment == null) return false;

                for (int i = 0; i < Capacity; i++)
                {
                    if (_shipments[i] == null)
                    {
                        _shipments[i] = shipment;
                        return true;
                    }
                }
                return false; // full
            }
        }
        #endregion
    }

}
