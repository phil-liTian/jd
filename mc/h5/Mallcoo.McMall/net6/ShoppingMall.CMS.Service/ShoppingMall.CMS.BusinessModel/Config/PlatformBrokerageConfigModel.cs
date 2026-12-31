using Mc.Mall.Enum;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.Config
{
    public class PlatformBrokerageConfigModel
    {
        /// <summary>
        /// 商户展示配置集合
        /// </summary>
        public List<PlatformBrokerageConfigListModel> ConfigList { get; set; }

        /// <summary>
        /// 数量
        /// </summary>
        public long Count { get; set; }

        /// <summary>
        /// 分页信息
        /// </summary>
        public string Page { get; set; }
    }

    public class PlatformBrokerageConfigListModel
    {
        /// <summary>
        /// 自增主键
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        ///商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商场名称
        /// </summary>
        public string MallName { get; set; }

        /// <summary>
        /// 分账商户ID
        /// </summary>
        public List<long> ShopIDList { get; set; }

        /// <summary>
        /// 分账商户名称
        /// </summary>
        public List<string> ShopNameList { get; set; }

        /// <summary>
        /// 商品渠道ID（ProductChannel.ID）
        /// </summary>
        public long ProductChannelID { get; set; }

        /// <summary>
        /// 商品渠道名称
        /// </summary>
        public string ProductChannelName { get; set; }

        /// <summary>
        /// 平台分账比例/商场抽佣比例
        /// </summary>
        public double BrokerageScale { get; set; }

        /// <summary>
        /// 1 电商平台收款  2 单商户收款
        /// </summary>
        public PayAccountType AccountType { get; set; }

        /// <summary>
        /// 平台收款账号
        /// </summary>
        public long MchID { get; set; }

        /// <summary>
        /// 收款账号名
        /// </summary>
        public string MchName { get; set; }

        /// <summary>
        /// 预算控制开关（true：开启，false：关闭）
        /// </summary>
        public bool OpenBudgetControl { get; set; }

        /// <summary>
        /// 数据状态
        /// </summary>
        public Status Status { get; set; }


        /// <summary>
        /// 商场抽佣商户号（集团公共库）
        /// </summary>
        public string MallBrokerageMerchant { get; set; }

        /// <summary>
        /// 商场抽佣商户号 对应商场名称（集团公共库）
        /// </summary>
        public string MallBrokerageMerchantName { get; set; }
    }
}
