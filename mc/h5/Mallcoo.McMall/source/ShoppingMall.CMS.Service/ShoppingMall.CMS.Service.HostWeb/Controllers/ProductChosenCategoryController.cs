using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.Service.HostWeb.Filters;
using ShoppingMall.Entity;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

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
        public Result Get(long id)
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
        public Result CategoryAdd([FromBody]ProductChosenCategory entity)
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
        public Result CategoryUpdate([FromBody]ProductChosenCategory entity)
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
        public Result CategoryDel(long? id)
        {
            var result = Business.ProductChosenCategoryBusiness.GetInstance.DelCategory(id);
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
        public Result ChangeCategorySort(ChangeItemSortModel request)
        {
            var result = Business.ProductChosenCategoryBusiness.GetInstance.ChangeCategorySort(request);
            return result;
        }

        #endregion

    }
}
