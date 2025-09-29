using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BinarySearchTree
{
    public class BST
    {
        // Node structure
        public class node
        {
            internal int element;
            internal node left;
            internal node right;

            internal node(int element)
            {
                this.element = element;
                this.left = null;
                this.right = null;
            }
        }

        // Fields and Constants
        private node _root;
        private int _length;

        // Methods
        public BST()
        {
            this._root = null;
            this._length = 0;
        }

        public bool IsEmpty() => this._root == null;
        public int GetSize() => this._length;
        public int GetRoot() => this._root.element;
        public node Root() => this._root;

        public void Add(int element)
        {

            //  Empty tree case
            if (this.IsEmpty())
            {
                node newnode = new node(element);
                this._root = newnode;
            }
            // Full tree case
            else
            {
                node _current = this._root;
                node _previous = null;    

                while(_current != null)
                {
                    _previous = _current;

                    if (_current.element == element)
                    {
                        Console.WriteLine("This element is already existing in the tree");
                        return;
                    }
                    else if (_current.element > element)
                    {
                        _current = _current.left;
                    }
                    else
                    {
                        _current = _current.right;
                    }
                }

                _current = new node(element); 
           
                if (_previous.element > element)
                {
                    _previous.left = _current;
                }
                else
                {
                    _previous.right = _current;
                }

                

            }
            this._length++;
        }
        public void Remove(int element)
        {
            if (this.IsEmpty())
            {
                Console.WriteLine("The tree is empty, can't delete any elements");
                return;
            }
            if (Search(this._root, element) == true)
            {
                if (this._length == 1 )
                {
                    this._root = null;
                }
                else 
                {
                    node _temp = this._root;
                    node _previous = null;

                    while (_temp.element != element)
                    {
                        _previous = _temp;

                        if (_temp.element > element)
                        { _temp = _temp.left; }
                        else
                        { _temp = _temp.right; }
                    }
                    if (_temp.left == null && _temp.right == null)
                    {
                        if (_previous.element > _temp.element)
                            _previous.left = null;
                        else
                            _previous.right = null;
                    }
                    else if (_temp.left == null && _temp.right != null)
                    {
                        if (_previous.element > _temp.element)
                        {
                            _previous.left = _temp.right;
                        }
                        else
                        {
                            _previous.right = _temp.right;
                        }
                        _temp.right = null;
                    }
                    else if (_temp.left != null && _temp.right == null)
                    {
                        if (_previous.element > _temp.element)
                        {
                            _previous.left = _temp.left;
                        }
                        else
                        {
                            _previous.right = _temp.left;
                        }
                        _temp.left = null;
                    }
                    else
                    {
                        node _current = _temp.left;
                        node _before = null;

                        while (_current.right != null)
                        {
                            _before = _current;
                            _current = _current.right;
                        }

                        _temp.element = _current.element;

                        if (_before == null)
                            _temp.left = _current.left;
                        else
                            _before.right = _current.left;
                    }

                    this._length--;




                }
            }
        }
        public bool Search(node Temp, int element)
        {

            if (Temp == null)
                return false;
            if (Temp.element == element)
                return true;
            if (Temp.element > element)
                return Search(Temp.left, element);
            else
                return Search(Temp.right, element);

        }
        public void Print(node Temp)
        {
            if (Temp != null)
            {

                Print(Temp.left);
                Console.Write(Temp.element + " ");
                Print(Temp.right);

            }
        }


    }
}