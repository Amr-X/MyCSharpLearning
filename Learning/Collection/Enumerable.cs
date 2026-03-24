using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Threading.Tasks;

namespace CollectionExample
{
    internal class MyStringCollection : ICollection<string>
    {

        // It's just a wrap around List
        // But Hey, You can define your own logic
        // Maybe you want to use primitive array and you manage it like how List manages Array? Growing when full or,shrink when low, and so own
        // Maybe add another type of collectoin to this and manages them the way you want?
        // Maybe a list of strings that only begin with 'a'?
        // Do whatever Ignore this simple example
        // Benefits? Now MyStringCollection behaves as a Collection ( Adding(Collection Initialization) - CLear - Contains - Copy to - Remove )
        // And also as a Enumerable<T> ( GetEnumerator ) - Don't forget Enumerable ( GetEnumerator ) That works with foreach loop now
        List<string> _myList;

        public MyStringCollection()
        {
            _myList = new List<string>();
        }


        // ICollection<T>
        public int Count => _myList.Count;

        public bool IsReadOnly => false;

        public void Add(string item)
        {
            // Any logic here
            _myList.Add(item);
        }

        public void Clear() => _myList.Clear();
        public bool Contains(string item) => _myList.Contains(item);
        public void CopyTo(string[] array, int arrayIndex) => _myList.CopyTo(array, arrayIndex);  
        public bool Remove(string item) => _myList.Remove(item);


        // IEnumerable<T>
        public IEnumerator<string> GetEnumerator()
        {
            return _myList.GetEnumerator();    
        }

        // IEnumerable
        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

        // Adding our own methods here -> Just using extension method
        public List<string> FindALl(Predicate<string> match)
        {
            // return _myList.FindALl(match);  
            // Or I can loop and do it manually -> Again my own logic the way I want

            List<string> l = new List<string>();
            for (int i = 0; i < _myList.Count; i++)
            {
                if (match(_myList[i])) l.Add(_myList[i]);
            }
            return l;
        }
    
    }
}
