using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ass4
{
    internal class Complex_Number
    {
        public int Real {  get; set; }
        public int img {  get; set; }

        public override string ToString()
        {
            return $"{Real}+{img}";
        }

        public static Complex_Number operator + (Complex_Number a, Complex_Number b)
        {
            Complex_Number result = new Complex_Number();
            result.Real = a?.Real??0+(b?.Real??0);
            result.img = a?.img ?? 0 + (b?.img ?? 0);
            return result ; 
        } 
        public static Complex_Number operator - (Complex_Number a, Complex_Number b)
        {
            Complex_Number result = new Complex_Number();
            if(a.Real >= b.Real) {
                result.Real = a?.Real ?? 0 - b?.Real ?? 0;
                result.img = a?.img ?? 0 - b?.img ?? 0;
                return result ;
            }
            else
            {
                {
                    result.Real = b?.Real ?? 0 - a?.Real ?? 0;
                    result.img = b?.img ?? 0 - a?.img ?? 0;
                    return result ;
                }
            }

        }
    }
}
