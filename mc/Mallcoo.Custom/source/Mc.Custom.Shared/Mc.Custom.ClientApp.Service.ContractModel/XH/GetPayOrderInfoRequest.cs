using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.XH
{
    /// <summary>
    /// 支付订单信息查询
    /// </summary>
    public class GetPayOrderInfoRequest : RequestModel, ISearchKey
    {
        public long MallID { get; set; }
        public long UserID { get; set; }

        /// <summary>
        /// 支付单号
        /// </summary>
        public string OrderNo { get; set; }


        public string GetSearchKey()
        {
            return $"mid:{MallID},uid:{UserID}";
        }
    }

    public class PayOrderCardConsumeRequest :GetPayOrderInfoRequest
    {

        public List<string> CardNoList { get; set; }

        public int Version { get; set; }

        public string OrderTime { get; set; }
        public string OrderPwd { get; set; }


        public string GetSearchKey()
        {
            return $"mid:{MallID},uid:{UserID}";
        }
    }


}
