using System;
// System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Schema;

namespace _9180_question
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Node<int> n1 = Arr2List(new int[] { 3, -4, 4, 7, 15, 9 }); //true: even Length, max(first half)<min(second half)
            Node<int> n2 = Arr2List(new int[] { 3, -4, 4, 7, 15, 9, 10 }); //false: odd Length
            Node<int> n3 = Arr2List(new int[] { 3, 30, 4, 7, 15, 9 }); //false: even Length, but 30>7

            Console.WriteLine(IsArranged(n1));
            Console.WriteLine(IsArranged(n2));
            Console.WriteLine(IsArranged(n3));



        }

        static Node<int> Arr2List(int[] arr)
        {
            Node<int> lst = new Node<int>(arr[0]);
            Node<int> last = lst;

            for (int i = 1; i < arr.Length; i++)
            {
                last.SetNext(new Node<int>(arr[i]));
                last = last.GetNext();
            }

            return lst;
        }

        //O(n), where n is the length of the list
        //the function accesses each node twice, each access is O(1), so O(2n)->O(n)

        //return true if:
        //1. Length of LL is even
        //2. all the numbers in first half of the list are less then all the numbers in the second half

        static bool IsArranged(Node<int> lst)
        {
            return false;
        }



    }
}
