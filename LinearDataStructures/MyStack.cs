using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LinearDataStructures
{
    public class MyStack
    {
        // Constants and Fields
        private const int MAXSIZE = 100;
        private int _size;
        private int _top;
        private int _lenght;
        private int[] _elements;

        public MyStack(int size)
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
            this._lenght = 0;
            this._top = -1;
        }

        public bool IsEmpty() => this._lenght == 0;
        public bool IsFull() => this._lenght == this._size;
        public int GetTop() => this._elements[this._top];
        public int GetSize() => this._lenght;


        public void Push(int element)
        {
            if (this.IsFull())
            {
                Console.WriteLine("The stack is full, can't add new element");
            }
            else
            {
                this._top++;
                this._elements[this._top] = element;
                this._lenght++;
            }
        }
        public void Pop()
        {
            if (this.IsEmpty())
            {
                Console.WriteLine("The stack is empty, can't delete any elements");
            }
            else
            {
                this._top--;
                this._lenght--;
            }
        }
        public void Print()
        {
            Console.Write("The Stack Elements : ");

            for (int i = 0; i < this._lenght; ++i)
                Console.Write(this._elements[i] + " ");

            Console.WriteLine("");
        }
    }
}
