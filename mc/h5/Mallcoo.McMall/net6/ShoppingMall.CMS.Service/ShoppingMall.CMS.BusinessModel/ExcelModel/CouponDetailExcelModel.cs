using ShoppingMall.CMS.BusinessModel.ExcelModel.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.ExcelModel
{
    /// <summary>
    /// 券明细导出
    /// </summary>
    public class CouponDetailExcelModel : ExcelModelBase
    {
        /// <summary>
        /// 订单号
        /// </summary>
        [ExcelCol("订单号")]
        public string OrderNo { get; set; }

        /// <summary>
        /// 商品名称
        /// </summary>
        [ExcelCol("商品名称")]
        public string ProductName { get; set; }

        /// <summary>
        /// 抖音码
        /// </summary>
        [ExcelCol("抖音码")]
        public string VCode { get; set; }

        /// <summary>
        /// 核销状态
        /// </summary>
        [ExcelCol("核销状态")]
        public string VerifyStatus { get; set; }

        /// <summary>
        /// 核销商户ID
        /// </summary>
        [ExcelCol("核销商户ID")]
        public long VerifyShopID { get; set; }

        /// <summary>
        /// 核销商户
        /// </summary>
        [ExcelCol("核销商户")]
        public string VerifyShopName { get; set; }

        /// <summary>
        /// 核销时间
        /// </summary>
        [ExcelCol("核销时间")]
        public string VerifyTime { get; set; }

        /// <summary>
        /// 核销人
        /// </summary>
        [ExcelCol("核销人")]
        public string VerifyUser { get; set; }


        /// <summary>
        /// 创建时间
        /// </summary>
        [ExcelCol("发券时间")]
        public string CreateTime { get; set; }
    }
}
