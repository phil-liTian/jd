using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.XH
{
    public class GetVipSalesTotalBonusResponse : ResponseModel<VipSalesTotalBonusModel>
    {

    }

    public class VipSalesTotalBonusModel
    {
        public string vipcode;

        public string totalbonus;

        public string totalamount;
    }
}
