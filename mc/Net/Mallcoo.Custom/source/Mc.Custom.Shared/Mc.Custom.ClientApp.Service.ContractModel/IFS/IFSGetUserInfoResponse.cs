using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.IFS
{
    public class IFSGetUserInfoResponse : ResponseModel<IFSUserInfoModel>
    {
        public IFSGetUserInfoResponse()
        {
            Data = new IFSUserInfoModel();
        }
    }

    public class IFSUserInfoModel
    {
        public string UserName { get; set; }
        public string CardNo { get; set; }
        public double Bonus { get; set; }
        public string Avatar { get; set; }
        public string CardPic { get; set; }
        public string CardTitle { get; set; }
        public string UpCardTitle { get; set; }
        public int CardLevel { get; set; }
        public double ConsumeAmount { get; set; }
        public double UpConsumeAmount { get; set; }
        public string ExpirationDate { get; set; }
    }
}
