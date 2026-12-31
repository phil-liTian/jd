using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.Activity
{
    public class GetList: RequestModel
    {
        public long MallID { get; set; }
        public string Mobile { get; set; }
        public DateTime Date { get; set; }
        public int PageIndex { get; set; }
        public int PageSize { get; set; }
    }
}
