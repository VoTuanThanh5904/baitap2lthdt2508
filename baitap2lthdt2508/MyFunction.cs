using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baitap2lthdt2508
{
    internal class MyFunction
    {
        public void NhapMang(out int[] m, out int n)
        {
            Console.Write("\n\t Nhập số phần tử của mảng: ");

            // Đảm bảo n > 0
            while (!int.TryParse(Console.ReadLine(), out n) || n <= 0)
            {
                Console.WriteLine("\t Số phần tử phải lớn hơn 0. Nhập lại:");
            }

            m = new int[n];

            for (int i = 0; i < n; i++)
            {
                Console.Write($"\t m[{i}] = ");
                while (!int.TryParse(Console.ReadLine(), out m[i]))
                {
                    Console.WriteLine("\t Giá trị không hợp lệ. Nhập lại:");
                    Console.Write($"\t m[{i}] = ");
                }
            }
        }
    }

}
