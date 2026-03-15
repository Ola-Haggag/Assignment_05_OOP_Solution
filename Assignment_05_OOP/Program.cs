namespace Assignment_05_OOP
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Part 01 Q1
            //An interface defines a contract that a class must follow
            //It specifies what a class can do, not how it does it

            //We use interfaces instead of depending directly on concrete classes
            //to make the system more flexible and loosely coupled

            // 3 benefits :Enable polymorphism without inheritance , Remove tight coupling between classes
            //             Enable multiple inheritance of behavior
            #endregion

            #region Part 01 Q2
            //a) 
            // both interfaces define a method called Greet()
            // translator class implements one greet method
            // so the same implementation is used for both interfaces

            //b)use explicit interface implementation so each interface has its own implementation

            //c)
            //No we cannot call translator Greet() directly because the methods are implemented explicitly
            //we must call them through the interface reference

            //IEnglishSpeaker English = new Translator();
            //English.Greet();
            //IArabicSpeaker Arabic = new Translator();
            //Arabic.Greet();
            #endregion

            #region Part 01 Q3
            //shallow copy copies the object but copies references for reference-type fields
            //deep copy copies the object and all nested objects, creating fully independent duplicates

            // when to use each:
            // shallow copy: when object contain value types or when sharing referenced objects is acceptable
            // Deep copy: Use when you need two completely independent objects and changes in one should not affect the other

            // Risk of using a Shallow Copy:
            //both the original and the copied object will share the same referenced object , Any change made through one object will affect the other
            #endregion

            #region Part 01 Q4
            //output  : Dev - Testing
            //           QA - Testing

            //shallowcopy uses memberwiseclone which copies the object 
            //but keeps the same reference for reference types

            //When e2.Title changes to QA, it affects only e2

            //But Dept is a reference type,
            // So both e1 and e2 reference the same Department object
            // when e2.Dept.Name changes to Testing, it also changes for e1
            #endregion

            #region Part 02
            Cinema c = new Cinema();
            c.Open();
            StandardTicket standard = new StandardTicket
            {
                id = 1,
                MovieName = "Inception",
                Price = 120,
                Seat  = "A5"
            };
            VIPTicket vip = new VIPTicket
            {
                id = 2,
                MovieName = "Avengers",
                LoungeAccess = true,
                Price = 200,
                fee = 10
            };
            IMAXTicket max = new IMAXTicket
            {
                id = 3,
                MovieName = "Dune",
                Price = 180,
                Is3D = true,
            };
            standard.book();
            vip.book();
            max.book();

            c.AddTicket(standard);
            c.AddTicket(vip);
            c.AddTicket(max);

            Console.WriteLine("--- All Tickets ---");
            c.PrintAllTickets();

            Console.WriteLine("--- Clone Test ---");
            VIPTicket clone = (VIPTicket)vip.Clone();
            clone.MovieName = "Interstellar";
            Console.Write("Original: ");
            vip.Print();
            Console.Write("clone: ");
            clone.Print();

            Console.WriteLine("--- After Cancellation ---");
            standard.cancel();
            standard.Print();
            
            Console.WriteLine("--- BookingHelper PrintAll ---");
            IPrintable[] arr = {standard , vip , max };
            BookingHelper.PrintAll(arr);

            c.Close();
            #endregion
        }
    }

    #region Part 01 Q2 b)
//    interface IEnglishSpeaker
//    {
//        void Greet();
//    }
//    interface IArabicSpeaker
//    {
//        void Greet();
//    }
//    class Translator : IEnglishSpeaker, IArabicSpeaker
//{
//    void IEnglishSpeaker.Greet()
//    {
//        Console.WriteLine("Hello");
//    }

//    void IArabicSpeaker.Greet()
//    {
//        Console.WriteLine("Ahlan");
//    }
//   }
    #endregion
}
