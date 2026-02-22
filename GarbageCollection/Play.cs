using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GarbageCollection
{
    public class Play : IDisposable
    {
        private bool disposed = false;

        public string Title { get; set; }
        public string AuthorFullName { get; set; }
        public string Genre { get; set; }
        public int Year { get; set; }

        public Play(string title, string author, string genre, int year)
        {
            Title = title;
            AuthorFullName = author;
            Genre = genre;
            Year = year;
        }

        public void PrintInfo()
        {
            CheckDisposed();
            Console.WriteLine($"Play: {Title}, Author: {AuthorFullName}, Genre: {Genre}, Year: {Year}");
        }

        public int GetAge()
        {
            CheckDisposed();
            return DateTime.Now.Year - Year;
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
                // Free managed resources
                Title = null;
                AuthorFullName = null;
                Genre = null;
            }

            disposed = true;
        }

        // Destructor
        ~Play()
        {
            Console.WriteLine("Play object finalized (GC collected)");
            Dispose(false);
        }

        private void CheckDisposed()
        {
            if (disposed)
                throw new ObjectDisposedException(nameof(Play));
        }
    }
}
