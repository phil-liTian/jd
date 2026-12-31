using Mc.PayCenter.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.PayCenter.MP.Models.PlatformAccountConfig
{
    public class AppIdConfigAddModel
    {
        /// <summary>
        /// 电商平台账号
        /// </summary>
        public long AccountId { get; set; }


        public List<AppIdConfigInfo> BindAppIdConfigList { get; set; }
    }
}