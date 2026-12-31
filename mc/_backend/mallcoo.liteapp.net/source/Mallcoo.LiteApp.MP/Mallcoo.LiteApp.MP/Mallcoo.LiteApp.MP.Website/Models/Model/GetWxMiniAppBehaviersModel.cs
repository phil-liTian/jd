using Mallcoo.LiteApp.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mallcoo.LiteApp.MP.Models
{
    /// <summary>
    /// 小程序异常信息列表查询
    /// </summary>
    public class GetWxMiniAppBehaviersModel
    {
        public Pager<GetWxMiniAppBehavierPageEntity> MiniAppBehaviers { get; set; }
    }

    /// <summary>
    /// 小程序行为实体
    /// </summary>
    public class GetWxMiniAppBehavierPageEntity
    {
     
        public long ID { get; set; }

        public string AppPath { get; set; }

        public long MallId { get; set; }

        public long UserId { get; set; }

        public string UUID { get; set; }

        public DateTime OccurrenceTime { get; set; }
    }


}