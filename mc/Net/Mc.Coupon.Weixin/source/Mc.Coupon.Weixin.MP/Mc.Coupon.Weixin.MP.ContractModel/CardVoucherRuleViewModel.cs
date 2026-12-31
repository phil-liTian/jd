using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace Mc.Coupon.Weixin.MP.ContractModel
{
    public class CardVoucherRuleViewModel
    {
        public long ID { get; set; }
        /// <summary>
        /// 券模板编号（自定义生成）
        /// </summary>
        public string RuleID { get; set; }
        /// <summary>
        /// 卡券规则（微信券批次）
        /// </summary>
        public string RuleNo { get; set; }
        /// <summary>
        /// 卡券规则名称
        /// </summary>
        public string RuleName { get; set; }
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 商场名称
        /// </summary>
        public string MallName { get; set; }
        /// <summary>
        /// 总库存
        /// </summary>
        public long StoreCount { get; set; }
        /// <summary>
        /// 剩余库存
        /// </summary>
        public long StoreOverCount { get; set; }
        /// <summary>
        /// 已发券数量
        /// </summary>
        public long DistributedCoupons { get; set; }
        /// <summary>
        /// 优惠类型
        /// </summary>
        public string TypeName { get; set; }
        /// <summary>
        /// 有效时间
        /// </summary>
        public string AvailableTime { get; set; }
        
        /// <summary>
        /// 券规则类型名
        /// </summary>
        public string StockStatusName { get; set; }
        /// <summary>
        /// 0未激活  1审核中  2运行中   3已暂停  4已停止
        /// </summary>
        public int StockStatus { get; set; }

        public string CardVoucherPutInChannelURL { get; set; }


        /// <summary>
        /// 券模板是否可用（true：可用，false：不可用）
        /// </summary>
        public bool IsAvailable { get; set; }

        /// <summary>
        /// 是否进行过券码导出
        /// </summary>
        public bool IsCodePutIn { get; set; }

        /// <summary>
        /// 券码导出数量
        /// </summary>
        public int CodePutInCount { get; set; }

        /// <summary>
        /// 是否配置过领取码
        /// </summary>
        public bool IsGetCode { get; set; }
    }
}