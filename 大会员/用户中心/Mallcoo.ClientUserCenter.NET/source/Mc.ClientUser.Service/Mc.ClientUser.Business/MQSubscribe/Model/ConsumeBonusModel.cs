using Mc.ClientUser.Enum;
using Mc.ClientUser.MQ.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Business.MQSubscribe.Model
{
    public class ConsumeBonusDModel
    {
        /// <summary>
        ///商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        ///商家ID
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 线下CRM会员关联ID
        /// </summary>
        public string CardRefID { get; set; }

        /// <summary>
        ///会员卡No
        /// </summary>
        public string CardNo { get; set; }

        /// <summary>
        /// 用户手机
        /// </summary>
        public string Mobile { get; set; }


        #region 消费积分相关
        /// <summary>
        /// 外部单据号,积分操作关联业务唯一ID
        /// </summary>
        public string RefID { get; set; }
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
        /// 会员卡当前卡等级ID(积分前会员等级)
        /// </summary>
        public long CardTypeID { get; set; }
        /// <summary>
        /// 消费小票集合
        /// </summary>
        public List<string> ConsumePhotoList { get; set; }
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
        /// 支付集合
        /// </summary>
        public List<ConsumePay> ConsumePayList { get; set; }
        /// <summary>
        /// 命中消费活动规则
        /// </summary>
        public List<MBonusActivityRuleInfoMQModel> MBonusActivityRuleInfoList { get; set; }
    }
}
