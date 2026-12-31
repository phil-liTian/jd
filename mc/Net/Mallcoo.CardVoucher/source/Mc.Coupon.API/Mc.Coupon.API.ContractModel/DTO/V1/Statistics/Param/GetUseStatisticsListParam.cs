using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Coupon.API.ContractModel.DTO.V1.Statistics
{
    /// <summary>
    /// 获取券核销统计列表（分页，支持按照券名称来查询） 入参
    /// </summary>
    public class GetUseStatisticsListParam : BaseParam
    {
        /// <summary>
        /// 商场ID【必传】
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商户ID【商户账号必传】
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
        /// 券名称查询（支持模糊查询）
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public GetUseStatisticsListParam()
        {
            PageSize = 20;
            PageIndex = 1;
        }
    }
}
