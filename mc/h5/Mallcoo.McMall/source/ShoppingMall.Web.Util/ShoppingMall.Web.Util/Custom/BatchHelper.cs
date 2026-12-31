using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Web.Util.Custom
{
    /// <summary>
    /// 批次号 帮助类
    /// </summary>
    public static class BatchHelper
    {

        private static string prefix = "JG";

        /// <summary>
        ///根据sku编码获取完整批次
        /// </summary>
        /// <param name="skuCode"></param>
        /// <param name="batch"></param>
        /// <returns></returns>
        public static string GetBatch(string skuCode, string batch)
        {
            return $"{prefix}{skuCode.Substring(2, 2)}{batch}";
        }

        /// <summary>
        /// 存酒率
        /// </summary>
        /// <param name="saleQty"></param>
        /// <param name="DepositQty"></param>
        /// <returns></returns>
        public static decimal GetDepositRate(int saleQty,int DepositQty) {
            decimal depositRate = 0M;
            if (saleQty == 0) { return depositRate; }
            depositRate= Math.Floor(Convert.ToDecimal(DepositQty * 10000 / saleQty)) / 100;
            return depositRate;
        }

        /// <summary>
        /// 获取指导价
        /// </summary>
        /// <param name="batchOver"></param>
        /// <param name="salePrice"></param>
        /// <param name="depositRate"></param>
        /// <returns></returns>
        public static decimal GetGuidePrice(bool batchOver,decimal salePrice,decimal depositRate) {
            if (!batchOver) {
                return salePrice;
            }
          return Convert.ToDecimal(Math.Floor(100 * salePrice * (1M + 1.5M * (1M - depositRate / 100M))) / 100M);
        }
    }
}
