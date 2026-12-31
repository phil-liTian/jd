using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.ClientUser.MP.WebSite
{
    public class LotteryModelResult
    {


        public int m { get; set; }

        public string e { get; set; }

        public List<LotteryModel> d { get; set; }
    }
    public class LotteryModel
    {
        public long ID { get; set; }

        public string Name { get; set; }

        public string DisplayTimeEnd { get; set; }

        public string DisplayTimeBegin { get; set; }

        public int Type { get; set; }

        public string TypeName { get; set; }
    }
}