using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.ContractModel.DTO.MP
{
    /// <summary>
    /// 基础分页参数
    /// </summary>
    public class BasePageListParam : BaseParam
    {      
        /// <summary>
        /// 数量
        /// </summary>
        public int PageSize { get; set; }

        /// <summary>
        /// 页数
        /// </summary>
        public int PageIndex { get; set; }
    }
}
