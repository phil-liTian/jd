using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Coupon.API.ContractModel.DTO.V1.Statistics
{
    /// <summary>
    /// 券发放统计明细（分页，每日发放明细） 入参
    /// </summary>
    public class GetDetailSendStatisticsListParam : BaseParam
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
        /// 券模板ID【必传】
        /// </summary>
        public long CVRID { get; set; }

        /// <summary>
        /// 每页展示条数
        /// 默认20
        /// </summary>
        public int PageSize { get; set; }

        /// <summary>
        /// 页码
        /// </summary>
        public int PageIndex { get; set; }

        #region 发放日期范围
        /// <summary>
        /// 发放开始日期
        /// 有值查此日期范围的，与结束日期配套
        /// </summary>
        public DateTime? StartTime { get; set; }

        /// <summary>
        /// 发券结束日期
        /// 有值查此日期范围的，与开始日期配套
        /// </summary>
        public DateTime? EndTime { get; set; }
        #endregion

        /// <summary>
        /// 
        /// </summary>
        public GetDetailSendStatisticsListParam()
        {
            PageSize = 20;
            PageIndex = 1;
        }
    }
}
