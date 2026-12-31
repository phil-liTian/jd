using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.Tuan.MP.WebSite.Models.Tuan.Params
{
    public class GetTuanListByIdsRequest
    {
        /// <summary>
        /// 需要查询的TuanID集合【必填】
        /// </summary>
        public List<long> TuanIdList { get; set; }

        /// <summary>
        /// 团购ID
        /// </summary>
        public long MallId { get; set; }

    }
}