using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LinearDataStructures
{
    public class MyLinkedList
    {
        // Nested types
        private class node
        {
            internal int element;
            internal node next;

            public node(int value)
            {
                element = value;
                next = null;
            }
        }

        // Fields and Constants
        private int _length;
        private node _head;
        private node _tail;

        // Methods
        public MyLinkedList()
        {
            this._length = 0;
            this._tail = this._head = null;
        }

        public bool IsEmpty() => this._length == 0;
        public int GetSize() => this._length;
        public int GetHead() => this._head.element;
        public int GetTail() => this._tail.element;

        public void AddFirst(int element)
        {
            if (this.IsEmpty())
            {
                this._head = new node(element);
                this._tail = this._head;
            }
            else
            {
                node newnode = new node(element);
                newnode.next = this._head;
                this._head = newnode;
            }

            this._length++;
        }
        public void AddLast(int element)
        {
            if (this.IsEmpty())
            {
                this._tail = new node(element);
                this._head = this._tail; 
            }
            else
            {
                node newnode = new node(element);
                this._tail.next = newnode;
                this._tail = newnode;
            }

            this._length++;
        }
        public void AddAt(int element, int position)
        {
            if (position < 0 || position > this._length)
            {
                Console.WriteLine("Out of range");
            }
            else if (position == 0)
            {
                this.AddFirst(element);
            }
            else if (position == this._length - 1)
            {
                this.AddLast(element);
            }
            else
            {
                node newnode = new node(element);
                node Temp = this._head;
                int counter = 0;

                for (int i = 1; i < position; ++i)
                    Temp = Temp.next;

                newnode.next = Temp.next;
                Temp.next = newnode;

                this._length++;
            }
        }
        public void RemoveFirst()
        {
            if (this.IsEmpty())
            {
                Console.WriteLine("The linked list is empty, can't delete any elements");
                return;
            }
            else if (this._length == 1)
            {
                this._head = this._tail = null;
            }
            else
            {
                node Temp = this._head;
                this._head = this._head.next;
                Temp.next = null;
            }
            this._length--;
        }
        public void RemoveLast()
        {
            if (this.IsEmpty())
            {
                Console.WriteLine("The linked list is empty, can't delete any elements");
                return;
            }
            else if (this._length == 1)
            {
                this._head = this._tail = null;
            }
            else
            {
                node Temp = this._head;
                while(Temp.next != this._tail)
                {
                    Temp = Temp.next;
                }
                Temp.next = null;
                this._tail = Temp;
            }
            this._length--;
        }
        public void RemoveAt(int position)
        {
            if (position < 0 || position >= this._length - 1)
            {
                Console.WriteLine("Out of range");
                return;
            }
            if (this.IsEmpty())
            {
                Console.WriteLine("The linked list is empty, can't delete any elements");
                return;
            }
            else if (position == 0)
            {
                this.RemoveFirst();
            }
            else if (position == this._length - 1)
            {
                this.RemoveLast();
            }
            else
            {
                node Temp1 = this._head.next;
                node Temp2 = this._head;
                for (int i = 1; i < position; ++i)
                {
                    Temp1 = Temp1.next;
                    Temp2 = Temp2.next;
                }
                Temp2.next = Temp1.next;
                Temp1.next = null;
                this._length--;
            }
        }
        public int Search(int element)
        {
            int position = 0;
            node Temp = this._head;

            while (Temp != null)
            {
                if (Temp.element == element)
                    return position;

                position++;
                Temp = Temp.next;
            }
            return -1;
        }
        public void Print()
        {
            Console.Write("Linked List elements :");

            node Temp = this._head;
            while(Temp != null)
            {
                Console.Write($"{Temp.element} ");
                Temp = Temp.next;
            }

            Console.WriteLine("");
        }
    }


}
