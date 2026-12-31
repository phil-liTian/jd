using Mc.Gift.MP.ContractModel.Base;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mc.Gift.MP.ContractModel.Redeem.Request
{
    public class RedeemRecordPageRequest:BasePageRequest
    {

        public long? ID { get; set; }
        public string NickName { get; set; }
        public string Mobile { get; set; }
        public DateTime? StartTime { get; set; }
        public DateTime? EndTime { get; set; }
    }
}
