using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Common_For_Session01.user_Defined_Data_Type
{
    internal enum MyEnum
    {
        //Conatin List of Constant Values [Labled] without any access Modifier

        //Enum is Value Type Stored in Stack Has Predefined Constant Values with Labled Names
        //المفروض بتتخرن القيم دى فى الDB as int Values مش زى ماهى =>
        //ولما تتخزن فى الEnum تاخد Default Value = Zero 
        //طب لو انا حددت الdefault مثلا انه يبدا من رقم 1 وعد بعدها يبقى كدةتعد من 1 الى الاخر انما لو مديتهوش اى حاجة هياخد الdefault value 
        //انا بعمل enum عشان اجبر الUser انه يبعتلى قيم من اللى موجودة داخل الEnum دا فقط انما لو انا عالم string مفيش اى Constrain يمنعنى انى ادخل اى قيم عشان كدة فى الحجات الثابته ومعروفة قيمها زى مثلا Gender وايام الاسبوع والشهور دى ثابته عمرها ماتتغير عشان كدة اعملها Enum 

        //Male,//Store in Databse as int Value طالماانا مدخلتهلهاش اى قيمة تاخد zero 
        //Female//تاخد واحد represent 1 in IL 


        //Male=1,//Store in Db and Represent this Value as 1 in Db In Il 
        //Female=2, //Represent as 2 حتى من غير ماكتبها 
        //كدة اجبرتك انك تحطلى القيمة اما male or Femal مفيش اى قيم تانى غير دول 


    }
}
