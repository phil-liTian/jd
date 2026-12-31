using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.BusinessModel
{
    /// <summary>
    /// 商品项实体
    /// </summary>
    public class ChooseItemBModel
    {
        /// <summary>
        /// 商品ID
        /// </summary>
        public long ProductID { get; set; }

        /// <summary>
        /// 商品属性(规格)值
        /// </summary>
        public string PropertyValueIds { get; set; }

        /// <summary>
        /// 购买数量
        /// </summary>
        public int BuyQuantity { get; set; }

        /// <summary>
        /// 备用字段1
        /// </summary>
        public string BackupField1 { get; set; }

        /// <summary>
        /// 备用字段2
        /// </summary>
        public string BackupField2 { get; set; }

        /// <summary>
        /// 分销员码
        /// </summary>
        public string DistributerNo { get; set; }

        /// <summary>
        /// 分销活动ID
        /// </summary>
        public long DAID { get; set; }

        /// <summary>
        /// 渠道来源类型
        /// </summary>
        public ChannelTypeEnum ChannelType { get; set; }

        /// <summary>
        /// 渠道码（目前为卓越导购屏 渠道码）
        /// </summary>
        public string ChannelCode { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public ChooseItemBModel()
        { }
    }
}
