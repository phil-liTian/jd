using Mc.ClientUser.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.MQ.Model
{
    /// <summary>
    ///消费积分事件
    /// </summary>
    public class MQConsumeBonus
    {
        /// <summary>
        ///商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商场名称
        /// </summary>
        public string MallName { get; set; }

        /// <summary>
        ///商家ID
        /// </summary>
        public long? ShopID { get; set; }

        /// <summary>
        /// 商家名称
        /// </summary>】
        public string ShopName { get; set; }
        /// <summary>
        /// 商户编号（ShopID、ShopCode）
        /// </summary>
        public string ShopCode { get; set; }

        /// <summary>
        ///用户ID
        /// </summary>
        public long UserID { get; set; }

        /// <summary>
        ///用户姓名
        /// </summary>
        public string UserName { get; set; }

        /// <summary>
        ///会员卡No
        /// </summary>
        public string CardNo { get; set; }

        /// <summary>
        /// 用户手机
        /// </summary>
        public string Mobile
        {
            get
            {
                if (!string.IsNullOrWhiteSpace(_Mobile) && _Mobile.StartsWith("Phone"))
                {
                    return "";
                }

                return _Mobile;
            }

            set { _Mobile = value; }
        }
        /// <summary>
        ///手机号
        /// </summary>
        private string _Mobile { get; set; }

        #region 消费积分相关
        /// <summary>
        ///业态ID
        /// </summary>
        public int? CommercialTypeID { get; set; }

        /// <summary>   
        /// 业态名称
        /// </summary>
        public string CommercialTypeName { get; set; }

        /// <summary>
        /// 消费金额
        /// </summary>
        public double Amount { get; set; }
        /// <summary>
        ///内部交易编号
        /// </summary>
        public string TradeID { get; set; }
        /// <summary>
        /// 交易单号
        /// </summary>
        public string TradeNo { get; set; }
        /// <summary>
        /// 交易流水号（监听盒子生成的唯一的交易流水号）
        /// </summary>
        public string TradeSerialNo { get; set; }
        /// <summary>
        /// 设备ID
        /// </summary>
        public string DeviceID { get; set; }

        /// <summary>
        /// 交易时间
        /// </summary>
        public DateTime? TradeTime { get; set; }
        /// <summary>
        /// 消费积分来源
        /// </summary>
        public ConsBonusOrigin ConsBonusOrigin { get; set; }
        /// <summary>
        /// 支付方式 
        /// </summary>
        [Obsolete("该字段已废弃")]
        public PayType PayType { get; set; }
        /// <summary>
        /// 应用渠道ID
        /// </summary>
        public string AppChannelID { get; set; }
        /// <summary>
        /// 应用渠道名称
        /// </summary>
        public string AppChannelName { get; set; }
        /// <summary>
        /// 业务来源ID{开放平台：1}
        /// </summary>
        public int BusinessSourceID { get; set; }
        /// <summary>
        /// 业务来源自定义数据
        /// </summary>
        public string BusinessSourceData { get; set; }

        #endregion

        /// <summary>
        /// 积分类型
        /// </summary>
        public BonusAction BonusAction { get; set; }
        /// <summary>
        ///积分
        /// </summary>
        public double Bonus { get; set; }
        /// <summary>
        /// 基础消费积分(目前只有单商场CRM有值)
        /// </summary>
        public double BasicConsumeBonus { get; set; }
        /// <summary>
        /// 当前可用积分
        /// </summary>
        public double CurrentBonus { get; set; }
        /// <summary>
        /// 描述
        /// </summary>
        public string Desc { get; set; }
        /// <summary>
        /// 预留拓展字段
        /// </summary>
        public string Other { get; set; }
        /// <summary>
        ///记录创建人ID
        /// </summary>
        public long CreatorID { get; set; }

        /// <summary>
        ///创建人
        /// </summary>
        public string Creator { get; set; }
        /// <summary>
        ///修改人ID
        /// </summary>
        public long UpdatorID { get; set; }

        /// <summary>
        ///修改人
        /// </summary>
        public string Updator { get; set; }
        /// <summary>
        ///记录创建时间
        /// </summary>
        public DateTime CreateTime { get; set; }
        /// <summary>
        /// 会员卡当前卡等级ID(积分前会员等级)
        /// </summary>
        public long CardTypeID { get; set; }
        /// <summary>
        /// 消费小票集合
        /// </summary>
        public List<string> ConsumePhotoList { get; set; }
        /// <summary>
        /// 支付集合
        /// </summary>
        public List<ConsumePay> ConsumePayList { get; set; }
        /// <summary>
        /// 命中消费活动规则
        /// </summary>
        public List<MBonusActivityRuleInfoMQModel> MBonusActivityRuleInfoList { get; set; }
    }

    /// <summary>
    /// 支付明细
    /// </summary>
    public class ConsumePay
    {
        /// <summary>
        /// 支付方式
        /// </summary>
        public PayType PayType { get; set; }
        /// <summary>
        ///支付金额
        /// </summary>
        public double Amount { get; set; }
        /// <summary>
        /// 支付单号
        /// </summary>
        public string PayNo { get; set; }
    }

    /// <summary>
    /// 命中消费活动规则
    /// </summary>
    public class MBonusActivityRuleInfoMQModel
    {
        /// <summary>
        /// 倍率
        /// </summary>
        public decimal Multiple { get; set; }
        /// <summary>
        /// 获得积分(倍率计算之后的数值)
        /// </summary>
        public double Bonus { get; set; }
        /// <summary>
        /// 消费活动积分规则ID
        /// </summary>
        public long MBonusActivityRuleID { get; set; }
        /// <summary>
        /// 规则名称
        /// </summary>
        public string RuleName { get; set; }
        /// <summary>
        /// 是否叠加
        /// </summary>
        public bool EnjoyAlone { get; set; }
        /// <summary>
        /// 活动积分清零时间
        /// </summary>
        public int ActivityClaerTimeType { get; set; }
        /// <summary>
        /// 清零时间
        /// </summary>
        public DateTime? BonusClearTime { get; set; }
        /// <summary>
        /// 每人额外赠送积分最大值
        /// </summary>
        public double? AdditionalGiveBonusMax { get; set; }
        /// <summary>
        /// 基础积分
        /// </summary>
        public double BasicsBonus { get; set; }
        /// <summary>
        /// 额外积分
        /// </summary>
        public double AdditionalBonus { get; set; }
        /// <summary>
        /// 积分类型 ：1代表基础积分，2代表活动积分
        /// </summary>
        public int BonusType { get; set; }
    }
}
