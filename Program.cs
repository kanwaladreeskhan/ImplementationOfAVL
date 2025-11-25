using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImplementationOfAVL
{
    internal class Program
    {
        static void Main(string[] args)
        {
            AVL tree = new AVL();
            tree.Add(8);
            tree.Add(9);
            tree.Add(10);
            tree.Add(11);
            tree.Add(5);
            tree.Add(6);
            tree.Add(7);
            tree.DisplayTree();
            tree.Find(6);
            tree.Find(20);
        }
    }
}
