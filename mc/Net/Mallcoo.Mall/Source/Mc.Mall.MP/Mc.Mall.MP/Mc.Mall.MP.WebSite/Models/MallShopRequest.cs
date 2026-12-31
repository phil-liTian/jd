using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.Mall.MP.WebSite.Models
{
    public class MallShopRequest
    {
        public long MallID { get; set; }
    }


    public class CheckProjectAdvertiseStatusRequest
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        public CheckProjectAdvertiseStatusRequest() { }

        public CheckProjectAdvertiseStatusRequest(long mallID)
        {
            MallID = mallID;
        }
    }

}