using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dictionaries
{
   
        public class SmartDictionary<TKey, TValue>
        {
        //list of the pairs
            private List<KeyValuePair<TKey, TValue>> items = new List<KeyValuePair<TKey, TValue>>();

            // find then  Add key-value pair
            public void Add(TKey key, TValue value)
            {
                if (ContainsKey(key))
                    throw new ArgumentException("Key already exists.");

                items.Add(new KeyValuePair<TKey, TValue>(key, value));
            }

            // ✅ Update existing key with new value
            public void Update(TKey key, TValue value)
            {
                for (int i = 0; i < items.Count; i++)
                {
                    if (items[i].Key.Equals(key))
                    {
                        items[i] = new KeyValuePair<TKey, TValue>(key, value);
                        return;
                    }
                }

                throw new KeyNotFoundException("Key not found.");
            }

            // ✅ Remove key-value pair
            public void Remove(TKey key)
            {
                items.RemoveAll(kvp => kvp.Key.Equals(key));
            }

            // ✅ Check if key exists
            public bool ContainsKey(TKey key)
            {
                foreach (var kvp in items)
                {
                    if (kvp.Key.Equals(key))
                        return true;
                }

                return false;
            }

            // ✅ Get value by key
            public TValue Get(TKey key)
            {
                foreach (var kvp in items)
                {
                    if (kvp.Key.Equals(key))
                        return kvp.Value;
                }

                throw new KeyNotFoundException("Key not found.");
            }

            // ✅ Get all key-value pairs
            public List<KeyValuePair<TKey, TValue>> GetAll()
            {
                return new List<KeyValuePair<TKey, TValue>>(items);
            }
        }


 }

