using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.BusinessModel
{
    /// <summary>
    /// 拼团信息表，包含活动信息，价格信息等
    /// 仅用于商品详情页获取当前拼团、预热拼团的活动及规格价格信息
    /// </summary>
    public class GroupInProductBModel
    {
        #region 拼团活动信息

        /// <summary>
        /// 拼团活动ID
        /// </summary>
        public long GAID { get; set; }

        /// <summary>
        /// 活动开始时间
        /// </summary>
        public DateTime STime { get; set; }

        /// <summary>
        /// 活动截止时间
        /// </summary>
        public DateTime ETime { get; set; }

        #endregion

        #region 商品、规格信息冗余
        
        /// <summary>
        /// 商品ID
        /// </summary>
        public long ProductID { get; set; }

        /// <summary>
        /// 商品属性(规格)值
        /// </summary>
        public string PropertyValueIds { get; set; }

        /// <summary>
        /// 拼团库存
        /// </summary>
        public long StoreCount { get; set; }

        #endregion
        
        #region 价格信息
        public decimal GroupPrice { get; set; }
        
        public decimal Price { get; set; }

        public decimal Points { get; set; }


        #endregion

        #region 是否可开团信息

        /// <summary>
        /// 是否可开团
        /// </summary>
        public bool CanCreateGroup { get; set; }

        #endregion
    }
}
