using Microsoft.AspNetCore.Mvc;
using ShoppingMall.CMS.Business;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.Service.HostWeb.Filters;
using ShoppingMall.Entity;
using ShoppingMall.Enum;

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
        [HttpPost]
        [CheckPermissions(PermissionType.CustomerCategoryChosenList)]
        [CheckUltraVires]
        public Result<CustomerCategoryDomain> Search(CustomerCategorySearch search)
        {
            var result = CustomerCategoryBusiness.GetInstance.Search(search);
            return result;
        }

        /// <summary>
        /// 分页的商品分类列表（包含了上下级关系）
        /// </summary>
        /// <param name="search"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermissions]
        [CheckUltraVires]
        public Result SearchList(CustomerCategorySearch search)
        {
            return CustomerCategoryBusiness.GetInstance.SearchList(search);
        }


        /// <summary>
        /// 获取商品分类
        /// </summary>
        /// <param name="ID"></param>
        /// <returns></returns>
        [HttpPost]
        [HttpGet]
        [CheckPermissions(PermissionType.CustomerCategoryChosenList)]
        [CheckUltraVires]
        public Result Get([FromRouteAndQuery] long ID, [FromRouteAndQuery] long mallId)
        {
            var result = CustomerCategoryBusiness.GetInstance.Get(ID, mallId);
            return result;
        }

        /// <summary>
        /// 新增更新商品分类
        /// </summary>
        /// <param name="customerCategory"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.CustomerCategoryEdit)]
        [HttpPost]
        [CheckUltraVires]
        public Result AddUpdate(CustomerCategory customerCategory)
        {
            var result = CustomerCategoryBusiness.GetInstance.AddUpdate(customerCategory);
            return result;
        }
        
        /// <summary>
        /// 变更商品分类状态
        /// </summary>
        /// <param name="id">主键ID</param>
        /// <param name="status">要变更到的状态</param>
        /// <returns></returns>
        [CheckPermission(PermissionType.CustomerCategoryDelete)]
        [HttpGet]
        [CheckUltraVires]
        public Result StatusChange([FromRouteAndQuery] long id, Mc.Mall.Enum.Status status,long mallId)
        {
            return CustomerCategoryBusiness.GetInstance.StatusChange(id, status,mallId);
        }


        /// <summary>
        /// 列表
        /// </summary>
        /// <param name="search"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermissions(PermissionType.PCL_CustomerCategoryChosenList)]
        [CheckUltraViresPCL]
        public Result SearchForPCL(CustomerCategorySearch search)
        {
            var result = CustomerCategoryBusiness.GetInstance.Search(search);
            return result;
        }

        /// <summary>
        /// 分页的商品分类列表（包含了上下级关系）
        /// </summary>
        /// <param name="search"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermissions(PermissionType.PCL_CustomerCategoryChosenList)]
        [CheckUltraViresPCL]
        public Result SearchListForPCL(CustomerCategorySearch search)
        {
            return CustomerCategoryBusiness.GetInstance.SearchList(search);
        }


        /// <summary>
        /// 获取商品分类
        /// </summary>
        /// <param name="ID"></param>
        /// <returns></returns>
        [HttpPost]
        [HttpGet]
        [CheckPermissions(PermissionType.PCL_CustomerCategoryChosenList)]
        [CheckUltraViresPCL]
        public Result GetForPCL([FromRouteAndQuery] long ID, [FromRouteAndQuery] long mallId)
        {
            var result = CustomerCategoryBusiness.GetInstance.Get(ID,0);
            return result;
        }

        /// <summary>
        /// 新增更新商品分类
        /// </summary>
        /// <param name="customerCategory"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.PCL_OperateTool)]
        [HttpPost]
        [CheckUltraViresPCL]
        public Result AddUpdateForPCL(CustomerCategory customerCategory)
        {
            var result = CustomerCategoryBusiness.GetInstance.AddUpdate(customerCategory);
            return result;
        }

        /// <summary>
        /// 变更商品分类状态
        /// </summary>
        /// <param name="id">主键ID</param>
        /// <param name="status">要变更到的状态</param>
        /// <returns></returns>
        [CheckPermission(PermissionType.PCL_OperateTool)]
        [HttpGet]
        [CheckUltraViresPCL]
        public Result StatusChangeForPCL([FromRouteAndQuery] long id, Mc.Mall.Enum.Status status,long mallId)
        {
            return CustomerCategoryBusiness.GetInstance.StatusChange(id, status,0);
        }

        #region 集团层

        /// <summary>
        /// 获取商品分类
        /// </summary>
        /// <param name="ID"></param>
        /// <returns></returns>
        [HttpPost]
        [HttpGet]
        [CheckUltraViresGroup]
        [CheckPermission(PermissionType.GroupProduct)]
        public Result GetForGroup([FromRouteAndQuery] long ID,long groupID)
        {
            var result = CustomerCategoryBusiness.GetInstance.GetForGroup(ID, groupID);
            return result;
        }

        /// <summary>
        /// 分页的商品分类列表（包含了上下级关系）
        /// </summary>
        /// <param name="search"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUltraViresGroup]
        [CheckPermission(PermissionType.GroupProduct)]
        public Result SearchListForGroup(CustomerCategorySearch search)
        {
            if (search.GroupID <= 0) {
                return Result.Error(CodeEnum.ParamError, "参数错误");
            }
            return CustomerCategoryBusiness.GetInstance.SearchList(search);
        }

        /// <summary>
        /// 新增更新商品分类
        /// </summary>
        /// <param name="customerCategory"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUltraViresGroup]
        [CheckPermission(PermissionType.GroupProduct)]
        public Result AddUpdateForGroup(CustomerCategory customerCategory)
        {
            if (customerCategory.GroupID <= 0)
            {
                return Result.Error(CodeEnum.ParamError, "参数错误");
            }
            customerCategory.ProductSource = ProductSource.GroupPublicProduct;
            var result = CustomerCategoryBusiness.GetInstance.AddUpdate(customerCategory);
            return result;
        }


        /// <summary>
        /// 变更商品分类状态
        /// </summary>
        /// <param name="id">主键ID</param>
        /// <param name="status">要变更到的状态</param>
        /// <returns></returns>
        [HttpGet]
        [CheckUltraViresGroup]
        [CheckPermission(PermissionType.GroupProduct)]
        public Result StatusChangeForGroup([FromRouteAndQuery] long id, Mc.Mall.Enum.Status status, long mallId,long groupId)
        {
            return CustomerCategoryBusiness.GetInstance.StatusChange(id, status, 0, groupId);
        }


        /// <summary>
        /// 列表
        /// </summary>
        /// <param name="search"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUltraViresGroup]
        [CheckPermission(PermissionType.GroupProduct)]
        public Result<CustomerCategoryDomain> SearchForGroup(CustomerCategorySearch search)
        {
            var result = CustomerCategoryBusiness.GetInstance.Search(search);
            return result;
        }

        #endregion
    }
}
