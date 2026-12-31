using Mc.PayCenter.Enum;
using Mc.PayCenter.Enum.FundOversea;
using Raven.Rpc.IContractModel;

namespace Mc.PayCenter.Protocol
{
    /// <summary>
    /// 资金出境申请记录请求参数
    /// </summary>
    public class GetFundOverseaRecordListRequest : RequestModel, ISearchKey, IRequestValidate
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
        /// 业务出境单号
        /// </summary>
        public string FundOverseaOrderNo { get; set; }
        /// <summary>
        /// 支付渠道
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
        /// 资金出境状态,1:出境未申请，，2：出境受理，3：出境成功，4：出境失败，5：申请中
        /// </summary>
        public FundOverseaOrderState Status { get; set; }

        /// <summary>
        /// 最后一条记录Id
        /// </summary>
        public string CutId { get; set; }

        /// <summary>
        /// 页码
        /// </summary>
        public int PageIndex { get; set; }

        /// <summary>
        /// 分页大小
        /// </summary>
        public int PageSize { get; set; }


        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public string GetSearchKey()
        {
            return ShopId.ToString();
        }




        /// <summary>
        /// 校验参数
        /// </summary>
        /// <returns></returns>
        public bool Validate()
        {
            if (MallId <= 0 || ShopId <= 0 || PageIndex <= 0)
            {
                return false;
            }
            return true;
        }
    }
}
