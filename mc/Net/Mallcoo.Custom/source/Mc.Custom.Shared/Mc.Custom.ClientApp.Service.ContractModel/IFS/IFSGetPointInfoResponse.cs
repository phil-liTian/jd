using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.IFS
{
    public class IFSGetPointInfoResponse : ResponseModel<IFSPointInfoModel>
    {
        public IFSGetPointInfoResponse()
        {
            Data = new IFSPointInfoModel();
        }
    }

    public class IFSPointInfoModel
    {
        public double Bonus { get; set; }
        public double ClearBonus { get; set; }
        public DateTime ClearTime { get; set; }
        public DateTime BonusStartTime { get { return new DateTime(DateTime.Now.Year, 1, 1); } }
    }
}
