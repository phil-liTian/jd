using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.WebSite.Core;
using ShoppingMall.CMS.WebSite.Core.APIClient;
using ShoppingMall.CMS.WebSite.Filters;
using ShoppingMall.Entity;
using ShoppingMall.Enum;
using ShoppingMall.Web.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Microsoft.AspNetCore.Mvc;
using Mc.Mall.Enum;

namespace ShoppingMall.CMS.WebSite.Controllers
{
    /// <summary>
    /// 分类
    /// </summary>
    public class CustomerCategoryController : BaseController
    {
        /// <summary>
        /// 分类首页
        /// </summary>
        /// <param name="cType">进入的分类类别（1：一级，2：二级）</param>
        /// <returns></returns>
        [CheckPermission(PermissionType.CustomerCategoryList)]
        public ActionResult Index(int cType = 1, long parentID = 0)
        {
            ViewBag.CType = cType;
            ViewBag.ParentID = parentID;
            ViewBag.IsPCLParentCategory = false;

            #region 判断父分类是否为公共商品库的分类，如果是，则隐藏新增入口

            var api = string.Format(CMSAPIUrlConfig.CustomerCategory_Get, parentID) + "?mallId=" + MallID;
            var parentCategory = CMSAPIClient._client.Get<Result<CustomerCategory>>(api);
            if (parentCategory != null && parentCategory.Data != null && parentCategory.Data.LinkedID > 0)
            {
                ViewBag.IsPCLParentCategory = true;
            }
            #endregion

            ViewBag.MallConfig= CMSAPIClient._client.Get<Result<MallConfig>>(string.Format(CMSAPIUrlConfig.MallConfig_Get, MallID))?.Data??new MallConfig();

            return View();
        }

        /// <summary>
        /// 列表数据
        /// </summary>
        /// <param name="search"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.CustomerCategoryList)]
        public ActionResult CustomerCategorys(CustomerCategorySearch search)
        {
            var result = CMSAPIClient._client.Post<CustomerCategorySearch, Result<CustomerCategoryDomain>>(CMSAPIUrlConfig.CustomerCategory_SearchList, search);
            var model = new CustomerCategorysModel()
            {
                CustomerCategoryDomain = result.Data,
                Page = new Pager().GetJumperForAjax(search.PageIndex, search.PageSize, result.Data.CustomerCategoryCount, "CustomerCategory.getCustomerCategoryList({0})")
            };
            ViewBag.IsParent = search.IsParent.HasValue ? search.IsParent.Value : false;
            ViewBag.ParentID = search.ParentID;
            ViewBag.SortList = search.Sort;
            return View(model);
        }

        /// <summary>
        /// 更新
        /// </summary>
        /// <param name="id">要编辑的分类主键ID</param>
        /// <param name="cType">进入的分类类别（1：一级，2：二级）</param>
        /// <param name="parentID">父级分类ID</param>
        /// <returns></returns>
        [CheckPermission(PermissionType.CustomerCategoryEdit)]
        public ActionResult Update(long id = 0, int cType = 1, long parentID = 0)
        {
            ViewBag.CType = cType;

            var api = string.Format(CMSAPIUrlConfig.CustomerCategory_Get, id)+"?mallId="+MallID;
            var result = CMSAPIClient._client.Get<Result<CustomerCategory>>(api);

            #region 跳转链接配置
            if (result.Data != null && result.Data.SysfunctionResID > 0)
            {
                var getSysResponse = Mc.Mall.Client.APIClient.GetInstance.GetSysfunctionResList(new Mc.Mall.Service.ContractModel.GetSysfunctionResListRequest()
                {
                    ResIDList = new List<long>() { result.Data.SysfunctionResID }
                });
                if (getSysResponse.Code == (int)CodeEnum.Success && getSysResponse.Data != null && getSysResponse.Data.Count == 1)
                {
                    ViewBag.SysfunctionData = Newtonsoft.Json.JsonConvert.SerializeObject(getSysResponse.Data[0]);
                }
            }
            #endregion
            if (result.Data == null) { result.Data = new CustomerCategory() { ParentID = parentID }; }
            return View(result.Data);
        }


        /// <summary>
        /// 更新商品分类
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.CustomerCategoryEdit)]
        public ActionResult AddOrUpdate(CustomerCategoryModel model, Mc.Mall.Service.ContractModel.SysfunctionResModel sysfunctionRes)
        {
            try
            {
                var entity = model.ToEntity();

                //上传 跳转链接内容
                entity.SysfunctionResID = UploadSysfunctionRes(sysfunctionRes);

                Result result = CMSAPIClient._client.Post<CustomerCategory, Result>(CMSAPIUrlConfig.CustomerCategory_AddUpdate, entity);
                if (result.Code == CodeEnum.Success)
                {
                    return Json(new { });
                }
                else
                {
                    throw result.Exception;
                }
            }
            catch (Exception ex)
            {
                return Json(new { AlertMessage = ex.Message });
            }
        }

        #region 上传 跳转链接内容
        /// <summary>
        /// 上传 跳转链接内容
        /// </summary>
        /// <param name="sysfunctionRes">配置的跳转链接内容</param>
        /// <returns>跳转链接内容对应主键</returns>
        private long UploadSysfunctionRes(Mc.Mall.Service.ContractModel.SysfunctionResModel sysfunctionRes)
        {
            if (sysfunctionRes == null) { return 0; }
            var updateSysRequest = new Mc.Mall.Service.ContractModel.UpdateSysfunctionResRequest() { UpdateList = new List<Mc.Mall.Service.ContractModel.SysfunctionResModel>() { sysfunctionRes } };
            var updateSysResponse = Mc.Mall.Client.APIClient.GetInstance.UpdateSysfunctionRes(updateSysRequest);
            if (updateSysResponse.Code != (int)CodeEnum.Success)
            {
                throw new Exception(string.Format("上传 跳转链接 内容失败，{0}", updateSysResponse.Message));
            }
            return updateSysResponse.Data[0];
        }
        #endregion

        /// <summary>
        /// 禁用/启用 商品分类
        /// </summary>
        /// <param name="ID">主键ID</param>
        /// <param name="status">要变更到的状态值</param>
        /// <returns></returns>
        [CheckPermission(PermissionType.CustomerCategoryEdit)]
        public ActionResult StatusChange(long ID, Status status,long mallId)
        {
            var data = new Dictionary<string, string>();
            data.Add("id", ID.ToString());
            data.Add("status", ((int)status).ToString());
            data.Add("mallId", mallId.ToString());
            var result = CMSAPIClient._client.Get<Result>(CMSAPIUrlConfig.CustomerCategory_StatusChange, data);

            return Json(result);
        }


        #region 商品分类 选择控件
        /// <summary>
        /// 选择商品分类控件
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <returns></returns>
        public ActionResult CustomerControl(long mallID)
        {
            ViewBag.MallID = mallID;
            return View();
        }
        /// <summary>
        /// 查询当前所有可用的商品分类信息
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <returns></returns>
        public ActionResult CustomerControlGetItem(long mallID)
        {
            CustomerCategorySearch search = new CustomerCategorySearch() { MallID = mallID,GroupID= GroupID, IsParent = true, PageSize = 10000, Status = Status.Normal, IsOnlyCurrent = true };
            string url = CMSAPIUrlConfig.CustomerCategory_SearchList;
            if (GroupID > 0) {
                url = CMSAPIUrlConfig.Group_CustomerCategory_SearchList;
            }
            var result = CMSAPIClient._client.Post<CustomerCategorySearch, Result<CustomerCategoryDomain>>(url, search);
            if (result.Code != CodeEnum.Success || result.Data == null)
            {
                return Json(new { });
            }
            return Json(new { data = result.Data.ChildCustomerCategorys, data2 = result.Data.CustomerCategorys });
        }
        #endregion


        #region 公共商品库
        /// <summary>
        /// 分类首页
        /// </summary>
        /// <param name="cType">进入的分类类别（1：一级，2：二级）</param>
        /// <returns></returns>
        [CheckPermission(PermissionType.PCL_CustomerCategoryList)]
        public ActionResult PCLIndex(int cType = 1, long parentID = 0)
        {
            ViewBag.CType = cType;
            ViewBag.ParentID = parentID;
            ViewBag.IsPCLParentCategory = false;

            #region 判断父分类是否为公共商品库的分类，如果是，则隐藏新增入口

            var api = string.Format(CMSAPIUrlConfig.PCL_CustomerCategory_Get, parentID)+"?mallId=0";
            var parentCategory = CMSAPIClient._client.Get<Result<CustomerCategory>>(api);
            if (parentCategory != null && parentCategory.Data != null && parentCategory.Data.LinkedID > 0)
            {
                ViewBag.IsPCLParentCategory = true;
            }
            #endregion

            return View("Index");
        }

        /// <summary>
        /// 列表数据
        /// </summary>
        /// <param name="search"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.PCL_CustomerCategoryList)]
        public ActionResult CustomerCategorysPCL(CustomerCategorySearch search)
        {
            var result = CMSAPIClient._client.Post<CustomerCategorySearch, Result<CustomerCategoryDomain>>(CMSAPIUrlConfig.PCL_CustomerCategory_SearchList, search);
            var model = new CustomerCategorysModel()
            {
                CustomerCategoryDomain = result.Data,
                Page = new Pager().GetJumperForAjax(search.PageIndex, search.PageSize, result.Data.CustomerCategoryCount, "CustomerCategory.getCustomerCategoryList({0})")
            };
            ViewBag.IsParent = search.IsParent.HasValue ? search.IsParent.Value : false;
            ViewBag.ParentID = search.ParentID;
            ViewBag.SortList = search.Sort;
            return View("CustomerCategorys", model);
        }

        /// <summary>
        /// 更新
        /// </summary>
        /// <param name="id">要编辑的分类主键ID</param>
        /// <param name="cType">进入的分类类别（1：一级，2：二级）</param>
        /// <param name="parentID">父级分类ID</param>
        /// <returns></returns>
        [CheckPermission(PermissionType.PCL_CustomerCategoryEdit)]
        public ActionResult UpdatePCL(long id = 0, int cType = 1, long parentID = 0)
        {
            ViewBag.CType = cType;

            var api = string.Format(CMSAPIUrlConfig.PCL_CustomerCategory_Get, id);
            var result = CMSAPIClient._client.Get<Result<CustomerCategory>>(api);

            #region 跳转链接配置
            if (result.Data != null && result.Data.SysfunctionResID > 0)
            {
                var getSysResponse = Mc.Mall.Client.APIClient.GetInstance.GetSysfunctionResList(new Mc.Mall.Service.ContractModel.GetSysfunctionResListRequest()
                {
                    ResIDList = new List<long>() { result.Data.SysfunctionResID }
                });
                if (getSysResponse.Code == (int)CodeEnum.Success && getSysResponse.Data != null && getSysResponse.Data.Count == 1)
                {
                    ViewBag.SysfunctionData = Newtonsoft.Json.JsonConvert.SerializeObject(getSysResponse.Data[0]);
                }
            }
            #endregion
            if (result.Data == null) { result.Data = new CustomerCategory() { ParentID = parentID }; }
            return View("Update", result.Data);
        }


        /// <summary>
        /// 更新商品分类
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.PCL_CustomerCategoryEdit)]
        public ActionResult AddOrUpdatePCL(CustomerCategoryModel model, Mc.Mall.Service.ContractModel.SysfunctionResModel sysfunctionRes)
        {
            try
            {
                var entity = model.ToEntity();

                //上传 跳转链接内容
                entity.SysfunctionResID = UploadSysfunctionRes(sysfunctionRes);

                Result result = CMSAPIClient._client.Post<CustomerCategory, Result>(CMSAPIUrlConfig.PCL_CustomerCategory_AddUpdate, entity);
                if (result.Code == CodeEnum.Success)
                {
                    return Json(new { });
                }
                else
                {
                    throw result.Exception;
                }
            }
            catch (Exception ex)
            {
                return Json(new { AlertMessage = ex.Message });
            }
        }

        /// <summary>
        /// 禁用/启用 商品分类
        /// </summary>
        /// <param name="ID">主键ID</param>
        /// <param name="status">要变更到的状态值</param>
        /// <returns></returns>
        [CheckPermission(PermissionType.PCL_CustomerCategoryEdit)]
        public ActionResult StatusChangePCL(long ID, Status status)
        {
            var data = new Dictionary<string, string>();
            data.Add("id", ID.ToString());
            data.Add("status", ((int)status).ToString());
            var result = CMSAPIClient._client.Get<Result>(CMSAPIUrlConfig.PCL_CustomerCategory_StatusChange, data);

            return Json(result);
        }

        #endregion


        #region 集团层

        /// <summary>
        /// 分类首页
        /// </summary>
        /// <param name="cType">进入的分类类别（1：一级，2：二级）</param>
        /// <returns></returns>
        [CheckGroup]
        [CheckPermission(PermissionType.GroupProduct)]
        public ActionResult GroupIndex(int cType = 1, long parentID = 0)
        {
            ViewBag.CType = cType;
            ViewBag.ParentID = parentID;
            ViewBag.IsPCLParentCategory = false;

            #region 判断父分类是否为公共商品库的分类，如果是，则隐藏新增入口

            var api = string.Format(CMSAPIUrlConfig.Group_CustomerCategory_Get, parentID) + "?groupID="+GroupID;
            var parentCategory = CMSAPIClient._client.Get<Result<CustomerCategory>>(api);
            if (parentCategory != null && parentCategory.Data != null && parentCategory.Data.LinkedID > 0)
            {
                ViewBag.IsPCLParentCategory = true;
            }
            #endregion

            return View("Index");
        }


        /// <summary>
        /// 列表数据
        /// </summary>
        /// <param name="search"></param>
        /// <returns></returns>
        [CheckGroup]
        [CheckPermission(PermissionType.GroupProduct)]
        public ActionResult CustomerCategorysGroup(CustomerCategorySearch search)
        {
            
            var result = CMSAPIClient._client.Post<CustomerCategorySearch, Result<CustomerCategoryDomain>>(CMSAPIUrlConfig.Group_CustomerCategory_SearchList, search);
            var model = new CustomerCategorysModel()
            {
                CustomerCategoryDomain = result.Data,
                Page = new Pager().GetJumperForAjax(search.PageIndex, search.PageSize, result.Data.CustomerCategoryCount, "CustomerCategory.getCustomerCategoryList({0})")
            };
            ViewBag.IsParent = search.IsParent.HasValue ? search.IsParent.Value : false;
            ViewBag.ParentID = search.ParentID;
            ViewBag.SortList = search.Sort;
            return View("CustomerCategorys", model);
        }


        /// <summary>
        /// 更新
        /// </summary>
        /// <param name="id">要编辑的分类主键ID</param>
        /// <param name="cType">进入的分类类别（1：一级，2：二级）</param>
        /// <param name="parentID">父级分类ID</param>
        /// <returns></returns>
        [CheckGroup]
        [CheckPermission(PermissionType.GroupProduct)]
        public ActionResult UpdateGroup(long id = 0, int cType = 1, long parentID = 0)
        {
            ViewBag.CType = cType;

            var api = string.Format(CMSAPIUrlConfig.Group_CustomerCategory_Get, id) + "?groupID=" + GroupID; ;
            var result = CMSAPIClient._client.Get<Result<CustomerCategory>>(api);

            #region 跳转链接配置
            if (result.Data != null && result.Data.SysfunctionResID > 0)
            {
                var getSysResponse = Mc.Mall.Client.APIClient.GetInstance.GetSysfunctionResList(new Mc.Mall.Service.ContractModel.GetSysfunctionResListRequest()
                {
                    ResIDList = new List<long>() { result.Data.SysfunctionResID }
                });
                if (getSysResponse.Code == (int)CodeEnum.Success && getSysResponse.Data != null && getSysResponse.Data.Count == 1)
                {
                    ViewBag.SysfunctionData = Newtonsoft.Json.JsonConvert.SerializeObject(getSysResponse.Data[0]);
                }
            }
            #endregion
            if (result.Data == null) { result.Data = new CustomerCategory() { ParentID = parentID }; }
            return View("Update", result.Data);
        }


        /// <summary>
        /// 更新商品分类
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckGroup]
        [CheckPermission(PermissionType.GroupProduct)]
        public ActionResult AddOrUpdateGroup(CustomerCategoryModel model, Mc.Mall.Service.ContractModel.SysfunctionResModel sysfunctionRes)
        {
            try
            {
                var entity = model.ToEntity();

                //上传 跳转链接内容
                entity.SysfunctionResID = UploadSysfunctionRes(sysfunctionRes);
                entity.ProductSource = ProductSource.GroupPublicProduct;
                Result result = CMSAPIClient._client.Post<CustomerCategory, Result>(CMSAPIUrlConfig.Group_CustomerCategory_AddUpdate, entity);
                if (result.Code == CodeEnum.Success)
                {
                    return Json(new { });
                }
                else
                {
                    throw result.Exception;
                }
            }
            catch (Exception ex)
            {
                return Json(new { AlertMessage = ex.Message });
            }
        }

        /// <summary>
        /// 禁用/启用 商品分类
        /// </summary>
        /// <param name="ID">主键ID</param>
        /// <param name="status">要变更到的状态值</param>
        /// <returns></returns>
        [CheckGroup]
        [CheckPermission(PermissionType.GroupProduct)]
        public ActionResult StatusChangeGroup(long ID, Status status,long mgroupId)
        {
            var data = new Dictionary<string, string>();
            data.Add("id", ID.ToString());
            data.Add("status", ((int)status).ToString());
            data.Add("groupId", GroupID.ToString());
            var result = CMSAPIClient._client.Get<Result>(CMSAPIUrlConfig.Group_CustomerCategory_StatusChange, data);

            return Json(result);
        }

        #endregion
    }
}