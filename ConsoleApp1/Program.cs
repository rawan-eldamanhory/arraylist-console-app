using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections;

namespace ConsoleApp1
{
    public class Program
    {
        static void Main(string[] args)
        {
            //create Arraylist
            ArrayList arr = new ArrayList();

            //add items in Arraylist
            arr.Add(1);      
            arr.Add(2);
            arr.Add(3);
            arr.Add(4);
            arr.Add(6);
            arr.Add(7);
            arr.Add(8);
            arr.Add(9);
            arr.Add(10);

            arr.Insert(4, 5);   // put element 5 at index 4

            //display Arraylist content
            Console.WriteLine("Arraylist content : ");
            for(int i=0;i<arr.Count;i++)
                Console.WriteLine(arr[i]);

            //another way
            //foreach(int item in arr)
            //  Console.WriteLine(item);

            //delete items
            arr.Remove(2);  //2 >>> item value

            Console.WriteLine("Arraylist content after removing : ");
            for (int i = 0; i < arr.Count; i++)
                Console.WriteLine(arr[i]);              // 1 3 4 5 6 7 8 9 10

            arr.RemoveAt(3);  // 3 >>> item index

            Console.WriteLine("Arraylist content after removing : ");
            for (int i = 0; i < arr.Count; i++)
                Console.WriteLine(arr[i]);             // 1 3 4 6 7 8 9 10

            arr.RemoveRange(0, 2);  // from index 0 delete two items

            Console.WriteLine("Arraylist content after removing : ");
            for (int i = 0; i < arr.Count; i++)
                Console.WriteLine(arr[i]);           // 4 6 7 8 9 10

            //arr.Clear();    // delete all items

            arr.Reverse();  
            Console.WriteLine("Arraylist content after reversing : ");
            for (int i = 0; i < arr.Count; i++)
                Console.WriteLine(arr[i]);     // 10 9 8 7 6 4

            arr.Sort();
            Console.WriteLine("Arraylist content after sorting : ");
            for (int i = 0; i < arr.Count; i++)
                Console.WriteLine(arr[i]);    // 4 6 7 8 9 10

            //check whether arraylist is fixed size or not
            Console.WriteLine("Is Fixedsize ? : " + arr.IsFixedSize);  //False

            //check whether arraylist is read only or not 
            Console.WriteLine("Is Readonly ? : " + arr.IsReadOnly);   //False

            //get the maximum size of the Arraylist
            Console.WriteLine("The capacity of Arraylist = " + arr.Capacity);

            //The number of elements in a Arraylist
            Console.WriteLine("The number of elements in Arraylist = " + arr.Count);  // 6

            //Fetch an element at a specified position in Arraylist
            Console.WriteLine("The first element = " + arr[0]);   // 4
            Console.WriteLine("The second element = " + arr[1]);  // 6

            //check elements in Arraylist
            Console.WriteLine("Arraylist contains element (7) ? : " + arr.Contains(7));  //True
            Console.WriteLine("Arraylist contains element (5) ? : " + arr.Contains(5)); //False

            //convert Arraylist to Array
            int[] myarray = arr.ToArray(typeof(int)) as int[];
            Console.WriteLine("Display Array content : ");
            for (int i = 0; i < myarray.Length; i++)
                Console.WriteLine(myarray[i]);    // 4 6 7 8 9 10

            Console.ReadKey();
        }
    }
}
