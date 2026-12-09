using Common_For_Session01;
using System.Net.Http.Headers;
using TestClassLibrary.Enums;

namespace TestClassLibrary
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Product product = new Product();
            //product.Id = 1;
            //product.Name = "Laptop";
            //product.Price = 1000.00m;
            //Console.WriteLine(product);//After Take Id File of Project Common تقدر تسخدم اى كود جواه عادى جدا من غير اى مشكلة 
            //Dll is Extention of File IL After Build [Compilation Time] 
            //Class Library is Non Excutable File just For Build this File احوله الى Il Not Machine Code 
            //لو فى Common Code لاكتر من Project =>Make Class Library Conatin This Code والباقى بيستخدموا الكود عن طريق Reference Il File From This 

            #region Access Modifier
            //Private    - Private Protected - Protected- internal - Protected internal - public 
            //Private is Accessible inside Scope only 
            //public is accible any where
            //internal is Accessible inside Scope and OutsideScope for the Same Project


            #endregion
            //=======================================================
            #region Enums
            /*Grads grad;*///Clr Will Be Allocate 4 byte in Stack Without Initialization 
            //Clr Declare Reference From Typ enums Without Object in heap as this Value Type 
            //grad=new Grads();//دى بتعمل Intiaize Enum وتيدله الdefault Value in Stack مش الnew اللى بتعمل allocation in heap
            //Console.WriteLine(grad);//Grad شايله الzero الى هى A Match Label لو مش Match تتطبع الIntValue
            //دى طريقة وفى طريقة تانى 
            //grad = Grads.A;//grad=0
            //Console.WriteLine(grad);//CLr Allocate Store Reference grad in Stack With Value 1 بتاعت الA
            //بوعيد نبيشوف هل 1 Match Label in Enum? if yes Print Lable in Enum if No Print Int Value

            //if 0==0 yes      if 0==1 No 
            
            //if(grad==Grads.A||grad==Grads.B)
            //{
            //    Console.WriteLine("Bravo");
            //}
            //else
            //{
            //    Console.WriteLine("Fail");
            //}


            //grad = (Grads)4;//كدة الgrad شايل 4 اللى هو D مهو بيشوف القيمة دى بكام فى الEnum عشان يخزنها 
            //Console.WriteLine(grad);//بيشوف هلى grad =4 هل Mach any Lable?? if yes Print Label= F if Not Print Value =4 بس دى شايله فى الStack 4 فقط مش بتخزن القيمة زى ماهى 
            
            //==================================================================================================================
            //Gender G01= new Gender();//G01=0 New Just For Intialize Reference in Stack 
            //Console.WriteLine(G01);//if G01 Match Lablel in Enum if yes return Lable if Not return Value => None 
            //G01=Gender.Female;
            //Console.WriteLine(G01);//Print Female but refernce G01=2 in Stack
            //G01 = (Gender)10;
            //Console.WriteLine(G01);//10 this Not Match Label So Print Value 
            //G01= (Gender)1;
            //Console.WriteLine(G01);//Male this Match Label in  Enum So Print Label
            #endregion
        }
    }
}
