using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.Pay;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK.CmbPay
{
    public interface ICmbRequestData
    {
        void AssembleData<TOrder>(CmbPayAccount account, TOrder order);
    }
}
