namespace GarbageCollection
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Play Test");

            using (Play play = new Play(
                "Hamlet",
                "William Shakespeare",
                "Tragedy",
                1601))
            {
                play.PrintInfo();
                Console.WriteLine("Play age: " + play.GetAge() + " years");
            }

            Console.WriteLine();
            Console.WriteLine("Store Test");

            Store store = new Store(
                "Daily Market",
                "12 Main Street",
                StoreType.Grocery);

            store.PrintInfo();

            store.ChangeAddress("25 Sunset Boulevard");
            store.PrintInfo();

            store.Dispose();

            Console.WriteLine();
            Console.WriteLine("Garbage Collector Test");

            CreateTempObjects();

            // Force GC
            GC.Collect();
            GC.WaitForPendingFinalizers();
            GC.Collect();

            Console.WriteLine("GC executed.");

            Console.WriteLine("\nPress any key...");
            Console.ReadKey();
        }

        static void CreateTempObjects()
        {
            Play play = new Play(
                "Death of a Salesman",
                "Arthur Miller",
                "Drama",
                1949);

            Store store = new Store(
                "Shoe Corner",
                "5 Sunset Blvd",
                StoreType.Footwear);

            play.PrintInfo();
            store.PrintInfo();
        }
    }
}
