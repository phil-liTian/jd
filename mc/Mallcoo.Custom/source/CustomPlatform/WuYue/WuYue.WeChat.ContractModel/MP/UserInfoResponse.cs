using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WuYue.WeChat.ContractModel.MP
{
    public class UserInfoResponse : ResponseModel<UserInfoModel>
    {

    }
    public class UserInfoModel
    {
        public string UserName { get; set; }
    }
}
