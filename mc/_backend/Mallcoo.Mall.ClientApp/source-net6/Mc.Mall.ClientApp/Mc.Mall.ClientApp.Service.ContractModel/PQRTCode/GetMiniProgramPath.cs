using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.ClientApp.Service.ContractModel.PQRTCode
{
    public class GetMiniProgramPathModel
    {
        public string Path { get; set; }
    }
    public class GetMiniProgramPathRquest: RequestModel
    {
        /// <summary>
        /// MallID
        /// </summary>
        public long MallID { get; set; }
       /// <summary>
       /// 前缀
       /// </summary>
        public string Prefix { get; set; }
    }
    public class GetMiniProgramPathResponse : ResponseModel<GetMiniProgramPathModel>
    {

    }
}
