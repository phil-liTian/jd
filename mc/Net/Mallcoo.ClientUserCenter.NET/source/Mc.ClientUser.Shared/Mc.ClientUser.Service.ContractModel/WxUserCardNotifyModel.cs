using Mc.Mall.Enum;
using Raven.Rpc.IContractModel;
using System;

namespace Mc.ClientUser.Service.ContractModel
{
    public class WxUserCardNotifyModel
    {
        
    }

    public class WxCardNotifyRequest : RequestModel, ISearchKey
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }
        /// <summary>
        /// 动作：1，新增；2修改;3 删除
        /// </summary>
        public int Act { get; set; }
        /// <summary>
        /// 用户授权token
        /// </summary>
        public string AuthToken { get; set; }
        /// <summary>
        /// 第三方平台用户ID
        /// </summary>
        public string OpenID { get; set; }
        /// <summary>
        /// 第三方平台用户ID-(删除会员卡操作时需要，不可以删除这个OpenID关联的卡)
        /// </summary>
        public string NotDelOpenID { get; set; }
        /// <summary>
        /// 平台类型
        /// </summary>
        public SNSType SNSType { get; set; }
        /// <summary>
        /// 变更积分
        /// </summary>
        public double Bonus { get; set; }
        /// <summary>
        /// 外部单号
        /// </summary>
        public string RefID { get; set; }

        public string GetSearchKey()
        {
            return string.Format("mid:{0}", MallID);
        }
    }

    public class WxUserCardManageNotifyRequest : RequestModel
    {
        /// <summary>
        /// 事件类型
        /// </summary>
        public string EventType { get; set; }

        /// <summary>
        /// 事件发生时间
        /// </summary>
        public DateTime EventTime { get; set; }

        /// <summary>
        /// 用户标识（小程序OpenID）
        /// </summary>
        public string OpenID { get; set; }

        /// <summary>
        /// 用户统一标识
        /// </summary>
        public string UnionID { get; set; }

        /// <summary>
        /// 微信会员卡模板ID
        /// </summary>
        public string CardID { get; set; }

        /// <summary>
        /// 微信会员Code
        /// </summary>
        public string Code { get; set; }
    }

    public class WxUserCardOpenCardNotifyRequest : RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 事件发生时间
        /// </summary>
        public DateTime EventTime { get; set; }
        /// <summary>
        /// 用户标识（小程序OpenID）
        /// </summary>
        public string OpenID { get; set; }
        /// <summary>
        /// 微信会员Code
        /// </summary>
        public string Code { get; set; }
        /// <summary>
        /// 微信AppID（小白盒拉新场景由支付系统透传）
        /// </summary>
        public string AppID { get; set; }
        /// <summary>
        /// 入会有礼活动ID（小白盒拉新场景，用于幂等）
        /// </summary>
        public string ActivityId { get; set; }
        /// <summary>
        /// 入会有礼奖励积分数（小白盒拉新场景）
        /// </summary>
        public int RewardPoints { get; set; }
    }
}
