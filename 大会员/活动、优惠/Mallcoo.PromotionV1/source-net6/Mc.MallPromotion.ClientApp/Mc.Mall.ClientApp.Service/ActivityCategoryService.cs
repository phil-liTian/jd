using Mc.Mall.ClientApp.Repository;
using Mc.Mall.ClientApp.Service.CacheUtil;
using Mc.Mall.ClientApp.Service.ContractModel;
using Mc.Mall.Entity;
using Mc.Mall.Enum;
using PromotionCategory = Mc.Mall.ClientApp.ActivityEntity.PromotionCategory;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.ClientApp.Service
{
    public class ActivityCategoryService
    {
        #region 仓储
        private readonly PromotionCategoryRepo ptRepo;

        public ActivityCategoryService(PromotionCategoryRepo ptRepo)
        {
            this.ptRepo = ptRepo;
        }
        #endregion

        /// <summary>
        /// 获取PromotionDisplayStyleResponse真实数据
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<PromotionDisplayStyleResponse> GetPromotionDisplayStyleResponse(GetActDisplayStyleRequest request)
        {
            PromotionDisplayStyleResponse cacheRes = new PromotionDisplayStyleResponse();

            //查询分类的展示方式
            PromotionDisplayStyle promotionDisplayStyle = PromotionDisplayStyle.BigGraphicVerlay;
            long parentID = 0;
            if (request.SubCategoryID.HasValue && request.SubCategoryID.Value > 0)
            {
                parentID = request.SubCategoryID.Value;
            }
            else if (request.CategoryID.HasValue && request.CategoryID.Value > 0)
            {
                parentID = request.CategoryID.Value;
            }
            PromotionCategory pcModel = null;
            var parentPromotionModel = await ptRepo.GetParentCategory(id: 0, mallID: request.MallID, type: request.Type);
            if (parentID > 0)
            {
                pcModel = await ptRepo.GetParentCategory(id: parentID, mallID: request.MallID, type: request.Type);
                pcModel = GetPromotionDisplayStyle(pcModel);
                if (pcModel != null)
                {
                    promotionDisplayStyle = pcModel.PromotionDisplayStyle.Value;
                }
            }
            else
            {
                //查找根结点
                pcModel = parentPromotionModel;
                pcModel = GetPromotionDisplayStyle(pcModel);
                if (pcModel != null)
                {
                    promotionDisplayStyle = pcModel.PromotionDisplayStyle.Value;
                }
            }

            cacheRes.PromotionDisplayStyle = promotionDisplayStyle;
            cacheRes.CalendarBgImg = parentPromotionModel.CalendarBGImg;
            cacheRes.IsLookBackShow = parentPromotionModel.IsLookBackShow;

            return cacheRes;
        }
        #region 获取展示的活动优惠分类
        /// <summary>
        /// 获取展示的活动优惠分类
        /// </summary>
        /// <param name="mallId">商场ID</param>
        /// <param name="type">类型【活动 | 优惠】</param>
        /// <returns></returns>
        public async Task<Tuple<List<long>, List<long>>> GetCategoryList(long mallId, PromotionUsedForType type)
        {
            var categoryList = await ptRepo.GetCategoryList(mallId: mallId, type: type);
            var categoryIdList = new List<long>();
            var subCategoryIdList = new List<long>();
            if (categoryList != null && categoryList.Count > 0)
            {
                categoryIdList = categoryList.FindAll(x => x.Level == 1).Select(o => o.ID).ToList();
                var subList = categoryList.FindAll(x => x.Level == 2);
                if (subList != null && subList.Count > 0)
                {
                    subCategoryIdList = subList.Select(o => o.ID).ToList();
                }
            }
            categoryIdList.Add(0); // 未选择时
            subCategoryIdList.Add(0); // 未选择时
            return new Tuple<List<long>, List<long>>(categoryIdList, subCategoryIdList);
        }

        #endregion

        #region 私有
        /// <summary>
        /// 兼容老数据的活动/优惠展示方式
        /// </summary>
        /// <param name="result"></param>
        /// <returns></returns>
        private PromotionCategory GetPromotionDisplayStyle(PromotionCategory result)
        {
            #region 兼容原来的老数据（活动/优惠展示模式）
            if (result != null)
            {
                if (!result.PromotionDisplayStyle.HasValue || (result.PromotionDisplayStyle.HasValue && result.PromotionDisplayStyle.Value == 0))
                {
                    if (result.IsSmallType)
                    {
                        result.PromotionDisplayStyle = PromotionDisplayStyle.SmallGraphic;
                    }
                    else
                    {
                        result.PromotionDisplayStyle = PromotionDisplayStyle.BigGraphicVerlay;
                    }
                }
            }
            return result;
            #endregion
        }
        #endregion

    }
}
