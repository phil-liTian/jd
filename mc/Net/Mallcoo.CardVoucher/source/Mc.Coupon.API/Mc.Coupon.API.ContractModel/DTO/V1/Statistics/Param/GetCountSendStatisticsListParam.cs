using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Coupon.API.ContractModel.DTO.V1.Statistics
{
    /// <summary>
    /// 券发放统计数量（分页，每日/每月 数量统计） 入参
    /// </summary>
    public class GetCountSendStatisticsListParam : BaseParam
    {
        /// <summary>
        /// 商户ID【必传】
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商户ID【商户账号必传】
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 券模板ID【必传】
        /// </summary>
        public long CVRID { get; set; }
        
        /// <summary>
        /// 展示方式（1：每日发券量，2：每月发券量）
        /// 默认为1
        /// </summary>
        public int Type { get; set; }

        /// <summary>
        /// 每页显示条数
        /// 默认20
        /// </summary>
        public int PageSize { get; set; }
        
        /// <summary>
        /// 当前页码（首页请传1）
        /// 默认1
        /// </summary>
        public int PageIndex { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public GetCountSendStatisticsListParam()
        {
            Type = 1;
            PageSize = 20;
            PageIndex = 1;
        }
    }
}
