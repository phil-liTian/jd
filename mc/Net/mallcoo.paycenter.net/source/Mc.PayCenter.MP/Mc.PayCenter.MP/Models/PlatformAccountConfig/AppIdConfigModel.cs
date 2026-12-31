using Mc.PayCenter.Entity;
using Mc.PayCenter.Enum.PlatformAccount;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Web;

namespace Mc.PayCenter.MP.Models.PlatformAccountConfig
{

    public class AppIdConfigModelListResponse : ResponseModel<List<AppIdConfigInfo>>
    {
        [DataMember(Name = "totalCount")]
        public long Count { get; set; }
    }
}