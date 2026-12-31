using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace YiJia.Tenant.ContractModel
{
    public class BaseResponseModel : ResponseModel<List<BaseTableResponse>>
    {

    }

    public class BaseTableResponse
    { }
    public class BaseTableResponse<TEntity> : BaseTableResponse
    {
        public IEnumerable<TEntity> Data { get; set; }
        public long Total { get; set; }
    }
}
