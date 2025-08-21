using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.ExampleTwo
{
    public delegate TResult CustomFunc<in T1 , in T2 , out TResult>(T1 arg01 , T2 arg02);


    internal static class SortingAlgorithm<T>
    {
        private static void SWAP(ref T x , ref T y)
        {
            T Temp = x;
            x = y;
            y = Temp;
        }


        #region Stratage Design Pattern
        //public static void BubbleSort(this int[] Numbers, ICustomComerer comerer)
        //{
        //
        //    if (Numbers is null) return;
        //
        //    for (int i = 0; i < Numbers.Length; i++)
        //    {
        //        for (int j = 0; j < Numbers.Length - 1 - i; j++)
        //        {
        //            if (comerer.Comerer(Numbers[j], Numbers[j + 1]))
        //            {
        //
        //                SWAP(ref Numbers[j], ref Numbers[j + 1]);
        //
        //            }
        //        }
        //    }
        //
        //}
        #endregion


        #region Use Delegate Generic

        public static void BubbleSort(T[] Numbers, CustomFunc<T , T , bool> func)
        {

            if (Numbers is null || func is null) return;

            for (int i = 0; i < Numbers.Length; i++)
            {
                for (int j = 0; j < Numbers.Length - 1 - i; j++)
                {
                    if (func.Invoke(Numbers[j] , Numbers[j + 1]))
                    {

                        SWAP(ref Numbers[j], ref Numbers[j + 1]);

                    }
                }
            }

        } 
        #endregion

        /// Da Esmo 3ak
        /// public static void BubbleSortdecs(int[] Numbers)
        /// {
        ///     if (Numbers is null) return;
        ///
        ///     for (int i = 0; i < Numbers.Length; i++)
        ///     {
        ///         for (int j = 0; j < Numbers.Length - 1 - i; j++)
        ///         {
        ///             if(Numbers[j] < Numbers[j + 1])
        ///             {
        ///
        ///                 SWAP(ref Numbers[j], ref Numbers[j+1]);
        ///
        ///             }
        ///         }
        ///     }
        /// }


    }


    class ComparsionTypes
    {
        public static bool ComperGRT(int x, int y) => x < y; // Sort Dec
        public static bool ComperGRT(string x, string y)
        {
            return x.CompareTo(y) == -1;
        }
        public static bool ComperLES(int x, int y) => x > y; // Sort Asc
        public static bool ComperLES(string x, string y)
        {
            return x.CompareTo(y) == 1;
        }

    }
   

   
}
