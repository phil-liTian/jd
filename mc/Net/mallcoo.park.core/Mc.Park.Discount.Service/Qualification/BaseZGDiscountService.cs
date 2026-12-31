using Mc.DiscountCore.Repository.Qualification;
using Mc.Park.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Discount.Service
{
    public class BaseZGDiscountService
    {
        protected BaseConfigInfoRepo baseConfigInfoRepo = RepositoryContainer.Resolve<BaseConfigInfoRepo>();
        protected ZGDiscountUseInfoRepo zgDiscountUseInfoRepo = RepositoryContainer.Resolve<ZGDiscountUseInfoRepo>();

    }
}
