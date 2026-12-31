using Microsoft.AspNetCore.Mvc;
using Org.BouncyCastle.Asn1.Ocsp;
using ShoppingMall.CMS.Business;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.BusinessModel.Request;
using ShoppingMall.CMS.Service.HostWeb.Filters;
using ShoppingMall.ContractModel.ShoppingService.Express;
using ShoppingMall.Entity;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Http;

namespace ShoppingMall.CMS.Service.HostWeb.Controllers
{
    /// <summary>
    /// 快递
    /// </summary>
    public class ExpressController : BaseApiController
    {
        /// <summary>
        /// 所有的快递公司 包含禁用的
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [HttpGet]
        [CheckPermissions(PermissionType.OrderList, PermissionType.PCL_OrderList, PermissionType.GroupOrder)]
        public Result<List<ExpressCompany>> GetCompanys(string keyword = "")
        {
            return ExpressBusiness.GetInstance.ExpressCompanys(keyword);
        }

        /// <summary>
        /// 物流号自动识别
        /// </summary>
        /// <param name="num"></param>
        /// <returns></returns>
        [HttpGet]
        [CheckPermissions(PermissionType.OrderList, PermissionType.PCL_OrderList, PermissionType.GroupOrder)]
        public async Task<Result<AutoExpressNumberResponse>> AutoNumger(string num)
        {
            var res = await ShoppingMall.Service.Client.APIClient.GetInstance.AutoExpressNumber(num);
            var result = new Result<AutoExpressNumberResponse>();
            result.Code = res.Code == 1 ? CodeEnum.Success : CodeEnum.Error;
            result.Message = res.Message;
            if (res.Data != null && !string.IsNullOrEmpty(res.Data.ComCode))
            {
                var ecom = ExpressBusiness.GetInstance.ExpressCompanysByCode(res.Data.ComCode);
                //如不在本系统中则不返回
                if (ecom == null)
                {
                    res.Data.ComCode = "";
                    res.Data.Name = "";
                }
            }
            result.Data = res.Data;
            return result;
        }

        /// <summary>
        /// 所有的快递公司 包含禁用的
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermissions(PermissionType.OrderList, PermissionType.PCL_OrderList, PermissionType.GroupOrder)]
        public Result<List<ExpressCompany>> Companys(GetCompanysRequest request)
        {
            return ExpressBusiness.GetInstance.ExpressCompanys(request.Keyword);
        }

        /// <summary>
        /// 保存物流公司
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.PCL_OperateTool)]
        public async Task<Result> SaveCompany(SaveExpressCompanysRequest request)
        {
            return await ExpressBusiness.GetInstance.SaveCompany(request, CurrentCMSUser);
        }
    }
}
