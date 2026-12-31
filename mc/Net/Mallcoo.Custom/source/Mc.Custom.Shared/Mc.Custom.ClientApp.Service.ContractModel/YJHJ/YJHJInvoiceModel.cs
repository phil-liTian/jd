using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.YJHJ
{
    /// <summary>
    /// 查询开票列表参数
    /// </summary>
    public class InvoiceSearchRequest : RequestModel, ISearchKey
    {
        /// <summary>
        /// MallID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 车牌号
        /// </summary>
        public string PlateNo { get; set; }
        /// <summary>
        /// 开始时间
        /// </summary>
        public DateTime StartTime { get; set; }
        /// <summary>
        /// 结束时间
        /// </summary>
        public DateTime EndTime { get; set; }
        /// <summary>
        /// 当前页面
        /// </summary>
        public int PageIndex { get; set; }
        /// <summary>
        /// 一页的数据条数
        /// </summary>
        public int PageSize { get; set; }
        /// <summary>
        /// 生成查询参数
        /// </summary>
        /// <returns></returns>
        public string GetSearchKey()
        {
            return string.Format($"MallID:{MallID},PlateNo:{PlateNo}");
        }
    }
    /// <summary>
    /// 返回参数
    /// </summary>
    public class InvoiceSearchResponse : ResponseModel<List<YJHJInvoiceModel>>
    {

    }
    /// <summary>
    /// 票参数
    /// </summary>
    public class YJHJInvoiceModel
    {
        /// <summary>
        /// 车牌号
        /// </summary>
        public string car_no { get; set; }
        /// <summary>
        ///入场时间
        /// </summary>
        public string enter_time { get; set; }
        /// <summary>
        /// 出场时间
        /// </summary>
        public string leave_time { get; set; }
        /// <summary>
        ///支付金额
        /// </summary>
        public string pay_value { get; set; }
        /// <summary>
        /// 本地系统缴费订单号
        /// </summary>
        public string bill_code { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string park_name { get; set; }

        /// <summary>
        /// 开票状态
        /// </summary>
        public int? invoice_status { get; set; }

        /// <summary>
        /// 开票状态
        /// </summary>
        public string invoice_status_desc { get; set; }
    }
}
