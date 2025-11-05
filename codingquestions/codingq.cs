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

            int n = int.Parse(Console.ReadLine());  // Example: 5
            int result = 0;

            for (int i = 1; i <= n; i++)
            {
                if (n % i == 0)
                {
                    result++;
                }
            }

            if (result == 2)
            {
                Console.WriteLine("Prime Number");
            }
            else
            {
                Console.WriteLine("Not Prime Number");
            }


            #endregion

            //string reverse = Console.ReadLine();
            //char[] arr = reverse.ToCharArray();
            //Array.Reverse(arr);
            //Console.WriteLine(arr);

            //string input = "********";
            //string rever = "";

            //for (int i = input.Length -1; i>=0;i--)
            //{
            //    rever += input[i];


            //    Console.WriteLine(rever);

            //}




        }
     }
 }
