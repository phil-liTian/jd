using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.OpenAPI
{
    public class MarketingTaskCheckRequest : RequestModel, ISearchKey
    {
        public long MallID { get; set; }
        public long PlanID { get; set; }
        //public long UserID { get; set; }
        public string Mobile { get; set; }
        public string CardNo { get; set; }

        public string GetSearchKey()
        {
            return $"mid:{MallID},mobile:{Mobile},cardno:{CardNo},planid:{PlanID}";
        }
    }
    public class MarketingTaskCheckResponse : ResponseModel<List<MarketingTaskCheckItemModel>>
    {

    }

    public class MarketingTaskCheckItemModel
    {
        public long TaskID { get; set; }
        public long PlanID { get; set; }
        public string Time { get; set; }
    }
}
