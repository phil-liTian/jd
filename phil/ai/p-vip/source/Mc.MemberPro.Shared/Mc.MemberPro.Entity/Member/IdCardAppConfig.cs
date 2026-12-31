using Mc.MemberPro.Enum.Member;
using MongoDB.Bson.Serialization.Attributes;

namespace Mc.MemberPro.Entity
{
    /// <summary>
    /// 身份证认证服务App配置
    /// </summary>
    [BsonIgnoreExtraElements]
    public class IdCardAppConfig : BaseMallEntity
    {
        #region 高级配置
        /// <summary>
        /// 付费会员收益显示
        /// </summary>
        public bool IncomeVisible { get; set; }
        /// <summary>
        /// 是否需要实名认证
        /// </summary>
        public bool IsCheckIdCard { get; set; }

        /// <summary>
        /// 实名认证配置类型
        /// </summary>
        public CheckIdCardType CheckIdCardType { get; set; }

        /// <summary>
        /// 延迟需求通知（true：延迟，false：即时）
        /// </summary>
        public bool DelayRenewInform { get; set; }
        #endregion

        #region 实名认证账号
        /// <summary>
        /// AppID或叫AppKey
        /// </summary>
        public string AppID { get; set; }
        public string AppSecret { get; set; }
        public string AppCode { get; set; }
        #endregion
    }
}
