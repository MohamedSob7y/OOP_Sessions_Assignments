using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TestClassLibrary.Access_Modifires;
namespace TestClassLibrary.Access_Modifires
{
    internal class TypeC
    {
      TypeA type=new TypeA();
        public void Inialize()
        {
            type.z = 15;//is public مش هتشوف الprivate ولا هتشوف الInternal لانك مش فى نفس الProject بتاع الTypeA عشان كدة مش عارف تشزفه 
        }
    }
}
