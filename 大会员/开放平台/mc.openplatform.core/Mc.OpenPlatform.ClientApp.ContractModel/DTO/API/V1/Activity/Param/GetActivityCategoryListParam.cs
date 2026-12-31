using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Activity
{
    public class GetActivityCategoryListParam : GetActivityPromotionCategoryListParam
    {
    }

    /// <summary>
    /// 活动优惠分类
    /// </summary>
    public class GetActivityPromotionCategoryListParam : BaseParam
    {
        /// <summary>
        ///  父级ID（不填时默认查询一级分类，查询二级分类时需传入对应的父级ID）
        /// </summary>
        public long ParentID { get; set; } = 0;
    }
}
