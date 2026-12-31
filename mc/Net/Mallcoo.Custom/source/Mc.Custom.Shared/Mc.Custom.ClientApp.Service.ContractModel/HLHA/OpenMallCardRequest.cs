using Mc.Mall.Enum;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.HLHA
{
    public class OpenMallCardRequest : BusinessSourceModel, ISearchKey
    {
        public long MallID { get; set; }
        public long UID { get; set; }
        public string UserName { get; set; }
        public byte Gender { get; set; }
        public string Birthday { get; set; }
        public string CardNo { get; set; }
        public string Pwd { get; set; }
        public DataSource DataSource { get; set; }

        public string GetSearchKey()
        {
            return $"mid:{MallID}";
        }
    }
}
