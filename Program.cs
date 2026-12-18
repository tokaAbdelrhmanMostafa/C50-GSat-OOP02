namespace C50_GSat_OOP02
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //) What is the difference between a class and a struct?
            //  class reference type , struct value type
            //Why are classes more suitable than structs for large application
            //class . it stores in heap
            //q2

            //a) Which class is the parent class? shipmet
            //) Which class is the child class? expressShipment
            //  c) What members are inherited by ExpressShipment? trackingcode
            //) Why is inheritance better than duplicating the same code in multiple class 
            // acurroding to solid write once use everywhere

            DeliveryCenter_Class deliveryCenter_Class01= new DeliveryCenter_Class();
            Console.WriteLine("Enter the center name");
            deliveryCenter_Class01.CenterName = Console.ReadLine();
            StandardShipment standardShipment01 = new StandardShipment( );
            ExpressShipment expressShipment01 = new ExpressShipment();
            InternationalShipment internationalShipment01 = new InternationalShipment();
            Console.WriteLine("enter shipment Description");
            string description = Console.ReadLine();

            Console.WriteLine("enter shipment weight");
            decimal weight = Convert.ToDecimal(Console.ReadLine());
            Console.WriteLine("enter shipment Delivery Free");
            decimal deliveryFree = Convert.ToDecimal(Console.ReadLine());
            Console.WriteLine("enter shipment Tracking Code");
            string trackingCode = Console.ReadLine();
            Shipment shipmet = new Shipment( trackingCode, description, weight, deliveryFree );
            deliveryCenter_Class01.AddShipment(shipmet);

            deliveryCenter_Class01.PrintShipment();
            standardShipment01.PrintShipment();
            expressShipment01.PrintShipment();
            internationalShipment01.PrintShipment();

        }
    }
}
