using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Custom.Enum.MallcooOpenPlatform;
using Raven.Rpc.IContractModel;

namespace Mc.Custom.ClientApp.Service.ContractModel.MiniProgram
{
    public class MiniProgramOpenUserMallCardRequest : RequestModel
    {
        public string Code { get; set; }
        public string AppID { get; set; }
        public string EncryptedData { get; set; }
        public string Iv { get; set; }
        public long MallID { get; set; }
        public string OpenID { get; set; }
        public OpenUserMallCardDataSource? DataSource { get; set; }
    }
}
