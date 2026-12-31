using Mc.CardVoucher.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.ContractModel.DTO.MP.MPPutInCoupon
{
    /// <summary>
    /// 查询卡券投放情况的出参
    /// </summary>
    public class PutInCouponManageModel
    {
        /// <summary>
        /// 编号
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商场名
        /// </summary>
        public string MallName { get; set; }

        /// <summary>
        /// 集团ID【集团券投放有值】
        /// </summary>
        public long GroupID { get; set; }

        /// <summary>
        /// 商户券投放有值
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 卡券模板编号
        /// </summary>
        public string RuleNo { get; set; }
        /// <summary>
        /// 卡券名称
        /// </summary>
        public string RuleName { get; set; }

        /// <summary>
        /// 集团券模板编号
        /// </summary>
        public string GroupRuleNo { get; set; }

        /// <summary>
        /// 商户券模板编号
        /// </summary>
        public string ShopRuleNo { get; set; }

        /// <summary>
        /// 卡券类型
        /// </summary>
        public string CardVoucherTypeName { get; set; }

        /// <summary>
        /// 使用有效期
        /// </summary>
        public string UseSpanDsc { get; set; }

        /// <summary>
        /// 投放渠道ID
        /// </summary>
        public long PutInChannelID { get; set; }

        /// <summary>
        /// 投放渠道
        /// </summary>
        public string PutInChannelName { get; set; }

        /// <summary>
        /// 第三方ID
        /// </summary>
        public string ThirdPartyID { get; set; }

        /// <summary>
        /// 第三方名称
        /// </summary>
        public string ThirdPartyName { get; set; }

        /// <summary>
        /// 库存总数(大于等于0)
        /// </summary>
        public int StoreCount { get; set; }

        /// <summary>
        /// 剩余库存
        /// </summary>
        public int StoreOverCount { get; set; }

        /// <summary>
        /// 渠道库存总数(大于等于0)
        /// </summary>
        public int ChannelStoreCount { get; set; }

        /// <summary>
        /// 渠道剩余库存
        /// </summary>
        public int ChannelStoreOverCount { get; set; }

        /// <summary>
        /// 是否已经停止使用
        /// </summary>
        public bool IsUseSpanEnd { get; set; }

        /// <summary>
        /// 得到最后修改的时间和修改人的描述
        /// </summary>
        public string UserModifiedDesc { get; set; }

        /// <summary>
        /// 券所属层级【冗余券模板】
        /// </summary>
        public LevelType LevelType { get; set; }

        /// <summary>
        /// 券所属层级描述【冗余券模板】
        /// </summary>
        public string LevelTypeDesc { get; set; }

        /// <summary>
        /// 券投放主体类型
        /// </summary>
        public PutInLevelType PutInLevelType { get; set; }

        /// <summary>
        /// 券投放主体类型
        /// </summary>
        public string PutInLevelTypeDesc { get; set; }

        /// <summary>
        /// 券渠道（猫酷券、微信券、……）
        /// </summary>
        public int PlatformType { get; set; }

        /// <summary>
        /// 券渠道描述
        /// </summary>
        public string PlatformTypeDesc { get; set; }

    }
}
