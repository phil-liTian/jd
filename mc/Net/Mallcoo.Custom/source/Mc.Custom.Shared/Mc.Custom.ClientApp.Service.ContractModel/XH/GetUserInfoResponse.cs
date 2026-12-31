using Mc.ClientUser.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.XH
{
    public class GetUserInfoResponse : ResponseModel<UserInfoModel>
    {

    }
    public class UserInfoModel
    {
        //public long MallID { get; set; }
        //public long UID { get; set; }
        public string RefID { get; set; }
        public CardLevel CardLevel { get; set; }
        public string CardTitle { get; set; }
        public double Bonus { get; set; }
        public string Mobile { get; set; }
        public string UserName { get; set; }
        public string CardNo { get; set; }
        public ClientUser.Enum.SyncState SyncState { get; set; }
    }
}
