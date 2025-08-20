using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LoadingClass
{
    public class Utils
    {
        public static string GetApplicationConfigValue(string nombre)
        {
            return Convert.ToString(System.Configuration.ConfigurationManager.AppSettings[nombre]);
        }
    }
}
