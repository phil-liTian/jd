using Mallcoo.Aliyun.OnsMq.Core.SDK;
using Mc.Settlement.Business.Interface;

namespace Mc.Settlement.MP.WebSite.Services
{
    public class EmptySettlementEnsure : ISettlementEnsure
    {
        public ConsumerAction MallSettlementEnsure(Message msg)
        {
            throw new NotImplementedException();
        }
    }
}
