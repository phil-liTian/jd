using Mc.Mall.Enum;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.ClientUser.Enum;

namespace Mc.ClientUser.API.ContractModel
{
    /// <summary>
    /// 优惠券列表
    /// </summary>
    public class DiscountModel
    {
        public long mallID { get; set; }
        #region 签到记录
        /// <summary>
        /// 签到记录相关TranID（命中送券规则的签到记录）
        /// </summary>
        public string TranID { get; set; }
        /// <summary>
        /// 签到日期String
        /// </summary>
        public string CheckinDateString { get; set; }
        /// <summary>
        /// 签到日期
        /// </summary>
        public DateTime CheckinDate { get; set; }
        #endregion

        #region 券


        #region 券规则
        /// <summary>
        /// 卡券规则ID
        /// </summary>
        public long CouponRuleID { get; set; }
        /// <summary>
        /// 投放ID
        /// </summary>
        public long PutOnID { get; set; }
        #endregion

        #region 券、WxCardID
        /// <summary>
        /// 券ID
        /// </summary>
        public long CouponID { get; set; }
        #endregion

        /// <summary>
        /// 优惠名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 券图片
        /// </summary>
        public string Url { get; set; }

        /// <summary>
        /// 副标题
        /// </summary>
        public string SubTitle { get; set; }

        public string IconTypeName { get; set; }

        /// <summary>
        /// 用户已经领取
        /// </summary>
        public long UserGetCount { get; set; }

        /// <summary>
        /// 是否少量剩余
        /// </summary>
        public bool IsLessSurplus { get; set; }

        /// <summary>
        /// 状态-1:已过期；0:已领完；1:已领取；2:未领取；3：已使用；4：已转赠
        /// </summary>
        public int Status { get; set; }

        /// <summary>
        /// 券的状态描述
        /// </summary>
        public string StatusDesc { get; set; }

        /// <summary>
        /// 有效期
        /// </summary>
        public string TimeBeginAEnd { get; set; }

        #endregion

        #region 积分
        /// <summary>
        /// 奖励值（积分）
        /// </summary>
        public string Points { get; set; }
        #endregion

        #region 抽奖
        /// <summary>
        /// 抽奖ID
        /// </summary>
        public long LotteryID { get; set; }
        /// <summary>
        /// 奖励次数
        /// </summary>
        public string LotteryCount { get; set; }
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
        /// <summary>
        /// 有效期描述字段
        /// </summary>
        public string LotteryExpiration { get; set; }
        #endregion



        /// <summary>
        /// 奖励类型
        /// </summary>
        public RewardType RewardType { get; set; }

    }

    /// <summary>
    /// 获取奖品列表
    /// </summary>
    public class ChekinRewardListRequest : RequestModel,ISearchKey
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        public RewardType? RewardType { get; set; }
        public int PageIndex { get; set; }
        public int PageSize { get; set; }

        public string GetSearchKey()
        {
            return string.Format("mid:{0}", MallID);
        }
    }

    public class ChekinRewardListResponse : ResponseModel<List<DiscountModel>>
    {

    }

    /// <summary>
    /// 领券请求
    /// </summary>
    public class GetCouponRequest : RequestModel,ISearchKey
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 投放ID
        /// </summary>
        public long PutOnID { get; set; }
        /// <summary>
        /// 签到TranID
        /// </summary>
        public string TranID { get; set; }
        /// <summary>
        /// 是否来自微信
        /// </summary>
        public bool IsFromWX { get; set; }

        public string GetSearchKey()
        {
            return string.Format("mid:{0}", MallID);
        }
    }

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


    public class GetCheckinRuleListRequest : RequestModel,ISearchKey
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        public string GetSearchKey()
        {
            return string.Format("mid:{0}", MallID);
        }
    }
}
