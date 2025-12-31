using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WpfApprentissage.Utils.MtdDtm
{
    public class Conversion
    {
        public static double mtd(double mm)
        {
            return mm * 96 / 25.4; //mtd = 96 / 25.4
        }
        //1 mm = 96/25.4 
        public static double dtm(double dpi)
        {
            return dpi * 25.4 / 96;
        }
    }


}
