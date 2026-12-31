using Mc.Mall.ClientApp.Repository;
using Mc.Mall.ClientApp.Service.CacheUtil;
using Mc.Mall.ClientApp.Service.ContractModel;
using Mc.Mall.Code;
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
    /// <summary>
    /// 【12692】【成都光环购物公园】 定制
    /// </summary>
    public class GHActivityService
    {
        #region 构造
        /// <summary>
        /// 活动、优惠
        /// </summary>
        private readonly ActivityCustomizedRepo activityCustomizedRepo;
        /// <summary>
        /// Type
        /// </summary>
        private readonly PromotionCategoryRepo ptRepo;
        /// <summary>
        /// 标签
        /// </summary>
        private readonly ActivityInfoRepo activityInfoRepo;
        public GHActivityService(ActivityCustomizedRepo activityCustomizedRepo, PromotionCategoryRepo ptRepo, ActivityInfoRepo activityInfoRepo)
        {
            this.activityCustomizedRepo = activityCustomizedRepo;
            this.ptRepo = ptRepo;
            this.activityInfoRepo = activityInfoRepo;
        }
        #endregion

        #region 查询商场活动列表 -- 日期和关键字查询
        /// <summary>
        /// 查询商场活动列表 -- 日期和关键字查询
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GHGetActivityListResponse> GetActList(GHGetActivityListRequest request)
        {
            var result = DeclareGetActListParam(request);
            if (result.Code != 1)
                return result;
            if(request.IsUseTimePeriod && request.EndTime.HasValue)
            {
                request.EndTime = request.EndTime.Value.Date.AddDays(1).AddSeconds(-1);
            }
            #region 获取有效分类
            List<long> categoryIdList = new List<long>();
            List<long> subCategoryIdList = new List<long>();
            // 获取有效分类的缓存，一次数据库查询
            var tupItem = await HuiLocalCache<Tuple<List<long>, List<long>>>.Instance().GetCache($"{request.MallID}_{request.Type}_GetCategoryList", async () =>
            {
                return await GetCategoryList(mallId: request.MallID, type: request.Type);
            }, seconds: 120);

            if (request.CategoryID < 1)
            {
                categoryIdList = tupItem.Item1;
            }
            // 传了二级分类ID时，查询分类下所有的数据，不管此分类是否隐藏
            if (request.SubCategoryID < 1)
            {
                subCategoryIdList = tupItem.Item2;
            }
            #endregion

            #region 获取父级分类 -- 是否展示过期数据
            bool isShowParentData = false;
            if(!request.IsUseTimePeriod)
            {
                var parentCategoryKey = $"{request.MallID}_{(int)request.Type}_getparentcategory";
                var categoryEn = await HuiLocalCache<PromotionCategory>.Instance().GetCache(parentCategoryKey, async () =>
                {
                    return await ptRepo.GetParentCategory(mallId: request.MallID, type: request.Type);
                }, seconds: 60);
                if(categoryEn != null && categoryEn.IsLookBackShow)
                {
                    isShowParentData = true;
                }
            }
            #endregion

            //获取活动、优惠，一次数据库查询,但这是分页大列表
            var promotionListKey = $"{request.MallID}_{(int)request.Type}_{request.SearchType}_{request.CategoryID}_{request.SubCategoryID}_{request.KeyWord}_{request.IsUseTimePeriod}_ {request.StartTime}_{request.EndTime}_{request.PageIndex}_{request.PageSize}_{request.OrderField}_{isShowParentData}_getactlist";
            var promotionList = await HuiLocalCache<List<Promotion>>.Instance().GetCache(promotionListKey, async () =>
            {
                return await activityCustomizedRepo.GetList(mallID:request.MallID,type:request.Type,searchType: request.SearchType,categoryID: request.CategoryID,subCategoryID: request.SubCategoryID,
                                                            keyword:request.KeyWord,isUseTimePeriod:request.IsUseTimePeriod,startTime:request.StartTime,endTime:request.EndTime,isShowParentData:isShowParentData,
                                                            orderField: request.OrderField,categoryIdList:categoryIdList,subCategoryIdList:subCategoryIdList,pageIndex: request.PageIndex,pageSize: request.PageSize);
            }, seconds: 60);
            if(promotionList == null || promotionList.Count == 0)
            {
                result.Data = new GHGetActivityModelResponse();
                return result;
            }
            var categoryList = await HuiLocalCache<List<PromotionCategory>>.Instance().GetCache($"getpromotioncategory{request.MallID}:{(int)request.Type}", async () =>
            {
                return await ptRepo.GetCategoryList(mallId: request.MallID, type: PromotionUsedForType.Promotion, isSearchShowInList: false);
            }, seconds: 60);

            var actInfoList = await HuiLocalCache<List<ActivityInfo>>.Instance().GetCache($"{request.MallID}_{string.Join("_", promotionList.Select(o => o.ID).ToList())}_LahelList", async () =>
            {
                return await activityInfoRepo.GetListByActList(actIdList: promotionList.Select(o => o.ID).ToList());
            }, seconds: 60);

            result.Data = GetActItem(promotions: promotionList, categories: categoryList, actInfoList: actInfoList);
            return result;
        }

        #region 拼接返回参数
        private GHGetActivityModelResponse GetActItem(List<Promotion> promotions,List<PromotionCategory> categories, List<ActivityInfo> actInfoList)
        {
            var model = new GHGetActivityModelResponse();
            model.GHGetActivityItems = new List<GHGetActivityItem>();
            var actItem = new GHGetActivityItem();
            foreach(var item in promotions)
            {
                var labelList = new List<string>();
                if (actInfoList != null && actInfoList.Count > 0)
                {
                    var actInfoItem = actInfoList.Find(x => x.ActID == item.ID);
                    if (actInfoItem != null && actInfoItem.ID > 0 && actInfoItem.ActLabelList != null && actInfoItem.ActLabelList.Count > 0)
                    {
                        labelList = actInfoItem.ActLabelList.OrderByDescending(x => x.Sort).ToList().Select(o => o.Title).ToList();
                    }
                }

                actItem = new GHGetActivityItem()
                {
                    ActLabels = labelList,
                    ID = item.ID,
                    MallID = item.MallID,
                    Name = item.Name,
                    SubTitle = item.SubTitle,
                    Photo = item.Photo,
                    Img = "",
                    StartTime = item.StartTime.ToString("yyyy-MM-dd HH:mm:ss"),
                    EndTime = item.EndTime.ToString("yyyy-MM-dd HH:mm:ss"),
                    ActStatus = item.StartTime > DateTime.Now ? 1 : (item.EndTime < DateTime.Now ? 3 : 2)
                };
                if (categories != null && categories.Count > 0)
                {
                    var categoryEn = categories.Find(x => item.CategoryID.HasValue && x.ID == item.CategoryID.Value);
                    if (categoryEn != null)
                    {
                        if (categoryEn.PromotionDisplayStyle.HasValue)
                        {
                            switch (categoryEn.PromotionDisplayStyle.Value)
                            {
                                case PromotionDisplayStyle.BigGraphicVerlay:
                                case PromotionDisplayStyle.BigImage:
                                case PromotionDisplayStyle.BigGraphicSeparate:
                                case PromotionDisplayStyle.BigGraphicSeparateWithCenterTitle:
                                    actItem.Img = item.Photo;
                                    break;
                                case PromotionDisplayStyle.SmallGraphic:
                                    actItem.Img = item.PhotoForList;
                                    break;
                                case PromotionDisplayStyle.TwoGraphic:
                                    actItem.Img = item.MidPhotoForList;
                                    break;
                            }
                            if (string.IsNullOrEmpty(actItem.Img))
                            {
                                actItem.Img = actItem.Photo;
                            }
                        }
                    }
                }
                model.GHGetActivityItems.Add(actItem);
            }
            return model;
        }
        #endregion

        #region 参数判断
        private GHGetActivityListResponse DeclareGetActListParam(GHGetActivityListRequest request)
        {
            var result = new GHGetActivityListResponse();
            result.Data = new GHGetActivityModelResponse();
            if(request == null || request.MallID < 1)
            {
                result.Code = Code.CodeEnum.ParamsError.GetValue();
                result.Message = Code.CodeEnum.ParamsError.GetDesc();
                return result;
            }
            if(request.Type < 0 || (int)request.Type > 2)
            {
                result.Code = Code.CodeEnum.ParamsError.GetValue();
                result.Message = Code.CodeEnum.ParamsError.GetDesc();
                return result;
            }
            if(request.SearchType < 0 || request.SearchType > 3)
            {
                result.Code = Code.CodeEnum.ParamsError.GetValue();
                result.Message = Code.CodeEnum.ParamsError.GetDesc();
                return result;
            }
            if (request.IsUseTimePeriod)
            {
                if(!request.StartTime.HasValue || !request.EndTime.HasValue)
                {
                    result.Code = Code.CodeEnum.ParamsError.GetValue();
                    result.Message = "请输入日期区间的值";
                    return result;
                }
                if(request.EndTime.Value <= request.StartTime.Value)
                {
                    result.Code = Code.CodeEnum.ParamsError.GetValue();
                    result.Message = "日期区间开始日期不能大于结束日期";
                    return result;
                }
            }
            return result;
        }
        #endregion

        #region 获取展示的活动优惠分类
        /// <summary>
        /// 获取展示的活动优惠分类
        /// </summary>
        /// <param name="mallId">商场ID</param>
        /// <param name="type">类型【活动 | 优惠】</param>
        /// <returns></returns>
        private async Task<Tuple<List<long>, List<long>>> GetCategoryList(long mallId, PromotionUsedForType type)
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

        #endregion

    }
}
