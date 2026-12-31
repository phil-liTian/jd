using Mc.Mall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Mc.ClientUser.Service.ContractModel
{

    #region 签到奖励列表查询
    public class UserRewardCModel
    {
        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        #region 券
        /// <summary>
        /// 投放ID
        /// </summary>
        public long LaunchID { get; set; }
        /// <summary>
        /// 券规则ID
        /// </summary>
        public long CouponRuleID { get; set; }
        /// <summary>
        /// 券ID
        /// </summary>
        public long CouponID { get; set; }
        /// <summary>
        /// 是否领取
        /// </summary>
        public bool CouponIsGet { get; set; }
        #endregion

        #region 积分
        /// <summary>
        /// 奖励值（积分）
        /// </summary>
        public double? Points { get; set; }
        #endregion

        #region 抽奖
        /// <summary>
        /// 抽奖ID
        /// </summary>
        public long LotteryID { get; set; }
        /// <summary>
        /// 奖励次数
        /// </summary>
        public int LotteryCount { get; set; }
        /// <summary>
        /// 抽奖名称
        /// </summary>
        public string LotteryName { get; set; }
        /// <summary>
        /// 抽奖机会版本：2-新版2.0
        /// </summary>
        public int LotteryVersion { get; set; }
        /// <summary>
        /// 抽奖地址
        /// </summary>
        public string LotteryUrl { get; set; }
        /// <summary>
        /// 抽奖开始时间
        /// </summary>
        public DateTime? LotteryTimeBegin { get; set; }
        /// <summary>
        /// 抽奖结束时间
        /// </summary>
        public DateTime? LotteryTimeEnd { get; set; }
        #endregion

        /// <summary>
        /// 业务单号 
        /// </summary>
        public string TranID { get; set; }

        /// <summary>
        /// 奖励类型
        /// </summary>
        public RewardType RewardType { get; set; }

        /// <summary>
        ///记录创建时间
        /// </summary>
        public DateTime CreateTime { get; set; }
    }

    public class UserRewardCModelRequest : RequestModel
    {

        public long MallID { get; set; }
        public long UserID { get; set; }
        public RewardType? RewardType { get; set; }
        public int PageIndex { get; set; }
        public int PageSize { get; set; }
    }
    public class UserRewardCModelResponse : ResponseModel<List<UserRewardCModel>>
    {
        /// <summary>
        /// 页码
        /// </summary>
        //public long PageCount { get; set; }
    }
    #endregion

    #region 签到发券列表查询

    public class UserCouponCModel
    {
        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 券规则ID
        /// </summary>
        public long CouponRuleID { get; set; }
        /// <summary>
        /// 券ID
        /// </summary>
        public long CouponID { get; set; }
        /// <summary>
        /// 关联ID（触发发券业务的ID），此处为签到ID
        /// </summary>
        //public long RefID { get; set; }
        /// <summary>
        /// 业务单号 
        /// </summary>
        public string TranID { get; set; }
        /// <summary>
        /// 投放ID
        /// </summary>
        public long LaunchID { get; set; }
        /// <summary>
        /// 业务类型（1：签到，2：XXXXXXXX,需要使用发券功能业务再拓展）
        /// </summary>
        public int BusinessType { get; set; }
        /// <summary>
        /// 是否领取
        /// </summary>
        public bool CouponIsGet { get; set; }
        /// <summary>
        ///记录创建时间
        /// </summary>
        public DateTime CreateTime { get; set; }

    }

    public class UserCouponCModelRequest : RequestModel
    {
        public long MallID { get; set; }
        public long UserID { get; set; }
        public int PageIndex { get; set; }
        public int PageSize { get; set; }
    }

    public class UserCouponCModelResponse : ResponseModel<List<UserCouponCModel>>
    {
        /// <summary>
        /// 页码
        /// </summary>
        //public long PageCount { get; set; }
    }
    #endregion

    #region 签到领券

    public class GetCouponModel
    {
        /// <summary>
        /// 微信cardid
        /// </summary>
        public string WxCardID { get; set; }
        /// <summary>
        /// 验证码
        /// </summary>
        public string VCode { get; set; }

        /// <summary>
        /// 是否触发微信领券
        /// </summary>
        public bool IsRunWXAddCard { get; set; }
    }
    public class GetCouponResponse : ResponseModel<GetCouponModel>
    {
    }

    public class GetCouponRequest : RequestModel
    {
        public long MallID { get; set; }
        /// <summary>
        /// 券ID
        /// </summary>
        //public long CouponID { get; set; }
        /// <summary>
        /// 单号ID
        /// </summary>
        public string TranID { get; set; }
        /// <summary>
        /// 平台类型（1：APP，2：Lapp，3：微信）
        /// </summary>
        public int OpType { get; set; }
        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }
    }

    #endregion


}
