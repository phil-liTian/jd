using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.Coupon.Param
{
    public class BaseParamWithVirfy : BaseParam
    {
        public virtual bool Verify() { return true; }
    }
}
