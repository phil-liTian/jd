using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.BI
{
    public class BIAPIResponse : ResponseModel<object>
    {

    }

    public class BIAPIResponse<TEntity> : ResponseModel<TEntity>
    {

    }
}
