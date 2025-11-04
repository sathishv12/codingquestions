using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace codingquestions
{
    public class codingq
    {

        public static void Main(string[] args)
        {


            #region palindrome madam

            //string pal = Console.ReadLine();

            //char[] arr = pal.ToCharArray();

            //Array.Reverse(arr);

            //string fr = new string(arr);

            //if (fr == pal)
            //{
            //    Console.WriteLine("is palindrome");
            //}
            //else
            //{

            //    Console.WriteLine("not a palindrome");
            //}


            #endregion

            #region factorial 1*2*6*24*120 (5)


            //int num = 5;
            //int fac = 1;

            //for (int i = 1; i <= num; i++)
            //{
            //    fac = fac * i;
            //}
            //Console.WriteLine("factorial of num: " + num + "is " + fac);



            #endregion

            #region fibonacci series 0112345

            //int a=0; int b=1; 
            //int n = int.Parse(Console.ReadLine());
            //int fob;
            //Console.Write(a + "" + b);
            //for(int i = 2; i < n; i++)
            //{
            //    fob = a + b;
            //    a = b;
            //    b = fob;
            //    Console.Write(b);

            //}

            #endregion


            #region primenumber or not

            int a = int.Parse(Console.ReadLine());
            int b = int.Parse(Console.ReadLine());

            for (int i = a; i <= b; i++)
            {
                int result = 0;
                for (int j = 1; j <= i; j++)
                {
                    if (i % j == 0)
                        result++;
                }
                if (result == 2)
                {
                    Console.WriteLine(i);
                }

            }


            #endregion
        }

    }
}
