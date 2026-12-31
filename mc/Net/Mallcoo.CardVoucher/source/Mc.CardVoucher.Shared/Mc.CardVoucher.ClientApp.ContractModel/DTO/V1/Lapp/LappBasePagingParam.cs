using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.ClientApp.ContractModel.DTO.V1.Lapp
{
    /// <summary>
    /// 带分页的基础参数
    /// </summary>
    public class LappBasePagingParam : LappBaseParam
    {
        /// <summary>
        /// 数量【必传】
        /// </summary>
        public int PageSize { get; set; }

        /// <summary>
        /// 当前页最小ID[因为是倒序](首页则填写0)【必传】
        /// </summary>
        public long MinID { get; set; }

        /// <summary>
        /// 默认构造函数
        /// </summary>
        public LappBasePagingParam()
        {
            PageSize = 10;
            MinID = 0;
        }
    }
}
