using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GarbageCollection
{
    public enum StoreType
    {
        Grocery,
        Household,
        Clothing,
        Footwear
    }

    public class Store : IDisposable
    {
        private bool disposed = false;

        public string Name { get; set; }
        public string Address { get; set; }
        public StoreType Type { get; set; }

        public Store(string name, string address, StoreType type)
        {
            Name = name;
            Address = address;
            Type = type;
        }

        public void PrintInfo()
        {
            CheckDisposed();
            Console.WriteLine($"Store: {Name}, Address: {Address}, Type: {Type}");
        }

        public void ChangeAddress(string newAddress)
        {
            CheckDisposed();
            Address = newAddress;
        }

        // IDisposable
        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            if (disposed) return;

            if (disposing)
            {
                Name = null;
                Address = null;
            }

            disposed = true;
        }

        // Destructor
        ~Store()
        {
            Console.WriteLine("Store object finalized (GC collected)");
            Dispose(false);
        }

        private void CheckDisposed()
        {
            if (disposed)
                throw new ObjectDisposedException(nameof(Store));
        }
    }
}
