using Mc.Gift.MP.API.HostWeb.Filters;
using Mc.Gift.MP.API.HostWeb.Util;
using Mc.Gift.MP.ContractModel.Base;
using Mc.Gift.MP.ContractModel.Gift.Model.Category;
using Mc.Gift.MP.ContractModel.Gift.Request;
using Mc.Gift.MP.Service.Gift;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Mc.Gift.MP.API.HostWeb.Controller.Gift
{
    public class GiftCategoryController : BaseController
    {
        GiftCategoryService giftCategoryService;

        public GiftCategoryController(GiftCategoryService _giftCategoryService)
        {
            giftCategoryService = _giftCategoryService;
        }

        [HttpPost]
        [CheckPermission(PermissionList.GiftCateogryList)]
        public async Task<BasePageResponse<GiftCategoryModel>> GetCategoryPageList(CategoryPageListRequest request)
        {
            return await giftCategoryService.GetCategoryPageList(request);
        }


        [HttpPost]
        public async Task<BaseResponse<List<BaseGiftCategoryModel>>> GetGiftCategoryListByMallID(BaseMallIDRequest request)
        {
            return await giftCategoryService.GetGiftCategoryListByMallID(request);
        }

        /// <summary>
        /// 获取分类详情
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<BaseResponse<GiftCategoryModel>> GetCategory(BaseIDRequest request)
        {
            return await giftCategoryService.GetCategory(request);
        }

        /// <summary>
        /// 编辑分类
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionList.GiftCateogryEdit)]
        public async Task<BaseResponse<GiftCategoryModel>> UpdateCategory(UpdateCategoryRequest request)
        {
            return await giftCategoryService.UpdateCategory(request);
        }

        /// <summary>
        /// 更新权重
        /// </summary>
        /// <param name="MallID"></param>
        /// <param name="id"></param>
        /// <param name="sort"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionList.GiftCateogryEdit)]
        public async Task<BaseResponse> UpdateCategoryRank(UpdateCategoryRankRequest request)
        {
            return await giftCategoryService.UpdateCategoryRank(request);
        }
        /// <summary>
        /// 变更状态
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionList.GiftCateogryEdit)]
        public async Task<BaseResponse> UpdateCategoryStatus(UpdateCategoryStatusRequest request)
        {
            return await giftCategoryService.UpdateCategoryStatus(request);
        }

    }
}
