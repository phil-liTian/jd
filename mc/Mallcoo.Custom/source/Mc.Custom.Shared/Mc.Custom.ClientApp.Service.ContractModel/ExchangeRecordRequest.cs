using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel
{
    public class ExchangeRecordRequest : RequestModel
    {
        public long MallID { get; set; }

        /// <summary>
        /// 用户id
        /// </summary>
        public long UID { get; set; }
        /// <summary>
        /// id
        /// </summary>
        public string ID { get; set; }


        //private int _limit = 10;
        /// <summary>
        /// 每页条数
        /// </summary>
        public int Limit { get; set; } = 10;
    }
}
