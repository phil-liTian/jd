using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.LKF
{
    public class QueryConsumeRequest : RequestModel, ISearchKey
    {
        public long MallID { get; set; }
        public long UID { get; set; }
        /// <summary>
        /// 开始时间 yyyy-MM-dd
        /// </summary>
        public string ConsumeStartTime { get; set; }
        /// <summary>
        /// 结束时间 yyyy-MM-dd
        /// </summary>
        public string ConsumeEndTime { get; set; }
        public string GetSearchKey()
        {
            return $"mid:{MallID}";
        }
    }
}
