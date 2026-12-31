using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.ShoppingMall
{
    /// <summary>
    /// 云泰积分商城销售记录
    /// </summary>
    public class YTShoppingMallSaleDataRequest : RequestModel
    {
        /// <summary>
        /// 开放平台应用对应的MallID
        /// </summary>
        public long AppMallID { get; set; }
        /// <summary>
        /// 开始日期
        /// </summary>
        public string startDate { get; set; }
        public DateTime StartDate
        {
            get
            {
                return DateTime.Parse(startDate + " 00:00:00.000");
            }
        }
        /// <summary>
        /// 结束日期
        /// </summary>
        public string endDate { get; set; }
        public DateTime EndDate
        {
            get
            {
                return DateTime.Parse(endDate + " 23:59:59.999");
            }
        }
        /// <summary>
        /// 云泰商场编号
        /// </summary>
        public string storeNo { get; set; }
    }
}
