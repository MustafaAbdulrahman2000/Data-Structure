using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace LinearDataStructures
{
    public class MyQueue
    {
        // Fields and Constants 
        private const int MAXSIZE = 100;
        private int _size;
        private int _length;
        private int _front;
        private int _rear;
        private int[] _elements;

        // Methods
        public MyQueue(int size)
        {
            // Validation
            if (size < 0 || size > Int32.MaxValue)
            {
                this._size = MAXSIZE;
            }
            else
            {
                this._size = size;
            }

            // Initialization
            this._elements = new int[this._size];
            this._front = 0;
            this._rear = this._size - 1;
            this._length = 0;

        }

        public bool IsEmpty() => this._length == 0;
        public bool IsFull() => this._length == this._size;
        public int GetSize() => this._length;
        public int GetFront() => this._elements[this._front];
        public int GetRear() => this._elements[this._rear];


        public void Enqueue(int element)
        {
            if (this.IsFull())
            {
                Console.WriteLine("The queue is full, can't add new element");
            }
            else
            {
                this._rear = (this._rear + 1) % this._size;
                this._elements[this._rear] = element;
                this._length++;
            }
        }
        public void Dequeue()
        { 
            if (IsEmpty())
            {
                Console.WriteLine("The queue is empty, can't delete any elements");
            }
            else
            {
                this._front = (this._front + 1) % this._size;
                this._length--;
            }

        }
        public void Print()
        {
            Console.Write("The queue elements : ");
            
            for (int i = this._front; i != this._rear; i=(i+1)%this._size)
                Console.Write(this._elements[i] + " ");

            Console.Write(this.GetRear());
            Console.WriteLine("");
        }

    }
}
