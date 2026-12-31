using Mc.Mall.ClientApp.Repository;
using Mc.Mall.ClientApp.Service.CacheUtil;
using Mc.Mall.ClientApp.Service.ContractModel;
using Mc.Mall.Code;
using Mc.Mall.Entity;
using Mc.Mall.Enum;
using PromotionCategory = Mc.Mall.ClientApp.ActivityEntity.PromotionCategory;
//using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.ClientApp.Service
{
    /// <summary>
    /// 分类列表
    /// </summary>
    public class PromotionCategoryService
    {
        /// <summary>
        /// Type
        /// </summary>
        private readonly PromotionCategoryRepo ptRepo;

        /// <summary>
        /// 活动、优惠
        /// </summary>
        private readonly PromotionRepo proRepo;
        /// <summary>
        /// 构造
        /// </summary>
        public PromotionCategoryService(PromotionCategoryRepo ptRepo, PromotionRepo proRepo)
        {
            this.ptRepo = ptRepo;
            this.proRepo = proRepo;
        }

        #region 获取分类数据
        /// <summary>
        ///  获取活动与优惠分类数据
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<CategoryListResponse> GetCategoryList(GetCategoryRequest request)
        {
            CategoryListResponse result = new CategoryListResponse();
            result.Data = new List<CategoryListModel>();
            if (request.MallID <= 0)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            PromotionUsedForType type = PromotionUsedForType.Activity;
            switch (request.CategoryType)
            {
                case 1:
                    type = PromotionUsedForType.Activity;
                    break;
                case 2:
                    type = PromotionUsedForType.Promotion;
                    break;
            }
            //查询总分类的ID即:ParentID=-1，根据该ID获取以及分类ID
            if (!(request.CategoryID.HasValue && request.CategoryID.Value > 0))
            {
                request.CategoryID = await ptRepo.GetCategoryID(mallid: request.MallID, type: type);
            }
            if (request.CategoryID.Value == 0)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = "查询该商场总分类失败!";
                return result;
            }
            var list = await ptRepo.GetListByMallAID(mallid: request.MallID, categoryID: request.CategoryID, type: type);
            if (list != null && list.Count > 0)
            {
                var reList = new List<CategoryListModel>();
                foreach (var item in list)
                {
                    var model = new CategoryListModel();
                    model.CategoryID = item.ID;
                    model.CategoryName = item.Name;
                    reList.Add(model);
                }
                result.Data = reList;
            }
            return result;
        }

        /// <summary>
        /// 查询分类数据
        /// </summary>
        /// <param name="request">入参</param>
        /// <returns></returns>
        public async Task<ActivityCategoryListResponse> GetActivityCategoryList(GetCategoryRequest request)
        {
            ActivityCategoryListResponse result = new ActivityCategoryListResponse();
            result.Data = new ActivityCategoryModel();
            if (request.MallID <= 0)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            PromotionUsedForType type = PromotionUsedForType.Activity;
            switch (request.CategoryType)
            {
                case 1:
                    type = PromotionUsedForType.Activity;
                    break;
                case 2:
                    type = PromotionUsedForType.Promotion;
                    break;
            }
            //查询总分类的ID即:ParentID=-1，根据该ID获取以及分类ID
            if (!(request.CategoryID.HasValue && request.CategoryID.Value > 0))
            {
               var categoryModel  = await ptRepo.GetCategoryBySomeID(mallid: request.MallID, type: type);
                if (categoryModel != null)
                {
                    request.CategoryID = categoryModel.ID;
                    result.Data.IsLookBackShow = categoryModel.IsLookBackShow;
                }
            }
            if (request.CategoryID.Value == 0)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = "查询该商场总分类失败!";
                return result;
            }
            var list = await ptRepo.GetListByMallAID(mallid: request.MallID, categoryID: request.CategoryID, type: type);
            if (list != null && list.Count > 0)
            {
                var reList = new List<CategoryListModel>();
                foreach (var item in list)
                {
                    var model = new CategoryListModel();
                    model.CategoryID = item.ID;
                    model.CategoryName = item.Name;
                    reList.Add(model);
                }
                result.Data.CategoryList = reList;
            }
            return result;
        }

        #endregion 

        #region 列表

        /// <summary>
        /// 列表
        /// </summary>
        /// <param name="request"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<PromotionIndexResponse> GetList(GetPromotionRequest request)
        {
            PromotionIndexResponse result = new PromotionIndexResponse();
            result.Data = new PromotionIndexModel();
            if(request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            if (request.MallID <= 0)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            //获取当前商场所有有效类
            List<PromotionCategoryModel> firstCategoryModelList = new List<PromotionCategoryModel>();
            // 返回需要的参数值
            var typeList = await HuiLocalCache<List<PromotionCategory>>.Instance().GetCache($"{request.MallID}_{request.Type}_GetListByMallIDAndUsedForType", async () =>
            {
                return await ptRepo.GetListByMallIDAndUsedForType(request.MallID, request.Type, projectionType: (int)request.Type);
            }, seconds: 120);
            if(typeList == null || typeList.Count < 1)
            {
                typeList = await ptRepo.GetListByMallIDAndUsedForType(request.MallID, request.Type, projectionType: (int)request.Type);
                HuiLocalCache<List<PromotionCategory>>.Instance().Set($"{request.MallID}_{request.Type}_GetListByMallIDAndUsedForType", typeList);
            }
            var model = typeList.Find(x => x.ParentID == -1);
            if (model != null)
            {
                result.Data.ID = model.ID;
                //result.Data.IsSmallType = model.IsSmallType;
                result.Data.Photo = model.Photo;
                result.Data.Title = model.Name;
                result.Data.IsLookBackShow = model.IsLookBackShow;
                result.Data.CalendarBgImg = model.CalendarBGImg;
                #region 获取一级分类
                var categoryList = typeList.FindAll(x => x.ParentID == model.ID && x.IsNotShowInHome == false);
                if (categoryList != null && categoryList.Count > 0)
                {
                    foreach (var item in categoryList)
                    {
                        if (!string.IsNullOrEmpty(item.TypeIcon))
                        {
                            result.Data.IsHasIcon = true;
                        }
                        firstCategoryModelList.Add(GetTypeData(item));
                    }
                }
                #endregion
            }

            result.Data.FirstCategoryList = firstCategoryModelList;

            return result;
        }

        #region 获取分类

        /// <summary>
        /// 获取分类
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="type">用途：1：活动 2：优惠</param>
        /// <returns></returns>
        public async Task<ResponseModel<List<PromotionCategoryModel>>> GetCategoryList(long mallID, PromotionUsedForType type)
        {
            var result = new ResponseModel<List<PromotionCategoryModel>>();

            if (mallID < 1)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            var pcmList = new List<PromotionCategoryModel>();
            //获取当前商场所有有效分类
            //var pcList = await ptRepo.GetList(mallID, type);

            //增加活动类型的缓存，二次数据库查询
            var pcList = await HuiLocalCache<List<PromotionCategory>>.Instance().GetCache($"{mallID}_{type}_GetListByMallIDAndUsedForTypeL", async () =>
            {
                return await ptRepo.GetListByMallIDAndUsedForType(mallID, type);
            }, seconds: 120);
            if (pcList.Count == 0)
            {
                result.Code = CodeEnum.Success.GetValue();
                result.Message = CodeEnum.Success.GetDesc();
                return result;
            }
            var pc = pcList.FirstOrDefault(x => x.ParentID == -1);
            //pcList.Remove(pc);
            var getCateList = new List<PromotionCategory>();
            getCateList.AddRange(pcList);
            getCateList.Remove(pc);
            pcmList.Add(new PromotionCategoryModel()
            {
                ID = -2,
                Name = "全部",
                ParentID = -1,
                Rank = 0,
                TypeIcon = pc.Photo,
                IsLookBackShow = pc.IsLookBackShow
            });

            PromotionCategoryModel pcm;
            foreach (var item in getCateList)
            {
                pcm = new PromotionCategoryModel();
                pcm.ID = item.ID;
                pcm.Name = item.Name;
                pcm.ParentID = item.ParentID == pc.ID ? -1 : item.ParentID;
                pcm.Rank = item.Rank;
                pcm.TypeIcon = item.TypeIcon;
                pcm.IsLookBackShow = pc.IsLookBackShow;
                pcmList.Add(pcm);
            }

            result.Code = CodeEnum.Success.GetValue();
            result.Message = CodeEnum.Success.GetDesc();
            result.Data = pcmList;
            return result;
        }

        #endregion

        /// <summary>
        /// 获取分类MallID与Type 必填  如果传递CategoryID一级分类ID则 为查询二级分类
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel<List<PromotionCategoryModel>>> GetCategoryList(GetPromotionRequest request)
        {
            var result = new ResponseModel<List<PromotionCategoryModel>>();

            if (request.MallID <= 0)
            {
                result.Code = CodeEnum.Error.GetValue();
                result.Message = CodeEnum.Error.GetDesc();
                return result;
            }
            //获取当前商场所有有效类
            //var typeList = await ptRepo.GetList(request.MallID, request.Type);
            var typeList = await ptRepo.GetListByMallIDAndUsedForType(request.MallID, request.Type);
            //查询二级分类
            if (request.CategoryID.HasValue && request.CategoryID.Value > 0)
            {
                #region 获取二级分类
                List<PromotionCategoryModel> firstCategoryModelList = new List<PromotionCategoryModel>();

                var categoryList = typeList.FindAll(x => x.ParentID == request.CategoryID.Value);
                if (categoryList != null && categoryList.Count > 0)
                {
                    foreach (var item in categoryList)
                    {
                        firstCategoryModelList.Add(GetTypeData(item));
                    }
                }
                #endregion
                result.Data = firstCategoryModelList;
            }
            else if (request.CategoryID.HasValue && request.CategoryID.Value == -1)//一级分类选择的All
            {
                #region 获取所有二级分类
                List<PromotionCategoryModel> firstCategoryModelList = new List<PromotionCategoryModel>();
                var model = typeList.Find(x => x.ParentID == -1);
                var categoryFirstList = typeList.FindAll(x => x.ParentID == model.ID);//获取一级分类
                var idList = categoryFirstList.Select(x => x.ID).ToList();
                var categoryList = typeList.FindAll(x => !idList.Contains(x.ID));//排除一级分类

                if (categoryList != null && categoryList.Count > 0)
                {
                    foreach (var item in categoryList)
                    {
                        if (item.ParentID != -1)
                        {
                            firstCategoryModelList.Add(GetTypeData(item));
                        }
                    }
                }
                #endregion
                result.Data = firstCategoryModelList;
            }
            else
            {
                //获取最大分类
                var model = typeList.Find(x => x.ParentID == -1);
                #region 获取一级分类
                List<PromotionCategoryModel> firstCategoryModelList = new List<PromotionCategoryModel>();
                var categoryList = typeList.FindAll(x => x.ParentID == model.ID);
                if (categoryList != null && categoryList.Count > 0)
                {
                    foreach (var item in categoryList)
                    {
                        firstCategoryModelList.Add(GetTypeData(item));
                    }
                }
                #endregion
                result.Data = firstCategoryModelList;
            }
            return result;
        }

        #endregion

        /// <summary>
        /// 分类实体转换
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        private PromotionCategoryModel GetTypeData(PromotionCategory entity)
        {
            return new PromotionCategoryModel()
            {
                ID = entity.ID,
                Name = entity.Name,
                TypeIcon = entity.TypeIcon,
                Rank = entity.Rank
            };
        }

        /// <summary>
        /// 优惠、活动实体转换
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="isSmallType">（true：图文模式，false：大图模式）</param>
        /// <returns></returns>
        private PromotionModel GetData(Promotion entity, bool isSmallType)
        {
            PromotionModel returnModel = new PromotionModel();
            returnModel.ID = entity.ID;
            returnModel.MallID = entity.MallID;
            if (isSmallType)
            {
                returnModel.Photo = entity.PhotoForList;
            }
            else
            {
                returnModel.Photo = entity.Photo;
            }
            returnModel.Name = entity.Name;
            returnModel.SubTitle = entity.SubTitle;
            returnModel.StartTime = entity.StartTime;
            returnModel.EndTime = entity.EndTime;

            var currentDate = DateTime.Now;
            if (entity.StartTime > currentDate)//即将开始
            {
                returnModel.Status = 2;
            }
            else if (entity.EndTime < currentDate)
            {
                returnModel.Status = 3;
            }
            else
            {
                returnModel.Status = 1;
            }

            return returnModel;
        }

    }
}
