using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImplementationOfAVL
{
    internal class AVL
    {
        Node root;
        public AVL()
        {
            root = null;
        }

        public void Add(int data)
        {
            Node newNode = new Node(data);
            if (root == null)
            {
                root = newNode;
            }
            else { root = Insert(root, newNode); }
        }
        private Node Insert(Node r, Node n)
        {
            if (r == null)
            {
                r = n;
                return r;
            }
            else if (n.data < r.data)
            {
                r.left = Insert(r.left, n);
                r = CheckandBalance(r);
            }
            else
            {
                r.right = Insert(r.right, n);
                r = CheckandBalance(r);
            }
            return r;
        }
        private Node CheckandBalance(Node temp)
        {
            int d = difference(temp);
            if (d > 1)
            {
                if (difference(temp.left) > 0)
                {
                    temp = RotateLL(temp);
                }
                else
                {
                    temp = RotateLR(temp);
                }
            }
            else { 
            if (d< -1)
            {
                if (difference(temp.right) > 0)
                {
                    temp = RotateRL(temp);
                }
                else
                {
                    temp = RotateRR(temp);
                }
            }
            }
            return temp;
        }
        private int Depth(Node current)
        {
            int dep = 0;
            if (current != null)
            {
                int l=Depth(current.left);
                int r=Depth(current.right);
                int m= max(l,r);
                dep = m + 1;
            }
            return dep;
        }
        private int difference(Node current)
        {
            int l = Depth(current.left);
            int r = Depth(current.right);
            int diff = l - r;
            return diff;
        }
        private Node RotateRR(Node parent)
        {
            Node temp = parent.right;
            parent.right = temp.left;
            temp.left = parent;
            return temp;
        }
        private Node RotateLL(Node parent)
        {
            Node temp = parent.left;
            parent.left = temp.right;
            temp.right = parent;
            return temp;
        }
        private Node RotateLR(Node parent)
        {
            Node temp = parent.left;
            parent.left = RotateRR(temp);
            return RotateLL(parent);
        }
        private Node RotateRL(Node parent)
        {
            Node temp = parent.right;
            parent.right = RotateLL(temp);
            return RotateRR(parent);
        }
        private int max(int l,int r)
        {
            if (l > r)
                return l;
            else return r;
        }
        public void DisplayTree()
        {
            if (root == null)
            {
                Console.WriteLine("The tree is empty!");
                return;
            }
            Inorder(root);
            Console.WriteLine();
            Preorder(root);
            Console.WriteLine();
            Postorder(root);
            Console.WriteLine();
        }
        private void Inorder(Node r)
        {
            if (r != null)
            {
                Inorder(r.left);
                Console.Write(" " + r.data);
                Inorder(r.right);
            }
        }
        private void Preorder(Node r)
        {
            if (r != null)
            {
                Console.Write(" " + r.data);
                Preorder(r.left);
                Preorder(r.right);
            }
        }
        private void Postorder(Node r)
        {
            if (r != null)
            {
                Postorder(r.left);
                Postorder(r.right);
                Console.Write(" " + r.data);
            }
        }
        public void Find(int key)
        {
            Node result = Find(key, root);
            if (result != null && result.data == key)
            {
                Console.WriteLine("{0} is found!", key);
            }
            else
            {
                Console.WriteLine("Key is not found!");
            }
        }
        private Node Find(int value, Node current)
        {
            if (current == null)
                return null;

            if (value < current.data)
            {
                if (value == current.data)
                {
                    return current;
                }
                else
                {
                    return Find(value, current.left);
                }
            }
            else
            {
                if (value == current.data)
                {
                    return current;
                }
                else
                {
                    return Find(value, current.right);
                }
            }
        }
    }
}
