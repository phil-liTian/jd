using Mc.PayCenter.Enum;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Protocol.FundOversea
{
    /// <summary>
    /// 
    /// </summary>
    public class ShopOrderListCanFundOverSeaRequest : RequestModel, ISearchKey, IRequestValidate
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
        /// 支付渠道,固定传值33，电商收付通
        /// </summary>
        public int PayChannel { get; set; }

        /// <summary>
        /// 时间范围:1:自定义时间段,2:整月时间段,3:全部时间,4:跨月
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
        /// 资金出境状态,0:全部状态,1:可申请出境，，2：已申请，处理中，3：出境成功，5：未解锁，6：未超过退款期限
        /// </summary>
        public QueryFundOverSeaStatus Status { get; set; }


        /// <summary>
        /// 验证基础字段的情况
        /// </summary>
        /// <returns></returns>
        public bool Validate()
        {
            if (ShopId <= 0 && MchId<=0 || MallId <= 0)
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
