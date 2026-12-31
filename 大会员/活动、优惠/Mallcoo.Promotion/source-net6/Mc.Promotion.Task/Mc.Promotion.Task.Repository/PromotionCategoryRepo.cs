using Mc.Mall.Entity;
using Mc.Mall.Enum;
using Mc.Promotion.BaseRepository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Promotion.TaskCore.Repository
{
    /// <summary>
    /// 活动优惠分类仓储
    /// </summary>
    public class PromotionCategoryRepo : MallSPBaseRepository_Mongo<PromotionCategory, long>
    {

        #region 获取父级分类
        public async Task<PromotionCategory> GetParentCategory(long mallid)
        {
            var filter = Filter.And(
                                Filter.Eq(x => x.MallID, mallid),
                                Filter.Eq(x => x.UsedForType, PromotionUsedForType.Activity),
                                Filter.Eq(x => x.Status, Status.Normal),
                                Filter.Eq(x => x.ParentID, -1)
                );
            return await base.GetAsync(filter: filter);
        }
        #endregion
    }
}
