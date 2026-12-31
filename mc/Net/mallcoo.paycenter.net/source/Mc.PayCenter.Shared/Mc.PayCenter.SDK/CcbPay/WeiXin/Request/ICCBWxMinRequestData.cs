using Mc.PayCenter.Entity.Pay;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK.CcbPay
{
    public interface ICCBWxMinRequestData
    {
        void AssembleData<TOrder>(CCBWxPayAccount account, TOrder order);
    }
}
