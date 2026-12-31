using System;
using System.Collections.Generic;
using System.Text;

namespace Mc.Content.ClientApp.Service.ContractModel
{
    public class CheckProjectAdvertiseStatusRequest
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        public string miniProgramAppId { get; set; }

        public CheckProjectAdvertiseStatusRequest() { }

        public CheckProjectAdvertiseStatusRequest(long mallID, string miniProgramAppId)
        {
            MallID = mallID;
            this.miniProgramAppId = miniProgramAppId;
        }
    }

    public class Customv3Result<T>
    {
        public T d { get; set; }

        public int m { get; set; }
        public string e { get; set; }
    }

    public class Customerv3Data
    {
        public int bizCode { get; set; }
        public string msg { get; set; }

        public bool data { get; set; }
    }
}
