using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Mc.Lottery.Enum;

namespace Mc.Mall.MP.WebSite.Areas.API.Model.DTO
{
    public class LotteryInfoModel
    {
        /// <summary>
        /// 编号
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 抽奖类型
        /// </summary>
        public string Type { get; set; }

        /// <summary>
        ///抽奖 开始时间
        /// </summary>
        public DateTime StartTime { get; set; }

        /// <summary>
        ///抽奖 结束时间
        /// </summary>
        public DateTime EndTime { get; set; }

        /// <summary>
        ///状态 1|启用  0| 禁用  -1|删除
        /// </summary>
        public Status Status { get; set; }

    }
}