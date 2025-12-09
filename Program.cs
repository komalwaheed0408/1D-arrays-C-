//LECTURE-8-PPT K CODE:

//1) Komal, ghor kro on Arr[i] = i + 0; agr ap plus 2 kro tho 2 se display hoga.
//int[] Arr = new int[5];

//for (int i = 0; i < Arr.Length; i++)
//{
//    Arr[i] = i + 0;

//    Console.Write(" " + Arr[i]);
//}

//2) An Unhandled exception:
//int[] myArray = { 1, 2, 3, 4, 5, 6 };
//Console.WriteLine(myArray[6]);

//3) Reversing an array:
//int[] arr1 = { 1, 2, 3, 4, 5, 6, 7 };
//int length = arr1.Length;
//int[] arr2 = new int[length];

//for (int i = 0; i < length; i++)
//{
//    arr2[length - i - 1] = arr1[i];
//}
//for(int i = 0; i < length; i++)
//{
//    Console.WriteLine(arr2[i]);
//}

//4) Reversing an array shorter method:
//int[] arr1 = new int[] { 1, 2, 3, 4, 5, 6, 7 };
//for (int i = arr1.Length-1; i >= 0; i--)
//{
//    Console.WriteLine(arr1[i] + " ");
//}

//5) searching into array:
//string checkingstring = "abc";
//string [] arr = { "abc", "def", "ghi" };

//foreach(string s in arr)
//{
//    if (s.Equals(checkingstring))
//    {
//        Console.WriteLine("found it: " + s);
//    }
//}

//6)properties of array class:
//char[] arr = { 'a', 'b', 'c', 'd', 'e', 'f' };
//char[,] arr1 = {
//    {'a', 'b', 'c'},
//    {'c', 'd', 'e'},

//};
//Console.WriteLine(arr.IsFixedSize);
//Console.WriteLine(arr.IsReadOnly);
//Console.WriteLine(arr.LongLength);
//Console.WriteLine(arr.Rank);
//Console.WriteLine(arr1.Rank);

//7) Methods of array class (manipulating array elements):
//a)Clear:
//int[] numbers = { 1, 2, 3, 4, 5, 6 };
//Array.Clear(numbers, 1, 2);
//Console.Write(numbers[1]);
//Console.Write(numbers[2]);

//b)Copy/CopyTo:
//int[] source = { 1, 2, 3, 4, 5 };
//int[] destination = { 4, 5, 6, 7, 7 };
//Array.Copy(source, destination, 2);
//above the third argument is the number of elements we are copying.
//Console.Write(destination[0]);

//source.CopyTo(destination, 0);
//above the second argument is the starting index.
//for(int i=0; i< destination.Length; i++)
//{
//    Console.WriteLine(destination[i]);
//}

//c) Reverse:
//int[] arr= { 1, 2, 3, 4, 5 };
//Array.Reverse(arr);
//for (int i = 0; i < arr.Length; i++)
//{
//    Console.WriteLine(arr[i]);
//}

//d) Sort:
//int[] arr = { 8, 80, 77, 9, 4, 0, 1};
//Array.Sort(arr);
//for (int i = 0; i < arr.Length; i++)
//{
//    Console.WriteLine(arr[i]);
//}

//GETTING INFORMATION ABOUT ARRAY:
//e) GetLength/getlonglength: specifically used for more than 1 dimensional arrays.
//int[ , ] num = new int[2, 8];

//Console.WriteLine(num.GetLength(1));

//f) GetLowerBound/GetUpperBound:
//int[] num = new int[5];
//Console.WriteLine(num.GetLowerBound(0));
//Console.WriteLine(num.GetUpperBound(0));

//g) GetType:
//int[] num = new int[5];
//Console.WriteLine(num.GetType());


//WORKING WITH INDIVIDUAL ELEMENTS:

//h)GetValue/SetValue:
//int[] num = { 12, 13, 14, 15, };
//num.SetValue(44, 55, 77, 99);
//object var = num.GetValue(1);
//Console.WriteLine(var);

//i)IndexOf:
//int[] kiki = { 1, 4, 5, 6 };
//int var = Array.IndexOf(kiki, 3);

//Console.WriteLine(var);

//j)toString():
//string[] fruits = { "apple", "banana", "citrus lemon" };
//Console.WriteLine(fruits.ToString());


//8) foreach loop pe ghhor kro, yaha var se mtlb hai k jo ooper data type use huwa hai wohi use kro:
//char[] array = { 'z', 'a', 'b', '1', '2', '@' };
//Array.Sort(array);
//foreach( var c in array)
//{
//    Console.WriteLine(c);
//}

//9) console se values lo, pahly size k liye and then elements k liye for an array 

//a) for an int array:
//int n = int.Parse(Console.ReadLine());
//int[] array = new int[n];
//for (int i = 0; i<n; i++)
//{
//    array[i] = int.Parse(Console.ReadLine())
//}

//b) for a string array:
//string []s = new string[4];
//for (int i = 0; i < 4; i++)
//{
//    s[i] = Console.ReadLine();
//}

//10)

//using System.Runtime.Intrinsics.X86;

//double[] array = new double[6];
//Console.WriteLine("Please Enter 6 Floating numbers");
//for (int i = 0; i < 6; i++)
//{
//    array[i] = Convert.ToDouble(Console.ReadLine());
//}


//double sum = 0;

//foreach (double d in array)
//{
//    sum += d;
//}
//double average = sum / 6;
//Console.WriteLine("===============================================");
//Console.WriteLine("The Values you've entered are");
//Console.WriteLine("{0}{1,8}", "index", "value");
//for (int counter = 0; counter < 6; counter++)
//    Console.WriteLine("{0,5}{1,8}", counter, array[counter]);
//Console.WriteLine("===============================================");
//Console.WriteLine("The average is ;");
//Console.WriteLine(average);
//Console.WriteLine("===============================================");



//WHAT IS {0}{1,8} IN ABOVE CODE?
//"{0}{1,8}" is a format string that tells Console.WriteLine how to print the two values that 
//follow it ("index" and "value").
//Placeholders {0} and {1,8}
//{ 0}
//“0” = use the first argument after the format string.
//Here, that is "index", so {0} becomes the word index.
//{1,8}
//“1” = use the second argument after the format string.
//“,8” = print it in a field that is 8 characters wide, right‑aligned.
//Here, that is "value", so it prints value with spaces in front so the whole thing is 8 characters wide.


//11) switch:jab banay banaye array se apne marzi k index ki value dekhni ho
//Console.WriteLine("would you like to search for a certain elemnt ? (enter yes or no)");
//string answer = Console.ReadLine();
//switch (answer)
//{
//    case "yes":
//        Console.WriteLine("===============================================");
//        Console.WriteLine("please enter the array index you wish to get the value of it");
//        int index = Convert.ToInt32(Console.ReadLine());
//        Console.WriteLine("===============================================");
//        Console.WriteLine("The Value of the selected index is:");
//        Console.WriteLine(array[index]);
//        break;

//    case "no":
//        Console.WriteLine("===============================================");
//        Console.WriteLine("HAVE A NICE DAY SIR");
//        break;
//}
