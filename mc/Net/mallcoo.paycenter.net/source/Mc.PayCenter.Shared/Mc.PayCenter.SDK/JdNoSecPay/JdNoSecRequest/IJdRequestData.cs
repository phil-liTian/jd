using Mc.PayCenter.Entity.Pay;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK.JdNoSecPay
{
    public interface IJdRequestData
    {
        void AssembleData<TOrder>(JdNoSecPayAccount account, TOrder order);
    }
}
