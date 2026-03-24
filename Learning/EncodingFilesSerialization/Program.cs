using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;
using System.Text.Json;
using System.Text.Json.Serialization.Metadata;
using System.Net.NetworkInformation;
using System.Runtime.Serialization.Formatters.Binary;
using System.Drawing;

namespace EncodingFilesSerialization
{
    //[Serializable] // MetaData for the Player Type -> Note: It's need for older serialization
    public struct Player
    {
        public int ID { get; set; }
        public string Name { get; set; }  
        public int Level { get; set; }

        public override string ToString() => $"ID: {ID},PlayerName: {Name},Level: {Level}";

    }
    internal class Program
    {
        static void Next()
        {
            Console.ReadKey();
            Console.Clear();
        }
        static void Encode()
        {
            // Good Read -> https://learn.microsoft.com/en-us/dotnet/standard/base-types/character-encoding-introduction

            // Why Works? string here can represent Unicode using UTF-16
            string unicodeString = "This string contains the unicode character Pi (\u03a0)";

            PrintChars(unicodeString);
            PrintChars("Hello");
            PrintChars("你好");
            PrintChars("🐂");

            // Using GetBytes 
            Console.WriteLine($"Using UTF8.GetBytes(\"{unicodeString}\")");
            var stringAsBytes = Encoding.UTF8.GetBytes(unicodeString); // How UTF8 Represent it
            foreach (char c in stringAsBytes)
            {
                Console.WriteLine($"{c}:{(byte)c}"); // Each byte display
            }

            Console.WriteLine($"Using UTF8.GetString(\"{unicodeString}\") on Bytes above");
            var unicodeBack = Encoding.UTF8.GetString(stringAsBytes);
            int k = 0;
            foreach (var c in unicodeBack)
            {
                Console.WriteLine($"{k++}: {c}");
            }

            Next();

            void PrintChars(string s)
            {
                Console.WriteLine($"\"{s}\".Length = {s.Length}");
                for (int i = 0; i < s.Length; i++)
                {
                    Console.WriteLine($"s[{i}] = '{s[i]}' ('\\u{(int)s[i]:x4}')");
                }
                Console.WriteLine();
            }
        }
        static void Literals()
        {
            int decimalNum = 1_234_567;
            int hexNum = 0xAD_BE_EF;
            int binaryNum = 0b1010_1101_1110;

            long longNum = 1234567890L;
            ulong ulongNum = 1234567890UL;
            float floatNum = 3.14F;
            double doubleNum = 2.71828;
            decimal decimalValue = 3.1415M;

            // Characters
            char simpleChar = 'A';
            char unicodeChar = '\u03A9';
            char escapedChar = '\n';

            // Strings
            string normalString = "Hello\nWorld";
            string verbatimString = @"Hello
                                    World";

        }

        static void FilesDirectoryDrive()

        {
            // I don't want to show every thing here but here the important classes

            // Static File Class
            // works with files - Limited write and read operation -> Functional
            string filePath = @"d:\Test.txt";
            File.WriteAllText(filePath, "Some Text Content"); // UTF-8 Encoding by default
            // More Static There

            // Fileinfo Class 
            // Same Like File Class But Stores the state of that file -> OOP
            FileInfo myFile = new FileInfo(filePath);
            myFile.Open(FileMode.OpenOrCreate).Close(); // Return FileStream Object we have to close


            // Static Directory Class
            // Works with Directorys as static methods

            Directory.CreateDirectory(@"d:\DirNew");
            Console.WriteLine(Directory.GetCreationTime(@"d:\DirNew"));

            // DirectoryInfo Class
            // Same Like Directory Class But Stores the state of that Directory


            // DriveInfo Class
            // Self Explanatory
            var myDDrive = new DriveInfo("D");
            Console.WriteLine(myDDrive.Name); // D:\

            Next();
        }
        static void StreamIO()
        {
            // Class FileStream
            string filePath = @"d:\Test.txt";
            var sw = new FileStream(filePath, FileMode.OpenOrCreate, FileAccess.ReadWrite);
            var bytes = Encoding.ASCII.GetBytes("Hello World"); // Raw Bytes
            sw.Write(bytes,0,bytes.Length);
            sw.Close();

            // Open Again to read
            var swr = new FileStream(filePath, FileMode.Open,FileAccess.Read);
            swr.Read(bytes,0,bytes.Length);

            foreach(var bb in bytes)
                Console.WriteLine($"{bb} => As ASCII Char('{(char)bb}')");

            swr.Close();


            Next();
            // Low-Level Raw IO -> Used in anything that is not text => Photos Formats - Sounds - Data Bundles - Etc
        }
        static void TextStreamIO()
        {
            string filePath = @"d:\Test.txt";
            var fi = new FileInfo(filePath);    
            using (var fileWriter = new StreamWriter(filePath))
            {
                fileWriter.WriteLine("Hello World");
            }  // fileWriter.Close();

            using (var fileReader = new StreamReader(filePath))
            {
                string line = fileReader.ReadLine();
                Console.WriteLine("Some Text ");
            }

            using (var fiw = fi.AppendText()) // Use any method (static or non-static) that returns StreamReader or StreamWriter Object <- This is what you use for text
            {
                fiw.WriteLine("New Line Here");
            } // Always close the file when done

            Next();
        }
        static void BinaryStreamIO()
        {
            string filePath = @"d:\Test.bin";
            // Simply Copy everything we have in Memory to Disk -> Performance
            // dumping structured memory to disk.

            var player = new Player { ID = 1000, Name = "Amr", Level = 100 };
            using (var bw = new BinaryWriter(new FileStream(filePath, FileMode.OpenOrCreate,FileAccess.Write)))
            {
                bw.Write(true); // here it's 00000001
                bw.Write(false); // 00000000
                bw.Write(10); // 0000[00000010] 32-bit
                bw.Write('A'); // 00 41
            }

            // Let's Read Now
            using (var br = new BinaryReader(new FileStream(filePath, FileMode.Open, FileAccess.Read)))
            {
                Console.WriteLine(br.ReadBoolean()); // True
                Console.WriteLine(br.ReadBoolean()); // False
                Console.WriteLine(br.ReadInt32()); // 10
                Console.WriteLine(br.ReadChar()); // 'A'
            }
            Next();
        }


        static void BinarySerialization()
        {
            // Class BinaryFormatter 
            // The Old Way - Security Flaws - 
            // It does what Json does but in a different format that could only be used in c# programs 

            // XMl And Json Solves this and become the main formats that we use everywhere now
        }

        static void Json()
        {
            // Using Text.JsonSerializer -> Modern .Net Json - Manually Add References it needs Or Just Go .Net Core 
            var playerInMemory = new Player { ID = 1000, Name ="Amr",Level = 100 };
            string playerInJson;
            using (var stream = new StreamWriter(@"D:\Player.json"))
            {
                var options = new JsonSerializerOptions { WriteIndented = true};
                playerInJson = JsonSerializer.Serialize<Player>(playerInMemory,options);
                Console.WriteLine(playerInJson); // To Console
                Console.WriteLine(ser(playerInMemory)); // My Own To Console
                stream.WriteLine(playerInJson); // To File
            }

            // reading
            using (var stream = new FileStream(@"D:\Player.json",FileMode.Open))
            {
                // It Reads Correctly even if you played with the string json -> There is options you can specify
                Player playerInMemoryFromJson = JsonSerializer.Deserialize<Player>(stream);
                Console.WriteLine(playerInMemoryFromJson );
            }
            Next();
            // Reflection -> You can ask the runtime for information about the object
            // This is what I could do on my own Using GetType(); Didn't really got that deep in it
            // Issues: Handling Object referencing Objects (Graph Traversal)
            // Different Types: String with "" Any Enumerable in [,,] and Null and More
            // Loop Through Fields and Properties Also
            string ser<TValue>(TValue obj)
            {
                var objectType = obj.GetType();
                var fields = objectType.GetProperties();

                var sb = new StringBuilder("{\n");
                int i = 0;
                foreach ( var field in fields )
                {
                    var fieldValue = field.GetValue(obj);
                    sb.Append($"  \"{field.Name}\":{fieldValue}");
                    if(i++ < fields.Length - 1)
                    {
                        sb.Append(",\n");
                    }
                    else
                    {
                        sb.Append("\n");
                    }
                }
                sb.Append("}");
                return sb.ToString();
            }
        }

        static void Xml()
        {
            var playerInMemory = new Player { ID = 1000, Name ="Amr",Level = 100 };
            var xmlSer = new XmlSerializer(typeof(Player));
            var file = new FileInfo(@"D:\Player.xml");
            using (var stream = file.Create())
            {
                xmlSer.Serialize(stream, playerInMemory);
            } 
            using (var stream = file.OpenText())
            {
                var playerBackInMemory = (Player)xmlSer.Deserialize(stream);
                Console.WriteLine(playerBackInMemory);
            }

        }

        static void Main(string[] args)
        {

            Encode();
            Literals();
            FilesDirectoryDrive();
            StreamIO();
            TextStreamIO();
            BinaryStreamIO();
            BinarySerialization();
            Json();
            Xml();
        }


    }
} 