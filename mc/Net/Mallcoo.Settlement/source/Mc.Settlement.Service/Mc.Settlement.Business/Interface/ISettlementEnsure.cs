using Mallcoo.Aliyun.OnsMq.Core.SDK;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mc.Settlement.Business.Interface
{
    public interface ISettlementEnsure
    {
        Mallcoo.Aliyun.OnsMq.Core.SDK.ConsumerAction MallSettlementEnsure(Message msg);
    }
}
