using Microsoft.Win32.SafeHandles;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace GC
{
    class FileConnection
    {
        private StreamWriter _writer;
        public FileConnection(string path)
        {
            _writer = new StreamWriter(path);
        }
        public void Write(string text)
        {
            _writer.Write(text);
        }
        ~FileConnection() { 
            _writer.Close();
        }
    }
    class FileConnectionDispose:IDisposable
    {
        private StreamWriter _writer;
        public FileConnectionDispose(string path)
        {
            _writer = new StreamWriter(path);
        }
        public void Write(string text)
        {
            _writer.Write(text);
        }
        public void Dispose() { 
            _writer.Close();    
        }

    }
    internal class Program
    {
        public static void CreateConnection()
        {
            FileConnection conn = new FileConnection("file.txt");
            conn.Write("text file");
            // here we provide a destructor that runs some logic before deleting the object (conn)

            // Called when GC deletes it
        }
        public static void DisposeCreateConnection() { 
            // I don't want to wait for the GC to delete the object so that we return the file to the os 
            // As soon as I'm done with the file I want the file to be returned

            // Implement the IDisposable Interface
            using (var conn = new FileConnectionDispose("file.txt"))
            {
                conn.Write("Some text");
            } // Calls here



        }
        public static void DoWork()
        {
            using var conn = new FileConnectionDispose("file.txt");


        }// Calls After DoWork method
        static void Main(string[] args)
        {
            StreamWriter s = new StreamWriter("file.txt");
            // You have to remember to close the file
            // After some time, So the resource is returned to the os.So, it's available to any other process that needs it
            s.Close();
        }
    }
}
