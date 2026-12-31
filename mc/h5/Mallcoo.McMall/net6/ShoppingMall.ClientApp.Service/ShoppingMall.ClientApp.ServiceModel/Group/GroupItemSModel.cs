using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel.Group
{
    /// <summary>
    /// 拼团内容Model
    /// </summary>
    public class GroupItemSModel
    {
        /// <summary>
        /// 拼团活动ID
        /// </summary>
        public long GAID { get; set;  }

        /// <summary>
        /// 拼团类型
        /// </summary>
        public GAType GAType { get; set; }

        /// <summary>
        /// 拼团人数，当拼团类型为普通拼团时有值
        /// </summary>
        public long Size { get; set; }

        /// <summary>
        /// 拼团活动排序值
        /// </summary>
        public long GARank { get; set; }

        /// <summary>
        /// 拼团商品排序
        /// </summary>
        public long Rank { get; set; }

        /// <summary>
        /// 已拼件数，按SPU汇总，并不是按SKU汇总
        /// </summary>
        public long JoinCount { get; set; }

        /// <summary>
        /// 已参与用户头像列表
        /// </summary>
        public List<string> JoinAvatars { get; set; }

        #region 拼团商品、规格基础信息

        /// <summary>
        /// 商品ID
        /// </summary>
        public long ProductID { get; set; }

        /// <summary>
        /// 商品名称
        /// </summary>
        public string ProductName { get; set; }

        /// <summary>
        /// 商品封面图片
        /// </summary>
        public string PhotoDefault { get; set; }

        /// <summary>
        /// 属性值Ids | 2,3
        /// </summary>
        public string PropertyValueIds { get; set; }

        /// <summary>
        /// 属性值名称 | 红色,170 (规格名称)
        /// </summary>
        public string PropertyValueNames { get; set; }
        
        /// <summary>
        /// 是否已售完
        /// </summary>
        public bool IsSaleOut { get; set; }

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

        #endregion

        /// <summary>
        /// 销售价
        /// </summary>
        public decimal SumPrice { get; set; }

        #region 拼团价格信息，如果是团长，则返回团长价格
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
