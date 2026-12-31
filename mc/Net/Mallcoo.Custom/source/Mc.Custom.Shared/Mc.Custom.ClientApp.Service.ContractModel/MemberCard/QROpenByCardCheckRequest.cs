using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.MemberCard
{
    public class QROpenByCardCheckRequest : RequestModel, ISearchKey
    {
        public long MallID { get; set; }
        public string q { get; set; }
        public string a { get; set; }

        public string GetSearchKey()
        {
            return $"mid:{MallID}";
        }
    }
}
