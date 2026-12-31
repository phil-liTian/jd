using Mc.Consume.Service.ContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Consume.Business.ConsumeTacticCenter
{
    public abstract class ConsumeTacticFactary
    {
        public static ConsumeTacticSuper HandlerFactory(int Channel)
        {
            switch (Channel)
            {
                case 1:
                case 5:
                    return new OnlineTac();
                case 2:
                case 6:
                    return new OfflineTac();
                case 3:
                case 4:
                    return new CRMTac();

                default: return null;
            }
        }
    }
}
