using Microsoft.AspNetCore.Mvc;
using ShoppingMall.CMS.Business;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.Service.HostWeb.Filters;
using ShoppingMall.Entity;
using ShoppingMall.Enum;

namespace ShoppingMall.CMS.Service.HostWeb.Controllers
{
    /// <summary>
    /// 拼团
    /// </summary>
    public class GroupActivityController : BaseApiController
    {
        /// <summary>
        /// 获取列表
        /// </summary>
        [CheckPermission(PermissionType.GroupActivityList)]
        [HttpPost]
        [CheckUltraVires]
        public Result<List<GroupActivityModel>, long> GetList(GroupListRequestModel request)
        {
            return GroupActivityBusiness.GetInstance.GetList(request);
        }
        /// <summary>
        /// 获取详情
        /// </summary>
        [CheckPermission(PermissionType.GroupActivityEdit)]
        [HttpPost]
        [CheckUltraVires]
        public Result<GroupDetailModel> GetDetail(GroupGetDetailRequest request)
        {
            return GroupActivityBusiness.GetInstance.GetDetail(request);
        }
        /// <summary>
        /// 保存拼团活动
        /// </summary>
        [CheckPermission(PermissionType.GroupActivityEdit)]
        [HttpPost]
        [CheckUltraVires]
        public Result<GroupActivityRequest> Save(GroupActivityRequest entity)
        {
            return GroupActivityBusiness.GetInstance.Save(entity);
        }
        /// <summary>
        /// 上线/下线
        /// </summary>
        [CheckPermission(PermissionType.GroupActivityEdit)]
        [HttpPost]
        [CheckUltraVires]
        public Result Online(GroupOnlineRequest request)
        {
            return GroupActivityBusiness.GetInstance.Online(request, CurrentUID, CurrentUName);
        }
        /// <summary>
        /// 删除
        /// </summary>
        [CheckPermission(PermissionType.GroupActivityEdit)]
        [HttpPost]
        [CheckUltraVires]
        public Result Delete(GroupDeleteRequest request)
        {
            return GroupActivityBusiness.GetInstance.Delete(request, CurrentUID, CurrentUName);
        }
        /// <summary>
        /// 修改权重
        /// </summary>
        [CheckPermission(PermissionType.GroupActivityEdit)]
        [HttpPost]
        [CheckUltraVires]
        public Result ChangeRank(GroupChangeRankRequest request)
        {
            return GroupActivityBusiness.GetInstance.ChangeRank(request, CurrentUID, CurrentUName);
        }
        #region
        /// <summary>
        /// 获取商品信息及规格、价格
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.ProductList)]
        [HttpPost]
        [CheckUltraVires]
        public Result GetGroupProductAndSpecList(GetGroupProductAndSpecRequest request)
        {
            var result = new Result<GroupProductAndSpecDomain>() { Data = new GroupProductAndSpecDomain() };
            //isSupportCoupon=false 标记拼团暂不支持电子券商品，需要后期开发
            var res = ProductBusiness.GetInstance.GetProductAndSpecList(request.MallID, request.ShopID, request.ProductIDs, request.Keyword, request.PageIndex, request.PageSize, isSupportCoupon: true, includeTakeOut: false,includeGroup:false);
            if (res.Code == CodeEnum.Success)
            {
                var productList = res.Data;
                result.Data = GroupActivityBusiness.GetInstance.GetGroupProductAndSpecList(productList, request.MallID, request.STime, request.ETime);
            }
            else
            {
                result.Code = res.Code;
                result.Exception = res.Exception;
            }
            return result;
        }

        #endregion
        #region 配置

        /// <summary>
        /// 保存配置
        /// </summary>
        [HttpPost]
        [CheckPermission(PermissionType.GroupActivityEdit)]
        [CheckUltraVires]
        public Result<GroupSetting> SaveSetting(GroupSetting entity)
        {
            return GroupActivityBusiness.GetInstance.SaveSetting(entity);
        }

        /// <summary>
        /// 获取配置
        /// </summary>
        [HttpPost]
        [CheckPermission(PermissionType.GroupActivityEdit)]
        [CheckUltraVires]
        public Result<GroupSetting> GetSetting(GroupSettingRequest request)
        {
            return GroupActivityBusiness.GetInstance.GetSetting(request);
        }

        #endregion


        /// <summary>
        /// 活动导出
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.GroupActivityEdit)]
        [CheckUltraVires]
        public async Task<Result> Export(GroupListRequestModel request)
        {
            return await GroupActivityBusiness.GetInstance.Export(request, this.CurrentCMSUser, Core.WebConfig.Export_MaxCount, Core.WebConfig.UploadUrl, Core.WebConfig.UploadBaseKey);
        }
    }
}