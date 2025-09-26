using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Collections
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Collections
            //
            // bool - 1 bit
            // byte - 8 bits (non signed) 
            // int - int16 (short) int32 (int) int64(long) 
            // float - floating point (32 bits)
            // double - double float
            // char - single ascii symbol 
            // string - a group/collection/array of char

            // collections: array (3 versions), stack/queue, List
            int x = 0; // singular
            int[] nums = new int[] { }; // plural
            nums = new int[5]; // this can hold 5 ints
            //nums = new int[] { 1, 2, 3, 4, 5 }; // with the 5 initial values

            // length 5
            // starting index = 0
            // ending index = 4 (length - 1)
            #region 1D array
            nums[0] = 0;
            nums[1] = 1;
            nums[2] = 2;
            nums[3] = 3;
            nums[4] = 4;

            for (int a = 0; a < nums.Length; a++)
            {
                nums[a] = a;
            }

            Console.Write(nums[0]);
            Console.Write(nums[1]);
            Console.Write(nums[2]);
            Console.Write(nums[3]);
            Console.Write(nums[4]);

            for (int a = 0; a < nums.Length; a++)
            {
                Console.Write(nums[a]);
            }
            #endregion

            Console.Clear();

            string message = "Southville";
            Console.WriteLine(message);
            for(int a = 0; a < message.Length; a++)
            {
                Console.WriteLine(message[a]);
            }

            Console.Clear();
            #region 2D array
            int[][] numss = new int[5][];
            //numss[0] = new int[3];

            for (int a = 0; a < numss.Length; a++)
            {
                numss[a] = new int[5];
            }

            for (int a = 0; a < numss.Length; a++)
            {
                for (int b = 0; b < numss[a].Length; b++)
                {
                    numss[a][b] = (a + 1) * (b + 1);
                }
            }

            for (int a = 0; a < numss.Length; a++)
            {
                for (int b = 0; b < numss[a].Length; b++)
                {
                    Console.Write(numss[a][b] + "\t");
                }
                Console.WriteLine();
            }

            string[] words = new string[5];
            #endregion

            int[,] intss = new int[5, 5];

            for(int a = 0; a < intss.GetLength(0); a++)
            {
                for(int b = 0; b < intss.GetLength(1); b++)
                {
                    intss[a, b] = (a + 1) * (b + 1);
                }
            }

            for (int a = 0; a < intss.GetLength(0); a++)
            {
                for (int b = 0; b < intss.GetLength(1); b++)
                {
                    Console.Write(intss[a, b]);
                }
                Console.WriteLine();
            }

            /*
             * int[][][]
             * int[,,]
             * int[,][]
             * int[][,]
             */

            Stack<int> theStack = new Stack<int>();
            Queue<int> theQueue = new Queue<int>();

            // Lists
            List<int> intList = new List<int>();
            intList.Add(0);
            intList.Add(0);
            intList.Add(0);
            intList.Add(0);
            intList.Add(0);
            intList.Add(0);

            intList[0] = 6;
            intList[2] = 6;

            intList.Remove(2);
        }
    }
}
