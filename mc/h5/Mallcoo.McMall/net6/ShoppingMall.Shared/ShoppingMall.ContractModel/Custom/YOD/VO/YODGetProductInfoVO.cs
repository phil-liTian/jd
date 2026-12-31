using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ContractModel.Custom.YOD.VO
{
    /// <summary>
    /// 商品基本信息
    /// </summary>
    public class YODGetProductInfoVO
    {
        /// <summary>
        /// 商品ID
        /// </summary>
        public long ProductID { get; set; }

        /// <summary>
        /// 商品名称
        /// </summary>
        public string ProductName { get; set; }

        /// <summary>
        /// 商品编号
        /// </summary>
        public string ProductCode { get; set; }

        /// <summary>
        /// 商品图片
        /// </summary>
        public string Photo { get; set; }

        /// <summary>
        /// 商品参与活动类型 1 私定 2 创世版
        /// </summary>
        public int ActType { get; set; }
    }
}
