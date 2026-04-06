using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp8
{
    public static class DateExtensionsatic
    {

        public static bool IsNew(this DateTime date)
        {
            return (DateTime.Now - date).TotalDays <= 7;
        }

    }
}
