using System;
using System.Collections.Generic;
using System.Text;

namespace Mc.Gift.BaseRepository
{
    public class DBConfigHelp
    {
        /// <summary>
        /// 礼品卡库
        /// </summary>
        public static string MongoDB_MP_Gift = string.Empty;

        public static void Init(string sp_gift)
        {
            MongoDB_MP_Gift = sp_gift;
        }
    }
}
