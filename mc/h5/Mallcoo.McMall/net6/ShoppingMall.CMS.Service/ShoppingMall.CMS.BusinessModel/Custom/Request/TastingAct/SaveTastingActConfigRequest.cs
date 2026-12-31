using ShoppingMall.Enum.Custom;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.Custom.Request
{
    /// <summary>
    /// 保存酒局配置接口 入参
    /// </summary>
    public class SaveTastingActConfigRequest
    {
        /// <summary>
        /// 活动ID
        /// </summary>
        public string TacID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 活动主办方类型
        /// </summary>
        public TastingActOrganizerType OrganizerType { get; set; }

        /// <summary>
        /// 联系人手机号
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 总库存
        /// </summary>
        public int StoreCount { get; set; }

        /// <summary>
        /// 用户最大创建酒局数量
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
        /// 企微码ID
        /// </summary>
        public string EnChatCodeID { get; set; }

        /// <summary>
        /// 关联ID（创建来源ID）
        /// </summary>
        public string RefID { get; set; }

        /// <summary>
        /// 是否唯一码
        /// </summary>
        public bool IsUniqueCode { get; set; }
    }
}
