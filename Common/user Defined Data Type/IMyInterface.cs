using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Common_For_Session01.user_Defined_Data_Type
{
    internal interface IMyInterface
    {
        //بيطبق فكرة الInhertiance + Abstraction 
        //بنكتب جواهاه => Signature of Method ,Property+ Default implemented Method  وهيجى class يمضى على الinterface دا ويعمله implementation then Excute implementation for this Method or Property 
        //From C# 08 تقدر تعمل Default implemented Method دى عشان لو عندى اكتر من class implement this interface بيعموا نفس الimplemntation for this Method 

        //access Modifier Inside Interface: For Sinature of Method + Property كله تمم معادا اPrivate 
        //Default implemented method has access modifier كله 

        //by default Access Modifier Inside Interface: public 
    }
}
