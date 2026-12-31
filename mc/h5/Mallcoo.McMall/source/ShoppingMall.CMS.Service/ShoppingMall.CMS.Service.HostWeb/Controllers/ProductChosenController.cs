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
    /// 商品分类控制层
    /// </summary>
    public class ProductChosenController : BaseApiController
    {
        #region 查询

        /// <summary>
        /// 根据商场ID查询精选商品信息
        /// </summary>
        /// <param name="mallid"></param>
        /// <returns></returns>
        public Result GetChildren(long mallid)
        {
            var result = Business.ProductChosenBusiness.GetInstance.GetList(mallid);
            return result;
        }

       
        
        /// <summary>
        /// 根据ID查询
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public Result GetEntity(long id)
        {
            return Business.ProductChosenBusiness.GetInstance.GetEntity(id);
        }

        /// <summary>
        /// 判断是否重复
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="categoryID"></param>
        /// <param name="itemID"></param>
        /// <returns></returns>
        public Result GetRepeat(long mallID, long categoryID, long itemID)
        {
            return Business.ProductChosenBusiness.GetInstance.GetRepeat(mallID, categoryID, itemID);
        }



        #endregion

        #region 新增、修改

        /// <summary>
        /// 批量新增精选商品
        /// </summary>
        /// <param name="chosenList">精选商品集合</param>
        /// <returns></returns>
        [CheckPermission(PermissionType.ProductChosenCategoryEdit)]
        public Result<Dictionary<long, bool>> AddBatch(List<ProductChosen> chosenList)
        {
            return Business.ProductChosenBusiness.GetInstance.AddBatch(chosenList,CurrentCMSUser);
        }

        /// <summary>
        /// 新增
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.ProductChosenCategoryEdit)]
        public Result AddEntity(ProductChosen entity)
        {
            return Business.ProductChosenBusiness.GetInstance.Add(entity);
        }

        /// <summary>
        /// 修改
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.ProductChosenCategoryEdit)]
        public Result UpdateEntity(ProductChosen entity)
        {
            entity.UpdateTime = DateTime.Now;
            entity.Updator = CurrentCMSUser.Name;
            entity.UpdatorID = CurrentCMSUser.ID;
            return Business.ProductChosenBusiness.GetInstance.UpdateEntity(entity);
        }
        #endregion 

        #region ProductChosen 精选商品删除

        /// <summary>
        /// 精选商品删除
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.ProductChosenCategoryDelete)]
        public Result DelEntity(long id)
        {
            return Business.ProductChosenBusiness.GetInstance.DelEntity(id);
        }


        /// <summary>
        /// 精选商品批量删除
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionType.ProductChosenCategoryDelete)]
        public Result DelBacth(ChoseDeleteBatchRequest request) {
            return Business.ProductChosenBusiness.GetInstance.DelBacth(request);
        }
        #endregion

        #region 商品节点移动(上移、下移、拖拽)
        /// <summary>
        /// 商品节点移动(上移、下移、拖拽)
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionType.ProductChosenCategoryEdit)]
        public Result ChangeItemSort(ChangeItemSortModel request)
        {
            return Business.ProductChosenBusiness.GetInstance.ChangeItemSort(request);
        }

        #endregion
    }
}
