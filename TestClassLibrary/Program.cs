using Common_For_Session01;
using System.Net.Http.Headers;

namespace TestClassLibrary
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Product product = new Product();
            product.Id = 1;
            product.Name = "Laptop";
            product.Price = 1000.00m;
            Console.WriteLine(product);//After Take Id File of Project Common تقدر تسخدم اى كود جواه عادى جدا من غير اى مشكلة 
            //Dll is Extention of File IL After Build [Compilation Time] 
            //Class Library is Non Excutable File just For Build this File احوله الى Il Not Machine Code 
            //لو فى Common Code لاكتر من Project =>Make Class Library Conatin This Code والباقى بيستخدموا الكود عن طريق Reference Il File From This 


            #region Access Modifier
            //Private    - Private Protected - Protected- internal - Protected internal - public 
            //Private is Accessible inside Scope only 
            //public is accible any where
            //internal is Accessible inside Scope and OutsideScope for the Same Project


            #endregion
        }
    }
}
