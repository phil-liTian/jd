using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.XH
{
    public class GetVipSalesTotalBonusRequest : RequestModel, ISearchKey
    {
        public long MallID { get; set; }
        public string CardNO { get; set; }
        public string StartDate { get; set; }
        public string EndDate { get; set; }
        public string GetSearchKey()
        {
            return $"mid:{MallID},cardno:{CardNO}";
        }
    }
}
