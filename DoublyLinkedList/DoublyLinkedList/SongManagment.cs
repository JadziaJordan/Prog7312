using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace DoublyLinkedList
{
    public class SongManagment<T>
    {
        //Node<T> is kinda like saying string name but obvs its node and name 
        private Node<T> head;
        private Node<T> tail;
        private int count = 0;
        private int currentIndex;
       
        public int Count => count; // Read-only property for external access


        public void Add(T data)
        {
            var newNode = new Node<T>(data);
            if (head == null)
            {
                head = tail = newNode;
            }
            else
            {
                tail.Next = newNode;
                newNode.Prev = tail;
                tail = newNode;
            }
            count++;
        }

        public T GetHead()
        {
            if (head != null)
            {
                return head.Data;
            }
            else
            {
                return default(T); // returns null for reference types
            }
        }


        public T Skip(string audio)
        {
            var current = head;

            while (current != null)
            {
                if (current.Data.ToString() == audio)
                {
                    if (current.Next != null)
                        return current.Next.Data; 
                    else
                        return default(T); // No next node to skip to
                }else
                    current = current.Next;
            }

            return default(T); 
        }

        public T Previous(string audio)
        {
            var current = head;

            while (current != null)
            {
                if (current.Data.ToString() == audio)
                {
                    if (current.Prev != null)
                        return current.Prev.Data;
                    else
                        return default(T); // No next node to skip to
                }
                else
                    current = current.Next;
            }

            return default(T);
        }


        public List<T> GetAll()
        {
            var result = new List<T>();
            var current = head;
            while (current != null)
            {
                result.Add(current.Data);
                current = current.Next;
            }
            return result;
        }



    }
}
