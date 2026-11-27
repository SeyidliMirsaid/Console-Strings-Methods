using System;
using System.Linq;

namespace String_methods__Datetime_05._08._25
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // ===========================
            string name = "Matrix";
            char[] chars = name.ToCharArray();

            for (int i = 0; i < chars.Length; i++)
            {
                // her bir herfi goturmek olur.
                Console.WriteLine(name[i]);
            }
            //Console.WriteLine(name[0]);

            // -----------------

            string stringArray = "Matrix Academy 2025";

            stringArray.Contains("a");
            /* Contains-de verilen deyere gore olub olmadigini yoxlayib true ve ya false qaytarir */
            stringArray.EndsWith("2025");
            /* Endswith verilen deyerle bitib-bitmediyin yoxlayib true ve ya false qaytarir */
            stringArray.Insert(6, " Data");
            /* verilen indexden sonraya yazilan stringi elave edir Matrix Data Academy 2025 */
            stringArray.Substring(stringArray.Length - 4);
            /* 
             verilen index qeder kesir qalan hissein gosterir
             output: 2025 
             */
            stringArray.Substring(6,stringArray.Length - 8);
            /* 
             ilk verilen index-den sonrani ikinci verilen reqem qederin goturub yazdirir
             output: ' Academy 2'
             */
            string[] strArr = stringArray.Split(" ");

            String.Join(",", strArr);
            /*
             Verilen deyere gore bolub array yaradir.
               Console.WriteLine(strArr);
              output: strArr[0] = Matrix;
                      strArr[1] = Academy;
                      strArr[2] = 2025;
             */

            string a = "a";
            stringArray.Concat(a);
            String.Concat(a, stringArray);
            /*
             2 stringi bir biri ile birlesdirir.
             */

            int age = 8;
            string CourseName = "Matrix";
            //Console.WriteLine($"{name} {age} yasindadir");
            string result = string.Format("{1} {0} yasindadir", name, age);
            //Console.WriteLine(result);

            DateTime dt = DateTime.Now;
            //dt.DayOfWeek = DayOfWeek.Sunday;
            Console.WriteLine((int)dt.DayOfWeek); 
            // enum type yeni reqem qarsiligi ile kodalsib mes. thurday qarsiligi 4cu gun
            //DayOfWeek dayOfWeek = DayOfWeek.Monday;
            Console.WriteLine(dt.ToString("MMMM dd yyyy"));
        }

    }
}
