using ShoppingMall.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel
{
    public class ProductChannelDomain
    {
        public List<ProductChannelModel> ProductChannels { get; set; }

        public int ProductChannelCount { get; set; }

        public ProductChannelDomain()
        {
            this.ProductChannelCount = 0;
            this.ProductChannels = new List<ProductChannelModel>();
        }
    }

    /// <summary>
    /// 渠道实体Model
    /// </summary>
    public class ProductChannelModel
    {
        /// <summary>
        /// 商品库ID
        /// </summary>
        public long ID { get; set; }
        
        /// <summary>
        /// 集团ID
        /// </summary>
        public long GroupID { get; set; }

        /// <summary>
        /// 商品库名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 来源类型
        /// </summary>
        public Enum.ProductSource3TP SourceType { get; set; }

        /// <summary>
        /// 商品库备注
        /// </summary>
        public string Comment { get; set; }

        /// <summary>
        /// 记录创建时间
        /// </summary>
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 记录修改时间
        /// </summary>
        public DateTime UpdateTime { get; set; }

        /// <summary>
        /// 运费模板ID
        /// </summary>
        public long DeliverTemplateID { get; set; }

        /// <summary>
        /// 运费模板名称
        /// </summary>
        public string DeliverTemplateName { get; set; }

        #region 跨境交易相关配置
        /// <summary>
        /// 是否跨境交易（true：是，false：否）
        /// </summary>
        public bool IsCrossBorderTran { get; set; }

        /// <summary>
        /// 平台海关备案编号
        /// </summary>
        public string PlatformCustomsRecordNo { get; set; } = "";

        /// <summary>
        /// 平台海关备案名称
        /// </summary>
        public string PlatformCustomsRecordName { get; set; }= "";
        #endregion
    }
}
