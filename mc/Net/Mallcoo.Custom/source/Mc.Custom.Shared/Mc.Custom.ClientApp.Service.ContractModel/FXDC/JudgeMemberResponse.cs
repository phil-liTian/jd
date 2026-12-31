using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.FXDC
{
    public class JudgeMemberResponse : ResponseModel<JudgeMemberData>
    {

    }

    public class JudgeMemberData
    {
        public int code { get; set; }
        public object data { get; set; }
        public string msg { get; set; }
    }
}
