using ShoppingMall.CMS.Business;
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
    public class CustomerCategoryController : BaseApiController
    {
        /// <summary>
        /// 列表
        /// </summary>
        /// <param name="search"></param>
        /// <returns></returns>
        public Result Search(CustomerCategorySearch search)
        {
            var result = CustomerCategoryBusiness.GetInstance.Search(search);
            return result;
        }

        /// <summary>
        /// 分页的商品分类列表（包含了上下级关系）
        /// </summary>
        /// <param name="search"></param>
        /// <returns></returns>
        public Result SearchList(CustomerCategorySearch search)
        {
            return CustomerCategoryBusiness.GetInstance.SearchList(search);
        }


        /// <summary>
        /// 获取商品分类
        /// </summary>
        /// <param name="ID"></param>
        /// <returns></returns>
        public Result Get(long ID)
        {
            var result = CustomerCategoryBusiness.GetInstance.Get(ID);
            return result;
        }

        /// <summary>
        /// 新增更新商品分类
        /// </summary>
        /// <param name="customerCategory"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.CustomerCategoryEdit)]
        public Result AddUpdate(CustomerCategory customerCategory)
        {
            var result = CustomerCategoryBusiness.GetInstance.AddUpdate(customerCategory);
            return result;
        }
        ///// <summary>
        ///// 根据id删除数据
        ///// </summary>
        ///// <param name="ID"></param>
        ///// <returns></returns>
        //[CheckPermission(PermissionType.CustomerCategoryDelete)]
        //[HttpGet]
        //public Result Delete(long ID)
        //{
        //    var result = CustomerCategoryBusiness.GetInstance.Delete(ID);
        //    return result;
        //}

        /// <summary>
        /// 变更商品分类状态
        /// </summary>
        /// <param name="id">主键ID</param>
        /// <param name="status">要变更到的状态</param>
        /// <returns></returns>
        [CheckPermission(PermissionType.CustomerCategoryDelete)]
        [HttpGet]
        public Result StatusChange(long id, Mallcoo.Lib.Enum.Status status)
        {
            return CustomerCategoryBusiness.GetInstance.StatusChange(id, status);
        }
    }
}
