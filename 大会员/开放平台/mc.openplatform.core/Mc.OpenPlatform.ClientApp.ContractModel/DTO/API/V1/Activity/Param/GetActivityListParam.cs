using Mc.OpenPlatform.Enum.Event;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Activity
{
    /// <summary>
    /// [获取活动优惠列表接口]参数
    /// </summary>
    public class GetActivityListParam : BaseParam
    {
        //public long MallID { get; set; }

        ///// <summary>
        ///// 活动用途
        ///// </summary>
        //public Mc.Mall.Enum.PromotionUsedForType UsedForType { get; set; }

        /// <summary>
        /// 一级分类ID
        /// </summary>
        public long? ActivityCategoryID { get; set; }
        /// <summary>
        /// 二级分类ID
        /// </summary>
        public long? ActivitySubCategoryID { get; set; }
        /// <summary>
        /// 状态
        /// </summary>
        public EventStateType? State { get; set; }

        public int SortField { get; set; } = 1;

        public int PageIndex { get; set; } = 1;

        public int PageSize { get; set; } = 10;
    }
}
