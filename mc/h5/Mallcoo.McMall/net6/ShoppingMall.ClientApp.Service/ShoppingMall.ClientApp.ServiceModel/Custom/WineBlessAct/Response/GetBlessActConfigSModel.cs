using System;
using System.Collections.Generic;

namespace ShoppingMall.ClientApp.ServiceModel.Custom.WineBlessAct.Response
{
    public class GetBlessActConfigSModel
    {
        /// <summary>
        /// 活动期数标识
        /// </summary>
        public string RoundNo { get; set; }

        /// <summary>
        /// 单人领券上限
        /// </summary>
        public int UserLimitCount { get; set; }

        /// <summary>
        /// 活动开始时间
        /// </summary>
        public DateTime ActStartTime { get; set; }

        /// <summary>
        /// 活动结束时间
        /// </summary>
        public DateTime ActEndTime { get; set; }
        /// <summary>
        /// 祝福语模板
        /// </summary>
        public List<string> BlessMsgLit { get; set; }
    }
}
