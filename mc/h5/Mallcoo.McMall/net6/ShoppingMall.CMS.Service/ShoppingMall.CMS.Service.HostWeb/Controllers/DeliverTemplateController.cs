using Microsoft.AspNetCore.Mvc;
using ShoppingMall.CMS.Business;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.Service.HostWeb.Filters;
using ShoppingMall.Entity;
using ShoppingMall.Enum;

namespace ShoppingMall.CMS.Service.HostWeb.Controllers
{
    /// <summary>
    /// 运费模板
    /// </summary>
    public class DeliverTemplateController : BaseApiController
    {
        /// <summary>
        /// 添加更新
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.DeliverTemplateEdit)]
        [HttpPost]
        [CheckUltraVires]
        public Result AddUpdate(DeliverTemplate entity)
        {
            entity.Updator = this.CurrentUName;
            entity.UpdatorID = this.CurrentUID;
            entity.UpdateTime = DateTime.Now;
            return DeliverTemplateBusiness.GetInstance.AddUpdate(entity);
        }

        /// <summary>
        ///  查询
        /// </summary>
        /// <param name="search"></param>
        /// <returns></returns>
        [CheckPermissions(PermissionType.DeliverTemplateList)]
        [HttpPost]
        [CheckUltraVires]
        public Result Search(DeliverTemplateSearch search)
        {
            return DeliverTemplateBusiness.GetInstance.Search(search);
        }

        /// <summary>
        /// 根据shopID查询
        /// </summary>
        /// <param name="shopID"></param>
        /// <returns></returns>
        [CheckPermissions(PermissionType.DeliverTemplateList, PermissionType.PCL_DeliverTemplateList)]
        [HttpGet]
        [CheckUltraVires]
        [Obsolete]
        public Result SearchByShopID(long shopID)
        {
            return DeliverTemplateBusiness.GetInstance.GetListByShopID(shopID);
        }

        /// <summary>
        ///  查询
        /// </summary>
        /// <param name="ID"></param>
        /// <returns></returns>
        [HttpPost]
        [HttpGet]
        [CheckPermissions(PermissionType.DeliverTemplateList)]
        [CheckUltraVires]
        public Result<DeliverTemplate> Get([FromRouteAndQuery] int ID, [FromRouteAndQuery] long mallId)
        {
            return DeliverTemplateBusiness.GetInstance.Get(ID, mallId);
        }

        #region 获取公共商品层创建的所有可用运费模板基本信息列表
        /// <summary>
        /// 获取公共商品层创建的所有可用运费模板基本信息列表
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [CheckPermission(PermissionType.PCL_DeliverTemplateList)]
        public Result<List<DeliverTemplateByTierTypeModel>> GetListByTierType()
        {
            return DeliverTemplateBusiness.GetInstance.GetListByTierType();
        }
        #endregion



        /// <summary>
        /// 添加更新
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.PCL_OperateTool)]
        [HttpPost]
        [CheckUltraViresPCL]
        public Result AddUpdateForPCL(DeliverTemplate entity)
        {
            entity.Updator = this.CurrentUName;
            entity.UpdatorID = this.CurrentUID;
            entity.UpdateTime = DateTime.Now;
            return DeliverTemplateBusiness.GetInstance.AddUpdate(entity);
        }

        // <summary>
        ///  查询
        /// </summary>
        /// <param name="search"></param>
        /// <returns></returns>
        [CheckPermissions(PermissionType.PCL_DeliverTemplateList)]
        [HttpPost]
        [CheckUltraViresPCL]
        public Result SearchForPCL(DeliverTemplateSearch search)
        {
            return DeliverTemplateBusiness.GetInstance.Search(search);
        }


        /// <summary>
        ///  查询
        /// </summary>
        /// <param name="ID"></param>
        /// <returns></returns>
        [HttpPost]
        [HttpGet]
        [CheckPermissions(PermissionType.PCL_DeliverTemplateList)]
        [CheckUltraViresPCL]
        public Result<DeliverTemplate> GetForPCL([FromRouteAndQuery] int ID, [FromRouteAndQuery] long mallId)
        {
            return DeliverTemplateBusiness.GetInstance.Get(ID, mallId);
        }


        #region 集团层
        /// <summary>
        /// 获取公共商品层创建的所有可用运费模板基本信息列表
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [CheckUltraViresGroup]
        [CheckPermissions(PermissionType.GroupFreight)]
        public Result<List<DeliverTemplateByTierTypeModel>> GetListByTierTypeForGroup(long groupId)
        {
            return DeliverTemplateBusiness.GetInstance.GetListByTierType(groupId);
        }

        // <summary>
        ///  查询
        /// </summary>
        /// <param name="search"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUltraViresGroup]
        [CheckPermissions(PermissionType.GroupFreight, PermissionType.GroupProduct)]
        public Result SearchForGroup(DeliverTemplateSearch search)
        {
            if (search.GroupID <= 0)
            {
                return Result<List<DeliverTemplateByTierTypeModel>>.Success(new List<DeliverTemplateByTierTypeModel>());
            }
            return DeliverTemplateBusiness.GetInstance.Search(search);
        }

        /// <summary>
        /// 添加更新
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUltraViresGroup]
        [CheckPermissions(PermissionType.GroupFreight)]
        public Result AddUpdateForGroup(DeliverTemplate entity)
        {
            if (entity.GroupID <= 0)
            {
                return Result.Error(CodeEnum.ParamError,"参数错误");
            }
            entity.Updator = this.CurrentUName;
            entity.UpdatorID = this.CurrentUID;
            entity.UpdateTime = DateTime.Now;
            return DeliverTemplateBusiness.GetInstance.AddUpdate(entity);
        }

        /// <summary>
        ///  查询
        /// </summary>
        /// <param name="ID"></param>
        /// <returns></returns>
        [HttpPost]
        [HttpGet]
        [CheckUltraViresGroup]
        [CheckPermissions(PermissionType.GroupFreight, PermissionType.GroupProduct)]
        public Result<DeliverTemplate> GetForGroup([FromRouteAndQuery] int ID,long groupId)
        {
            return DeliverTemplateBusiness.GetInstance.GetForGroup(ID, groupId);
        }
        #endregion

    }
}
