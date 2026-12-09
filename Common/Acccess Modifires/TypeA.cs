using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestClassLibrary.Access_Modifires
{
    public class TypeA
    {
        private int x;//default Access Modifier is Private inside Class=> is Accessible inside ites Scope  
        internal int y;
        public int z;


        //Scope inside Class => private + internal + public كله شايفه  inside Class [inside Scope]
        public void Intialize()
        {
            x = 10;
            y = 20;
            z = 30;
        }

    }
}
