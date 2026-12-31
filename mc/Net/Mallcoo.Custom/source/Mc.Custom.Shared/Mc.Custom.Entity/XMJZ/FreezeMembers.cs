using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.XMJZ
{
    /// <summary>
    /// 厦门加州商业广场
    /// 冻结会员
    /// </summary>
    public class FreezeMembers : LBaseMPEntity
    {
        /// <summary>
        /// 会员用户ID
        /// </summary>
        public long UserId { get; set; }
        /// <summary>
        /// 会员名称
        /// </summary>
        public string UserName { get; set; }
        /// <summary>
        /// 冻结时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime FreezeTime { get; set; }
        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }
        /// <summary>
        /// 卡号
        /// </summary>
        public string CardNo { get; set; }
        /// <summary>
        /// 当前积分
        /// </summary>
        public double Integral { get; set; }

        /// <summary>
        /// 商户ID
        /// </summary>
        public long? ShopID { get; set; }
        /// <summary>
        /// 本次触发值(积分Or次数)
        /// </summary>
        public string Value { get; set; }
        /// <summary>
        /// 规则值(积分Or次数)
        /// </summary>
        public string RuleValue { get; set; }
        /// <summary>
        /// 触发积分上限类型(0:全部，1:消费积分，4:积分调整，10:新用户奖励积分，7:签到奖励积分，12:完善个人资料奖励，6:抽奖发放积分等)积分动作枚举
        /// </summary>
        public int BonusAction { get; set; }
        /// <summary>
        /// 当前积分类型(本笔)积分动作枚举
        /// </summary>
        public int CurBonusAction { get; set; }
        /// <summary>
        /// 积分上限场景类型(1:商场，2:商户)
        /// </summary>
        public int BonusLimitSceneType { get; set; }
        /// <summary>
        /// 积分上限对象类型(1:商场Or商户，2:个人)
        /// </summary>
        public int BonusLimitObjType { get; set; }
        /// <summary>
        /// 积分上限动作类型(1:积分，2:次数)
        /// </summary>
        public int BonusLimitActionType { get; set; }
        /// <summary>
        /// 时间类型(1:每天，2:每月)
        /// </summary>
        public int BonusLimitTimeType { get; set; }
        /// <summary>
        /// 描述(超上线原因)
        /// </summary>
        public string Desc { get; set; }

        /// <summary>
        /// 会员状态冻结说明
        /// 用户推送消息
        /// </summary>
        [BsonIgnore]
        public string Reason
        {
            get
            {
                string result = string.Empty;
                if (BonusLimitTimeType == 1)
                {
                    if (BonusLimitActionType == 2)
                        result = $"您当天在本商场积分次数已达上限{ RuleValue}次";
                    else if (BonusLimitActionType == 1)
                        result = $"您当天在本商场积分值已达上限{ RuleValue }";
                }
                else
                {
                    if (BonusLimitActionType == 2)
                        result = $" 您当月在本商场积分次数已达上限{ RuleValue}次";
                    else if (BonusLimitActionType == 1)
                        result = $" 您当月在本商场积分值已达上限{ RuleValue }";
                }
                return result;
            }
        }
        /// <summary>
        /// 消息发送结果
        /// </summary>
        public List<MsgDetail> MsgDetails { get; set; }
    }
    public class MsgDetail
    {
        /// <summary>
        /// 消息渠道
        /// </summary>
        public string Channel { get; set; }
        /// <summary>
        /// 信息发送状态
        /// </summary>
        public int msgSendStatus { get; set; }
        /// <summary>
        /// 信息发送备注
        /// </summary>
        public string msgSendRemark { get; set; }
    }
}
