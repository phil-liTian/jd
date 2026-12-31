using Mc.Mall.Entity;
using Mc.Mall.Enum;
using Mc.Mall.MP.Repository;
using Mc.Mall.MP.WebSite.Filters;
using Mc.Mall.MP.WebSite.Util;
using MongoDB.Bson;
using MongoDB.Repository;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using MongoDB.Driver;

namespace Mc.Mall.MP.WebSite.Controllers
{
    public class AdvertisementController : BaseController
    {
        private static APPAdvertisementRepo appAdvertisementRepo = RepositoryContainer.Resolve<APPAdvertisementRepo>();
        private static ProjectAppRepo projectAppRepo = RepositoryContainer.Resolve<ProjectAppRepo>();

        #region 商场APP广告
        [CheckPermission(PermissionList.APPAdvertisementList)]
        public ActionResult APPAdvertisementList()
        {
            ViewBag.mallID = Identity.MallID;
            return View();
        }

        [CheckPermission(PermissionList.APPAdvertisementList)]
        public async Task<ActionResult> APPAdvertisementListView(long? mallid, string advertisementname, DateTime? starttime, DateTime? endtime, Status? status, string jsFunc, int pageIndex = 1, int pageSize = 10)
        {
            if (!mallid.HasValue)
            {
                mallid = Identity.MallID;
            }
            
            var list = await appAdvertisementRepo.GetList(mallid,null, advertisementname, starttime, endtime, status, pageIndex, pageSize);
            var count = await appAdvertisementRepo.GetCount(mallid,null, advertisementname, starttime, endtime, status);
            var pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)count, jsFunc + "({0})");

            ViewBag.list = list;
            ViewBag.pager = pager;
            return View();
        }

        public async Task<ActionResult> APPAdvertisementEdit(long? id)
        {
            if (id.HasValue)
            {
                ViewBag.appAdvertisement = await appAdvertisementRepo.GetAsync(x => x.ID == id);
            }
            ViewBag.mallID = Identity.MallID;
            return View();
        }

        /// <summary>
        /// 检测广告名称是否已经存在
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.APPAdvertisementEdit)]
        public async Task<String> CheckAdvertisementName(long Mall_id, string AdvertisementName, long ID)
        {
            var entity=await appAdvertisementRepo.GetAsync(x => x.MallID == Mall_id && x.AdvertisementName == AdvertisementName && x.Status == Status.Normal && x.ID != ID);
            return entity == null ? "true" : "false";
        }

        /// <summary>
        /// 检测已经存在的广告的时间是否晚于该广告的开始时间
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.APPAdvertisementEdit)]
        public async Task<String> CheckStartTime(long Mall_id, DateTime StartTime, DateTime EndTime, long ID, string Operate)
        {
            if (ID>0)//修改
            {
                //上面一条数据
                var entityup = await appAdvertisementRepo.GetAsync(x => x.MallID == Mall_id && x.Status == Status.Normal && x.ID > ID);
                //下面一条数据
                var entitydown = await appAdvertisementRepo.GetAsync(x => x.MallID == Mall_id && x.Status == Status.Normal && x.ID < ID);

                if (entityup != null && entitydown != null)
                {
                    return EndTime < entityup.StartTime.ToLocalTime() && StartTime > entitydown.EndTime.ToLocalTime() ? "true" : "false";
                }
                else if (entityup != null && entitydown == null)
                {
                    return EndTime < entityup.StartTime.ToLocalTime() ? "true" : "false";
                }
                else if (entityup == null && entitydown != null)
                {
                    return StartTime > entitydown.EndTime.ToLocalTime() ? "true" : "false";
                }
                else
                {
                    return "true";
                }
            }
            else
            {
                var entity = await appAdvertisementRepo.GetAsync(x => x.MallID == Mall_id && x.Status == Status.Normal && x.ID != ID);
                if (entity != null)
                {
                    return StartTime > entity.EndTime ? "true" : "false";
                }
                else
                {
                    return "true";
                }
            }

        }

        /// <summary>
        /// 广告-新增
        /// </summary>
        /// <param name="postData"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.APPAdvertisementEdit)]
        [HttpPost]
        public async Task<ActionResult> DoSaveAdvertisement(string formData,string resListData)
        {
            var flag = false;

            try
            {
                if (!string.IsNullOrEmpty(formData))
                {
                    var model = JsonConvert.DeserializeObject<APPAdvertisement>(formData, settings);
                    //ID大于0则为更新
                    if (model.ID > 0)
                    {
                        //获取数据库中已经存在的广告数据进行更新
                        var advertisement = await appAdvertisementRepo.GetAsync(model.ID);
                        var oldentity = advertisement.ToBsonDocument();
                        advertisement.AdvertisementName = model.AdvertisementName;
                        advertisement.AdvertisementPhoto = model.AdvertisementPhoto;
                        advertisement.AdvertisementType = model.AdvertisementType;
                        advertisement.AnimationEffects = model.AnimationEffects;
                        advertisement.BGColor = model.BGColor;
                        advertisement.StartTime = model.StartTime;
                        advertisement.EndTime = model.EndTime;
                        advertisement.UpdateTime = DateTime.Now;
                        advertisement.Updator = Identity.CMSUser.Name;
                        advertisement.UpdatorID = Identity.CMSUser.ID;
                        //advertisement.Url = model.Url;
                        //TODO 关于状态的变更需要后续需求确认进行变更
                        //更新最新数据到数据库中
                        if (!string.IsNullOrEmpty(resListData))
                        {
                            var resList = JsonConvert.DeserializeObject<SysfunctionRes>(resListData);
                            resList.Usage = SysfuncUsage.AppAdvertisement;
                            if (resList.CmsType == 0)
                            {
                                await Mc.Mall.MP.Business.SysfuncBusiness.DelSysfunctionRes(advertisement.SysfunctionResID, Identity.CMSUser.ID, Identity.CMSUser.Name);
                                advertisement.SysfunctionResID = 0;//选择了无
                                advertisement.Url = "";
                            }
                            else
                            {
                                await Mc.Mall.MP.Business.SysfuncBusiness.UpdateSysfunctionRes(resList, Identity.CMSUser.ID, Identity.CMSUser.Name);
                                advertisement.SysfunctionResID = resList.ID;
                                var res = Mc.Mall.Client.APIClient.GetInstance.GetSysfunctionUrl(new Service.ContractModel.GetSysfunctionUrlRequest()
                                {
                                    MallID = model.MallID,
                                    SysfunctionResID = resList.ID
                                });
                                if (res != null && res.Code == 1)
                                {
                                    advertisement.Url = resList.CmsType == CmsType.Sysfunc ? "https:" + res.Data.Url : res.Data.Url;
                                }
                                else
                                {
                                    advertisement.Url = "";
                                }
                            }
                        }
                        await appAdvertisementRepo.UpdateAsync(x => x.ID == model.ID, advertisement, oldentity);
                    }
                    else
                    {
                        model.CreateTime =model.UpdateTime= DateTime.Now;
                        model.CreatorID =model.UpdatorID= Identity.CMSUser.ID;
                        model.Creator =model.Updator= Identity.CMSUser.Name;

                        model.Status = Status.Normal;

                        if (!string.IsNullOrEmpty(resListData))
                        {
                            var resList = JsonConvert.DeserializeObject<SysfunctionRes>(resListData);
                            resList.Usage = SysfuncUsage.AppAdvertisement;
                            if (resList.CmsType == 0)
                            {
                                model.SysfunctionResID = 0;//选择了无
                                model.Url = "";
                            }
                            else
                            {
                                await Mc.Mall.MP.Business.SysfuncBusiness.UpdateSysfunctionRes(resList, Identity.CMSUser.ID, Identity.CMSUser.Name);
                                model.SysfunctionResID = resList.ID;
                                var res = Mc.Mall.Client.APIClient.GetInstance.GetSysfunctionUrl(new Service.ContractModel.GetSysfunctionUrlRequest()
                                {
                                    MallID = model.MallID,
                                    SysfunctionResID = resList.ID
                                });
                                if (res != null && res.Code == 1)
                                {
                                    model.Url = resList.CmsType == CmsType.Sysfunc ? "https:" + res.Data.Url : res.Data.Url;
                                }
                                else
                                {
                                    model.Url = "";
                                }
                            }
                        }
                        
                        //保存新增数据
                        await appAdvertisementRepo.InsertAsync(model);
                    }

                    

                    


                    flag = true;
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = flag, err = ex.Message });
            }

            return Json(new { success = flag });
        }


        /// <summary>
        /// 修改规则状态（-1为删除状态值）
        /// </summary>
        /// <param name="userID"></param>
        /// <param name="status"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionList.APPAdvertisementEdit)]
        public async Task<JsonResult> ChangeDeleteStatus(int ID)
        {
            bool success = false;
            string err = "错误，操作失败！";

            var obj = await appAdvertisementRepo.GetAsync(x => x.ID == ID);

            if (obj != null)
            {
                await appAdvertisementRepo.FindOneAndUpdateAsync(x => x.ID == obj.ID, u => u.Set(x => x.Status, Status.Deleted).Set(x => x.UpdateTime, DateTime.Now).Set(x => x.UpdatorID, Identity.CMSUser.ID).Set(x => x.Updator, Identity.CMSUser.Name), obj.MallID, Identity.CMSUser.ID, Identity.CMSUser.Name);
                success = true;
            }
            return Json(new { success = success, err = err });
        }

        /// <summary>
        /// 修改规则状态
        /// </summary>
        /// <param name="userID"></param>
        /// <param name="status"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionList.APPAdvertisementEdit)]
        public async Task<JsonResult> ChangeEnabledStatus(int ID)
        {
            bool success = false;
            string err = "错误，操作失败！";

            var obj = await appAdvertisementRepo.GetAsync(x => x.ID == ID);

            if (obj != null)
            {
                await appAdvertisementRepo.FindOneAndUpdateAsync(x => x.ID == obj.ID, u => u.Set(x => x.Status, Status.Normal).Set(x => x.UpdateTime, DateTime.Now).Set(x => x.UpdatorID, Identity.CMSUser.ID).Set(x => x.Updator, Identity.CMSUser.Name), obj.MallID, Identity.CMSUser.ID, Identity.CMSUser.Name);
                success = true;
            }
            return Json(new { success = success, err = err });
        }

        /// <summary>
        /// 修改规则状态
        /// </summary>
        /// <param name="userID"></param>
        /// <param name="status"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionList.APPAdvertisementEdit)]
        public async Task<JsonResult> ChangeDisabledStatus(int ID)
        {
            bool success = false;
            string err = "错误，操作失败！";

            var obj = await appAdvertisementRepo.GetAsync(x => x.ID == ID);

            if (obj != null)
            {
                await appAdvertisementRepo.FindOneAndUpdateAsync(x => x.ID == obj.ID, u => u.Set(x => x.Status, Status.Freezed).Set(x => x.UpdateTime, DateTime.Now).Set(x => x.UpdatorID, Identity.CMSUser.ID).Set(x => x.Updator, Identity.CMSUser.Name), obj.MallID, Identity.CMSUser.ID, Identity.CMSUser.Name);
                success = true;
            }
            return Json(new { success = success, err = err });
        }
        #endregion

        #region 集团商场APP广告
        [CheckPermission(PermissionList.GroupAPPAdvertisementList)]
        public ActionResult GroupAPPAdvertisementList()
        {
            return View();
        }

        [CheckPermission(PermissionList.GroupAPPAdvertisementList)]
        public async Task<ActionResult> GroupAPPAdvertisementListView(string advertisementname, DateTime? starttime, DateTime? endtime, Status? status, string jsFunc, int pageIndex = 1, int pageSize = 10)
        {
            List<long> projectappidlist = null;
            if (!(Identity.CMSUser.IdentityType == MPUserIdentity.Enum.CMSUserType.InnerUser) && !CheckLoginUtil.IsSupperAdmin(Identity.CMSUser.ID))
            {
                if (Identity.CMSUser.MallIDList != null && Identity.CMSUser.MallIDList.Count > 0)
                {
                    List<long> mallIDList = Identity.CMSUser.MallIDList;
                    var palist=await projectAppRepo.GetList(mallIDList);
                    ViewBag.projectapplist = palist;
                    if (palist!=null && palist.Count>0)
                    {
                        projectappidlist = palist.Select(x => x.ID).ToList();
                    }
                }
                else
                {
                    return View();
                }
            }
            else
            {
                var palist = await projectAppRepo.GetListAsync(x=>x.Status==Status.Normal);
                ViewBag.projectapplist = palist;
            }
            var list = await appAdvertisementRepo.GetList(null, projectappidlist, advertisementname, starttime, endtime, status, pageIndex, pageSize);
            var count = await appAdvertisementRepo.GetCount(null, projectappidlist, advertisementname, starttime, endtime, status);
            var pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)count, jsFunc + "({0})");

            ViewBag.list = list;
            ViewBag.pager = pager;
            return View();
        }

        [CheckPermission(PermissionList.GroupAPPAdvertisementEdit)]
        public async Task<ActionResult> GroupAPPAdvertisementEdit(long? id)
        {
            if (id.HasValue)
            {
                ViewBag.appAdvertisement = await appAdvertisementRepo.GetAsync(x => x.ID == id);
            }
            if (!(Identity.CMSUser.IdentityType == MPUserIdentity.Enum.CMSUserType.InnerUser) && !CheckLoginUtil.IsSupperAdmin(Identity.CMSUser.ID))
            {
                if (Identity.CMSUser.MallIDList != null && Identity.CMSUser.MallIDList.Count > 0)
                {
                    List<long> mallIDList = Identity.CMSUser.MallIDList;
                    var palist = await projectAppRepo.GetList(mallIDList);
                    ViewBag.projectapplist = palist;
                }
            }
            else
            {
                var palist = await projectAppRepo.GetListAsync(x => x.Status == Status.Normal);
                ViewBag.projectapplist = palist;
            }
            ViewBag.mallID = Identity.MallID;
            return View();
        }

        /// <summary>
        /// 检测广告名称是否已经存在
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.GroupAPPAdvertisementEdit)]
        public async Task<String> CheckAdvertisementName_Group(string AdvertisementName, long ID)
        {
            var entity = await appAdvertisementRepo.GetAsync(x =>x.ProjectAppID>0 && x.AdvertisementName == AdvertisementName && x.Status == Status.Normal && x.ID != ID);
            return entity == null ? "true" : "false";
        }

        /// <summary>
        /// 检测已经存在的广告的时间是否晚于该广告的开始时间
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.GroupAPPAdvertisementEdit)]
        public async Task<String> CheckStartTime_Group( DateTime StartTime, DateTime EndTime, long ID, string Operate)
        {
            if (ID > 0)//修改
            {
                //上面一条数据
                var entityup = await appAdvertisementRepo.GetAsync(x => x.ProjectAppID > 0 && x.Status == Status.Normal && x.ID > ID);
                //下面一条数据
                var entitydown = await appAdvertisementRepo.GetAsync(x => x.ProjectAppID > 0 && x.Status == Status.Normal && x.ID < ID);

                if (entityup != null && entitydown != null)
                {
                    return EndTime < entityup.StartTime.ToLocalTime() && StartTime > entitydown.EndTime.ToLocalTime() ? "true" : "false";
                }
                else if (entityup != null && entitydown == null)
                {
                    return EndTime < entityup.StartTime.ToLocalTime() ? "true" : "false";
                }
                else if (entityup == null && entitydown != null)
                {
                    return StartTime > entitydown.EndTime.ToLocalTime() ? "true" : "false";
                }
                else
                {
                    return "true";
                }
            }
            else
            {
                var entity = await appAdvertisementRepo.GetAsync(x => x.ProjectAppID > 0 && x.Status == Status.Normal && x.ID != ID);
                if (entity != null)
                {
                    return StartTime > entity.EndTime ? "true" : "false";
                }
                else
                {
                    return "true";
                }
            }

        }

        /// <summary>
        /// 广告-新增
        /// </summary>
        /// <param name="postData"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.GroupAPPAdvertisementEdit)]
        [HttpPost]
        public async Task<ActionResult> DoSaveAdvertisement_Group(string formData)
        {
            var flag = false;

            try
            {
                if (!string.IsNullOrEmpty(formData))
                {
                    var model = JsonConvert.DeserializeObject<APPAdvertisement>(formData, settings);
                    //ID大于0则为更新
                    if (model.ID > 0)
                    {
                        //获取数据库中已经存在的广告数据进行更新
                        var advertisement = await appAdvertisementRepo.GetAsync(model.ID);
                        var oldentity = advertisement.ToBsonDocument();
                        advertisement.AdvertisementName = model.AdvertisementName;
                        advertisement.AdvertisementPhoto = model.AdvertisementPhoto;
                        advertisement.AdvertisementType = model.AdvertisementType;
                        advertisement.AnimationEffects = model.AnimationEffects;
                        advertisement.BGColor = model.BGColor;
                        advertisement.StartTime = model.StartTime;
                        advertisement.EndTime = model.EndTime;
                        advertisement.UpdateTime = DateTime.Now;
                        advertisement.Updator = Identity.CMSUser.Name;
                        advertisement.UpdatorID = Identity.CMSUser.ID;
                        advertisement.Url = model.Url;
                        advertisement.ProjectAppID = model.ProjectAppID;
                        //TODO 关于状态的变更需要后续需求确认进行变更
                        //更新最新数据到数据库中
                        await appAdvertisementRepo.UpdateAsync(x => x.ID == model.ID, advertisement, oldentity);
                    }
                    else
                    {
                        model.CreateTime = model.UpdateTime = DateTime.Now;
                        model.CreatorID = model.UpdatorID = Identity.CMSUser.ID;
                        model.Creator = model.Updator = Identity.CMSUser.Name;

                        model.Status = Status.Normal;
                        //保存新增数据
                        await appAdvertisementRepo.InsertAsync(model);
                    }
                    flag = true;
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = flag, err = ex.Message });
            }

            return Json(new { success = flag });
        }


        /// <summary>
        /// 修改规则状态（-1为删除状态值）
        /// </summary>
        /// <param name="userID"></param>
        /// <param name="status"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionList.GroupAPPAdvertisementEdit)]
        public async Task<JsonResult> ChangeDeleteStatus_Group(int ID)
        {
            bool success = false;
            string err = "错误，操作失败！";

            var obj = await appAdvertisementRepo.GetAsync(x => x.ID == ID);

            if (obj != null)
            {
                await appAdvertisementRepo.FindOneAndUpdateAsync(x => x.ID == obj.ID, u => u.Set(x => x.Status, Status.Deleted).Set(x => x.UpdateTime, DateTime.Now).Set(x => x.UpdatorID, Identity.CMSUser.ID).Set(x => x.Updator, Identity.CMSUser.Name), obj.MallID, Identity.CMSUser.ID, Identity.CMSUser.Name);
                success = true;
            }
            return Json(new { success = success, err = err });
        }

        /// <summary>
        /// 修改规则状态
        /// </summary>
        /// <param name="userID"></param>
        /// <param name="status"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionList.GroupAPPAdvertisementEdit)]
        public async Task<JsonResult> ChangeEnabledStatus_Group(int ID)
        {
            bool success = false;
            string err = "错误，操作失败！";

            var obj = await appAdvertisementRepo.GetAsync(x => x.ID == ID);

            if (obj != null)
            {
                await appAdvertisementRepo.FindOneAndUpdateAsync(x => x.ID == obj.ID, u => u.Set(x => x.Status, Status.Normal).Set(x => x.UpdateTime, DateTime.Now).Set(x => x.UpdatorID, Identity.CMSUser.ID).Set(x => x.Updator, Identity.CMSUser.Name), obj.MallID, Identity.CMSUser.ID, Identity.CMSUser.Name);
                success = true;
            }
            return Json(new { success = success, err = err });
        }

        /// <summary>
        /// 修改规则状态
        /// </summary>
        /// <param name="userID"></param>
        /// <param name="status"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionList.GroupAPPAdvertisementEdit)]
        public async Task<JsonResult> ChangeDisabledStatus_Group(int ID)
        {
            bool success = false;
            string err = "错误，操作失败！";

            var obj = await appAdvertisementRepo.GetAsync(x => x.ID == ID);

            if (obj != null)
            {
                await appAdvertisementRepo.FindOneAndUpdateAsync(x => x.ID == obj.ID, u => u.Set(x => x.Status, Status.Freezed).Set(x => x.UpdateTime, DateTime.Now).Set(x => x.UpdatorID, Identity.CMSUser.ID).Set(x => x.Updator, Identity.CMSUser.Name), obj.MallID, Identity.CMSUser.ID, Identity.CMSUser.Name);
                success = true;
            }
            return Json(new { success = success, err = err });
        }
        #endregion
    }
}