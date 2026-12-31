using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.MiniProgram
{
    public class MiniProgramDecryptEncryptDataRequest
    {
        public long MallID { get; set; }
        public string OpenID { get; set; }
        public string Iv { get; set; }
        public string EncryptedData { get; set; }
    }
}
