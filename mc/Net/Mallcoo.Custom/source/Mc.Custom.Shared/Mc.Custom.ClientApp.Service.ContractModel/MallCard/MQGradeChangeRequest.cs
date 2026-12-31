using Mc.ClientUser.Enum;
using Raven.Rpc.IContractModel;
using System;

namespace Mc.Custom.ClientApp.Service.ContractModel.MallCard
{
    public class MQGradeChangeRequest : RequestModel, ISearchKey
    {
        public string MallType { get; set; }
        public MQGradeChangeModel Data { get; set; }
        public string GetSearchKey()
        {
            return $"mid:{Data.MallID},uid:{Data.UserID}";
        }
    }
    public class MQGradeChangeModel
    {
        /// <summary>
        /// 事件ID
        /// </summary>
        public long EventID { get; set; }
        /// <summary> 
        /// 商场ID 
        /// </summary> 
        public long MallID { get; set; }
        /// <summary> 
        /// 用户ID 
        /// </summary> 
        public long UserID { get; set; }
        /// <summary>
        /// 会员卡号
        /// </summary>
        public string CardNo { get; set; }
        /// <summary>
        /// 升降级类型 0升级，1降级
        /// </summary>
        public int GradeType { get; set; }

        /// <summary>
        /// 会员卡等级名称(调整后)
        /// </summary>
        public string TitleAfter { get; set; }
        /// <summary>
        /// 会员卡等级ID（调整后）
        /// </summary>
        public long CardTypeAfterID { get; set; }

        /// <summary>
        /// 会员卡等级名称（调整前）
        /// </summary>
        public string TitleBefore { get; set; }
        /// <summary>
        /// 会员卡等级ID（调整前）
        /// </summary>
        public long CardTypeBeforeID { get; set; }
        /// <summary>
        /// 升降级时间
        /// </summary>
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 变动备注
        /// </summary>
        public string Desc { get; set; }
        /// <summary> 
        /// 升降级规则ID 
        /// </summary> 
        public long? GradeChangeRuleID { get; set; }

        /// <summary> 
        /// 升降级变更类型 
        /// </summary> 
        public GradeChangeType? GradeChangeType { get; set; }
        /// <summary>
        /// 等级变更记录ID
        /// </summary>
        public string GradeChangeID { get; set; }
    }
}
