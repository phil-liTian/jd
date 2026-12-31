using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Coupon.API.ContractModel.DTO.V1.Statistics
{
    /// <summary>
    /// 撤销核销记录列表（分页） 入参
    /// </summary>
    public class GetCancelUseListParam : BaseParam
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 每页展示条数
        /// 默认20
        /// </summary>
        public int PageSize { get; set; }

        /// <summary>
        /// 当前页码
        /// 默认1
        /// </summary>
        public int PageIndex { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public GetCancelUseListParam()
        {
            PageSize = 20;
            PageIndex = 1;
            ShopID = 0;
        }
    }
}
