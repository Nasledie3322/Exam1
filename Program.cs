// Task1
// int[] arr = new int[6];
// int snt = 0;
// for (int i = 0; i < arr.Length; i++)
// {
//     arr[i] = Convert.ToInt32(Console.ReadLine());
//     for (int j = 0; j < arr.Length; j++)
//     {
//         arr[j] = Convert.ToInt32(arr[i]);
//         if (arr[i] == arr[j])
//         {
//             snt++;
//         }
//     }
// }
// System.Console.WriteLine(snt);


// Task2.
// int[] arr = new int[7];
// int b = Convert.ToInt32(Console.ReadLine());
// for (int i = 0; i < arr.Length; i++)
// {
//     arr[i] = Convert.ToInt32(Console.ReadLine());
// }
// for (int i = 0; i < arr.Length; i++)
// {
//     if (arr[i] != arr[b])
//     {
//         System.Console.Write(arr[i] + " ");
//     }
// }


// Task3
// int[] arr = new int[5];
// int max = -9999;
// int min = 9999;
// for (int i = 0; i < arr.Length; i++)
// {
//     arr[i] = Convert.ToInt32(Console.ReadLine());
// }
// for (int i = 0; i < arr.Length; i++)
// {
//     if (arr[i] > max)
//     {
//         max = arr[i];
//     }
// }
// for (int i = 0; i < arr.Length; i++)
// {
//     if (arr[i] < min)
//     {
//         min = arr[i];
//     }
// }
// for (int i = 0; i < arr.Length; i++)
// {
//     if (i > 1 && i < 3)
//     {
//         System.Console.Write(min + " " + arr[i] + " " + max);
//     }
// }



// Task4.
// int[] arr = new int[5];
// for (int i = 0; i < arr.Length; i++)
// {
//     arr[i] = Convert.ToInt32(Console.ReadLine());
// }
// for (int i = 0; i < arr.Length; i++)
// {
//     if (arr[i] > 0)
//     {
//         arr[i] = 0;
//     }
//     System.Console.Write(arr[i] + " ");
// }



// Task5.
// int[] arr = new int[Convert.ToInt32(Console.ReadLine())];
// int j = Convert.ToInt32(Console.ReadLine());
// int sum = Convert.ToInt32(0);
// for (int i = 0; i < arr.Length; i++)
// {
//     arr[i] = Convert.ToInt32(Console.ReadLine());
// }
// for (int i = 0; i < arr.Length; i++)
// {
//     if (arr[i] == j)
//     {
//         sum++;
//     }
// }
// System.Console.WriteLine(sum);


// Task6?
// void Fib(int n)
// {
//     if (n == 1)
//     {
//         System.Console.WriteLine(1);
//     }
//     else
//     {
//         Fib(n-1)+(n-2);
//     }
// }


// Task7.
// int n = Convert.ToInt32(Console.ReadLine());
// int b = 0;
// int sum = 0;
// for (int i = n; i > 0; i /= 10)
// {
//     b = i % 10;
//     sum += b;
// }
// System.Console.WriteLine("The sum of the digits of the number 1234 is : " + sum);


// Task8
// void Swap(ref int x, ref int y)
// {
//     x = y;
//     y = x;
//     System.Console.Write("x = " + x);
//     System.Console.WriteLine();
//     System.Console.WriteLine("y = " + y);
// }
// int x = Convert.ToInt32(Console.ReadLine());
// int y = Convert.ToInt32(Console.ReadLine());
// Swap(ref x, ref y);




// Task9.
// int[] arr = new int[5];
// int b = Convert.ToInt32(5);
// for (int i = 0; i < arr.Length; i++)
// {
//     arr[i] = Convert.ToInt32(Console.ReadLine());
// }
// for (int i = 0; i < arr.Length; i++)
// {
//     System.Console.Write(arr[i]+b + " ");
// }



// Task10 ?
// int Sum(int a, int b)
// {
//     if (a == b)
//     {
//         return b;
//     }
//     else
//     {
//         return a + Sum(a - 1);
//     }
// }
// int a = Convert.ToInt32(Console.ReadLine());
// int b = Convert.ToInt32(Console.ReadLine());
// System.Console.Write(Sum(a,b));