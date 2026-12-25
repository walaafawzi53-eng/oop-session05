using System;

namespace SmartDeliveryManagementSystem
{
    // ================================================================
    // PART 01 - THEORETICAL QUESTIONS (answers are included as comments)
    // Q1(a) Abstraction: showing the essential features of an object and
    // hiding implementation details that are not necessary to the user.
    // Q1(b) It is one of the four OOP pillars because it reduces complexity,
    // exposes a clear contract, and lets code use objects without knowing
    // the details of how each object performs its work.
    // Q2(a) An abstract class can contain fields, constructors, implemented
    // methods and abstract members. An interface defines a contract that
    // implementing classes agree to provide; it is not instantiated directly.
    // Q2(b) Choose an interface when unrelated classes need the same contract
    // or when a class needs to support more than one capability.
    // Q2(c) In C#, a class cannot inherit from multiple classes (abstract or
    // concrete), but it can implement multiple interfaces.
    // ================================================================

    public struct DeliveryAddress
    {
        public string City { get; set; }
        public string Street { get; set; }
        public int BuildingNumber { get; set; }

        public DeliveryAddress(string city, string street, int buildingNumber)
        { City = city; Street = street; BuildingNumber = buildingNumber; }

        public string GetFullAddress() => $"{BuildingNumber} {Street}, {City}";
    }

    public class Driver
    {
        public int DriverId { get; set; }
        public string FullName { get; set; }
        public string PhoneNumber { get; set; }

        public Driver(int driverId, string fullName, string phoneNumber)
        {
            DriverId = driverId;
            FullName = string.IsNullOrWhiteSpace(fullName) ? "Unknown Driver" : fullName;
            PhoneNumber = string.IsNullOrWhiteSpace(phoneNumber) ? "N/A" : phoneNumber;
        }
    }

    // Interfaces describe capabilities. Different shipment classes provide
    // their own implementation of these contracts.
    public interface ITrackable
    {
        string GetTrackingStatus();
    }

    public interface IInsurable
    {
        decimal CalculateInsurance();
    }

    // Shipment is now abstract: it contains shared data/validation, while
    // each concrete shipment supplies its own cost and printing behavior.
    public abstract class Shipment
    {
        private string _trackingCode;
        private string _description;
        private decimal _weight;
        private decimal _deliveryFee;

        public string TrackingCode
        {
            get => _trackingCode;
            private set { if (!string.IsNullOrWhiteSpace(value)) _trackingCode = value; }
        }
        public string Description
        {
            get => _description;
            set { if (!string.IsNullOrWhiteSpace(value)) _description = value; }
        }
        public decimal Weight
        {
            get => _weight;
            set { if (value > 0) _weight = value; }
        }
        public decimal DeliveryFee
        {
            get => _deliveryFee;
            private set { if (value > 0) _deliveryFee = value; }
        }

        // Composition: each shipment owns a DeliveryAddress value.
        public DeliveryAddress Destination { get; set; }

        // Abstract property and method required by Assignment 04.
        public abstract decimal EstimatedCost { get; }
        public abstract void PrintShipment();

        public Shipment(string trackingCode)
            : this(trackingCode, "Unknown", 1m, 50m,
                  new DeliveryAddress("Unknown", "Unknown", 0)) { }

        public Shipment(string trackingCode, string description, decimal weight,
                        decimal deliveryFee, DeliveryAddress destination)
        {
            if (string.IsNullOrWhiteSpace(trackingCode))
                throw new ArgumentException("Tracking code cannot be empty.");
            _trackingCode = trackingCode;
            _description = "Unknown";
            _weight = 1m;
            _deliveryFee = 50m;
            Destination = destination;
            Description = description;
            Weight = weight;
            DeliveryFee = deliveryFee;
        }

        public void UpdateDeliveryFee(decimal newFee)
        { if (newFee > 0) DeliveryFee = newFee; }

        // Assignment 03 functionality: both UpdateWeight overloads remain.
        public void UpdateWeight(decimal newWeight)
        { if (newWeight > 0) Weight = newWeight; }
        public void UpdateWeight(decimal newWeight, decimal extraPackingWeight)
        { if (newWeight > 0 && extraPackingWeight >= 0) Weight = newWeight + extraPackingWeight; }
    }

    public class StandardShipment : Shipment, ITrackable, IInsurable
    {
        public StandardShipment(string trackingCode, string description, decimal weight,
            decimal deliveryFee, DeliveryAddress destination)
            : base(trackingCode, description, weight, deliveryFee, destination) { }

        public override decimal EstimatedCost => DeliveryFee + (Weight * 5m);
        public override void PrintShipment()
        {
            Console.WriteLine("\nStandard Shipment");
            Console.WriteLine($"Tracking Code : {TrackingCode}");
            Console.WriteLine($"Description   : {Description}");
            Console.WriteLine($"Weight        : {Weight} KG");
            Console.WriteLine($"Delivery Fee  : {DeliveryFee} EGP");
            Console.WriteLine($"Destination   : {Destination.GetFullAddress()}");
            Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");
        }
        public string GetTrackingStatus() => $"Shipment {TrackingCode} is Ready.";
        public decimal CalculateInsurance() => EstimatedCost * 0.05m;
    }

    public class ExpressShipment : Shipment, ITrackable, IInsurable
    {
        private decimal _extraFee;
        public decimal ExtraFee
        {
            get => _extraFee;
            set { if (value >= 0) _extraFee = value; }
        }
        public ExpressShipment(string trackingCode, string description, decimal weight,
            decimal deliveryFee, DeliveryAddress destination, decimal extraFee)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
            if (extraFee < 0) throw new ArgumentException("Extra fee cannot be negative.");
            ExtraFee = extraFee;
        }
        public override decimal EstimatedCost => DeliveryFee + (Weight * 5m) + ExtraFee;
        public override void PrintShipment()
        {
            Console.WriteLine("\nExpress Shipment");
            Console.WriteLine($"Tracking Code : {TrackingCode}");
            Console.WriteLine($"Description   : {Description}");
            Console.WriteLine($"Weight        : {Weight} KG");
            Console.WriteLine($"Delivery Fee  : {DeliveryFee} EGP");
            Console.WriteLine($"Extra Fee     : {ExtraFee} EGP");
            Console.WriteLine($"Destination   : {Destination.GetFullAddress()}");
            Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");
        }
        public string GetTrackingStatus() => $"Shipment {TrackingCode} is Out for Delivery.";
        public decimal CalculateInsurance() => EstimatedCost * 0.08m;
    }

    public class InternationalShipment : Shipment, ITrackable, IInsurable
    {
        private string _destinationCountry;
        private decimal _customsFee;
        public string DestinationCountry
        {
            get => _destinationCountry;
            set { if (!string.IsNullOrWhiteSpace(value)) _destinationCountry = value; }
        }
        public decimal CustomsFee
        {
            get => _customsFee;
            set { if (value >= 0) _customsFee = value; }
        }
        public InternationalShipment(string trackingCode, string description, decimal weight,
            decimal deliveryFee, DeliveryAddress destination, string destinationCountry, decimal customsFee)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
            if (string.IsNullOrWhiteSpace(destinationCountry))
                throw new ArgumentException("Destination country cannot be empty.");
            if (customsFee < 0) throw new ArgumentException("Customs fee cannot be negative.");
            _destinationCountry = destinationCountry;
            _customsFee = customsFee;
        }
        public override decimal EstimatedCost => DeliveryFee + (Weight * 5m) + CustomsFee;
        public override void PrintShipment()
        {
            Console.WriteLine("\nInternational Shipment");
            Console.WriteLine($"Tracking Code         : {TrackingCode}");
            Console.WriteLine($"Description           : {Description}");
            Console.WriteLine($"Weight                : {Weight} KG");
            Console.WriteLine($"Delivery Fee          : {DeliveryFee} EGP");
            Console.WriteLine($"Destination           : {Destination.GetFullAddress()}");
            Console.WriteLine($"Destination Country   : {DestinationCountry}");
            Console.WriteLine($"Customs Fee           : {CustomsFee} EGP");
            Console.WriteLine($"Estimated Cost        : {EstimatedCost} EGP");
        }
        public string GetTrackingStatus() => $"Shipment {TrackingCode} has been Delivered.";
        public decimal CalculateInsurance() => EstimatedCost * 0.12m;

        // Assignment 03 method retained for international shipments.
        public virtual void GenerateCustomsReport()
        {
            Console.WriteLine($"Customs Report for {TrackingCode}:");
            Console.WriteLine($"Country: {DestinationCountry}");
            Console.WriteLine($"Customs Fee: {CustomsFee} EGP");
        }
    }

    public class PriorityInternationalShipment : InternationalShipment
    {
        public PriorityInternationalShipment(string trackingCode, string description, decimal weight,
            decimal deliveryFee, DeliveryAddress destination, string destinationCountry, decimal customsFee)
            : base(trackingCode, description, weight, deliveryFee, destination, destinationCountry, customsFee) { }

        // Sealed override retained from Assignment 03.
        public sealed override void GenerateCustomsReport()
        {
            Console.WriteLine($"PRIORITY CUSTOMS REPORT for {TrackingCode}");
            Console.WriteLine($"Destination: {DestinationCountry}");
            Console.WriteLine($"Customs Fee: {CustomsFee} EGP");
            Console.WriteLine("Priority processing required.");
        }
    }

    // The former sealed CompletedShipment remains concrete and keeps all
    // abstract members implemented. It also supports both interfaces.
    public sealed class CompletedShipment : Shipment, ITrackable, IInsurable
    {
        public CompletedShipment(string trackingCode, string description, decimal weight,
            decimal deliveryFee, DeliveryAddress destination)
            : base(trackingCode, description, weight, deliveryFee, destination) { }
        public override decimal EstimatedCost => DeliveryFee + (Weight * 5m);
        public override void PrintShipment()
        {
            Console.WriteLine("\nCompleted Shipment");
            Console.WriteLine($"Tracking Code : {TrackingCode}");
            Console.WriteLine($"Description   : {Description}");
            Console.WriteLine($"Weight        : {Weight} KG");
            Console.WriteLine($"Delivery Fee  : {DeliveryFee} EGP");
            Console.WriteLine($"Destination   : {Destination.GetFullAddress()}");
            Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");
            Console.WriteLine("Status: Completed");
        }
        public string GetTrackingStatus() => $"Shipment {TrackingCode} has been Delivered.";
        public decimal CalculateInsurance() => EstimatedCost * 0.05m;
    }

    // These methods accept interfaces, not concrete shipment classes.
    // This is interface polymorphism: the implementation is selected at runtime.
    public class DeliveryReport
    {
        public void PrintShipment(ITrackable shipment)
        { Console.WriteLine(shipment.GetTrackingStatus()); }
        public void PrintInsurance(IInsurable shipment)
        { Console.WriteLine($"Insurance Cost: {shipment.CalculateInsurance():F2} EGP"); }
    }

    public class DeliveryCenter
    {
        private readonly Shipment[] _shipments = new Shipment[20];
        public string CenterName { get; set; }
        public Driver Driver { get; set; }
        public DeliveryCenter(string centerName)
        { CenterName = string.IsNullOrWhiteSpace(centerName) ? "Unnamed Center" : centerName; }

        // Assignment 03 indexers retained.
        public Shipment this[int index]
        {
            get => index >= 0 && index < _shipments.Length ? _shipments[index] : null;
            set { if (index >= 0 && index < _shipments.Length) _shipments[index] = value; }
        }
        public Shipment this[string trackingCode]
        {
            get
            {
                if (string.IsNullOrWhiteSpace(trackingCode)) return null;
                foreach (Shipment shipment in _shipments)
                    if (shipment != null && shipment.TrackingCode.Equals(trackingCode, StringComparison.OrdinalIgnoreCase))
                        return shipment;
                return null;
            }
        }
        public bool AddShipment(Shipment shipment)
        {
            if (shipment == null) return false;
            for (int i = 0; i < _shipments.Length; i++)
                if (_shipments[i] == null) { _shipments[i] = shipment; return true; }
            return false;
        }
        public bool RemoveShipment(string trackingCode)
        {
            if (string.IsNullOrWhiteSpace(trackingCode)) return false;
            for (int i = 0; i < _shipments.Length; i++)
                if (_shipments[i] != null && _shipments[i].TrackingCode.Equals(trackingCode, StringComparison.OrdinalIgnoreCase))
                {
                    for (int j = i; j < _shipments.Length - 1; j++) _shipments[j] = _shipments[j + 1];
                    _shipments[_shipments.Length - 1] = null;
                    return true;
                }
            return false;
        }
        public void PrintAllShipments()
        {
            Console.WriteLine("\n==========================================");
            Console.WriteLine($"Delivery Center: {CenterName}");
            Console.WriteLine("==========================================");
            if (Driver != null)
                Console.WriteLine($"Driver: {Driver.FullName} | ID: {Driver.DriverId} | Phone: {Driver.PhoneNumber}");
            bool any = false;
            foreach (Shipment shipment in _shipments)
                if (shipment != null) { any = true; shipment.PrintShipment(); Console.WriteLine("------------------------------------------"); }
            if (!any) Console.WriteLine("No shipments available.");
        }

        // Assignment 04: loop through stored shipments using ITrackable.
        public void PrintTrackingStatuses()
        {
            foreach (Shipment shipment in _shipments)
                if (shipment is ITrackable trackable)
                    Console.WriteLine(trackable.GetTrackingStatus());
        }
    }

    public static class DeliveryHelper
    {
        public static void PrintShipmentDetails(Shipment shipment)
        {
            if (shipment == null) { Console.WriteLine("Shipment is null."); return; }
            shipment.PrintShipment();
        }
    }

    internal class Program
    {
        private static void Main()
        {
            Driver driver = new Driver(1, "Ahmed Mohamed", "01000000000");
            DeliveryCenter center = new DeliveryCenter("Main Delivery Center") { Driver = driver };

            DeliveryAddress address1 = new DeliveryAddress("Cairo", "Tahrir Street", 15);
            DeliveryAddress address2 = new DeliveryAddress("Giza", "Nile Street", 10);
            DeliveryAddress address3 = new DeliveryAddress("Berlin", "Main Street", 5);

            // Required sample data matches the assignment's expected output.
            StandardShipment standard = new StandardShipment("SH001", "Laptop", 3m, 80m, address1);
            ExpressShipment express = new ExpressShipment("SH002", "Mobile Phone", 2m, 60m, address2, 30m);
            InternationalShipment international = new InternationalShipment("SH003", "Television", 8m, 120m, address3, "Germany", 100m);

            center.AddShipment(standard);
            center.AddShipment(express);
            center.AddShipment(international);

            // a-e: create three shipment types, add them and print their details.
            center.PrintAllShipments();

            DeliveryReport report = new DeliveryReport();
            Console.WriteLine("\n==========================================");
            Console.WriteLine("Tracking Status");
            Console.WriteLine("==========================================");
            // f: statuses are printed through the ITrackable interface.
            center.PrintTrackingStatuses();

            Console.WriteLine("\n==========================================");
            Console.WriteLine("Insurance");
            Console.WriteLine("==========================================");
            // g: insurance costs are printed through the IInsurable interface.
            Console.WriteLine($"Standard Shipment Insurance : {standard.CalculateInsurance():F2} EGP");
            Console.WriteLine($"Express Shipment Insurance : {express.CalculateInsurance():F2} EGP");
            Console.WriteLine($"International Shipment Insurance : {international.CalculateInsurance():F2} EGP");

            // h: store objects in ITrackable[] and demonstrate interface polymorphism.
            ITrackable[] trackableShipments = { standard, express, international };
            Console.WriteLine("\nTracking using ITrackable[]:");
            foreach (ITrackable item in trackableShipments) report.PrintShipment(item);

            // i: store objects in IInsurable[] and demonstrate interface polymorphism.
            IInsurable[] insurableShipments = { standard, express, international };
            Console.WriteLine("\nInsurance using IInsurable[]:");
            foreach (IInsurable item in insurableShipments) report.PrintInsurance(item);

            // Assignment 03 features are retained and demonstrated below.
            Console.WriteLine("\nPrinting Using DeliveryHelper...");
            DeliveryHelper.PrintShipmentDetails(standard);
            DeliveryHelper.PrintShipmentDetails(express);
            DeliveryHelper.PrintShipmentDetails(international);

            Console.WriteLine("\nUpdating Weight...");
            Console.WriteLine($"Original Weight: {standard.Weight} KG");
            standard.UpdateWeight(5m);
            Console.WriteLine($"Updated Weight: {standard.Weight} KG");
            standard.UpdateWeight(5m, 0.5m);
            Console.WriteLine($"Updated Weight After Packing: {standard.Weight} KG");

            Console.WriteLine("\nPrinting Using Shipment[]...");
            Shipment[] mixedShipments = { standard, express, international };
            foreach (Shipment shipment in mixedShipments) shipment.PrintShipment();

            CompletedShipment completed = new CompletedShipment("SH004", "Documents", 1m, 40m, address1);
            completed.PrintShipment();
            PriorityInternationalShipment priority = new PriorityInternationalShipment(
                "SH005", "Urgent Package", 4m, 90m, address3, "France", 75m);
            priority.GenerateCustomsReport();

            Console.WriteLine("\n==========================================");
            Console.WriteLine("Interface Polymorphism Demonstrated Successfully.");
            Console.WriteLine("==========================================");
        }
    }
}
