using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.LiteApp.Business
{
    public static class Extensons
    {
        public static bool IsEmptyList<T>(this List<T> list)
        {
            return list == null || list.Count == 0;
        }
    }
}
