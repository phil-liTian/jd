using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.MiniProgram
{
    public class GetMiniProgramOpenIDRequest
    {
        public long MallID { get; set; }

        public string Code { get; set; }
    }
}
