using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Coupon.API.ContractModel.DTO.V1.Statistics
{
    /// <summary>
    /// 核销明细列表 分页，按核销时间倒叙排列 入参
    /// </summary>
    public class GetUseDetailListParam : BaseParam
    {
        /// <summary>
        /// 商场ID【必填】
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// ShopID【商户账号必填】
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 券码（精确查询）
        /// </summary>
        public string VCode { get; set; }

        /// <summary>
        /// 券模板ID
        /// </summary>
        public long CVRID { get; set; }

        /// <summary>
        /// 时间段-开始
        /// </summary>
        public DateTime? StartTime { get; set; }

        /// <summary>
        /// 时间段-结束
        /// </summary>
        public DateTime? EndTime { get; set; }

        /// <summary>
        /// 每页展示条数
        /// 默认20
        /// </summary>
        public int PageSize { get; set; }

        /// <summary>
        /// 页码
        /// </summary>
        public int PageIndex { get; set; }

        ///// <summary>
        ///// 最小ID
        ///// 默认0
        ///// </summary>
        //public long MinID { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public GetUseDetailListParam()
        {
            PageSize = 20;
            PageIndex = 1;
            //MinID = 0;
        }
    }
}
