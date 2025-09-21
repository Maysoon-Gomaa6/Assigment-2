using System.Security.Principal;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Assigment_2
{
    internal class Program
    {
        static void Main()
        {
            #region Question 1

            //Q1//Write a program that allows the user to enter a number then print it

            /* Console.WriteLine("Enter A number");
             int.TryParse(Console.ReadLine(), out int X);
             Console.WriteLine(X);*/


            #endregion

            #region Question 2

            /*
             * Q2
             Write C# program that converts a string to an
             integer, but the string contains non-numeric
             characters. And mention what will happen 
            */

            /*string Str1 = "Maysoon";
            int X = Convert.ToInt32(Str1); //Return Execption Because We Try To Convert String To a number
            Console.WriteLine(X);

            string Str2 = "Maysoon";
            int y = int.Parse(Str2);//Return Execption Because We Try To Convert String To a number
            Console.WriteLine(y);

            string Str3 = "Maysoon";
            int.TryParse(Str3,out int z);//Return 0 Because We Try To Convert String To a number But Not Return Exception
            Console.WriteLine(z);
            */
            #endregion

            #region Question 3

            /*
             * Q3
               Write C# program that Perform a simple arithmetic
               operation with floating-point numbers And mention
               what will happen
            */

            /*float FirstNum = 10.8793444f;
            float SecondNum= 15.0982222f;

            float Sum = FirstNum + SecondNum; 
            float sub = FirstNum - SecondNum;
            float div = FirstNum / SecondNum;
            //Because We Use Float If Result More Than Number Of Bytes of Float We Will Lose Data
            Console.WriteLine(Sum); //25.977566
            Console.WriteLine(sub); //-4.218878
            Console.WriteLine(div); //0.7205712
            */
            #endregion

            #region Question 4

            //Q4// Write C# program that Extract a substring from a given string

            // string text = "Hello,Maysoon!";
            // Console.WriteLine("OriginalString "+ text);
            // Console.WriteLine("SubString1 " + text.Substring(0, 6));
            //Console.WriteLine("SubString2 " + text.Substring(6));

            #endregion

            #region Question 5
            /*
             * Q5
              Write C# program that Assigning one value type
             variable to another and modifying the value of one
             variable and mention what will happen
            */
            /*int x = 6;//x = 6
            int y = x;//y = 6

            x = 10;//x = 10 , y = 6 

            //Check
            Console.WriteLine(x);
            Console.WriteLine(y);
            */
            #endregion

            #region Question 6

            /*
             * Q6
             Write C# program that Assigning one reference type
             variable to another and modifying the object through
             one variable and mention what will happen
            */

            /*
            Test T1 = new Test();
            Console.WriteLine(T1.x);//0
            Console.WriteLine(T1.y);//0

            T1.x = 6;
            T1.y = 7;
            Console.WriteLine(T1.x);//6
            Console.WriteLine(T1.y);//7

            Test T2 = new Test() { x = 50 , y = 60 };
            Console.WriteLine(T2.x);//50
            Console.WriteLine(T2.y);//60

            T1 = T2; //Value Of T2 Will Change If We Change Value Of T1 Because Now The Two Object Point To Same Data In Heap

            T1.x = 10;
            T1.y = 20;

            Console.WriteLine(T2.x);//10
            Console.WriteLine(T2.y);//20
            */
            #endregion

            #region Question 7
            //Q 7// Write C# program that take two string variables and print them as one variable
            /*
            string FirstString;
            string SecondString;
            Console.WriteLine("Enter A First String: ");
            FirstString = Console.ReadLine();
            Console.WriteLine("Enter A Second String: ");
            SecondString = Console.ReadLine();
            Console.WriteLine(FirstString +" "+ SecondString);
            Console.WriteLine($"{FirstString} {SecondString}");//Another Method

            */

            #endregion

            #region Question 8
            /*
             * Q 8
               Write a program that calculates the simple interest
               given the principal amount, rate of interest, and
               time. The formula for simple interest is
               Interest = (principal * rate * time ) /100
            */

            /*
            Console.WriteLine("Enter Principle Amount: ");
            double Principle = Convert.ToDouble(Console.ReadLine());//console.readLine() Take String Only 

            Console.WriteLine("Enter rate of interest: ");
            double rate = Convert.ToDouble(Console.ReadLine());

            Console.WriteLine("Enter time: ");
            double time = Convert.ToDouble(Console.ReadLine());

            double Result = (Principle * rate * time) / 100;
            Console.WriteLine(Result);

            */
            #endregion

            #region Question 9

            /*
             Write a program that calculates the Body Mass Index
            (BMI) given a person's weight in kilograms and height
            in meters. The formula for BMI is
            BMI = (Weight)/(Height*Height)
            */
            /*
            Console.WriteLine("Enter Your Weight in kilograms: ");
            double Weight = Convert.ToDouble(Console.ReadLine());

            Console.WriteLine("Enter Your Height in meters: ");
            double Height = Convert.ToDouble(Console.ReadLine());

            double BMI = (Weight) / (Height * Height);
            Console.WriteLine($"{BMI:F2}");//F2 To Give Me Only 2 Number After Point

            */
            #endregion

            #region Question 10

            /*
             * Q 10
           Write a program that uses the ternary operator to
           check if the temperature is too hot, too cold, or
           just good. Assign the result in a variable then
           display the result. Assume that below 10 degrees is
           "Just Cold", above 30 degrees is "Just Hot", and
           anything else is "Just Good"
            */
            /*
            Console.WriteLine("Enter The Temperature: ");
            double Temperature = Convert.ToDouble(Console.ReadLine());

            string result = (Temperature<10) ? "Just Cold" : (Temperature>30) ? "Just Hot" : "Just Good";
            Console.WriteLine(result);
            */


            #endregion

            #region Question 11
            /*
             * Q 11
            Write a program that takes the date from the user
            and displays it in various formats using string
            interpolation.
            Ex :
            Today’s date : 20 , 11 , 2001
            Today's date : 20 / 11 / 2001
            Today's date : 20 – 11 – 2001
            */
            /*
            Console.WriteLine("Enter a Date: ");
            int Day = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Enter a Month: ");
            int Month = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Enter a Year: ");
            int Year = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine($"Today’s date : {Day} , {Month} , {Year}");
            Console.WriteLine($"Today’s date : {Day} / {Month} / {Year}");
            Console.WriteLine($"Today’s date : {Day} - {Month} - {Year}");
            */
            #endregion

            #region Question 12
            /*
            DateTime date = new DateTime(2024, 6, 14);
            Console.WriteLine($"The event is on {date:MM/dd/yyyy}");
            */

            //The Result : 
            //c) The event is on 06/14/2024


            #endregion

            #region Question 13
            /*
            int d;
            d = Convert.ToInt32( !(30 < 20) );
            */

            //Result
            //f) A value 1 will be assigned to d.

            #endregion

            #region Question 14
            /*
            Console.WriteLine(13 / 2 + " " + 13 % 2);// int/int --> int
            */

            //Result
            //d) 6 1

            #endregion

            #region Question 15
            /*
           int num = 1, z = 5;
           if (!(num <= 0))
           Console.WriteLine( ++num + z++ + " " + ++z );// 2 + 5   7
           else
           Console.WriteLine( --num + z-- + " " + --z );
           */

            //Result
            //d) 7 7




            #endregion

        }
    }
}
