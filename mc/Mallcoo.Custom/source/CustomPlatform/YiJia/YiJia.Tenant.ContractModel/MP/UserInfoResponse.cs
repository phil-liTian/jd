using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace YiJia.Tenant.ContractModel.MP
{
    public class UserInfoResponse : ResponseModel<UserInfoModel>
    {

    }
    public class UserInfoModel
    {
        public string UserName { get; set; }
    }
}
