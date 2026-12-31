using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.Shop
{
    public class ZCGetShopListRequest : RequestModel
    {
        public string keyword { get; set; }
        public string multiparams { get; set; }
        public string partnerid { get; set; }
        //public ZCMultiParamsModel _MultiParams { get; set; }
    }
    public class ZCMultiParamsModel
    {
        public long mallid { get; set; }
        public int count { get; set; }
    }
}
