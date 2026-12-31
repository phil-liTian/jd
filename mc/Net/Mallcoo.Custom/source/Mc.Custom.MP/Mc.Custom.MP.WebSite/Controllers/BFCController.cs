using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.BFC;
using Mc.Custom.MP.Business;
using Mc.Custom.MP.Repository;
using Mc.Custom.MP.WebSite.Filters;
using Mc.Custom.MP.WebSite.Models.Exceptions;
using Mc.Custom.MP.WebSite.Util;
using Mc.OpenPlatform.ClientApp.Code;
using MongoDB.Repository;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace Mc.Custom.MP.WebSite.Controllers
{
    public class BFCController : BaseController<BFCCustombusiness>
    {
        private MLong_CustomRepostory<ModifyUserAvatarLog> modifyUserAvatarLogRepo => RepositoryContainer.Resolve<MLong_CustomRepostory<ModifyUserAvatarLog>>();

        private static bool IsUploading = false;
        /// <summary>
        /// 线上支付送积分
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.BFCPayRewardBonusConfig)]
        public async Task<ActionResult> PayRewardBonusConfig(long mallId)
        {
            if (!CheckMallPermission(mallId))
            {
                ThrowMallPermissionException();
            }
            var config = await baseBusiness.GetPayRewardBonusConfig(mallId);
            if (config == null)
            {
                config = new BFCPayRewardBonusConfig();
            }
            return View(config);
        }
        /// <summary>
        /// 线上支付送积分
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionList.BFCPayRewardBonusConfig)]
        public async Task<ActionResult> PayRewardBonusConfig(BFCPayRewardBonusConfig entity)
        {
            if (entity == null)
            {
                return JsonResult(Models.ResponseModel.FailResponse("参数错误"));
            }
            if (!CheckMallPermission(entity.MallID))
            {
                ThrowMallPermissionException();
            }
            await baseBusiness.SavePayRewardBonusConfig(entity);
            return JsonResult(Models.ResponseModel.SuccessResponse);
        }

        [CheckPermission(PermissionList.BFCBlackCardParkingCustomerService)]
        public async Task<ActionResult> BlackCardParkingCustomerServiceList(long mallId)
        {
            if (!CheckMallPermission(mallId))
            {
                ThrowMallPermissionException();
            }
            return View();
        }

        [CheckPermission(PermissionList.BFCBlackCardParkingCustomerService)]
        public async Task<ActionResult> BlackCardParkingCustomerServiceListView(long mallId, int pageIndex, int pageSize, string jsFunc)
        {
            if (!CheckMallPermission(mallId))
            {
                ThrowMallPermissionException();
            }
            var tuple = await baseBusiness.GetBlackCardCustomerServiceConfigs(mallId, null, pageIndex, pageSize);
            var pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)tuple.Item2, jsFunc + "({0})");

            ViewBag.DataList = tuple.Item1;
            ViewBag.pager = pager;
            return View();
        }


        [CheckPermission(PermissionList.BFCBlackCardParkingCustomerService)]
        public async Task<ActionResult> BlackCardParkingCustomerServiceEdit(long mallId, long? id)
        {
            if (!CheckMallPermission(mallId))
            {
                ThrowMallPermissionException();
            }
            if (id.HasValue)
            {
                var entity = await baseBusiness.GetBlackCardCustomerServiceConfig(mallId, id.Value);
                return View(entity ?? new BFCBlackCardCustomerServiceConfig());
            }
            return View(new BFCBlackCardCustomerServiceConfig());
        }

        [HttpPost]
        [CheckPermission(PermissionList.BFCBlackCardParkingCustomerService)]
        public async Task<ActionResult> BlackCardParkingCustomerServiceEdit(BFCBlackCardCustomerServiceConfig entity)
        {
            if (!CheckMallPermission(entity.MallID))
            {
                ThrowMallPermissionException();
            }
            //return JsonResult(new { success = false, entity });
            await baseBusiness.SaveBlackCardCustomerServiceConfig(entity);
            return JsonResult(new { success = true });
        }

        [HttpPost]
        [CheckPermission(PermissionList.BFCBlackCardParkingCustomerService)]
        public async Task<ActionResult> BlackCardParkingCustomerServiceChangeStatus(BFCBlackCardCustomerServiceConfig entity)
        {
            if (!CheckMallPermission(entity.MallID))
            {
                ThrowMallPermissionException();
            }
            var flag = await baseBusiness.BlackCardCustomerServiceConfigChangeStatus(entity);
            return JsonResult(new { success = flag });
        }

        [HttpPost]
        [CheckPermission(PermissionList.BFCBlackCardParkingCustomerService)]
        public async Task<ActionResult> BlackCardParkingCustomerServiceDelete(BFCBlackCardCustomerServiceConfig entity)
        {
            if (!CheckMallPermission(entity.MallID))
            {
                ThrowMallPermissionException();
            }
            var flag = await baseBusiness.DeleteBlackCardCustomerServiceConfig(entity);
            return JsonResult(new { success = flag });
        }


        [CheckPermission(PermissionList.BFCBlackCardParkingCustomerService)]
        public async Task<ActionResult> BlackCardParkingCustomerServiceDetail(long mallId, long? id)
        {
            if (!CheckMallPermission(mallId))
            {
                ThrowMallPermissionException();
            }
            if (id.HasValue)
            {
                var entity = await baseBusiness.GetBlackCardCustomerServiceConfig(mallId, id.Value);
                if (entity != null)
                {
                    return View(entity);
                }
            }
            return RedirectToAction("BlackCardParkingCustomerServiceList", new { mallId = mallId });
        }
        #region 批量更新会员头像

        public ActionResult ModifyUserAvatar(long mallId)
        {
            ViewBag.MallID = mallId;
            return View(new BFCModifyUserAvatar { MallId = mallId });
        }
        [HttpPost]
        public async Task<ActionResult> BatchModifyUserAvatar(long mallId)
        {
            string str_mallid = mallId.ToString();
            if (Request.Files == null || Request.Files.Count == 0)
                return JsonResult(new { Code = ClientCode.Fail, Message = "请上传zip文件" });
            if (IsUploading)
                return JsonResult(new { Code = ClientCode.Fail,Message="处理中，请稍后"});
            IsUploading = true;
            HttpPostedFile postFile = System.Web.HttpContext.Current.Request.Files[0];
            string filePath = Server.MapPath("~/temp/" + str_mallid + "/");
            string fileName = filePath + Guid.NewGuid() + ".zip";
            string protocol = System.Web.HttpContext.Current.Request.Url.Scheme + ":";
            if (!Directory.Exists(filePath))
                Directory.CreateDirectory(filePath);
            postFile.SaveAs(fileName);
            string err = string.Empty;
            Mc.Web.Util.Zip.UnZipFile(fileName, filePath, out err);
            if (!string.IsNullOrEmpty(err))
            {
                IsUploading = false;
                return JsonResult(new { Code = ClientCode.Fail, Message = "解压失败" });
            }
            DirectoryInfo dir = new DirectoryInfo(filePath);
            FileInfo[] files = dir.GetFiles();
            var userAvatars = new List<ModifyUserAvatar>();
            foreach (var item in files)
            {
                string extension = System.IO.Path.GetExtension(item.FullName);
                if (extension.ToLower() == ".jpg" || extension.ToLower() == ".jpeg" || extension.ToLower() == ".png" || extension.ToLower() == ".gif")
                {
                    string filePhone = System.IO.Path.GetFileNameWithoutExtension(item.FullName);
                    var uploadResult = Mc.MultiMedia.Upload.Client.FW.PubUtil.UpLoadFile(protocol + ConfigurationManager.AppSettings["UploadBasePath"], folder: "sp_mall", filePath: item.FullName);
                    if (string.IsNullOrEmpty(uploadResult.Item1))
                    {
                        userAvatars.Add(new Entity.BFC.ModifyUserAvatar { Phone = filePhone, ImageUrl = protocol + ConfigurationManager.AppSettings["DynamicImagePath"] + uploadResult.Item2 });
                    }
                }

            }
            //TODO:
            //getuserbyphone,
            //postuser
            var insertLogList = new List<ModifyUserAvatarLog>();
            foreach (var item in userAvatars)
            {
                var insertLog = new ModifyUserAvatarLog();
                insertLog.CreateTime = DateTime.Now;
                insertLog.Creator = Identity.CMSUser.Name;
                insertLog.CreatorID = Identity.CMSUser.ID;
                insertLog.Phone = item.Phone;
                insertLog.ImageUrl = item.ImageUrl;
                insertLog.MallID = Convert.ToInt64(str_mallid);
                var response = await ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(new ClientUser.Service.ContractModel.UserGetRequest
                {
                    MallID = Convert.ToInt64(str_mallid),
                    Mobile = item.Phone
                });

                if (response.Code == 1)
                {
                    insertLog.UserName = response.Data.UserName;
                    var updataResult = await ClientUser.Service.Client.APIClient.GetInstance.PostUserAsync(new ClientUser.Service.ContractModel.UserPostRequestV2
                    {
                        UserPostCModel = new ClientUser.Service.ContractModel.UserPostCModel { MallID = mallId, ID = response.Data.ID, Avatar = item.ImageUrl }
                    });
                    if (updataResult.Code == 1)
                        insertLog.Message = "更新成功";
                    else
                        insertLog.Message = updataResult.Message;
                }
                else
                    insertLog.Message = "获取用户信息失败";

                insertLogList.Add(insertLog);
            }
            if (insertLogList.Count > 0)
            {
                await modifyUserAvatarLogRepo.InsertBatchAsync(insertLogList);
            }
            else
            {
                IsUploading = false;
                return JsonResult(new { Code = ClientCode.Fail, Message = "上传头像失败" });
            }
            Directory.Delete(filePath, true);
            IsUploading = false;
            return JsonResult(new { Code = ClientCode.Success, Data = insertLogList });
        }

        public async Task<ActionResult> GetAvatarLogTableListView(long mallID, string jsFunc, int pageIndex = 1, int pageSize = 10)
        {
            var res = await modifyUserAvatarLogRepo.GetListAsync(d => d.MallID == mallID, limit: pageSize, skip: (pageIndex - 1) * pageSize, sortExp: d => d.CreateTime, sortType: SortType.Descending);
            var count = await modifyUserAvatarLogRepo.CountAsync(d => d.MallID == mallID);
            var pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)count, jsFunc + "({0})");
            ViewBag.pager = pager;
            return View(res);
        }
        [HttpPost]
        public async Task<ActionResult> ClearList(long mallId)
        {
            await modifyUserAvatarLogRepo.DeleteManyAsync(d => d.MallID == mallId);
            return JsonResult(new { success = true });
        }
        #endregion


    }
}