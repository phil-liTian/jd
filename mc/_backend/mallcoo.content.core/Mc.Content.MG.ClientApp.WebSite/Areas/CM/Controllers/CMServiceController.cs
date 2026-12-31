using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using Microsoft.AspNetCore.Mvc;
using Mc.Content.ClientApp.Service.ContractModel;
using Mc.Content.Entity.CM;
using Mc.Content.Enum.CM;
using Mc.Content.MG.ClientApp.WebSite.Controllers;
using ParkService = Mc.Park.Service.ContractModel;
using ConsumeService = Mc.Consume.Service.ContractModel;
using Mc.Content.MG.ClientApp.WebSite.Filters;
using Mc.Content.MG.ClientApp.WebSite.Util;

namespace Mc.Content.MG.ClientApp.WebSite.Areas.CM.Controllers
{
    /// <summary>
    /// 服务事项
    /// </summary>
    [Area("CM")]
    public class CMServiceController : BaseController
    {

        #region 客户信息
        /// <summary>
        /// 获取用户信息
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="mobile"></param>
        /// <returns></returns>
        public async Task<JsonResult> GetCustomer(long mallID, string mobile)
        {
            var code = 1;
            var mes = "";
            var result = new CMCustomerDetialResponse();
            try
            {
                result=await Mc.Content.Client.APIClient.GetInstance.GetCMCustomerByMobile(new CMCustomerDetialRequest { MallID = mallID, Mobile= mobile, ManagerUserID=Identity.CMSUser.ID });
                if (result.Code!=1) {
                    code = result.Code;
                    mes = result.Message;
                }

            }
            catch (Exception e)
            {
                code = 2;
                mes = "接口调用失败！";
            }
            return Json(new { result = result, Code = code, Message = mes });

        }
        #endregion

        #region 服务记录
        /// <summary>
        /// 新增
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.AddCMService)]
        public ActionResult AddService()
        {
            return View();
        }

        /// <summary>
        /// 服务记录列表
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.CMServiceList)]
        public ActionResult ServiceList()
        {
            return View();
        }

        /// <summary>
        /// 服务记录详情
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="ID"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.CMServiceDetial)]
        public async Task<ActionResult> DetialService(long mallID, long ID)
        {
            var res = new CMServiceItemResponse();
            try
            {
                res = await Mc.Content.Client.APIClient.GetInstance.GetCMServiceItemList(new CMServiceItemRequest { MallID = mallID, CMServiceID = ID });
            }
            catch (Exception e)
            {
            }
            ViewBag.CMServiceItemList = res.Code;
            return View();
        }

        /// <summary>
        /// 服务记录列表
        /// </summary>
        /// <returns></returns>
        public async Task<JsonResult> GetServiceList(long mallID,bool isComplete,int pageIndex,int pageSize=10)
        {
            var CMServiceList = new CMServiceResponse();
            try
            {
                CMServiceList = await Mc.Content.Client.APIClient.GetInstance.GetCMServiceList(new CMServiceRequest { MallID = mallID, UserID = Identity.CMSUser.ID, isComplete= isComplete, pageIndex = pageIndex, pageSize = pageSize });
            }
            catch (Exception e) {
            }

            return Json(new { result = CMServiceList.Data, Code = CMServiceList.Code, Message = CMServiceList.Message });
        }

        /// <summary>
        /// 服务记录详情
        /// </summary>
        /// <returns></returns>
        public async Task<JsonResult> GetCMServiceDetial(long ID)
        {
            var result = new CMServiceDetialResponse();
            try
            {
                result = await Mc.Content.Client.APIClient.GetInstance.GetCMServiceDetial(new CMServiceDetialRequest { ID = ID });
            }
            catch (Exception e)
            {
            }

            return Json(new { result = result.Data, Code = result.Code, Message = result.Message });
        }

        /// <summary>
        /// 编辑
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="ID"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.EditCMService)]
        public async Task<ActionResult> EditService(long mallID, long ID)
        {
            var result = new CMServiceDetialResponse();
            var res = new CMServiceItemResponse();
            try
            {
                result = await Mc.Content.Client.APIClient.GetInstance.GetCMServiceDetial(new CMServiceDetialRequest { ID = ID });
                res = await Mc.Content.Client.APIClient.GetInstance.GetCMServiceItemList(new CMServiceItemRequest { MallID = mallID, CMServiceID = ID });
            }
            catch (Exception  e) {
            }
            ViewBag.CMService = result;
            ViewBag.CMServiceItemList = res.Code;
            return View();
        }

        /// <summary>
        /// 新增服务记录
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="userID"></param>
        /// <param name="serviceType"></param>
        /// <param name="serviceStartTime"></param>
        /// <param name="managerID"></param>
        /// <returns></returns>
        public async Task<JsonResult> AddCMService(long mallID, long userID, int serviceType, DateTime serviceStartTime,long managerID)
        {
            var code = 1;
            var mes = "";
            var result = new AddCMServiceResponse();
            try
            {
                result = await Mc.Content.Client.APIClient.GetInstance.AddCMService(new AddCMServiceRequest
                {
                    MallID = Identity.MallID,
                    UserID = userID,
                    ServiceType = (Content.Enum.CM.ServiceType)serviceType,
                    ServiceStartTime = serviceStartTime,
                    ManagerID = managerID,
                    CreatorID = Identity.CMSUser.ID,
                    Creator = Identity.CMSUser.Name
                });

                if (result.Code != 1)
                {
                    code = result.Code;
                    mes = result.Message;
                }

            }
            catch (Exception e)
            {
                code = 2;
                mes = "接口调用失败！";
            }
            return Json(new { result = result, Code = code, Message = mes });

        }

        /// <summary>
        /// 编辑修改服务记录
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="userID"></param>
        /// <param name="serviceType"></param>
        /// <param name="serviceStartTime"></param>
        /// <param name="managerID"></param>
        /// <returns></returns>
        public async Task<JsonResult> ModifyCMService(long ID,string PhotoList, string desciption,  DateTime? serviceEndTime = null,bool onlyPhoto = false)
        {
            var code = 1;
            var mes = "";
            var result = new ResponseModel();
            try
            {
                result = await Mc.Content.Client.APIClient.GetInstance.ModifyCMService(new AddCMServiceRequest
                {
                    ID = ID,
                    PhotoList= PhotoList,
                    Description = desciption,
                    ServiceEndTime = serviceEndTime,
                    OnlyPhoto = onlyPhoto,
                    UpdatorID = Identity.CMSUser.ID,
                    Updator = Identity.CMSUser.Name
                });

                if (result.Code != 1)
                {
                    code = result.Code;
                    mes = result.Message;
                }

            }
            catch (Exception e)
            {
                code = 2;
                mes = "接口调用失败！";
            }
            return Json(new { Code = code, Message = mes });

        }
        #endregion

        #region 服务事项
        /// <summary>
        ///新增服务事项
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.AddServiceItem)]
        public ActionResult AddServiceItem()
        {
            return View();
        }

        /// <summary>
        /// 修改服务事项
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.EditServiceItem)]
        public ActionResult EditServiceItem()
        {
            return View();
        }

        /// <summary>
        /// 获取服务事项详情
        /// </summary>
        /// <param name="ID"></param>
        /// <returns></returns>
        public async Task<JsonResult> GetCMServiceItem(long ID)
        {
            var code = 1;
            var mes = "";
            var result = new CMServiceItemDetialResponse();
            try
            {
                result = await Mc.Content.Client.APIClient.GetInstance.GetCMServiceItemDetial(new CMServiceItemDetialRequest { ID = ID });
                if (result.Code != 1)
                {
                    code = result.Code;
                    mes = result.Message;
                }

            }
            catch (Exception e)
            {
                code = 2;
                mes = "接口调用失败！";
            }
            return Json(new { result = result.Data, Code = code, Message = mes });

        }

        /// <summary>
        /// 新增服务事项
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="userID"></param>
        /// <param name="serviceType"></param>
        /// <param name="serviceStartTime"></param>
        /// <param name="managerID"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.AddServiceItem)]
        public async Task<JsonResult> AddCMServiceItem(long userID,long ServiceID, int ItemType, long MallID, string Remark, ItemConsume itemConsume, ItemPark itemPark)
        {
            var code = 1;
            var mes = "";
            var result = new ResponseModel();
            try
            {
                result = await Mc.Content.Client.APIClient.GetInstance.AddCMServiceItem(new AddCMServiceItemRequest
                {
                    UserID = userID,
                    ServiceID = ServiceID,
                    ItemType = (Content.Enum.CM.ItemType)ItemType,
                    MallID = MallID,
                    ItemConsume = itemConsume,
                    ItemPark = itemPark,
                    Remark = Remark,
                    CreatorID = Identity.CMSUser.ID,
                    Creator = Identity.CMSUser.Name
                });

                if (result.Code != 1)
                {
                    code = result.Code;
                    mes = result.Message;
                }

            }
            catch (Exception e)
            {
                code = 2;
                mes = "接口调用失败！";
            }
            return Json(new { Code = code, Message = mes });

        }

        /// <summary>
        /// 编辑修改服务事项
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="userID"></param>
        /// <param name="serviceType"></param>
        /// <param name="serviceStartTime"></param>
        /// <param name="managerID"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.EditServiceItem)]
        public async Task<JsonResult> ModifyCMServiceItem(long ID, long ServiceID, int ItemType, long MallID, string Remark, ItemConsume itemConsume, ItemPark itemPark)
        {
            var code = 1;
            var mes = "";
            if (ItemType == 1)
            {
                itemPark = new ItemPark();
            }
            else if (ItemType == 2 || ItemType == 3)
            {
                itemConsume = new ItemConsume();
            }
            else if (ItemType == 4)
            {
                itemPark = new ItemPark();
                itemConsume = new ItemConsume();
            }

            var result = new ResponseModel();
            try
            {
                result = await Mc.Content.Client.APIClient.GetInstance.ModifyCMServiceItem(new AddCMServiceItemRequest
                {
                    ID = ID,
                    ServiceID = ServiceID,
                    ItemType = (Content.Enum.CM.ItemType)ItemType,
                    MallID = MallID,
                    ItemConsume = itemConsume,
                    ItemPark = itemPark,
                    Remark = Remark,
                    UpdatorID = Identity.CMSUser.ID,
                    Updator = Identity.CMSUser.Name
                });

                if (result.Code != 1)
                {
                    code = result.Code;
                    mes = result.Message;
                }

            }
            catch (Exception e)
            {
                code = 2;
                mes = "接口调用失败！";
            }
            return Json(new { Code = code, Message = mes });

        }

        /// <summary>
        /// 删除服务事项
        /// </summary>
        /// <param name="ID"></param>
        /// <param name="ServiceID"></param>
        /// <param name="ItemType"></param>
        /// <param name="MallID"></param>
        /// <param name="Remark"></param>
        /// <param name="ItemConsume"></param>
        /// <param name="ItemPark"></param>
        /// <returns></returns>
        public async Task<JsonResult> DeleteCMServiceItem(long id)
        {
            var code = 1;
            var mes = "";
            var result = new ResponseModel();
            try
            {
                result = await Mc.Content.Client.APIClient.GetInstance.DeleteCMServiceItem(new DeleteCMServiceItemRequest
                {
                    ID = id,
                    UpdatorID = Identity.CMSUser.ID,
                    Updator = Identity.CMSUser.Name
                });

                if (result.Code != 1)
                {
                    code = result.Code;
                    mes = result.Message;
                }

            }
            catch (Exception e)
            {
                code = 2;
                mes = "接口调用失败！";
            }
            return Json(new { Code = code, Message = mes });

        }


        #endregion

        #region 车场信息
        /// <summary>
        /// 获取车牌号
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="userID"></param>
        /// <returns></returns>
        public async Task<JsonResult> GetPlateNoByUID(long mallID,long userID)
        {
            var code = 1;
            var mes = "";
            var result = new ParkService.GetPlateNoByUIDResponse();
            var resUser = new Mc.ClientUser.Service.ContractModel.GetUserForOpenResponse();
            try
            {
                result=await Mc.Park.Service.Client.ServiceClient.GetInstance.GetPlateNoByUIDAsync(new ParkService.GetPlateNoByUIDRequest() { MallID = mallID, UID = userID });
                if (result.Code != 1)
                {
                    code = result.Code;
                    mes = result.Message;
                }
                resUser = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserForOpenAsync(new ClientUser.Service.ContractModel.GetUserForOpenRequest() { MallID = mallID, UID = userID });
                if (resUser.Code != 1)
                {
                    code = resUser.Code;
                    mes = resUser.Message;
                }

                var carNo = new ParkService.PlateNoUserModel();
                if (resUser!=null && resUser.Data!=null && resUser.Data.CarNO!="") {
                    carNo.PlateNo = resUser.Data.CarNO;
                    result.Data.Add(carNo);
                }
            }
            catch (Exception e)
            {
                code = 2;
                mes = "接口调用失败！";
            }
            return Json(new { result = result.Data, Code = code, Message = mes });

        }
        #endregion

        #region 消费信息
        /// <summary>
        /// 单条消费记录查询
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="userID"></param>
        /// <returns></returns>
        public async Task<JsonResult> GetConsumeByTradeID(long mallID, string tradeID)
        {
            var code = 1;
            var mes = "";
            var result = new ConsumeService.GetConsumeResponse();
            try
            {
                result = await Mc.Consume.Service.Client.APIClient.GetInstance.GetConsumeByTradeIDAsync(new ConsumeService.GetConsumeByTradeIDRequest() { MallID = mallID, TradeID = tradeID });
                if (result.Code != 1)
                {
                    code = result.Code;
                    mes = result.Message;
                }

            }
            catch (Exception e)
            {
                code = 2;
                mes = "接口调用失败！";
            }
            return Json(new { result = result.Data, Code = code, Message = mes });

        }

        /// <summary>
        /// 获取消费列表
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="userID"></param>
        /// <returns></returns>
        public async Task<JsonResult> GetConsumeList(long mallID, long userID)
        {
            var code = 1;
            var mes = "";
            var result = new ConsumeService.GetConsumeListResponse();
            try
            {
                result = await Mc.Consume.Service.Client.APIClient.GetInstance.GetConsumeListAsync(new ConsumeService.GetConsumeListRequest() { MallID = mallID, UserID = userID });
                if (result.Code != 1)
                {
                    code = result.Code;
                    mes = result.Message;
                }

            }
            catch (Exception e)
            {
                code = 2;
                mes = "接口调用失败！";
            }
            return Json(new { result = result.Data, Code = code, Message = mes });

        }

        /// <summary>
        /// 获取消费信息列表
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="userID"></param>
        /// <returns></returns>
        public async Task<JsonResult> GetItemConsumeList(long mallID, long userID)
        {
            var code = 1;
            var mes = "";
            var result = new List<ItemConsume>();
            try
            {
                result = await Mc.Content.Client.APIClient.GetInstance.GetItemConsumeList(new ItemConsumeRequest { UserID = userID, MallID = mallID });

            }
            catch (Exception e)
            {
                code = 2;
                mes = "接口调用失败！";
            }
            return Json(new { result = result, Code = code, Message = mes });

        }
        #endregion
    }
}