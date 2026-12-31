using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.YYWL
{
    public class RealNameResponse : ResponseModel<RealNameResultModel>
    {
    }
    public class RealNameResultModel
    {
        public int error_code { get; set; }
        public string reason { get; set; }
        public string realName { get; set; }
        public string cardNo { get; set; }
    }
    //更新线下的认证
    public class UpdateVipRealNameModel
    {
        public BaseResult Header { get; set; }
        public bool success { get; set; }
        public VipRealNameModel Data { get; set; }
    }
    public class BaseResult
    {
        public string errcode { get; set; }
        public string errmsg { get; set; }
        public string exbox { get; set; }
        public int count { get; set; }
    }

    public class VipRealNameModel
    {
        public string VipCode { get; set; }
        public string VipCardNo { get; set; }
        public string VipRealName { get; set; }
        public string ISRealName { get; set; }
    }

}
