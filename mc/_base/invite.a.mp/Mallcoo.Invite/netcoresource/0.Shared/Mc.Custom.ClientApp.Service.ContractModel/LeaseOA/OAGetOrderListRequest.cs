using Raven.Rpc.IContractModel;

namespace Mc.Custom.ClientApp.Service.ContractModel.LeaseOA
{
    public class OAGetOrderListRequest : RequestModel
    {
        public long MallID { get; set; }
        public string Status { get; set; }
        public string Query { get; set; }
        public int PageIndex { get; set; }
        public int PageSize { get; set; }
    }

}