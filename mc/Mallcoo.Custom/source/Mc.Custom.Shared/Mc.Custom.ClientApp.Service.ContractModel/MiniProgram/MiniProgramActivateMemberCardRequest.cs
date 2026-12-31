using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.MiniProgram
{
    public class MiniProgramActivateMemberCardRequest
    {
        public long MallID { get; set; }
        public string encrypt_code { get; set; }
        public string Mobile { get; set; }
        public string OpenID { get; set; }
        public string UnionID { get; set; }
    }
}
