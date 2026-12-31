using EmitMapper;
using Mc.Gift.Entity;
using Mc.Gift.MP.ContractModel.Base;
using Mc.Gift.MP.ContractModel.Gift.Model.Category;
using Mc.Gift.MP.ContractModel.Gift.Request;
using Mc.Gift.Repository;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Gift.MP.Service.Gift
{
    public class GiftCategoryService : BaseService
    {
        GiftCategoryRepo giftCategoryRepo;
        MallGiftConfigRepo mallGiftConfigRepo;

        public GiftCategoryService(GiftCategoryRepo _giftCategoryRepo, MallGiftConfigRepo _mallGiftConfigRepo)
        {
            giftCategoryRepo = _giftCategoryRepo;
            mallGiftConfigRepo = _mallGiftConfigRepo;
        }

        /// <summary>
        /// 获取礼品列表
        /// </summary>
        /// <returns></returns>
        public async Task<BasePageResponse<GiftCategoryModel>> GetCategoryPageList(CategoryPageListRequest request)
        {
            if (request.EndTime.HasValue)
            {
                request.EndTime = request.EndTime.Value.AddDays(1);
            }
            var list = giftCategoryRepo.GetList(request.MallID, request.StartTime, request.EndTime, request.Keyword, request.PageIndex, request.PageSize); ;
            var count = giftCategoryRepo.GetListCount(request.MallID, request.StartTime, request.EndTime, request.Keyword);
            await Task.WhenAll(list, count);

            return new BasePageResponse<GiftCategoryModel>()
            {
                Data = ObjectMapperManager.DefaultInstance.GetMapper<List<GiftCategory>, List<GiftCategoryModel>>().Map(list.Result),
                Count = count.Result
            };
        }

        /// <summary>
        /// 根据mallID获取这个商场所有的分类
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<BaseResponse<List<BaseGiftCategoryModel>>> GetGiftCategoryListByMallID(BaseMallIDRequest request)
        {
            var categorys = await giftCategoryRepo.GetListByMall(request.MallID);
            return new BaseResponse<List<BaseGiftCategoryModel>>()
            {
                Data = ObjectMapperManager.DefaultInstance.GetMapper<List<GiftCategory>, List<BaseGiftCategoryModel>>().Map(categorys),
            };
        }

        /// <summary>
        /// 获取分类详情
        /// </summary>
        /// <returns></returns>
        public async Task<BaseResponse<GiftCategoryModel>> GetCategory(BaseIDRequest request)
        {
            var category = await giftCategoryRepo.GetGiftCategoryDetail(request.ID);
            return new BaseResponse<GiftCategoryModel>()
            {
                Data = ObjectMapperManager.DefaultInstance.GetMapper<GiftCategory, GiftCategoryModel>().Map(category),
            };
        }
        /// <summary>
        /// 编辑分类
        /// </summary>
        /// <returns></returns>
        public async Task<BaseResponse<GiftCategoryModel>> UpdateCategory(UpdateCategoryRequest request)
        {

            if (request.ID > 0)
            {
                var category = await giftCategoryRepo.GetGiftCategoryDetail(request.ID);
                if (category != null)
                {
                    category.Name = request.Name;
                    category.Photo = request.Photo;
                    category.Sort = request.Sort;
                    category.Desc = request.Desc;
                    category.NoShowInList = request.NoShowInList;
                    category.UpdatorID = CurrentUser.UserId;
                    category.Updator = CurrentUser.UserName;
                    category.UpdateTime = DateTime.Now;
                    category = await giftCategoryRepo.EditCategory(category);
                    return new BaseResponse<GiftCategoryModel>()
                    {
                        Code = 1,
                        Data = ObjectMapperManager.DefaultInstance.GetMapper<GiftCategory, GiftCategoryModel>().Map(category)
                    };
                }
                else {
                    return new BaseResponse<GiftCategoryModel>()
                    {
                        Code=0,
                        Message="分类不存在"
                    };
                }
            }
            else
            {
                var category = ObjectMapperManager.DefaultInstance.GetMapper<UpdateCategoryRequest, GiftCategory>().Map(request);
                category.UpdatorID = CurrentUser.UserId;
                category.Updator = CurrentUser.UserName;
                category.UpdateTime = DateTime.Now;
                category.CreateTime = DateTime.Now;
                category.Creator = CurrentUser.UserName;
                category.CreatorID = CurrentUser.UserId;
                category.CreateTime = DateTime.Now;
                category.Status = Mall.Enum.Status.Normal;
                await giftCategoryRepo.InsertAsync(category);
                return new BaseResponse<GiftCategoryModel>()
                {
                    Code = 1,
                    Data = ObjectMapperManager.DefaultInstance.GetMapper<GiftCategory, GiftCategoryModel>().Map(category)
                };
            }
         
        }

        /// <summary>
        /// 更新权重
        /// </summary>
        /// <param name="MallID"></param>
        /// <param name="id"></param>
        /// <param name="sort"></param>
        /// <returns></returns>
        public async Task<BaseResponse> UpdateCategoryRank(UpdateCategoryRankRequest request)
        {
            await giftCategoryRepo.UpdateGiftCategorySort(request.ID, request.Rank);
            return new BaseResponse();
        }

        /// <summary>
        /// 变更状态
        /// </summary>
        /// <returns></returns>
        public async Task<BaseResponse> UpdateCategoryStatus(UpdateCategoryStatusRequest request)
        {
            if (request.ID<=0) {
                return new BaseResponse()
                {
                    Code=0,
                    Message="参数异常"
                };
            }
            await giftCategoryRepo.UpdateGiftCategory(request.ID, request.Status);
            return new BaseResponse();
        }
    }
}
