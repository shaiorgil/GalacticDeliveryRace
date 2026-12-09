using System;
using System.Collections.Generic;
using System.Text;

namespace DataAccessLayer
{
    public class RepoHelper
    {
        public static void Log(string text)
        {
            Console.WriteLine($"{DateTime.UtcNow}(UTC) DAL log: {text}");
        }
    }
}
