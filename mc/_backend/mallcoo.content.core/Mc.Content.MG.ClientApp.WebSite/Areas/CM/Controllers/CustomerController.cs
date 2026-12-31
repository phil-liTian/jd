using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using Microsoft.AspNetCore.Mvc;
using Mc.ClientUser.Service.ContractModel;
using Mc.Content.ClientApp.Service.ContractModel;
using Mc.Content.MG.ClientApp.WebSite.Controllers;
using Mc.Content.MG.ClientApp.WebSite.Filters;
using Mc.Content.MG.ClientApp.WebSite.Util;
using Mc.DataAccess.Model.UserTags;

namespace Mc.Content.MG.ClientApp.WebSite.Areas.CM.Controllers
{
    [Area("CM")]
    public class CustomerController : BaseController
    {
        // GET: CM/Manager
        /// <summary>
        /// 客户列表
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="mobile"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.CMCustomerList)]
        public async Task<ActionResult> List(long mallID,string mobile="")
        {
            var result = new CMCustomerResponse();
            try
            {
                result = await Mc.Content.Client.APIClient.GetInstance.GetCMCustomerList(new CMCustomerRequest { MallID = mallID, ManagerUserID = Identity.CMSUser.ID, Mobile = mobile });
            }
            catch (Exception e) {
            }
            ViewBag.mallID = mallID;
            ViewBag.CustomerList = result;
            return View();
        }

        /// <summary>
        /// 客户详情
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="customerID"></param>
        /// <param name="userID"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.CMCustomerDetial)]
        public async Task<ActionResult> Detial(long mallID,long customerID,long userID)
        {
            var Customer = new CMCustomerDetialResponse();
            var CMServiceList = new CMServiceResponse();
            var TagList = new UserTagsResponse();
            var resUser = new GetUserForOpenResponse();
            try
            {
                ///获取用户详情
                Customer = await Mc.Content.Client.APIClient.GetInstance.GetCMCustomerDetial(new CMCustomerDetialRequest { MallID = mallID, ID = customerID });
                if (Customer!=null && Customer.Data!=null && Customer.Data.UserMobile!="") {
                    resUser = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserForOpenAsync(new ClientUser.Service.ContractModel.GetUserForOpenRequest() { MallID = mallID, Mobile = Customer.Data.UserMobile });
                }
            }catch (Exception e) {
            }
            try
            {
                ///获取服务列表
                CMServiceList = await Mc.Content.Client.APIClient.GetInstance.GetCMServiceList(new CMServiceRequest { MallID = mallID, UserID = userID,isByManager=false });
            }catch (Exception e) {
            }
            try
            {
                ///获取标签列表
                /*TagList = Mc.DataAccess.Client.ApiClient.GetInstance.GetUserTags(new UserTagsRequest
                {
                    mallid = mallID,
                    uid = userID,
                    isgroup = false,
                });*/
                TagList = Mc.BIOpenApi.Client.ApiClient.GetInstance.GetUserTags(new UserTagsRequest
                {
                    mallid = mallID,
                    uid = userID,
                    isgroup = false
                });

            }catch (Exception e) {
            }
            ViewBag.mallID = mallID;
            ViewBag.Customer = Customer.Data;
            ViewBag.resUser = resUser.Data;
            ViewBag.CMServiceList = CMServiceList.Data;
            ViewBag.TagList = TagList.Data;
            return View();
        }
    }
}