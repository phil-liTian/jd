using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel.Group
{
   /// <summary>
   /// 拼团参加样式选择，用户参团或拼团时候的规格选择
   /// </summary>
    public class GroupJoinStylesResponse
    {
        /// <summary>
        /// 商品ID
        /// </summary>
        public long ProductID { get; set; }
        
        /// <summary>
        /// 拼团阶梯列表
        /// </summary>
        public List<GroupJoinStyle> GroupJoinStyleList { get; set; }

        /// <summary>
        /// 商品属性
        /// </summary>
        public List<PropertyValueSModel> PropertyValueList { get; set; }
    }

    public class GroupJoinStyle
    {
        /// <summary>
        /// 拼团活动ID
        /// </summary>
        public long GAID { get; set; }

        /// <summary>
        /// 商品ID
        /// </summary>
        public long ProductID { get; set; }

        /// <summary>
        /// 属性值Ids | 2,3
        /// </summary>
        public string PropertyValueIds { get; set; }

        // <summary>
        /// 库存数
        /// </summary>
        public long StoreCount { get; set; }

        /// <summary>
        /// 限购数量
        /// </summary>
        public long QtyLimit { get; set; }

        /// <summary>
        /// 是否为默认
        /// </summary>
        public bool IsDefault { get; set; }

        /// <summary>
        /// 价格信息
        /// </summary>
        public List<GroupJoinPrice> GroupJoinPrices { get;set;}
    }

    public class GroupJoinPrice
    {
        /// <summary>
        /// 拼团阶梯ID
        /// </summary>
        public long GLadderID { get; set; }

        /// <summary>
        /// 拟参团人数
        /// </summary>
        public long Size { get; set; }

        #region 拼团价格信息，如果是团长，则返回团长价格

        /// <summary>
        /// 拼团价格类型
        /// </summary>
        public GLItemType GLItemType { get; set; }

        /// <summary>
        /// 划线价格
        /// </summary>
        public decimal MarketPrice { get; set; }

        /// <summary>
        /// 拼团 - 需支付金额
        /// </summary>
        public decimal Price { get; set; }

        /// <summary>
        ///  拼团 - 需支付积分
        /// </summary>
        public decimal Point { get; set; }

        #endregion
    }

}
