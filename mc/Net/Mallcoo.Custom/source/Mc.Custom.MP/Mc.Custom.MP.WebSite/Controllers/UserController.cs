using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using Mc.Custom.Enum.XC;
using Mc.Custom.MP.Business;
using Mc.Custom.MP.Business.UserAndMallCard;
using Mc.Custom.MP.WebSite.Filters;
using Mc.Custom.MP.WebSite.Util;
using Newtonsoft.Json;

namespace Mc.Custom.MP.WebSite.Controllers
{
    public class UserController : BaseController
    {
        [CheckPermission(PermissionList.MallCardUnRegisterAdmin)]
        public async Task<ActionResult> UnRegisterList(long mallId)
        {
            ViewBag.MallID = mallId;
            return View();
        }
        [CheckPermission(PermissionList.MallCardUnRegisterAdmin)]
        public async Task<ActionResult> UnRegisterListView(long mallId, string jsFunc, int pageIndex = 1, int pageSize = 10)
        {
            var res = await UnRegisterBusiness.GetListAsync(mallId, pageIndex, pageSize);
            var pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)res.Item2, jsFunc + "({0})");
            ViewBag.pager = pager;
            ViewBag.DataList = res.Item1;
            return View();
        }
        [HttpPost]
        [CheckPermission(PermissionList.MallCardUnRegisterAdmin)]
        public async Task<ActionResult> CheckUnRegisterByCardNoOrMobile(long mallId, string cardNo, string mobile)
        {
            var mallcardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new ClientUser.Service.ContractModel.MallCardGetRequest()
            {
                MallID = mallId,
                CardNO = cardNo,
                Mobile = mobile,
                ISRealBonus = true,
            });
            if (mallcardRes.Code != 1)
            {
                return Json(new Models.ResponseModel() { Code = mallcardRes.Code, Message = mallcardRes.Message });
            }
            //var userRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(new ClientUser.Service.ContractModel.UserGetRequest()
            //{
            //    MallID = mallID,
            //    UID = mallcardRes.Data.UID,
            //});
            //string mallcardString = JsonConvert.SerializeObject(mallcardRes.Data);
            return Json(new Models.ResponseModel<ClientUser.Service.ContractModel.MallCardCModel>() { Code = 1, Data = mallcardRes.Data });
        }
        [HttpPost]
        [CheckPermission(PermissionList.MallCardUnRegisterAdmin)]
        public async Task<ActionResult> UnRegisterByCardNoOrMobile(long mallId, string cardNo, string mobile)
        {
            var mallcardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new ClientUser.Service.ContractModel.MallCardGetRequest()
            {
                MallID = mallId,
                CardNO = cardNo,
                Mobile = mobile,
                ISRealBonus = true,
            });
            if (mallcardRes.Code != 1)
            {
                return Json(new Models.ResponseModel() { Code = mallcardRes.Code, Message = mallcardRes.Message });
            }
            var userRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(new ClientUser.Service.ContractModel.UserGetRequest()
            {
                MallID = mallId,
                UID = mallcardRes.Data.UID,
            });
            string mallcardString = JsonConvert.SerializeObject(mallcardRes.Data);
            string userString = JsonConvert.SerializeObject(userRes.Data);
            string desMallCard = Web.Util.Common.DesEncrypt(mallcardString, UnRegisterBusiness.UnregisterDESKey);
            string desUser = Web.Util.Common.DesEncrypt(userString, UnRegisterBusiness.UnregisterDESKey);
            string desMobile = Web.Util.Common.DesEncrypt(mobile, UnRegisterBusiness.UnregisterDESKey);
            await UnRegisterBusiness.UnRegisterUserAndMallCard(new Entity.User.UnRegisterUserRecord()
            {
                MallID = mallId,
                UID = mallcardRes.Data.UID,
                EncryptMobile = desMobile,
                Creator = Identity.CMSUser.Name,
                CreatorID = Identity.CMSUser.ID,
                EncryptMallCardData = desMallCard,
                EncryptUserData = desUser,
                IsDel = false,
            });
            //注销账户
            var loginOffRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.LoginOffAsync(new ClientUser.Service.ContractModel.LoginOffRequest()
            {
                MallID = mallId,
                UserID = mallcardRes.Data.UID,
                LoginOffType = 1,
                UserLoginOffWays = ClientUser.Enum.UserLoginOffWays.InterfaceCall,
                Remarks = $"后台注销用户及留存-{ViewBag.MallName}-{Identity.CMSUser.Name}",
            });
            return Json(new Models.ResponseModel() { Code = loginOffRes.Code, Message = loginOffRes.Message });
        }
        [HttpPost]
        [CheckPermission(PermissionList.MallCardUnRegisterAdmin)]
        public async Task<ActionResult> ReRegisterByMobile(long mallID, string mobile)
        {
            var mallcardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new ClientUser.Service.ContractModel.MallCardGetRequest()
            {
                MallID = mallID,
                Mobile = mobile,
            });
            //if (mallcardRes.Code == 1)
            //{
            //    return Json(new Models.ResponseModel() { Code = 0, Message = "此手机号已注册" });
            //}
            string desMobile = Web.Util.Common.DesEncrypt(mobile, UnRegisterBusiness.UnregisterDESKey);
            var entity = await UnRegisterBusiness.GetUnRegisterData(mallID, desMobile);
            if (entity == null)
            {
                return Json(new Models.ResponseModel() { Code = 0, Message = "无此手机号记录" });
            }
            string mallcardString = Web.Util.Common.DesDecrypt(entity.EncryptMallCardData, UnRegisterBusiness.UnregisterDESKey);
            string userString = Web.Util.Common.DesDecrypt(entity.EncryptUserData, UnRegisterBusiness.UnregisterDESKey);
            var mallcard = JsonConvert.DeserializeObject<ClientUser.Service.ContractModel.MallCardCModel>(mallcardString);

            var postMallCardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.PostMallCardAsync(new ClientUser.Service.ContractModel.MallCardPostRequestV2()
            {
                MallCardPostCModel = new ClientUser.Service.ContractModel.MallCardPostCModel()
                {
                    MallID = mallID,
                    Mobile = mobile,
                    DataSource = Mall.Enum.DataSource.MiniWeixin,
                },
                UserInfo = userString,
            });
            if (postMallCardRes.Code == 1)
            {
                await UnRegisterBusiness.Delete(entity);
            }

            return Json(new Models.ResponseModel() { Code = postMallCardRes.Code, Message = postMallCardRes.Message });
        }
    }
}