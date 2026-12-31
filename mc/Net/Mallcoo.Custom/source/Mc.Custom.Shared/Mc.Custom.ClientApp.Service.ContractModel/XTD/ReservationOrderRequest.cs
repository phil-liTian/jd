using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.XTD
{
    public class ReservationOrderRequest:BaseMallIdRequest
    {
        /// <summary>
        ///页数
        /// </summary>
        public string PageIndex { get; set; }
        /// <summary>
        /// 一页的数量
        /// </summary>
        public string PageSize { get; set; }
    }
}
