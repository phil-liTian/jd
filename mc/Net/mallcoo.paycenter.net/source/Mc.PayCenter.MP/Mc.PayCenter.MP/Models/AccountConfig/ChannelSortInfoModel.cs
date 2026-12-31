using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.PayCenter.MP.Models.AccountConfig
{
    public class ChannelSortInfoModel
    {

        public string GroupName { get; set; }
        public int ChannelCode { get; set; }
        public int SortID { get; set; }
    }

    public class ChannelNameComparer : IEqualityComparer<ChannelSortInfoModel>
    {
        public bool Equals(ChannelSortInfoModel c1, ChannelSortInfoModel c2)
        {
            if (c1 == null)
                return c2 == null;
            return c1.GroupName == c2.GroupName;
        }

        public int GetHashCode(ChannelSortInfoModel p)
        {
            if (p == null)
                return 0;
            return p.GroupName.GetHashCode();
        }
    }
}