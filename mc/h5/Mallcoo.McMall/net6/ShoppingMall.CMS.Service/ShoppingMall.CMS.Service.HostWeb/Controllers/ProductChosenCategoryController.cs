using Microsoft.AspNetCore.Mvc;
using NPOI.OpenXmlFormats.Wordprocessing;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.Service.HostWeb.Filters;
using ShoppingMall.Entity;
using ShoppingMall.Enum;

namespace ShoppingMall.CMS.Service.HostWeb.Controllers
{
    /// <summary>
    /// 商品分类
    /// </summary>
    public class ProductChosenCategoryController : BaseApiController
    {
        #region  查询
        /// <summary>
        /// 根据商场ID查询商品分类信息
        /// </summary>
        /// <param name="mallid"></param>
        /// <returns></returns>
        [HttpPost]
        [HttpGet]
        [CheckPermissions(PermissionType.ProductChosenCategoryList)]
        [CheckUltraVires]
        public Result GetCategoryTree(long mallid)
        {
            long count = 0;
            var result = Business.ProductChosenCategoryBusiness.GetInstance.GetList(out count, mallid, false);
            return result;
        }

        /// <summary>
        /// 根据ID获得精选商品分类
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpPost]
        [HttpGet]
        [CheckPermissions(PermissionType.ProductChosenCategoryList)]
        [CheckUltraVires]
        public Result Get([FromRouteAndQuery] long id, [FromRouteAndQuery] long mallId)
        {
            return Business.ProductChosenCategoryBusiness.GetInstance.Get(id);
        }


        #endregion 

        #region  新增
        /// <summary>
        /// 精选商品分类新增
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.ProductChosenCategoryEdit)]
        [HttpPost]
        [CheckUltraVires]
        public Result CategoryAdd(ProductChosenCategory entity)
        {
            entity.Creator = entity.Updator = CurrentCMSUser.Name;
            entity.CreatorID = entity.UpdatorID = CurrentCMSUser.ID;
            entity.CreateTime = entity.UpdateTime = DateTime.Now;
            var result = Business.ProductChosenCategoryBusiness.GetInstance.Add(entity);
            return result;
        }

        #endregion 

        #region 修改
        /// <summary>
        /// 精选商品分类修改
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.ProductChosenCategoryEdit)]
        [HttpPost]
        [CheckUltraVires]
        public Result CategoryUpdate(ProductChosenCategory entity)
        {
            entity.Updator = CurrentCMSUser.Name;
            entity.UpdatorID = CurrentCMSUser.ID;
            entity.UpdateTime = DateTime.Now;
            var result = Business.ProductChosenCategoryBusiness.GetInstance.UpdateByEntity(entity);
            return result;
        }

        #endregion

        #region 删除
        /// <summary>
        /// 精选商品分类删除
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.ProductChosenCategoryDelete)]
        [CheckUltraVires]
        public Result CategoryDel([FromRouteAndQuery] long? id, [FromRouteAndQuery] long mallId)
        {
            var result = Business.ProductChosenCategoryBusiness.GetInstance.DelCategory(id, mallId);
            return result;
        }

        #endregion

        #region 排序
        /// <summary>
        /// 精选商品分类排序
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.ProductChosenCategoryEdit)]
        [HttpPost]
        [CheckUltraVires]
        public Result ChangeCategorySort(ChangeItemSortModel request)
        {
            var result = Business.ProductChosenCategoryBusiness.GetInstance.ChangeCategorySort(request);
            return result;
        }

        #endregion


        /// <summary>
        /// 根据商场ID查询商品分类信息
        /// </summary>
        /// <param name="mallid"></param>
        /// <returns></returns>
        [HttpPost]
        [HttpGet]
        [CheckPermissions(PermissionType.PCL_ProductChosenCategoryList)]
        [CheckUltraViresPCL]
        public Result GetCategoryTreeForPCL(long mallid)
        {
            long count = 0;
            var result = Business.ProductChosenCategoryBusiness.GetInstance.GetList(out count, mallid, false);
            return result;
        }


        /// <summary>
        /// 根据ID获得精选商品分类
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpPost]
        [HttpGet]
        [CheckUltraViresPCL]
        [CheckPermissions(PermissionType.PCL_ProductChosenCategoryList)]
        public Result GetForPCL([FromRouteAndQuery] long id)
        {
            return Business.ProductChosenCategoryBusiness.GetInstance.Get(id);
        }

        /// <summary>
        /// 精选商品分类排序
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.PCL_OperateTool)]
        [HttpPost]
        [CheckUltraViresPCL]
        public Result ChangeCategorySortForPCL(ChangeItemSortModel request)
        {
            var result = Business.ProductChosenCategoryBusiness.GetInstance.ChangeCategorySort(request);
            return result;
        }


        /// <summary>
        /// 精选商品分类新增
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.PCL_OperateTool)]
        [HttpPost]
        [CheckUltraViresPCL]
        public Result CategoryAddForPCL(ProductChosenCategory entity)
        {
            entity.Creator = entity.Updator = CurrentCMSUser.Name;
            entity.CreatorID = entity.UpdatorID = CurrentCMSUser.ID;
            entity.CreateTime = entity.UpdateTime = DateTime.Now;
            var result = Business.ProductChosenCategoryBusiness.GetInstance.Add(entity);
            return result;
        }


        /// <summary>
        /// 精选商品分类修改
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.PCL_OperateTool)]
        [HttpPost]
        [CheckUltraViresPCL]
        public Result CategoryUpdateForPCL(ProductChosenCategory entity)
        {
            entity.Updator = CurrentCMSUser.Name;
            entity.UpdatorID = CurrentCMSUser.ID;
            entity.UpdateTime = DateTime.Now;
            var result = Business.ProductChosenCategoryBusiness.GetInstance.UpdateByEntity(entity);
            return result;
        }


        /// <summary>
        /// 精选商品分类删除
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUltraViresPCL]
        [CheckPermission(PermissionType.PCL_OperateTool)]
        public Result CategoryDelForPCL([FromRouteAndQuery] long? id, [FromRouteAndQuery] long mallId)
        {
            var result = Business.ProductChosenCategoryBusiness.GetInstance.DelCategory(id, mallId);
            return result;
        }

    }
}
