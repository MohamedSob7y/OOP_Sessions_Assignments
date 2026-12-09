using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestClassLibrary.Access_Modifires
{
    internal class TypeB
    {
        TypeA Type = new TypeA();
        public void Iniatlize()
        {
            Type.z = 15;//is public 
            Type.y = 20;//is internal دى شايفها عادى عشان الclass موجود فى نفس الProject اللى موجود فيه الclass  Type A 
            //private is Not Accessbile 
        }
    }
}
