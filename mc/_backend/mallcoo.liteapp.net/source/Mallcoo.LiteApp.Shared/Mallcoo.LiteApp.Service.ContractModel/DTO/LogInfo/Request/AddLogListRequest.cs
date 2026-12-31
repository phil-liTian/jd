using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.LiteApp.Service.ContractModel.DTO
{
    
    public class AddLogListRequest : RequestModel
    {
        public List<LogData> LogList { get; set; }
    }

    public class LogData
    {
        public long MallId { get; set; }

        public string Version { get; set; }

        public long UserId { get; set; }

        public string UUID { get; set; }

        public string PagePath { get; set; }

        public string LogInfo { get; set; }

        public string SystemInfo { get; set; }

        public DateTime OccurrenceTime { get; set; }
    }
}
