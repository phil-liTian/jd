using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel
{
    public class AdjustPriceRequest
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商品ID
        /// </summary>
        public long ProductID { get; set; }

        public AdjustSourceForm SourceForm { get; set; }

        /// <summary>
        /// 设置的商品规格价格集合
        /// </summary>
        public List<AdjustPriceInfo_In> AdjustPriceInfoList { get; set; }

        public AdjustPriceRequest() {
            SourceForm = AdjustSourceForm.common;
        }
    }

    public class AdjustPriceInfo_In
    {
        /// <summary>
        /// 商品规格价格ID
        /// </summary>
        public long ProductSpecExpensesID { get; set; }

        /// <summary>
        /// 金额（需支付）
        /// </summary>
        public decimal Price { get; set; }

        /// <summary>
        /// 积分
        /// </summary>
        public decimal Points { get; set; }

        /// <summary>
        /// 规格名称
        /// </summary>
        public string SkuName { get; set; }

        /// <summary>
        /// 销售价 （商场层修改价格）
        /// </summary>
        public decimal SumPrice { get; set; }

        /// <summary>
        /// 划线价 （商场层修改价格）
        /// </summary>
        public decimal MarketPrice { get; set; }
    }

    
}
