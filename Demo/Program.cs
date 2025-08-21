using Demo.ExampleTwo;
using System;
namespace Demo
{
    #region Delegates User Define
    // Step 0: Delegate Decalration
    public delegate int CustomFunc(string arg01);

    public delegate bool CustomPredicate<in T>(T arg01);

    /// NEW Delegate(Class) , The Reference From This Delegate Can Refere To Function Or More [Pointer To Function]
    /// these Function Can Be Class Memeber [Static] or Object Memeber [Non Static]
    /// These Function Must Have The Same Signature Of The Delegate: Int(String)
    /// RegardLess Function Access Modifier RegardLEss Naming (Function Name , Parameters Name)
   
    #endregion

    
    #region MyClass

    class StringFunctions
    {
        public static int GetCountOfUpperCaseChar(string str)
        {
            int count = 0;

            if (str.Length > 0)
            {
                for (int i = 0; i < str.Length; i++)
                {
                    if (char.IsUpper(str[i]))
                    {
                        count++;
                    }
                }
            }
            return count;
        }
        public static int GetCountOfLowerCaseChar(string str)
        {
            int count = 0;

            if (str.Length > 0)
            {
                for (int i = 0; i < str.Length; i++)
                {
                    if (char.IsLower(str[i]))
                    {
                        count++;
                    }
                }
            }
            return count;
        }
    }


    class ConditionsFunctions
    {
        public static bool IsOdd(int num) => num % 2 == 1;
        public static bool IsEven(int num) => num % 2 == 0;
        public static bool IsDivisibleBy7(int num) => num % 7 == 0;
        public static bool IsLengthEquals04(string name) => name.Length > 4;
    }


    class SomeFunctions
    {

        public static string Cast(int number) { return number.ToString(); }

        public static void SayHello(string Name)
        {
            Console.WriteLine($"Hello {Name}");
        }

    }

    #endregion

    internal class Program
    {

        public static List<T> FindElement<T>(List<T> nums, /*CustomPredicate<T>*/ Predicate<T> predicate)
        {

            List<T> result = new List<T>();

            if (nums?.Count > 0 && predicate is not null)
            {

                foreach (T element in nums)
                {
                    if (predicate(element))
                    {
                        result.Add(element);
                    }

                }

            }

            return result;
        }


        /// Da Esmo 3ak
        /// public static List<int> FindEvens(List<int> nums)
        /// {
        ///
        ///     List<int> result = new List<int>();
        ///
        ///     if (nums?.Count > 0)
        ///     {
        ///
        ///         for (int i = 0; i < nums.Count; i++)
        ///         {
        ///             if (nums[i] % 2 == 0)
        ///             {
        ///                 result.Add(nums[i]);
        ///             }
        ///         }
        ///
        ///     }
        ///
        ///     return result;
        /// }

        #region Function Retrun Function As Parameter
        public static Action DelegateDoAction()
        {
            return delegate () { Console.WriteLine("Hello World"); };
            // return () => Console.WriteLine("Hello World");
        } 
        #endregion
        static void Main(string[] args)
        {

            #region ExampleOne
            // // Step 1: Declare Reference From Delegate 
            // CustomFunc reference;
            //
            // // Step 2: Initialize The Delegate Reference [Pointer To Func]
            // reference = new CustomFunc(StringFunctions.GetCountOfUpperCaseChar);
            // reference = StringFunctions.GetCountOfUpperCaseChar; // Syntax Suger
            // reference += StringFunctions.GetCountOfLowerCaseChar;
            //
            // // Step 3: Use The Delegate Reference
            //
            // int R = reference.Invoke("AHMed");
            // Console.WriteLine($"Count  Is: {R}"); // 2 Invoke() --> Last Function

            #endregion

            #region ExampleTwo

            //int[] nums = [8, 2, 9, 10, 7, 3, 6, 1, 4];

            /// Stratege Design Pattern
            /// SortingAlgorithm.BubbleSort(nums , new DecCustomComperer());
            ///SortingAlgorithm.BubbleSort(nums , new AscCustomComperer());

            /// Excetention Method
            ///nums.BubbleSort(new DecCustomComperer());

            ///CustomFunc<int> func = ComparsionTypes.ComperLES;
            ///SortingAlgorithm.BubbleSort(nums, func);
            ///SortingAlgorithm.BubbleSort(nums, delegate(int x , int y) {return x > y;});

            /// When Use Generic With Delegate
            /// string[] Names = { "Omar", "Nada", "Ziad", "Amer", "Mona", "Yami" };
            /// 
            /// CustomFunc<string, string, bool> Func = ComparsionTypes.ComperLES;
            /// 
            /// SortingAlgorithm<string>.BubbleSort(Names, Func);
            /// 
            /// 
            /// foreach (string i in Names)
            /// {
            ///     Console.WriteLine(i);
            /// }



            #endregion

            #region ExampleThree

            //List<int> Numbers = Enumerable.Range(0 , 100).ToList(); // 0..99


            #region Find EvenNums
            //Console.WriteLine("--------------- Evens ------------------");
            //List<int> Evens = FindElement(Numbers , ConditionsFunctions.IsEven);
            //foreach (int i in Evens)
            //{
            //    Console.Write($"{i} ");
            //}
            //
            //Console.WriteLine(); 
            #endregion

            #region Find OddNums
            //Console.WriteLine("--------------- Odds ------------------");
            //
            //List<int> Odds = FindElement(Numbers, ConditionsFunctions.IsOdd);
            //
            //foreach (int i in Odds)
            //{
            //    Console.Write($"{i} ");
            //}
            //
            //Console.WriteLine(); 
            #endregion

            #region Find DivisiblBy7
            //Console.WriteLine("--------------- DivisibleBy7 ------------------");
            //
            //
            //List<int> DivisibleBy7 = FindElement(Numbers, ConditionsFunctions.IsDivisibleBy7);
            //
            //foreach (int i in DivisibleBy7)
            //{
            //    Console.Write($"{i} ");
            //} 
            #endregion


            #region After Use Generics In FindElement


            #region FindEvens
            // CustomPredicate<int> customPredicate  = ConditionsFunctions.IsEven;
            // 
            // List<int> result = FindElement(Numbers, customPredicate);
            // 
            // foreach (int num in result)
            // {
            //     Console.Write(num);
            // } 
            #endregion


            #region FindOdds
            // CustomPredicate<int> customPredicate = ConditionsFunctions.IsOdd;
            // 
            // List<int> result = FindElement(Numbers, customPredicate);
            // 
            // foreach (int num in result)
            // {
            //     Console.Write($"{num} ");
            // }

            #endregion


            #region Find Name With Length > 4
            // List<string> Names = new List<string>(10) { "Ahmed", "Nadia", "Amany", "Ali", "Aya" , "Ola" };
            // 
            // List<string> NamesWithLengthMoreThanFour = FindElement<string>(Names, ConditionsFunctions.IsLengthEquals04);
            // 
            // foreach(string name in NamesWithLengthMoreThanFour)
            // {
            //     Console.WriteLine(name);
            // } 
            #endregion


            #endregion

            #endregion

            #region [Old Way] Built-In Delegate [Predicate , Func , Action]

            /// Predicate
            /// Predicate<int> predicate = SomeFunctions.Test;
            /// predicate.Invoke(10);
            /// Console.WriteLine(predicate(10));

            /// Func
            /// Func<int , string> func = SomeFunctions.Cast;
            /// func.Invoke(10);
            /// Console.WriteLine(func(10));

            /// Action
            /// Action<string> action = SomeFunctions.SayHello;
            /// action.Invoke("Ahmed");
            /// action("Ahmed");

            #endregion

            #region Anonymous Function Vs Lamda Expression 

            #region Anonymous Function : C# 2.0 Feature (.Net Framwork 2.0 [2005])



            /// Predicate
            /// Predicate<int> predicate  =  delegate(int x){ return x > 0; };
            /// predicate.Invoke(10);
            /// Console.WriteLine(predicate(10));

            /// Func
            /// Func<int, string> func = delegate (int number) { return number.ToString(); };
            /// func.Invoke(10);
            /// Console.WriteLine(func(10));

            ///  Action
            /// Action<string> action = delegate(string Name){
            /// 
            ///     Console.WriteLine($"Hello {Name}");
            /// 
            /// };
            /// action.Invoke("Ahmed");
            /// action("Ahmed");


            #endregion

            #region Lamda Expression c# 3.0 Feature(.Net FramWork 3.5 [2007])
            // => Called As 'FatArrow' And Read As 'GoesTo'

            /// Predicate
            ///Predicate<int> predicate =  N => N > 0; 
            ///predicate.Invoke(10);
            ///Console.WriteLine(predicate(10));

            /// Func
            ///Func<int, string> func =  number =>  number.ToString();
            ///func.Invoke(10);
            ///Console.WriteLine(func(10));

            /// Action
            ///Action<string> action =  (Name) =>  Console.WriteLine($"Hello {Name}");
            ///action.Invoke("Ahmed");
            ///action("Ahmed");


            #endregion

            #endregion

            #region NEW Feature In Delegate Using (Var) KeyWord

            // Var KeyWord --> Implicitly Typed (Local Varical) [c# 2.0]
            // var Name = "Ahmed" ?? "";

            // var x; // Invalid ,The compiler won't know its type because you haven't given it an initial value.
            // Name = 22;// Invalid

            /// Predicate
            /// var predicate =  (int N) => N > 0; 
            /// predicate.Invoke(10);
            /// Console.WriteLine(predicate(10));

            /// Func
            /// var func =  (int number) =>  number.ToString();
            /// func.Invoke(10);
            /// Console.WriteLine(func(10));

            /// Action
            /// var action =  (string Name) =>  Console.WriteLine($"Hello {Name}");
            /// action.Invoke("Ahmed");
            /// action("Ahmed");

            #endregion

            #region List Methods That Take Function as a Parameter


            /// List<int> nums = new List<int>() { 1,2,3,4,5,6,7,8,9,10};
            /// 
            /// List<int> OddNums = FindElement(nums, ConditionsFunctions.IsOdd);
            /// List<int> OddNums = FindElement(nums, delegate (int number) { return number % 2 != 0; });
            /// List<int> OddNums = FindElement(nums,  (number) => number % 2 == 1 );
            /// 
            /// List<int> OddNumbers = nums.FindAll((N) => N % 2 == 1);
            /// int fisrtElementOdd = nums.Find((N) => N % 2 == 1);
            /// int fisrtElementOddLast = nums.FindLast((N) => N % 2 == 1);
            /// 
            /// foreach (int item in OddNumbers) // 1
            /// {                                // 3
            ///                                  // 5
            ///     Console.WriteLine(item);     // 7
            ///                                  // 9
            /// }
            /// 
            /// Console.WriteLine("------------");
            /// Console.WriteLine(fisrtElementOdd); // 1
            /// Console.WriteLine(fisrtElementOddLast); // 9
            /// 
            /// 
            /// nums.Exists(x => x > 0);
            /// 
            /// nums.TrueForAll(x => x > 0);
            /// 
            /// nums.ForEach(N =>
            /// {
            ///     N += 10;
            /// 
            /// });
            /// 
            /// nums.RemoveAll(x => x % 2 == 0); 
            /// foreach (int item in OddNumbers)    
            ///     Console.WriteLine(item);   // 1 3 5 7 9  






            #endregion

            #region Function Returns Function

            // DelegateDoAction()();

            #endregion


        }

    }

}

