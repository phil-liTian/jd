using ShoppingMall.Enum.Custom;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.Custom.Response
{
    /// <summary>
    /// 酒局配置Model
    /// </summary>
    public class TastingActConfigModel
    {
        /// <summary>
        /// 主键
        /// </summary>
        public string ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 活动主办方类型
        /// </summary>
        public TastingActOrganizerType OrganizerType { get; set; }

        /// <summary>
        /// 活动主办方类型描述
        /// </summary>
        public string OrganizerTypeDesc { get; set; }

        /// <summary>
        /// 活动主办方名称
        /// </summary>
        public string OrganizerName { get; set; }

        /// <summary>
        /// 联系人手机号
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 投放库存
        /// </summary>
        public int StoreCount { get; set; }

        /// <summary>
        /// 剩余库存
        /// </summary>
        public int StoreOverCount { get; set; }

        /// <summary>
        /// 用户最大创建酒局数量
        /// </summary>
        public int UserLimitCount { get; set; }

        /// <summary>
        /// 活动开始时间（站点对DateTime的格式支持有问题，所以此处换成string）
        /// </summary>
        public string ActStartTime { get; set; }

        /// <summary>
        /// 活动结束时间（站点对DateTime的格式支持有问题，所以此处换成string）
        /// </summary>
        public string ActEndTime { get; set; }

        /// <summary>
        /// 活动有效期描述
        /// </summary>
        public string ActTimeDesc { get; set; }

        /// <summary>
        /// 活动状态描述
        /// </summary>
        public string ConfigStatusDesc { get; set; }

        /// <summary>
        /// 上下线状态
        /// </summary>
        public TastingActOnlineState OnlineState { get; set; }

        /// <summary>
        /// 上下线状态描述
        /// </summary>
        public string OnlineStateDesc { get; set; }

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
