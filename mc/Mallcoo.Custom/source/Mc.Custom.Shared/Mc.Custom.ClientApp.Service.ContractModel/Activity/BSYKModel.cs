using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.Activity
{
    public class UpdatePasswordRequest: RequestModel
    {
        public string OldPwd { get; set; }
        public string NewPwd { get; set; }
        public long MallID { get; set; }
        public string Mobile { get; set; }
        public string VCode { get; set; }
    }
}
