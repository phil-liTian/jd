using Mallcoo.Lib.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ShoppingMall.CMS.WebSite.Models
{
    /// <summary>
    /// 运费模板视图模型
    /// </summary>
    public class DeliverTemplateModel
    {
        /// <summary>
        /// ID
        /// </summary>
        public int ID { get; set; }

        /// <summary>
        /// 名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 省
        /// </summary>
        public int Province { get; set; }

        /// <summary>
        /// 省名
        /// </summary>
        public string ShenName { get; set; }

        /// <summary>
        /// 市
        /// </summary>
        public int City { get; set; }

        /// <summary>
        ///  市名
        /// </summary>
        public string ShiName { get; set; }

        /// <summary>
        /// 区
        /// </summary>
        public int County { get; set; }

        /// <summary>
        /// 区名
        /// </summary>
        public string QuName { get; set; }

        /// <summary>
        /// 发货时间
        /// </summary>
        public int SendTime { get; set; }

        /// <summary>
        /// 是否包邮
        /// </summary>
        public bool IsBaoYou { get; set; }

        /// <summary>
        /// 是否快递
        /// </summary>
        public bool IsKuaiDi { get; set; }

        /// <summary>
        /// 是否EMS
        /// </summary>
        public bool IsEMS { get; set; }

        /// <summary>
        /// 是否平邮
        /// </summary>
        public bool IsPingYou { get; set; }

        /// <summary>
        /// 描述
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        ///  商场ID
        /// </summary>
        public long MallId { get; set; }

        /// <summary>
        /// 商铺ID
        /// </summary>
        public long ShopId { get; set; }

        /// <summary>
        /// 创建者ID
        /// </summary>
        public long CreateId { get; set; }

        /// <summary>
        /// 更新着ID
        /// </summary>
        public long UpdateId { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 更新时间
        /// </summary>
        public DateTime UpdateTime { get; set; }

        /// <summary>
        /// EMS默认配置
        /// </summary>
        public DeliverTemplateDefault EMS { get; set; }

        /// <summary>
        /// 快递默认配置
        /// </summary>
        public DeliverTemplateDefault KuaiDi { get; set; }

        /// <summary>
        /// 平邮默认配置
        /// </summary>
        public DeliverTemplateDefault PingYou { get; set; }

        /// <summary>
        /// EMS其他配置
        /// </summary>
        public List<DeliverTemplateOther> EMSOther { get; set; }

        /// <summary>
        /// 快递设置
        /// </summary>
        public List<DeliverTemplateOther> KuaiDiOther { get; set; }

        /// <summary>
        /// 平邮设置
        /// </summary>
        public List<DeliverTemplateOther> PingYouOther { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public Status Status { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public DeliverTemplateModel()
        {
            this.EMSOther = new List<DeliverTemplateOther>();
            this.KuaiDiOther = new List<DeliverTemplateOther>();
            this.PingYouOther = new List<DeliverTemplateOther>();
            this.CreateTime = DateTime.Now;
            this.UpdateTime = DateTime.Now;
            this.Status = Mallcoo.Lib.Enum.Status.Normal;
        }
    }

    /// <summary>
    /// 默认运费模板
    /// </summary>
    public class DeliverTemplateDefault
    {
        /// <summary>
        /// 首件
        /// </summary>
        public int FirstNumber { get; set; }

        /// <summary>
        /// 首件运费
        /// </summary>
        public decimal FirstAmount { get; set; }


        /// <summary>
        /// 续件
        /// </summary>
        public int NextNumber { get; set; }

        /// <summary>
        /// 续件运费
        /// </summary>
        public decimal NextAmount { get; set; }
    }

    /// <summary>
    /// 自定义运费模板视图模型
    /// </summary>
    public class DeliverTemplateOther
    {
        /// <summary>
        /// 地区
        /// </summary>
        public List<int> AreaIds { get; set; }

        /// <summary>
        /// 地区名称
        /// </summary>
        public string AreaNames { get; set; }

        /// <summary>
        /// 首件
        /// </summary>
        public int FirstNumber { get; set; }

        /// <summary>
        /// 首件运费
        /// </summary>
        public decimal FirstAmount { get; set; }


        /// <summary>
        /// 续件
        /// </summary>
        public int NextNumber { get; set; }

        /// <summary>
        /// 续件运费
        /// </summary>
        public decimal NextAmount { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public DeliverTemplateOther()
        {
            this.AreaIds = new List<int>();
        }
    }
}