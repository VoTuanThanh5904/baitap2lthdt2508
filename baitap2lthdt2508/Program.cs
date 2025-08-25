// See https://aka.ms/new-console-template for more information
//Console.WriteLine("Hello, World!");
namespace baitap2lthdt2508
{
    internal class Program
    {
        static void Main()
        {
            Console.OutputEncoding =
            MyFunction myFunction = new MyFunction();
            myFunction.NhapMang(out int[] arr, out int n);

            Console.WriteLine("\nMảng bạn đã nhập là:");
            for (int i = 0; i < n; i++)
            {
                Console.Write($"{arr[i]} ");
            }
        }
    }
}
