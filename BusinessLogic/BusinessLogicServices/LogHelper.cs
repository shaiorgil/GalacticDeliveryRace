using System;
using System.Collections.Generic;
using System.Text;

namespace BusinessLogic.BusinessLogicServices
{
    public static class LogHelper
    {
        public static void Log(string text)
        {
            Console.WriteLine($"{DateTime.UtcNow}(UTC) BL  log: {text}");
        }
    }
}
