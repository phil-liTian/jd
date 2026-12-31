using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Activity
{
    public class ActivityCategoryModel : ActivityPromotionCategoryModel
    {
    }

    /// <summary>
    /// 活动优惠分类
    /// </summary>
    public class ActivityPromotionCategoryModel
    {
        /// <summary>
        /// 分类ID
        /// </summary>
        public long ActivityCategoryID { get; set; }

        /// <summary>
        /// 分类名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 分类图标
        /// </summary>
        public string TypeIcon { get; set; }
    }
}
