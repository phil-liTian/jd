using Mc.PayCenter.Enum;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Protocol
{
    /// <summary>
    /// 商户手续费信息请求参数(商圈收付通)
    /// </summary>
   public  class ShopChargeInfoRequest : RequestModel, ISearchKey, IRequestValidate
    {
        /// <summary>
        /// 店铺Id
        /// </summary>
        public long ShopId { get; set; }

        /// <summary>
        /// 商户ID
        /// </summary>
        public long MallId { get; set; }

        /// <summary>
        /// 商户号Id
        /// </summary>
        public long MchId { get; set; }

        /// <summary>
        /// 支付渠道
        /// </summary>
        public int Channel { get; set; }

        /// <summary>
        /// 时间范围
        /// </summary>
        public ExportTimeRangeType TimeRangeType { get; set; }
        /// <summary>
        /// 月份时间
        /// </summary>
        public string MonthTime { get; set; }
        /// <summary>
        ///自定义时间段-起始日期
        /// </summary>
        public string BeginTime { get; set; }

        /// <summary>
        ///自定义时间段-截止日期
        /// </summary>
        public string EndTime { get; set; }

        /// <summary>
        /// 开票状态
        /// </summary>
        public QueryInvoiceStatus Status { get; set; }

        /// <summary>
        /// 验证基础字段的情况
        /// </summary>
        /// <returns></returns>
        public bool Validate()
        {
            if (ShopId <= 0 || MallId <= 0)
            {
                return false;
            }
            return true;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public string GetSearchKey()
        {
            return ShopId.ToString();
        }

    }
}
