using System;
using System.Collections.Generic;
using System.Data.Common;
using System.IO.IsolatedStorage;
using System.Linq;
using System.Linq.Expressions;
using System.Runtime.CompilerServices;
using System.Security.Policy;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace GenericClassWithArrays
{
    internal class DataBase<TKey,TValue>
    {

        private TKey[] _keys;
        private TValue[] _values;
        private int _index;

        private bool IsFull => _index == _keys.Length;
        private bool IsEmpty => _index == 0;
        

        public DataBase(int size = 1)
        {
            _keys = new TKey[size];
            _values = new TValue[size];
            _index = 0;
        }
        public int Count() => _index;
        private void Remove(int index)
        {
            for(int i = index+1; i < _keys.Length; i++)
                _keys[i-1] = _keys[i];

            for(int i = index+1; i < _values.Length; i++)
                _values[i-1] = _values[i];

            _index--;
        }
        private void Grow(int newSize)
        {
            TKey[] newKeys = new TKey[newSize];
            _keys.CopyTo(newKeys, 0);
            _keys = newKeys;

            TValue[] newValues = new TValue[newSize];
            _values.CopyTo(newValues, 0);
            _values = newValues;
        }
        private void Shrink(int newSize)
        {
            // Can't do it with .CopyTo or .Clone
            // Manual
            TKey[] newKeys = new TKey[newSize];
            TValue[] newValues = new TValue[newSize];   
            for (int i = 0; i < _index; i++)
            {
                newKeys[i] = _keys[i];
                newValues[i] = _values[i];
            }
        }
        private void Resize(int newSize)
        {
            if(newSize >= _keys.Length)
            {
                Grow(newSize);
            }
            else
            {
                Shrink(newSize);
            }
        }

        public void Add(TKey key, TValue value)
        {
            if (IsFull)
            {
                Resize(2 * _keys.Length);
            }
            _keys[_index] = key;
            _values[_index] = value;
            _index++;
        }
        public bool Remove(TKey key)
        {
            if (IsEmpty)
            {
                Console.WriteLine("Can't remove from empty array.");
                return false;
            }
            int index = Array.IndexOf(_keys, key);
            if (index == -1)
            {
                Console.WriteLine("Key is not found");
                return false;
            }
            Remove(index);

            if (_index <= _keys.Length / 4)
                Resize(_keys.Length / 2);
            return true;
        }
        public bool TryGetValue(TKey key, out TValue value)
        {
            int index = Array.IndexOf(_keys, key);
            if (index == -1)
            {
                value = default; // 0 or null 
                return false;
            }
            value = _values[index];
            return true;
        }
        public void ViewInfo() {

            for (int i = 0; i < _index; i++)
                Console.WriteLine($"{_keys[i]} : {_values[i]}"); 
        }

    }

    internal class Program
    {

        static void Swap<Type>(ref Type a,ref Type b)
        {
            Type temp = a;
            a = b;
            b = temp;
        }
        static void Main(string[] args)
        {
            DataBase<string, int> db = new DataBase<string, int> { };
            db.Add("a", 1);
            db.Add("b", 2);
            db.Add("c", 3);
            db.Add("d", 4);
            db.Add("e", 5);
            db.ViewInfo();
            Console.WriteLine();

            db.Remove("b");
            db.ViewInfo();
            Console.WriteLine();

            db.TryGetValue("e",out int value);
            Console.WriteLine(value);

            db.TryGetValue("b", out value);
            Console.WriteLine(value); // Doesn't exist - So how the method is reposible for the value to be given? It's default -> 0 in this case
            Console.WriteLine();

            db.Remove("b");
            db.Remove("c");
            db.Remove("d");
            db.Remove("e");
            db.Remove("e");
            db.ViewInfo();
            Console.WriteLine(db.Count());
            Console.WriteLine();


            var arr = new string[] { "a", "b", "c" };
            Swap(ref arr[1],ref arr[2]); // why the explicit ref? So That the caller knows this value might change

            foreach(var i in arr)
            {
                Console.WriteLine(i);
            }


        }
    }
}
