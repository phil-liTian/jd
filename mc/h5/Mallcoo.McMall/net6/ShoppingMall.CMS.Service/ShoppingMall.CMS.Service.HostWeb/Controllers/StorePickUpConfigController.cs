using Microsoft.AspNetCore.Mvc;
using ShoppingMall.CMS.Business;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.Service.HostWeb.Filters;
using ShoppingMall.Entity;
using ShoppingMall.Enum;

namespace ShoppingMall.CMS.Service.HostWeb.Controllers
{
    /// <summary>
    /// 商户自提地址配置
    /// </summary>
    public class StorePickUpConfigController : BaseApiController
    {

        /// <summary>
        /// 获取自提列表
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="shopID"></param>
        /// <returns></returns>
        [HttpGet]
        [CheckPermissions]
        [CheckUltraVires]
        public Result<List<StorePickUpConfigResponse>> GetList(long mallID, long shopID)
        {
            var result = new Result<List<StorePickUpConfigResponse>>();
            var list = StorePickUpConfigBusiness.GetInstance.GetList(mallID, shopID);
            result.Data = list;
            return result;
        }


        /// <summary>
        /// 保存数据
        /// </summary>
        /// <param name="m"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermissions]
        [CheckUltraVires]
        public Result Save(StorePickUpConfigRequest m)
        {
            var result = new Result();
            try
            {
                StorePickUpConfigBusiness.GetInstance.Save(m);
                result.Code = CodeEnum.Success;
            }
            catch (Exception e)
            {
                result.Code = CodeEnum.Error;
                result.Message = e.Message;
            }
            return result;
        }


        /// <summary>
        /// 删除
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermissions]
        [CheckUltraVires]
        public Result DelPickUpConfig(DelPickUpConfigRequest request)
        {

            return StorePickUpConfigBusiness.GetInstance.DelPickUpConfig(0, request.MallID, request.PickUpConfigID, CurrentCMSUser);
        }


        #region 集团层

        /// <summary>
        /// 获取自提列表
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="shopID"></param>
        /// <returns></returns>
        [HttpGet]
        [CheckUltraViresGroup]
        [CheckPermissions(PermissionType.GroupProduct, PermissionType.GroupBaseConfig)]
        public Result<List<StorePickUpConfigResponse>> GetListForGroup(long mallID, long shopID, long groupId)
        {
            var result = new Result<List<StorePickUpConfigResponse>>();
            if (groupId <= 0)
            {
                return Result<List<StorePickUpConfigResponse>>.Error(CodeEnum.ParamError, "参数错误");
            }
            var list = StorePickUpConfigBusiness.GetInstance.GetList(mallID, shopID, groupId);
            result.Data = list;
            return result;
        }


        /// <summary>
        /// 保存数据
        /// </summary>
        /// <param name="m"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUltraViresGroup]
        [CheckPermission(PermissionType.GroupBaseConfig)]
        public Result SaveForGroup(StorePickUpConfigRequest m)
        {
            var result = new Result();
            if (m.GroupID <= 0)
            {
                return Result.Error(CodeEnum.ParamError, "参数错误");
            }
            try
            {
                StorePickUpConfigBusiness.GetInstance.Save(m);
                result.Code = CodeEnum.Success;
            }
            catch (Exception e)
            {
                result.Code = CodeEnum.Error;
                result.Message = e.Message;
            }
            return result;
        }


        /// <summary>
        /// 删除
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUltraViresGroup]
        [CheckPermission(PermissionType.GroupBaseConfig)]
        public Result DelPickUpConfigForGroup(DelPickUpConfigRequest request)
        {
            if (request.GroupID <= 0)
            {
                return Result.Error(CodeEnum.ParamError, "参数错误");
            }
            return StorePickUpConfigBusiness.GetInstance.DelPickUpConfig(request.GroupID, request.MallID, request.PickUpConfigID, CurrentCMSUser);
        }

        #endregion
    }
}
