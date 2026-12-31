using Mc.Mall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace OuterApi.Models.EnergyMonster
{
    public class BaseRequest : RequestModelWithSign
    {
        public string Method { get; set; }
    }
    public class GetUserByMobileRequest : BaseRequest
    {
        /// <summary>
        /// 手机号
        /// </summary>
        [APISign("mobile")]
        public string Mobile { get; set; }
    }
    /// <summary>
    /// 手机号直接开通会员卡
    /// </summary>
    public class OpenUserMallcardByMobileRequest : BaseRequest
    {
        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 数据来源
        /// </summary>
        public int? DataSource { get; set; }
    }

    /// <summary>
    /// 根据手机号增加会员积分
    /// </summary>
    public class UserScorePlusByMobileRequest : BaseRequest
    {
        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 需要增加的积分
        /// </summary>
        public double Score { get; set; }

        /// <summary>
        /// 事物ID（当前应用下不得重复，保证提交的唯一性）
        /// </summary>
        public string TransID { get; set; }

        /// <summary>
        /// 积分事件
        /// </summary>
        public int ScoreEvent { get; set; }

        /// <summary>
        /// 积分原因
        /// </summary>
        public string Reason { get; set; }
    }

    /// <summary>
    /// 根据手机号扣减会员积分
    /// </summary>
    public class UserScoreSubtractByMobileRequest : BaseRequest
    {
        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 需要扣减的积分
        /// </summary>
        public double Score { get; set; }

        /// <summary>
        /// 事物ID（当前应用下不得重复，保证提交的唯一性）
        /// </summary>
        public string TransID { get; set; }

        /// <summary>
        /// 积分事件
        /// </summary>
        public int ScoreEvent { get; set; }

        /// <summary>
        /// 积分原因
        /// </summary>
        public string Reason { get; set; }
    }

}