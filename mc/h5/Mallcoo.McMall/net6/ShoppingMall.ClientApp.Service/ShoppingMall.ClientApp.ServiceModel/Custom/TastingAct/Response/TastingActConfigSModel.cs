using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel.Custom.TastingAct.Response
{
    /// <summary>
    /// 酒局首页配置返回Model
    /// </summary>
    public class TastingActConfigSModel
    {
        /// <summary>
        /// 投放库存
        /// </summary>
        public int StoreCount { get; set; }

        /// <summary>
        /// 剩余库存
        /// </summary>
        public int StoreOverCount { get; set; }

        /// <summary>
        /// 组局完成数量（表示一共几个人参与了才算组局成功）
        /// </summary>
        public int ParticipantComposedCount { get; set; }

        /// <summary>
        /// 是否可用（true：可用，false：不可用）
        /// </summary>
        public bool IsEnable { get; set; }

        /// <summary>
        /// 当前用户是否可创建酒局（true：可创建，false：不可创建）
        /// </summary>
        public bool CanCreateAct { get; set; }

        /// <summary>
        /// 活动执行状态（1：没有活动，2：即将开始，3：进行中，4：已结束）
        /// </summary>
        public int ActStatus { get; set; }

        /// <summary>
        /// 活动是否已终结（true：已终结）
        /// 比如：下线
        /// </summary>
        public bool IsActFinaly { get; set; }

        /// <summary>
        /// 用户最大创建酒局数量
        /// </summary>
        public int UserLimitCount { get; set; }

        /// <summary>
        /// 当前登录用户昵称
        /// </summary>
        public string NickName { get; set; }

        /// <summary>
        /// 活动开始时间
        /// </summary>
        public DateTime ActStartTime { get; set; }

        /// <summary>
        /// 活动结束时间
        /// </summary>
        public DateTime ActEndTime { get; set; }

        /// <summary>
        /// 当前时间
        /// </summary>
        public DateTime NowTime { get; set; }

        /// <summary>
        /// 企微码ID
        /// </summary>
        public string EnChatCodeID { get; set; }

        /// <summary>
        /// 用户是否已关注企微（true：已关注：false：未关注）
        /// </summary>
        public bool IsFollowEnChat { get; set; }

        /// <summary>
        /// 1 经销商 2 平台 3 平台开盒有礼
        /// </summary>
        public int ActType { get; set; }
    }
}
