using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Incentive.ClientApp.ContractModel.DTO.V1.Lapp.Order
{
    /// <summary>
    /// 满赠参与记录列表传入参数
    /// </summary>
    public class GetOrderListParam : LappBaseParam
    {
        public long GroupID { get; set; }

        public long UserID { get; set; }

        public int PageSize { get; set; }

        public int PageIndex { get; set; }
    }
}
