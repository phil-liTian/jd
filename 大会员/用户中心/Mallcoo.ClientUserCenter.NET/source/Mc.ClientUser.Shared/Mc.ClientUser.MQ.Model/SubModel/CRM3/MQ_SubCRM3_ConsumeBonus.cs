using Mc.ClientUser.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.MQ.Model.SubModel.CRM3
{
    public class MQ_SubCRM3_ConsumeBonus
    {
        /// <summary>
        /// 集团ID
        /// </summary>
        public long groupId { get; set; }
      
        /// <summary>
        ///所在商场ID
        /// </summary>
        public long projectId { get; set; }

        /// <summary>
        ///用户ID
        /// </summary>
        public long userId { get; set; }
        /// <summary>
        /// 用户外部编号
        /// </summary>
        public string userRefId { get; set; }
        /// <summary>
        /// 外部单据号,积分操作关联业务唯一ID
        /// </summary>
        public string refId { get; set; }
        /// <summary>
        ///积分动作
        /// </summary>
        public BonusAction bonusAction { get; set; }
        /// <summary>
        /// 基础积分
        /// </summary>
        public double basicConsumeBonus { get; set; }

        /// <summary>
        /// 本次获取积分（变更积分）
        /// </summary>
        public double updatedBonus { get; set; }

        /// <summary>
        ///变更后积分
        /// </summary>
        public double currentBonus { get; set; }

        /// <summary>
        /// 积分时间（产生积分业务的时间）
        /// </summary>

        public DateTime? changeTime { get; set; }
        /// <summary>
        ///商家ID
        /// </summary>
        public long shopId { get; set; }

        /// <summary>
        /// 消费金额
        /// </summary>
        public double amount { get; set; }
        /// <summary>
        /// 交易单号
        /// </summary>
        public string tradeNo { get; set; }
        /// <summary>
        /// 交易流水号
        /// </summary>
        public string tradeSerialNo { get; set; }
        /// <summary>
        /// 设备ID
        /// </summary>
        public string deviceId { get; set; }

        /// <summary>
        /// 交易时间
        /// </summary>
        public DateTime tradeTime { get; set; }
        /// <summary>
        /// 消费积分来源
        /// </summary>
        public ConsBonusOrigin consBonusOrigin { get; set; }
        /// <summary>
        /// 应用渠道ID
        /// </summary>
        public string appChannelID { get; set; }
        /// <summary>
        /// 应用渠道名称
        /// </summary>
        public string appChannelName { get; set; }
        /// <summary>
        /// 描述
        /// </summary>
        public string remark { get; set; }
        /// <summary>
        /// 业务来源ID
        /// </summary>
        public string businessSourceId { get; set; }
        /// <summary>
        /// 业务来源自定义数据
        /// </summary>
        public string businessSourceData { get; set; }
        /// <summary>
        /// 会员卡当前卡等级ID(积分前会员等级)
        /// </summary>
        public long cardTypeId { get; set; }
        /// <summary>
        /// 小票图片
        /// </summary>
        public List<string> consumePhotoList { get; set; }
        /// <summary>
        /// 命中消费活动规则2
        /// </summary>
        public List<BonusActivityRuleInfoMqEvent> bonusActivityRuleInfoList { get; set; }
    }

    public class BonusActivityRuleInfoMqEvent
    {
        /// <summary>
        /// 倍率
        /// </summary>
        public decimal multiple { get; set; }
        /// <summary>
        /// 获得积分(倍率计算之后的数值)
        /// </summary>
        public double bonus { get; set; }
        /// <summary>
        /// 消费活动积分规则ID
        /// </summary>
        public long mBonusActivityRuleId { get; set; }
        /// <summary>
        /// 规则名称
        /// </summary>
        public string ruleName { get; set; }
        /// <summary>
        /// 是否叠加
        /// </summary>
        public bool enjoyAlone { get; set; }
        /// <summary>
        /// 活动积分清零时间
        /// </summary>
        public int activityClearTimeType { get; set; }
        /// <summary>
        /// 清零时间
        /// </summary>
        public DateTime? bonusClearTime { get; set; }
        /// <summary>
        /// 每人额外赠送积分最大值
        /// </summary>
        public double? additionalGiveBonusMax { get; set; }
        /// <summary>
        /// 基础积分
        /// </summary>
        public double basicsBonus { get; set; }
        /// <summary>
        /// 额外积分
        /// </summary>
        public double additionalBonus { get; set; }
        /// <summary>
        /// 积分类型 ：1代表基础积分，2代表活动积分
        /// </summary>
        public int bonusType { get; set; }
    }
}
