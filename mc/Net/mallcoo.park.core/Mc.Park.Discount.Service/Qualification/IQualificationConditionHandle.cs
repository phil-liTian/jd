using Mc.Park.DiscountService.ContractModel;
using Mc.Park.Entity.QualificationDiscount;
using Mc.Park.Enum.QualificationDiscount;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Discount.Service
{
    public interface IQualificationConditionHandle
    {
        Task<bool> ConditionHandle(GetStandardRightsRequest request, AdvancedTerm advancedTerm);
    }
}
