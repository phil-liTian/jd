using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.ProviderEntity
{
    public class RefundCreateResult
    {
        public string ErrCode { get; set; }
        public string ErrMsg { get; set; }
        public ResultState State { get; set; }
        public string TransactionId { get; set; }
    }

    public enum ResultState
    {
        Watting = 0,
        Success = 1,
        Failed = 2,
    }
}
