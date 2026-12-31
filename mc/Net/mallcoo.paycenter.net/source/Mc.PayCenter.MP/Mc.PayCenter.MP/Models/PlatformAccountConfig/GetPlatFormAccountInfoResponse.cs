using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.PayCenter.MP.Models.PlatformAccountConfig
{
    public class GetPlatFormAccountInfoResponse : ResponseModel<PlatFormAccountInfo>
    {

    }

    public class PlatFormAccountInfo
    {
        /// <summary>
        /// 电商平台账号
        /// </summary>
        public long PlatFormAccountId { get; set; }

    }

}