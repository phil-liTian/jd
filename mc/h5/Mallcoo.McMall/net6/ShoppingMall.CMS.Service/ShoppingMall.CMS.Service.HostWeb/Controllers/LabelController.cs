using Microsoft.AspNetCore.Mvc;
using Org.BouncyCastle.Asn1.Ocsp;
using ShoppingMall.CMS.Business;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.BusinessModel.Label;
using ShoppingMall.CMS.Service.HostWeb.Filters;
using ShoppingMall.Enum;

namespace ShoppingMall.CMS.Service.HostWeb.Controllers
{
    /// <summary>
    /// 标签管理
    /// </summary>
    public class LabelController : BaseApiController
    {

        #region 素材库

        /// <summary>
        /// 获取商品标签素材库
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        [HttpPost]
        [HttpGet]
        [CheckPermission(PermissionType.FocusPhotosList)]
        [CheckUltraVires]
        public Result<List<PhotoDto>> GetSources(long mallId)
        {
            var result = new Result<List<PhotoDto>>();
            var data = LabelBusiness.GetInstance.GetLabelSources(mallId);
            result.Data = data ?? new List<PhotoDto>();
            return result;
        }

        /// <summary>
        /// 添加素材
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.FocusPhotosList)]
        [CheckUltraVires]
        public Result<PhotoDto> AddSource(AddSourceModel model)
        {
            var result = new Result<PhotoDto>();
            // 最多只能上传200个
            var count = LabelBusiness.GetInstance.GetLabelSources(model.MallId).Count;
            if (count > 200)
            {
                result.SetException(new Exception("最多只能上传200个素材"));
                return result;
            }
            var data = LabelBusiness.GetInstance.AddSource(model.MallId, model.ImgUrl);
            result.Data = data;
            return result;
        }



        /// <summary>
        /// 删除标签素材
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.FocusPhotosList)]
        [CheckUltraVires]
        public Result DelSources(DelSourceModel model)
        {
            var result = new Result();
            try
            {
                LabelBusiness.GetInstance.DelLabelSource(model.MallId, model.PhotoIds);
            }
            catch (Exception e)
            {
                result.SetException(e);
            }

            return result;
        }
        #endregion


        /// <summary>
        /// 获取标签列表
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.FocusPhotosList)]
        [HttpGet]
        [CheckUltraVires]
        public Result<List<LabelModel>> GetLabels(long mallId)
        {
            var result = new Result<List<LabelModel>>();
            var data = LabelBusiness.GetInstance.GetLabelModels(mallId, Enum.LabelType.Product);
            result.Data = data ?? new List<LabelModel>();
            return result;
        }

        /// <summary>
        /// 修改标签状态
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.FocusPhotosList)]
        [CheckUltraVires]
        public Result UpdateLabelStatus(UpdateLabelStatusModel model)
        {
            var result = new Result();
            try
            {
                LabelBusiness.GetInstance.UpdateLabelStatus(model.Id, model.Status, this.CurrentCMSUser);
            }
            catch (Exception e)
            {

                result.SetException(e);
            }
            return result;
        }

        /// <summary>
        /// 修改标签适用范围
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.FocusPhotosList)]
        [CheckUltraVires]
        public Result UpdateLabelScope(UpdateLabelScopeRequest request)
        {
            return LabelBusiness.GetInstance.UpdateLabelScope(request, this.CurrentCMSUser);
        }

        /// <summary>
        /// 新增或修改标签
        /// </summary>
        /// <param name="label"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.FocusPhotosList)]
        [CheckUltraVires]
        public Result AddOrUpdate(AddOrUpdateModel label)
        {
            var result = new Result();
            try
            {
                //数据校验
                var checkResult = LabelBusiness.GetInstance.CheckData(label);
                if (checkResult.Code != CodeEnum.Success)
                {
                    return checkResult;
                }
                LabelBusiness.GetInstance.AddOrUpdate(label, this.CurrentCMSUser);
            }
            catch (Exception e)
            {

                result.SetException(e);
            }
            return result;
        }

        /// <summary>
        /// 标签 下拉选择 数据
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        [HttpGet]
        [CheckPermissions]
        [CheckUltraVires]
        public Result<List<SelectModel>> GetLabelsForSelect(long mallId)
        {
            var result = new Result<List<SelectModel>>();
            result.Data = LabelBusiness.GetInstance.GetLabelsForSelect(mallId);
            return result;
        }

        /// <summary>
        /// 获取标签图标
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="labelId"></param>
        /// <returns></returns>
        [HttpGet]
        [CheckPermission(PermissionType.FocusPhotosList)]
        [CheckUltraVires]
        public Result<List<PhotoDto>> GetLabelPhotos(long mallId, long labelId)
        {
            var result = new Result<List<PhotoDto>>();
            result.Data = LabelBusiness.GetInstance.GetLabelPhotos(mallId, labelId);
            return result;
        }

        /// <summary>
        /// 添加默认标签图片
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [CheckPermission(PermissionType.FocusPhotosList)]
        public Result AddDefaultLabeImage()
        {
            var result = new Result();
            LabelBusiness.GetInstance.AddDefaultLabeImage();
            return result;
        }

        #region 商品服务标签
        /// <summary>
        /// 获取标签列表
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        [HttpGet]
        [CheckPermissions]
        [CheckUltraVires]
        public Result<List<LabelModel>> GetServiceLabels(long mallId)
        {
            var result = new Result<List<LabelModel>>();
            var data = LabelBusiness.GetInstance.GetLabelModels(mallId, Enum.LabelType.Service_Product);
            result.Data = data ?? new List<LabelModel>();
            return result;
        }
        #endregion


        #region 集团层
        /// <summary>
        /// 获取标签列表
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        [HttpGet]
        [CheckUltraViresGroup]
        [CheckPermissions(PermissionType.GroupBaseConfig, PermissionType.GroupProduct)]
        public Result<List<LabelModel>> GetServiceLabelsForGroup(long groupId)
        {
            var result = new Result<List<LabelModel>>();
            if (groupId <= 0) {
                result.Code = CodeEnum.ParamError;
                return result;
            }
            var data = LabelBusiness.GetInstance.GetLabelModels(0, Enum.LabelType.Service_Product, groupId);
            result.Data = data ?? new List<LabelModel>();
            return result;
        }


        /// <summary>
        /// 新增或修改标签
        /// </summary>
        /// <param name="label"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUltraViresGroup]
        [CheckPermission(PermissionType.GroupBaseConfig)]
        public Result AddOrUpdateForGroup(AddOrUpdateModel label)
        {
            var result = new Result();
            if (label.GroupID <= 0)
            {
                result.Code = CodeEnum.ParamError;
                return result;
            }
            try
            {
                //数据校验
                var checkResult = LabelBusiness.GetInstance.CheckData(label);
                if (checkResult.Code != CodeEnum.Success)
                {
                    return checkResult;
                }
                LabelBusiness.GetInstance.AddOrUpdate(label, this.CurrentCMSUser);
            }
            catch (Exception e)
            {

                result.SetException(e);
            }
            return result;
        }

        /// <summary>
        /// 修改标签适用范围
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUltraViresGroup]
        [CheckPermission(PermissionType.GroupBaseConfig)]
        public Result UpdateLabelScopeForGroup(UpdateLabelScopeRequest request)
        {
            if (request.GroupID <= 0)
            {
                return Result.Error(CodeEnum.ParamError,"参数错误");
            }
            return LabelBusiness.GetInstance.UpdateLabelScope(request, this.CurrentCMSUser);
        }


        /// <summary>
        /// 修改标签状态
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUltraViresGroup]
        [CheckPermission(PermissionType.GroupBaseConfig)]
        public Result UpdateLabelStatusForGroup(UpdateLabelStatusModel model)
        {
            if (model.GroupID <= 0)
            {
                return Result.Error(CodeEnum.ParamError, "参数错误");
            }
            var result = new Result();
            try
            {
                LabelBusiness.GetInstance.UpdateLabelStatus(model.Id, model.Status, this.CurrentCMSUser);
            }
            catch (Exception e)
            {

                result.SetException(e);
            }
            return result;
        }

        #endregion
    }
}
