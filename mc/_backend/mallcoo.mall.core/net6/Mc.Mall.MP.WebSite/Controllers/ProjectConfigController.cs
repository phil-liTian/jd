using Mc.Mall.Entity;
using Mc.Mall.Enum;
using Mc.Mall.MP.Repository;
using Mc.Mall.MP.WebSite.Filters;
using Mc.Mall.MP.WebSite.Util;
using MongoDB.Bson;

using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using Microsoft.AspNetCore.Mvc;
using Mc.Mall.MP.Repository.Group;
using MongoDB.Driver;
using Mc.Mall.MP.WebSite.Models;
using Mc.Mall.ViewModel;
using System.Text.RegularExpressions;
using Mc.ClientUser.Entity;
using MallCoo.Framework.MongoDB;

namespace Mc.Mall.MP.WebSite.Controllers
{
    public class ProjectConfigController : BaseController
    {
        private static MallRepo mallRepo = RepositoryContainer.Resolve<MallRepo>();
        private static ProjectConfigRepo projectConfigRepo = RepositoryContainer.Resolve<ProjectConfigRepo>();
        private static AppInfoRepo appinfoRepo = RepositoryContainer.Resolve<AppInfoRepo>();
        private static ProjectAppRepo projectAppRepo = RepositoryContainer.Resolve<ProjectAppRepo>();
        private static AppVersionRepo appVersionRepo = RepositoryContainer.Resolve<AppVersionRepo>();
        private static MallConfigRepo mallConfigRepo = RepositoryContainer.Resolve<MallConfigRepo>();
        private static MallCardSettingRepo mallCardSettingRepo = RepositoryContainer.Resolve<MallCardSettingRepo>();
        private static UserBusinessPoolRepo userBusinessPoolRepo = RepositoryContainer.Resolve<UserBusinessPoolRepo>();

        private static MallGroupRepo mallGroupRepo = RepositoryContainer.Resolve<MallGroupRepo>();
        private static MallSubGroupRepo mallSubGroupRepo = RepositoryContainer.Resolve<MallSubGroupRepo>();

        #region 集团商场配置
        /// <summary>
        /// 集团商场配置
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.ProjectConfigList)]
        public async Task<ActionResult> ProjectConfigList()
        {
            ViewBag.mallList = await mallRepo.GetListAsync(x => x.Status == Mc.Mall.Enum.Status.Normal, null, t => t.ID, SortType.Ascending);
            return View();
        }

        [CheckPermission(PermissionList.ProjectConfigList)]
        public async Task<ActionResult> ProjectConfigListView(long? mallID, string name, string jsFunc, int pageIndex = 1, int pageSize = 0)
        {
            var list = await projectConfigRepo.GetList(mallID, name, pageIndex, pageSize);
            if (list?.Count > 0)
            {
                var pcIDList = list.Select(t => t.ID).ToList();
                var mallGroupList = await mallGroupRepo.GetListAsync(t => pcIDList.Contains(t.ProjectConfigID) && t.Status == Status.Normal);
                ViewBag.MallGroupList = mallGroupList;
            }
            ViewBag.list = list;
            long count = await projectConfigRepo.GetCount(mallID, name);
            ViewBag.pager = new Util.Pager().GetJumperForAjax(pageIndex, pageSize, (int)count, jsFunc + "({0})");
            var malllist = await mallRepo.GetListAsync(x => x.Status == Mc.Mall.Enum.Status.Normal, null);
            ViewBag.mallDic = malllist != null ? malllist.ToDictionary(p => p.ID) : null;
            return View();
        }

        [CheckPermission(PermissionList.ProjectConfigEdit)]
        public async Task<ActionResult> ProjectConfigEdit2(long id)
        {

            var projectConfig = await projectConfigRepo.GetAsync(x => x.ID == id);
            ViewBag.projectconfig = projectConfig;
            ViewBag.mallgroup = await mallGroupRepo.GetMallGroup(projectConfig);
            ViewBag.mallList = await mallRepo.GetListAsync(x => x.Status == Mc.Mall.Enum.Status.Normal, null, t => t.ID, SortType.Ascending);
            return View();
        }


        [CheckPermission(PermissionList.ProjectConfigEdit)]
        public async Task<ActionResult> ProjectConfigEdit(long id)
        {
            var projectConfig = await projectConfigRepo.GetAsync(x => x.ID == id);
            ViewBag.projectconfig = projectConfig;
            var mallGroup = await mallGroupRepo.GetMallGroup(projectConfig);
            ViewBag.mallgroup = mallGroup;
            var mallList = await mallRepo.GetListAsync(x => (x.GroupID == null || x.GroupID == 0 || x.GroupID == mallGroup.ID)
                                                                && x.Status != Mc.Mall.Enum.Status.Deleted,
                sortExp: t => t.ID, sortType: SortType.Ascending);

            ViewBag.mallList = mallList ?? new List<Entity.Mall>();

            var mallSubGrouplist = await mallSubGroupRepo.GetListAsync(g => g.GroupID == mallGroup.ID && g.Status != Status.Deleted,
                sortExp: t => t.ID, sortType: SortType.Descending);
            ViewBag.mallSubGroupList = mallSubGrouplist ?? new List<MallSubGroup>();
            return View();
        }
        #region 20201201集团项目业务池
        [CheckPermission(PermissionList.ProjectConfigEdit)]
        public async Task<ActionResult> ProjectConfigEditV2(long? gId)
        {
            if (gId.HasValue)
            {
                var mallGroup = await mallGroupRepo.GetAsync(x => x.ID == gId.Value);
                ViewBag.mallGroup = mallGroup;
            }
            return View();
        }
        [CheckPermission(PermissionList.GroupBusinessPoolList)]
        public ActionResult GroupBusinessPoolList(long gId)
        {
            ViewBag.GroupID = gId;
            return View();
        }
        [CheckPermission(PermissionList.GroupBusinessPoolEdit)]
        public async Task<ActionResult> GroupBusinessPoolEdit(long gId, long? poolID)
        {
            var mallGroup = await mallGroupRepo.GetAsync(x => x.ID == gId);
            ViewBag.mallGroup = mallGroup;
            var mallList = await mallRepo.GetListAsync(x => (x.GroupID == null || x.GroupID == 0 || x.GroupID == gId)
                                                                && x.Status == Status.Normal,
                sortExp: t => t.ID, sortType: SortType.Ascending);
            ViewBag.mallList = mallList ?? new List<Entity.Mall>();
            if (poolID.HasValue)
            {
                var businessPool = await userBusinessPoolRepo.GetAsync(x => x.ID == poolID.Value);
                ViewBag.businessPool = businessPool;
            }
            return View();
        }
        [CheckPermission(PermissionList.GroupBusinessPoolList)]
        public async Task<ActionResult> GroupBusinessPoolListView(long gId, string jsFunc, int pageIndex = 1, int pageSize = 10)
        {
            var list = await userBusinessPoolRepo.GetList(gId, pageIndex, pageSize);
            ViewBag.list = list;
            long count = await userBusinessPoolRepo.GetCount(gId);
            ViewBag.pager = new Util.Pager().GetJumperForAjax(pageIndex, pageSize, (int)count, jsFunc + "({0})");
            var malllist = await mallRepo.GetListAsync(x => x.Status == Status.Normal, null);
            ViewBag.mallDic = malllist != null ? malllist.ToDictionary(p => p.ID) : null;
            ViewBag.GroupID = gId;
            return View();
        }
        [CheckPermission(PermissionList.GroupProjectList)]
        public ActionResult GroupProjectList(long gId)
        {
            ViewBag.GroupID = gId;
            return View();
        }
        [CheckPermission(PermissionList.GroupProjectList)]
        public async Task<ActionResult> GroupProjectListView(long gId, string jsFunc, int pageIndex = 1, int pageSize = 10)
        {
            var mallList = await mallRepo.GetListByGroupID(gId, pageIndex, pageSize);
            var userBusinessPoolList = await userBusinessPoolRepo.GetListAsync(x => x.GroupID == gId && x.Status == Status.Normal, includeFieldExp: t => new { t.ID, t.Name, t.BusinessType, t.IDList });
            List<GroupProjectResponse> groupProjectList = mallList.Select(x => new GroupProjectResponse
            {
                ID = x.ID,
                Name = x.Name,
                PrivateCRMMallID = x.PrivateCRMMallID,
                MainID = x.MainID,
                MemberPoolName = getBusinessPoolName(userBusinessPoolList, x.ID, 1),
                BonusPoolName = getBusinessPoolName(userBusinessPoolList, x.ID, 2)
            }).ToList();
            ViewBag.list = groupProjectList;
            long count = await mallRepo.GetCountByGroupID(gId);
            ViewBag.pager = new Util.Pager().GetJumperForAjax(pageIndex, pageSize, (int)count, jsFunc + "({0})");
            ViewBag.GroupID = gId;
            return View();
        }
        [CheckPermission(PermissionList.GroupProjectEdit)]
        public async Task<ActionResult> GroupProjectEdit(long gId, long? projectID)
        {
            var mallGroup = await mallGroupRepo.GetAsync(x => x.ID == gId);
            ViewBag.mallGroup = mallGroup;
            var allBusinessPoolList = await userBusinessPoolRepo.GetListAsync(x => x.GroupID == gId && x.Status == Status.Normal);
            if (projectID.HasValue)
            {
                var project = await mallRepo.GetAsync(x => x.ID == projectID.Value);
                if (project != null)
                    ViewBag.Project = new GroupProjectEditResponse
                    {
                        ID = project.ID,
                        Name = project.Name,
                        PrivateCRMMallID = project.PrivateCRMMallID,
                        MainID = project.MainID,
                        MemberBonusPoolID = getBusinessPoolID(allBusinessPoolList, project.ID, ClientUser.Enum.BusinessType.MemberBonusPool),
                        MemberPoolID = getBusinessPoolID(allBusinessPoolList, project.ID, ClientUser.Enum.BusinessType.MemberPool),
                        BonusPoolID = getBusinessPoolID(allBusinessPoolList, project.ID, ClientUser.Enum.BusinessType.BonusPool)
                    };
            }
            ViewBag.memberBonusPoolList = allBusinessPoolList.Where(x => x.BusinessType == ClientUser.Enum.BusinessType.MemberBonusPool).ToList();
            ViewBag.memberPoolList = allBusinessPoolList.Where(x => x.BusinessType == ClientUser.Enum.BusinessType.MemberPool).ToList();
            ViewBag.bonusPoolList = allBusinessPoolList.Where(x => x.BusinessType == ClientUser.Enum.BusinessType.BonusPool).ToList();
            var mallList = await mallRepo.GetListAsync(x => (x.GroupID == null || x.GroupID == 0 || x.GroupID == gId)
                                                                && x.Status == Status.Normal,
                sortExp: t => t.ID, sortType: SortType.Ascending);
            ViewBag.mallList = mallList ?? new List<Entity.Mall>();
            return View();
        }
        private long getBusinessPoolID(List<UserBusinessPool> businessPoolList, long projectID, ClientUser.Enum.BusinessType businessType)
        {
            long resultID = 0;
            var businessPool = businessPoolList.FirstOrDefault(x => x.IDList.Contains(projectID) && x.BusinessType == businessType);
            if (businessPool != null)
                resultID = businessPool.ID;
            return resultID;
        }
        private string getBusinessPoolName(List<UserBusinessPool> userBusinessPoolList, long projectId, int poolType)
        {
            var result = string.Empty;
            if (!userBusinessPoolList.Any())
                return result;
            switch (poolType)
            {
                //会员池
                case 1:
                    var userMemberPool = userBusinessPoolList.FirstOrDefault(x => x.IDList.Contains(projectId) && (x.BusinessType == ClientUser.Enum.BusinessType.MemberPool || x.BusinessType == ClientUser.Enum.BusinessType.MemberBonusPool));
                    if (userMemberPool != null)
                        result = userMemberPool.Name;
                    break;
                //积分池
                case 2:
                    var userBonusPool = userBusinessPoolList.FirstOrDefault(x => x.IDList.Contains(projectId) && (x.BusinessType == ClientUser.Enum.BusinessType.BonusPool || x.BusinessType == ClientUser.Enum.BusinessType.MemberBonusPool));
                    if (userBonusPool != null)
                        result = userBonusPool.Name;
                    break;
                default:
                    break;
            }
            return result;
        }
        [HttpPost]
        [CheckPermission(PermissionList.ProjectConfigEdit)]
        public async Task<JsonResult> UpdateProjectConfigMallGroup(ProjectMallGroupRequest req)
        {
            if (string.IsNullOrEmpty(req.GroupName))
            {
                return Json(new { success = false, err = "请输入集团名称" });
            }
            //if (req.CRMType == CRMType.UnKnown)
            //{
            //    return Json(new { success = false, err = "请选择集团CRM类型" });
            //}
            if (req.GroupID != 0)
            {
                var mallGroupObj = await mallGroupRepo.GetAsync(g => g.ID == req.GroupID && g.Status == Status.Normal);
                if (mallGroupObj == null)
                {
                    return Json(new { success = false, err = "参数输入错误，请重新输入" });
                }
                var projectConfig = await projectConfigRepo.GetAsync(g => g.ID == mallGroupObj.ProjectConfigID && g.Status != Status.Deleted);

                if (projectConfig == null)
                {
                    return Json(new { success = false, err = "参数输入错误，请重新输入" });
                }
                if (projectConfig.IDList != null && projectConfig.IDList.Count > 1 && req.ProjectType == 1)
                {
                    return Json(new { success = false, err = "参数输入错误，该集团下包含多个项目，不能设置为单项目集团" });
                }
                projectConfig.Name = req.GroupName;
                projectConfig.UpdatorID = Identity.CMSUser.ID;
                projectConfig.Updator = Identity.CMSUser.Name;
                projectConfig.UpdateTime = DateTime.Now;

                mallGroupObj.Name = req.GroupName;
                mallGroupObj.Desc = req.Desc;
                mallGroupObj.PrivateCRMGroupID = req.PrivateCRMGroupID;
                mallGroupObj.ProjectType = req.ProjectType;
                //mallGroupObj.CRMType = req.CRMType;
                //mallGroupObj.GroupBonusType = req.GroupBonusType;
                mallGroupObj.UpdatorID = Identity.CMSUser.ID;
                mallGroupObj.Updator = Identity.CMSUser.Name;
                mallGroupObj.UpdateTime = DateTime.Now;

                await mallGroupRepo.UpdateOneAsync(u => u.ID == mallGroupObj.ID, mallGroupObj);
                await projectConfigRepo.UpdateOneAsync(u => u.ID == projectConfig.ID, projectConfig);

                await mallSubGroupRepo.UpdateManyAsync(u => u.GroupID == mallGroupObj.ID && u.Status != Status.Deleted,
                    MallSubGroupRepo.Update.Set("GroupName", req.GroupName)
                        .Set("UpdatorID", Identity.CMSUser.ID)
                        .Set("Updator", Identity.CMSUser.Name)
                        .Set("UpdateTime", DateTime.Now));

                await mallRepo.UpdateManyAsync(u => u.GroupID == mallGroupObj.ID && u.Status != Status.Deleted,
                    MallRepo.Update.Set("GroupName", req.GroupName)
                        .Set("UpdatorID", Identity.CMSUser.ID)
                        .Set("Updator", Identity.CMSUser.Name)
                        .Set("UpdateTime", DateTime.Now));


                return Json(new { success = true, err = $"修改成功！" });
            }
            else
            {
                return Json(new { success = false, err = "参数输入错误，请重新输入" });
            }

        }
        [HttpPost]
        [CheckPermission(PermissionList.GroupBusinessPoolEdit)]
        public async Task<JsonResult> InsertUpdateGroupBusinessPool(GroupBusinessPoolRequest req)
        {
            #region 参数验证
            if (string.IsNullOrEmpty(req.Name))
            {
                return Json(new { success = false, err = "请输入业务池名称" });
            }
            var mallGroupObj = await mallGroupRepo.GetAsync(g => g.ID == req.GroupID && g.Status == Status.Normal);
            if (mallGroupObj == null)
            {
                return Json(new { success = false, err = "参数错误，集团不存在" });
            }
            var projectConfig = await projectConfigRepo.GetAsync(x => x.ID == mallGroupObj.ProjectConfigID && x.Status == Status.Normal);
            if (projectConfig == null)
            {
                return Json(new { success = false, err = "参数错误，集团项目关联不存在" });
            }
            if (req.IDList != null && req.IDList.Count > 0)
            {
                var item = req.IDList.FirstOrDefault(x => x == 0);
                req.IDList.Remove(item);

                if (mallGroupObj.ProjectType == 1)
                {
                    if (req.IDList.Count == 1)
                    {
                        if (projectConfig.IDList.Where(x => x != req.IDList.FirstOrDefault()).Count() > 0)
                            return Json(new { success = false, err = $"参数错误，集团【{mallGroupObj.Name}】为单项目集团，只能添加一个项目" });
                    }
                    if (req.IDList.Count > 1)
                    {
                        return Json(new { success = false, err = $"参数错误，集团【{mallGroupObj.Name}】为单项目集团，只能添加一个项目" });
                    }

                }
            }
            var allBusinessPoolList = await userBusinessPoolRepo.GetListAsync(x => x.Status == Status.Normal);
            var businessPoolList = allBusinessPoolList.Where(x => x.GroupID == req.GroupID).ToList();
            //CRM类型为"云单商场"、"云集团版2.0"、"私有化CRM2.0"、"第三方CRM"的，业务池类型只能是 会员积分池
            if (mallGroupObj.CRMType != CRMType.PrivateGroupCRM3 && req.BusinessType != ClientUser.Enum.BusinessType.MemberBonusPool)
            {
                return Json(new { success = false, err = "参数错误，该集团CRM类型的业务池必须为会员积分池" });
            }
            //CRM类型为“私有化CRM3.0”的
            if (mallGroupObj.CRMType == CRMType.PrivateGroupCRM3)
            {
                //"全集团会员积分通”的，业务池类型只能选择“会员积分池”，且一个集团下只能创建一个业务池
                if (mallGroupObj.GroupBonusType == GroupBonusType.AllGroupBonus)
                {
                    if (req.BusinessType != ClientUser.Enum.BusinessType.MemberBonusPool)
                    {
                        return Json(new { success = false, err = "参数错误，该集团CRM类型的业务池必须为会员积分池" });
                    }
                    var isExsit = false;
                    if (req.BusinessPoolID > 0)
                    {
                        isExsit = businessPoolList.FirstOrDefault(x => x.ID != req.BusinessPoolID) != null;
                    }
                    else
                    {
                        isExsit = (businessPoolList != null || businessPoolList.Count > 0);
                    }
                    if (isExsit)
                    {
                        return Json(new { success = false, err = "参数错误，该集团CRM类型的业务池已存在，只能创建一个" });
                    }
                }
                //"每个项目单独会员积分体系”的，业务池类型只能选择“会员积分池”，且一个业务池下只能有一个项目
                if (mallGroupObj.GroupBonusType == GroupBonusType.SingleGroupBonus)
                {
                    if (req.BusinessType != ClientUser.Enum.BusinessType.MemberBonusPool)
                    {
                        return Json(new { success = false, err = "参数错误，该集团CRM类型的业务池必须为会员积分池" });
                    }
                    if (req.IDList != null && req.IDList.Count > 1)
                    {
                        return Json(new { success = false, err = "参数错误，该集团CRM类型的业务池下只能有一个项目" });
                    }
                }
            }
            if (req.IDList != null && req.IDList.Count > 0)
            {
                if (req.BusinessType == ClientUser.Enum.BusinessType.MemberPool || req.BusinessType == ClientUser.Enum.BusinessType.MemberBonusPool)
                {
                    var memberBusinessPoolList = allBusinessPoolList.Where(x => x.BusinessType == ClientUser.Enum.BusinessType.MemberPool || x.BusinessType == ClientUser.Enum.BusinessType.MemberBonusPool).ToList();
                    var isExsit = false;
                    var exsitPool = new UserBusinessPool();
                    if (req.BusinessPoolID > 0)
                    {
                        exsitPool = memberBusinessPoolList.FirstOrDefault(x => x.ID != req.BusinessPoolID && IsExceptList(x.IDList, req.IDList));
                        isExsit = (exsitPool != null);
                    }
                    else
                    {
                        exsitPool = memberBusinessPoolList.FirstOrDefault(x => IsExceptList(x.IDList, req.IDList));
                        isExsit = (exsitPool != null);
                    }
                    if (isExsit)
                    {
                        return Json(new { success = false, err = $"参数错误，会员池{exsitPool.Name}中已包含该项目" });
                    }
                }
                if (req.BusinessType == ClientUser.Enum.BusinessType.BonusPool || req.BusinessType == ClientUser.Enum.BusinessType.MemberBonusPool)
                {
                    var bonusBusinessPoolList = allBusinessPoolList.Where(x => x.BusinessType == ClientUser.Enum.BusinessType.BonusPool || x.BusinessType == ClientUser.Enum.BusinessType.MemberBonusPool).ToList();
                    var isExsit = false;
                    var exsitPool = new UserBusinessPool();
                    if (req.BusinessPoolID > 0)
                    {
                        exsitPool = bonusBusinessPoolList.FirstOrDefault(x => x.ID != req.BusinessPoolID && IsExceptList(x.IDList, req.IDList));
                        isExsit = exsitPool != null;
                    }
                    else
                    {
                        exsitPool = bonusBusinessPoolList.FirstOrDefault(x => IsExceptList(x.IDList, req.IDList));
                        isExsit = exsitPool != null;
                    }
                    if (isExsit)
                    {
                        return Json(new { success = false, err = $"参数错误，积分池{exsitPool.Name}中已包含该项目" });
                    }
                }
            }
            #endregion

            var resutMsg = string.Empty;
            var mallSubGroupID = 0L;
            var mallSubGroupName = string.Empty;
            if (req.BusinessPoolID > 0)
            {
                var businessPool = await userBusinessPoolRepo.GetAsync(x => x.ID == req.BusinessPoolID && x.Status == Status.Normal);
                if (businessPool == null)
                {
                    return Json(new { success = false, err = "参数错误，业务池不存在" });
                }
                businessPool.Name = req.Name;
                businessPool.BusinessType = req.BusinessType;
                businessPool.PrivateCRMBusinessPoolID = req.PrivateCRMBusinessPoolID;
                businessPool.IDList = req.IDList;
                businessPool.UpdatorID = Identity.CMSUser.ID;
                businessPool.Updator = Identity.CMSUser.Name;
                businessPool.UpdateTime = DateTime.Now;
                await userBusinessPoolRepo.UpdateOneAsync(u => u.ID == businessPool.ID, businessPool);

                var mallSubGroup = await mallSubGroupRepo.GetAsync(x => x.BusinessPoolID == businessPool.ID && x.Status != Status.Deleted);
                if (mallSubGroup != null)
                {
                    mallSubGroupID = mallSubGroup.ID;
                    mallSubGroupName = businessPool.Name;

                    mallSubGroup.Name = businessPool.Name;
                    mallSubGroup.UpdatorID = Identity.CMSUser.ID;
                    mallSubGroup.Updator = Identity.CMSUser.Name;
                    mallSubGroup.UpdateTime = DateTime.Now;
                    await mallSubGroupRepo.FindOneAndUpdateAsync(x => x.ID == mallSubGroup.ID, mallSubGroup);
                }
                resutMsg = "修改成功！";
            }
            else
            {
                var businessPool = new UserBusinessPool
                {
                    Name = req.Name,
                    GroupID = req.GroupID,
                    BusinessType = req.BusinessType,
                    PrivateCRMBusinessPoolID = req.PrivateCRMBusinessPoolID,
                    IDList = req.IDList,
                    Status = Status.Normal,
                    CreatorID = Identity.CMSUser.ID,
                    Creator = Identity.CMSUser.Name,
                    CreateTime = DateTime.Now
                };
                await userBusinessPoolRepo.InsertAsync(businessPool);

                if (businessPool.BusinessType == ClientUser.Enum.BusinessType.MemberPool || businessPool.BusinessType == ClientUser.Enum.BusinessType.MemberBonusPool)
                {
                    var mallSubGroup = new MallSubGroup
                    {
                        GroupID = mallGroupObj.ID,
                        GroupName = mallGroupObj.Name,
                        Name = businessPool.Name,
                        ProjectConfigID = projectConfig.ID,
                        BusinessPoolID = businessPool.ID,
                        CreatorID = Identity.CMSUser.ID,
                        Creator = Identity.CMSUser.Name,
                    };
                    await mallSubGroupRepo.InsertAsync(mallSubGroup);
                    mallSubGroupID = mallSubGroup.ID;
                    mallSubGroupName = mallSubGroup.Name;
                }
                resutMsg = "添加成功！";
            }
            if (req.IDList != null && req.IDList.Count > 0)
            {
                await mallRepo.UpdateManyAsync(x => req.IDList.Contains(x.ID) && x.Status == Status.Normal,
                     MallRepo.Update.Set("GroupID", req.GroupID)
                         .Set(x => x.SubGroupID, mallSubGroupID)
                         .Set(x => x.SubGroupName, mallSubGroupName)
                         .Set("UpdatorID", Identity.CMSUser.ID)
                         .Set("Updator", Identity.CMSUser.Name)
                         .Set("UpdateTime", DateTime.Now));


                var newIDList = exceptList(projectConfig.IDList, req.IDList);
                if (newIDList.Any())
                {
                    projectConfig.IDList.AddRange(newIDList);
                    await projectConfigRepo.FindOneAndUpdateAsync(u => u.ID == projectConfig.ID,
                            ProjectConfigRepo.Update.Set("IDList", projectConfig.IDList)
                             .Set("UpdatorID", Identity.CMSUser.ID)
                             .Set("Updator", Identity.CMSUser.Name)
                             .Set("UpdateTime", DateTime.Now));

                }
            }
            return Json(new { success = true, err = resutMsg });
        }
        private List<long> exceptList(List<long> list1, List<long> list2)
        {
            var result = new List<long>();
            if (list2.Any())
            {
                foreach (var id in list2)
                {
                    if (!list1.Contains(id))
                        result.Add(id);
                }
            }
            return result;
        }
        private bool IsExceptList(List<long> list1, List<long> list2)
        {
            var count = list1.Count;
            var exceptCount = list1.Except(list2).Count();
            if (exceptCount < count)
                return true;
            else return false;
        }
        [HttpPost]
        [CheckPermission(PermissionList.GroupProjectEdit)]
        public async Task<JsonResult> InsertUpdateGroupProject(GroupProjectRequest req)
        {
            #region 参数验证
            var mallGroupObj = await mallGroupRepo.GetAsync(g => g.ID == req.GroupID && g.Status == Status.Normal);
            if (mallGroupObj == null)
            {
                return Json(new { success = false, err = "参数错误，集团不存在" });
            }
            var projectConfig = await projectConfigRepo.GetAsync(x => x.ID == mallGroupObj.ProjectConfigID && x.Status == Status.Normal);
            if (projectConfig == null)
            {
                return Json(new { success = false, err = "参数错误，集团项目关联不存在" });
            }
            if (mallGroupObj.ProjectType == 1 && projectConfig.IDList.Where(x => x != req.ProjectID).Count() > 0)
            {
                return Json(new { success = false, err = $"参数错误，集团【{mallGroupObj.Name}】为单项目集团，只能添加一个项目" });
            }
            var project = await mallRepo.GetAsync(x => x.ID == req.ProjectID && x.Status == Status.Normal);
            if (project == null)
            {
                return Json(new { success = false, err = "参数错误，请选择项目" });
            }
            var allUserBusinessPool = await userBusinessPoolRepo.GetListAsync(x => x.Status == Status.Normal);
            UserBusinessPool bonusPool = new UserBusinessPool();
            UserBusinessPool memberPool = new UserBusinessPool();
            UserBusinessPool memberBonusPool = new UserBusinessPool();
            var mallSubGroupID = 0L;
            var mallSubGroupName = string.Empty;
            if (req.BonusPoolID > 0)
            {
                bonusPool = allUserBusinessPool.FirstOrDefault(x => x.ID == req.BonusPoolID && x.BusinessType == ClientUser.Enum.BusinessType.BonusPool);
                if (bonusPool == null)
                    return Json(new { success = false, err = "参数错误，积分池不存在" });
            }
            if (req.MemberPoolID > 0)
            {
                memberPool = allUserBusinessPool.FirstOrDefault(x => x.ID == req.MemberPoolID && x.BusinessType == ClientUser.Enum.BusinessType.MemberPool);
                if (memberPool == null)
                    return Json(new { success = false, err = "参数错误，会员池不存在" });
                var mallSubGroup = await mallSubGroupRepo.GetAsync(x => x.BusinessPoolID == memberPool.ID && x.Status != Status.Deleted);
                mallSubGroupID = mallSubGroup == null ? 0L : mallSubGroup.ID;
                mallSubGroupName = mallSubGroup == null ? string.Empty : mallSubGroup.Name;
            }
            if (req.MemberBonusPoolID > 0)
            {
                memberBonusPool = allUserBusinessPool.FirstOrDefault(x => x.ID == req.MemberBonusPoolID && x.BusinessType == ClientUser.Enum.BusinessType.MemberBonusPool);
                if (memberBonusPool == null)
                    return Json(new { success = false, err = "参数错误，会员积分池不存在" });
                var mallSubGroup = await mallSubGroupRepo.GetAsync(x => x.BusinessPoolID == memberBonusPool.ID && x.Status != Status.Deleted);
                mallSubGroupID = mallSubGroup == null ? 0L : mallSubGroup.ID;
                mallSubGroupName = mallSubGroup == null ? string.Empty : mallSubGroup.Name;
            }
            if (!string.IsNullOrEmpty(req.MainID))
            {
                var mainDataCenterProject = await mallRepo.GetAsync(x => x.ID != req.ProjectID && x.GroupID == req.GroupID && x.MainID == req.MainID && x.Status == Status.Normal);
                if (mainDataCenterProject != null)
                {
                    return Json(new { success = false, err = "参数错误，该集团下已存在主数据系统项目ID" });
                }
            }
            if (mallGroupObj.CRMType != CRMType.PrivateGroupCRM3 && mallGroupObj.GroupBonusType != GroupBonusType.PartGroupBonus)
            {
                if (req.MemberPoolID > 0 || req.BonusPoolID > 0)
                    return Json(new { success = false, err = "参数错误，该集团CRM类型下的项目只能选择会员积分池" });
            }
            else
            {
                if (req.MemberBonusPoolID > 0)
                {
                    if (req.MemberPoolID > 0 || req.BonusPoolID > 0)
                        return Json(new { success = false, err = "参数错误，该集团CRM类型下的项目只能选择会员积分池或会员池、积分池" });
                }
            }

            //"每个项目单独会员积分体系”的，业务池类型只能选择“会员积分池”，且一个业务池下只能有一个项目
            if (mallGroupObj.CRMType == CRMType.PrivateGroupCRM3 && mallGroupObj.GroupBonusType == GroupBonusType.SingleGroupBonus && req.MemberBonusPoolID > 0)
            {
                var projectIds = memberBonusPool.IDList.Where(x => x != req.ProjectID).ToList();
                if (projectIds.Count > 0)
                {
                    return Json(new { success = false, err = "参数错误，该集团CRM类型的业务池下只能有一个项目" });
                }
            }
            #endregion
            //维护项目
            project.GroupID = req.GroupID;
            project.SubGroupID = mallSubGroupID;
            project.SubGroupName = mallSubGroupName;
            project.PrivateCRMMallID = req.PrivateCRMMallID;
            project.MainID = req.MainID;
            project.UpdatorID = Identity.CMSUser.ID;
            project.Updator = Identity.CMSUser.Name;
            project.UpdateTime = DateTime.Now;
            await mallRepo.FindOneAndUpdateAsync(x => x.ID == req.ProjectID, project);
            //维护集团项目关联
            if (!projectConfig.IDList.Contains(req.ProjectID))
            {
                projectConfig.IDList.Add(req.ProjectID);
                await projectConfigRepo.FindOneAndUpdateAsync(u => u.ID == projectConfig.ID,
                             ProjectConfigRepo.Update.Set("IDList", projectConfig.IDList)
                              .Set("UpdatorID", Identity.CMSUser.ID)
                              .Set("Updator", Identity.CMSUser.Name)
                              .Set("UpdateTime", DateTime.Now));
            }
            //List<UserBusinessPool> updateList = new List<UserBusinessPool>();

            List<UserBusinessPool> updateList = getUpdateBusinessPoolList(allUserBusinessPool, req);
            if (updateList.Any())
            {
                foreach (var item in updateList)
                {
                    await userBusinessPoolRepo.FindOneAndUpdateAsync(u => u.ID == item.ID,
                              UserBusinessPoolRepo.Update.Set("IDList", item.IDList)
                               .Set("UpdatorID", Identity.CMSUser.ID)
                               .Set("Updator", Identity.CMSUser.Name)
                               .Set("UpdateTime", DateTime.Now));
                }
            }
            return Json(new { success = true, err = "保存成功!" });
        }
        private List<UserBusinessPool> getUpdateBusinessPoolList(List<UserBusinessPool> allUserBusinessPool, GroupProjectRequest req)
        {
            long projectID = req.ProjectID;
            long poolID = 0;
            List<UserBusinessPool> updateList = new List<UserBusinessPool>();
            List<ClientUser.Enum.BusinessType> businessTypeList = new List<ClientUser.Enum.BusinessType>();
            businessTypeList.Add(ClientUser.Enum.BusinessType.MemberBonusPool);
            businessTypeList.Add(ClientUser.Enum.BusinessType.MemberPool);
            businessTypeList.Add(ClientUser.Enum.BusinessType.BonusPool);
            foreach (var businessType in businessTypeList)
            {
                if (businessType == ClientUser.Enum.BusinessType.MemberBonusPool)
                    poolID = req.MemberBonusPoolID;
                if (businessType == ClientUser.Enum.BusinessType.MemberPool)
                    poolID = req.MemberPoolID;
                if (businessType == ClientUser.Enum.BusinessType.BonusPool)
                    poolID = req.BonusPoolID;
                var oldPool = allUserBusinessPool.FirstOrDefault(x => x.IDList.Contains(projectID) && x.BusinessType == businessType);
                if (oldPool == null || (oldPool != null && oldPool.ID != poolID))
                {
                    var newPool = allUserBusinessPool.FirstOrDefault(x => x.ID == poolID && x.BusinessType == businessType);
                    if (newPool != null)
                    {
                        newPool.IDList.Add(projectID);
                        updateList.Add(newPool);
                    }
                    if (oldPool != null)
                    {
                        oldPool.IDList.Remove(projectID);
                        updateList.Add(oldPool);
                    }
                }
            }
            return updateList;
        }
        [CheckPermission(PermissionList.GroupProjectEdit)]
        public async Task<JsonResult> RemoveGroupProject(long groupID, long projectID)
        {
            var mallGroupObj = await mallGroupRepo.GetAsync(g => g.ID == groupID && g.Status == Status.Normal);
            if (mallGroupObj == null)
            {
                return Json(new { success = false, err = "参数错误，集团不存在" });
            }
            var projectConfig = await projectConfigRepo.GetAsync(x => x.ID == mallGroupObj.ProjectConfigID && x.Status == Status.Normal);
            if (projectConfig == null)
            {
                return Json(new { success = false, err = "参数错误，集团项目关联不存在" });
            }
            var project = await mallRepo.GetAsync(x => x.ID == projectID && x.Status == Status.Normal);
            if (project == null)
            {
                return Json(new { success = false, err = "参数错误，请选择项目" });
            }
            //移除会员积分池中的项目
            var businessPoolList = await userBusinessPoolRepo.GetListAsync(x => x.GroupID == groupID && x.IDList.Contains(projectID) && x.Status == Status.Normal);
            if (businessPoolList.Any())
            {
                foreach (var item in businessPoolList)
                {
                    item.IDList.Remove(projectID);
                    await userBusinessPoolRepo.FindOneAndUpdateAsync(x => x.ID == item.ID, UserBusinessPoolRepo.Update.Set("IDList", item.IDList)
                               .Set("UpdatorID", Identity.CMSUser.ID)
                               .Set("Updator", Identity.CMSUser.Name)
                               .Set("UpdateTime", DateTime.Now));
                }
            }
            //移除集团项目关联中的项目
            projectConfig.IDList.Remove(projectID);
            await projectConfigRepo.FindOneAndUpdateAsync(u => u.ID == projectConfig.ID,
                            ProjectConfigRepo.Update.Set("IDList", projectConfig.IDList)
                             .Set("UpdatorID", Identity.CMSUser.ID)
                             .Set("Updator", Identity.CMSUser.Name)
                             .Set("UpdateTime", DateTime.Now));
            //移除项目中的集团ID
            project.GroupID = 0;
            project.SubGroupID = 0;
            project.GroupName = "";
            project.SubGroupName = "";
            project.UpdatorID = Identity.CMSUser.ID;
            project.Updator = Identity.CMSUser.Name;
            project.UpdateTime = DateTime.Now;
            await mallRepo.FindOneAndUpdateAsync(x => x.ID == project.ID, project);
            return Json(new { success = true, err = $"移除成功！" });
        }
        #endregion


        [HttpPost]
        [CheckPermission(PermissionList.ProjectConfigEdit)]
        public async Task<JsonResult> InsertUpdateMallSubGroupAsync(InsertUpdateMallSubGroupRequest request)
        {
            if (string.IsNullOrEmpty(request.Name))
            {
                return Json(new { success = false, err = "请输入子集团名称" });
            }

            if (request.ID != 0)
            {
                var mallSubGroupObj = await mallSubGroupRepo.GetAsync(g => g.ID == request.ID && g.Status != Status.Deleted);
                if (mallSubGroupObj == null)
                {
                    return Json(new { success = false, err = "参数输入错误，请重新输入" });
                }
                var projectConfig = await projectConfigRepo.GetAsync(g => g.ID == mallSubGroupObj.ProjectConfigID && g.Status != Status.Deleted);
                if (projectConfig == null)
                {
                    return Json(new { success = false, err = "参数输入错误，请重新输入" });
                }

                List<Entity.Mall> listMall = new List<Entity.Mall>();

                if (request.MallIDList?.Count > 0)
                {
                    listMall = await mallRepo.GetListAsync(g => request.MallIDList.Contains(g.ID) && g.SubGroupID != request.ID && g.SubGroupID != null && g.SubGroupID != 0, includeFieldExp: p => new { p.ID, p.Name });
                }
                if (listMall?.Count > 0)
                {
                    return Json(new { success = false, err = $"商场“{ string.Join(",", listMall.Select(s => s.Name).ToArray())} ”已存在其他的子集团中" });
                }

                mallSubGroupObj.Name = request.Name;
                mallSubGroupObj.UpdateTime = DateTime.Now;
                mallSubGroupObj.Updator = Identity.CMSUser.Name;
                mallSubGroupObj.UpdatorID = Identity.CMSUser.ID;
                await mallSubGroupRepo.InsertUpdateAsync(mallSubGroupObj, request.MallIDList);
                return Json(new { success = true, err = $"修改成功！" });
            }
            else
            {
                var projectConfig = await projectConfigRepo.GetAsync(g => g.ID == request.ProjectConfigID && g.Status != Status.Deleted);
                if (projectConfig == null)
                {
                    return Json(new { success = false, err = "参数输入错误，请重新输入" });
                }

                var listMall = await mallRepo.GetListAsync(g => request.MallIDList.Contains(g.ID) && g.SubGroupID != null && g.SubGroupID != 0, includeFieldExp: p => new { p.ID, p.Name });
                if (listMall?.Count > 0)
                {
                    return Json(new { success = false, err = $"商场“{string.Join(",", listMall.Select(s => s.Name).ToArray())} ”已存在其他的子集团中" });
                }

                DateTime dt = DateTime.Now;

                var objmallGroup = await mallGroupRepo.GetAsync(g => g.ProjectConfigID == projectConfig.ID && g.Status != Status.Deleted);
                if (objmallGroup == null) return Json(new { success = false, err = "参数输入错误，请重新输入" });
                Entity.MallSubGroup mallSubGroupObj = new MallSubGroup
                {
                    Name = request.Name,
                    UpdateTime = dt,
                    Updator = Identity.CMSUser.Name,
                    UpdatorID = Identity.CMSUser.ID,
                    CreatorID = Identity.CMSUser.ID,
                    Creator = Identity.CMSUser.Name,
                    CreateTime = dt,
                    Status = Status.Normal,
                    GroupID = objmallGroup.ID,
                    GroupName = objmallGroup.Name,
                    ProjectConfigID = projectConfig.ID
                };
                await mallSubGroupRepo.InsertUpdateAsync(mallSubGroupObj, request.MallIDList);
                
                return Json(new { success = true, err = $"添加成功！" });
            }

        }

        [HttpPost]
        [CheckPermission(PermissionList.ProjectConfigEdit)]
        public async Task<JsonResult> UpdateProjectConfigMallGroupNameAsync(long projectConfigID, string name)
        {
            if (string.IsNullOrEmpty(name))
            {
                return Json(new { success = false, err = "请输入集团名称" });
            }

            if (projectConfigID != 0)
            {
                var projectConfig = await projectConfigRepo.GetAsync(g => g.ID == projectConfigID && g.Status != Status.Deleted);
                var mallGroupObj = await mallGroupRepo.GetAsync(g => g.ProjectConfigID == projectConfig.ID && g.Status != Status.Deleted);
                if (projectConfig == null)
                {
                    return Json(new { success = false, err = "参数输入错误，请重新输入" });
                }
                if (mallGroupObj == null)
                {
                    return Json(new { success = false, err = "参数输入错误，请重新输入" });
                }

                projectConfig.Name = name;
                projectConfig.UpdatorID = Identity.CMSUser.ID;
                projectConfig.Updator = Identity.CMSUser.Name;
                projectConfig.UpdateTime = DateTime.Now;

                mallGroupObj.Name = name;
                mallGroupObj.UpdatorID = Identity.CMSUser.ID;
                mallGroupObj.Updator = Identity.CMSUser.Name;
                mallGroupObj.UpdateTime = DateTime.Now;

                await mallGroupRepo.UpdateOneAsync(u => u.ID == mallGroupObj.ID, mallGroupObj);
                await projectConfigRepo.UpdateOneAsync(u => u.ID == projectConfig.ID, projectConfig);

                await mallSubGroupRepo.UpdateManyAsync(u => u.GroupID == mallGroupObj.ID && u.Status != Status.Deleted,
                    MallSubGroupRepo.Update.Set("GroupName", name)
                        .Set("UpdatorID", Identity.CMSUser.ID)
                        .Set("Updator", Identity.CMSUser.Name)
                        .Set("UpdateTime", DateTime.Now));

                await mallRepo.UpdateManyAsync(u => u.GroupID == mallGroupObj.ID && u.Status != Status.Deleted,
                    MallRepo.Update.Set("GroupName", name)
                        .Set("UpdatorID", Identity.CMSUser.ID)
                        .Set("Updator", Identity.CMSUser.Name)
                        .Set("UpdateTime", DateTime.Now));


                return Json(new { success = true, err = $"修改成功！" });
            }
            else
            {
                return Json(new { success = false, err = "参数输入错误，请重新输入" });
            }

        }

        [HttpPost]
        [CheckPermission(PermissionList.ProjectConfigEdit)]
        public async Task<JsonResult> SubGroupDelete(long subGroupID, long projectConfigID)
        {
            if (subGroupID == 0 || projectConfigID == 0)
            {
                return Json(new { success = false, err = "参数输入错误，请重新输入" });
            }


            var Objmallsubgroup = await mallSubGroupRepo.GetAsync(g => g.ID == subGroupID && g.Status != Status.Deleted);
            if (Objmallsubgroup == null)
            {
                return Json(new { success = false, err = "参数输入错误，请重新输入" });
            }

            if (Objmallsubgroup.ProjectConfigID != projectConfigID)
            {
                return Json(new { success = false, err = "参数输入错误，请重新输入" });
            }

            await mallSubGroupRepo.LogDelete(subGroupID, Identity.CMSUser.Name, Identity.CMSUser.ID);
            return Json(new { success = true, err = $"删除成功！" });
        }

        [HttpPost]
        [CheckPermission(PermissionList.ProjectConfigEdit)]
        public async Task<JsonResult> DoSaveProjectConfig(string data)
        {
            bool success = false;
            string err = string.Empty;

            var mcc = JsonConvert.DeserializeObject<ProjectConfig>(data, settings);
            if (mcc != null)
            {
                List<long> dlist = new List<long>();
                if (mcc.IDList != null && mcc.IDList.Count > 0)
                {
                    dlist = mcc.IDList.Distinct().ToList();
                    if (dlist.Count != mcc.IDList.Count)
                    {
                        return Json(new { success = success, err = "商场配置重复！" });
                    }

                }
                if (mcc.ID > 0)
                {
                    //判断是否重复添加mall
                    var mallList = await mallRepo.GetListAsync(x => x.Status == Mc.Mall.Enum.Status.Normal);
                    for (int i = 0; i < mcc.IDList.Count; i++)
                    {
                        long mid = mcc.IDList[i];
                        var pclist = await projectConfigRepo.GetList(mallID: mid);
                        if (pclist != null && pclist.Count > 0)
                        {
                            var tempclist = pclist.Where(x => x.ID != mcc.ID).ToList();
                            if (tempclist != null && tempclist.Count > 0)
                            {
                                return Json(new { success = success, err = "商场“" + mallList.FirstOrDefault(x => x.ID == mid).Name + "”已在其它集团商场中配置！" });
                            }
                        }
                    }

                    var omcc = await projectConfigRepo.GetAsync(x => x.ID == mcc.ID);
                    if (omcc != null)
                    {
                        //设置mallconfig IsGroup
                        //设置mallcardsetting IsWXCreatUser
                        if (dlist.Count > 1)//集团商场
                        {
                            await mallConfigRepo.UpdateManyAsync(x => dlist.Contains(x.MallID), t => t.Set(x => x.IsGroup, true));
                            await mallCardSettingRepo.UpdateManyAsync(x => dlist.Contains(x.MallID), t => t.Set(x => x.IsWXCreatUser, false));

                            if (omcc.IDList != null && omcc.IDList.Count > 0)
                            {
                                var unrepeatlist = omcc.IDList.Where(x => !dlist.Contains(x)).ToList();//取出原来IDList中被移除的mallid，重新变为非集团商场
                                if (unrepeatlist != null && unrepeatlist.Count > 0)
                                {
                                    await mallConfigRepo.UpdateManyAsync(x => unrepeatlist.Contains(x.MallID), t => t.Set(x => x.IsGroup, false));
                                    //await mallCardSettingRepo.UpdateManyAsync(x => unrepeatlist.Contains(x.MallID), t => t.Set(x => x.IsWXCreatUser, true));
                                    for (int i = 0; i < unrepeatlist.Count; i++)//删除移除的mallid的projectid
                                    {
                                        long mid = unrepeatlist[i];
                                        await Mc.Common.Cache.CommonCache.Instance.DeleteAsync(mid, Common.Cache.CommonCache.CommonCacheEnum.ProjectID);
                                    }

                                }
                            }
                            for (int i = 0; i < dlist.Count; i++)
                            {
                                long mid = dlist[i];
                                //缓存配置到cache
                                List<StackExchange.Redis.HashEntry> hashFields = new List<StackExchange.Redis.HashEntry>();
                                hashFields.Add(new StackExchange.Redis.HashEntry(nameof(CacheEntity.UserCenterConfig_CE.IsWXCreatUser), false));
                                await Mc.ClientUser.Cache.UserCenterConfigCache.Instance.SetUserCenterConfig(mid, hashFields);

                                await Mc.Common.Cache.CommonCache.Instance.SetAsync(mid, Common.Cache.CommonCache.CommonCacheEnum.ProjectID, mcc.ID.ToString());

                                //var cacheET = new CacheEntity.MallCardSetting_CE()
                                //{
                                //    MallID = mid,
                                //    IsWXCreatUser = false
                                //};
                                //Cache.MallCardSettingCache.Instance.Set(cacheET);
                            }
                        }
                        else//非集团商场
                        {
                            List<long> templist = new List<long>();
                            if (omcc.IDList != null && omcc.IDList.Count > 0)
                            {
                                templist.AddRange(omcc.IDList);
                                for (int i = 0; i < omcc.IDList.Count; i++)
                                {
                                    long mid = omcc.IDList[i];
                                    await Mc.Common.Cache.CommonCache.Instance.DeleteAsync(mid, Common.Cache.CommonCache.CommonCacheEnum.ProjectID);
                                }
                            }
                            if (dlist != null && dlist.Count == 1)
                            {
                                templist.Add(dlist[0]);
                                await Mc.Common.Cache.CommonCache.Instance.SetAsync(dlist[0], Common.Cache.CommonCache.CommonCacheEnum.ProjectID, omcc.ID.ToString());
                            }
                            templist = templist.Distinct().ToList();
                            await mallConfigRepo.UpdateManyAsync(x => templist.Contains(x.MallID), t => t.Set(x => x.IsGroup, false));
                        }

                        var oldomcc = omcc.ToBsonDocument();
                        omcc.Updator = Identity.CMSUser.Name;
                        omcc.UpdatorID = Identity.CMSUser.ID;
                        omcc.UpdateTime = DateTime.Now;
                        omcc.Name = mcc.Name;
                        omcc.IDList = mcc.IDList;
                        omcc.IsGroupMember = mcc.IsGroupMember;
                        await projectConfigRepo.UpdateAsync(x => x.ID == omcc.ID, omcc, oldomcc);
                        var cacheStr = string.Join(",", omcc.IDList);

                        await Mc.Common.Cache.CommonCache.Instance.SetAsync(omcc.ID, Common.Cache.CommonCache.CommonCacheEnum.GetMidListByProjectConfig, cacheStr);

                        success = true;
                    }
                    else
                    {
                        return Json(new { success = success, err = "参数错误，不存在该数据！" });
                    }
                }
                else
                {
                    return Json(new { success = success, err = "参数错误，不存在该数据！" });
                }
            }
            else
            {
                return Json(new { success = success, err = "数据发生错误，请重试！" });
            }
            success = true;
            return Json(new { success = success, err = err });
        }

        /// <summary>
        /// 修改规则状态
        /// </summary>
        /// <param name="userID"></param>
        /// <param name="status"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionList.ProjectConfigEdit)]
        public async Task<JsonResult> ChangeDeleteStatus_PC(int ID)
        {
            bool success = false;
            string err = "错误，操作失败！";

            var obj = await projectConfigRepo.GetAsync(ID);

            if (obj != null)
            {
                await projectConfigRepo.FindOneAndUpdateAsync(x => x.ID == ID, ProjectConfigRepo.Update.Set("Status", Status.Deleted), 0, Identity.CMSUser.ID, Identity.CMSUser.Name);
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
        [CheckPermission(PermissionList.ProjectConfigEdit)]
        public async Task<JsonResult> ChangeEnabledStatus_PC(int ID)
        {
            bool success = false;
            string err = "错误，操作失败！";

            var obj = await projectConfigRepo.GetAsync(x => x.ID == ID);

            if (obj != null)
            {
                await projectConfigRepo.FindOneAndUpdateAsync(x => x.ID == obj.ID, u => u.Set(x => x.Status, Status.Normal).Set(x => x.UpdateTime, DateTime.Now).Set(x => x.UpdatorID, Identity.CMSUser.ID).Set(x => x.Updator, Identity.CMSUser.Name), 0, Identity.CMSUser.ID, Identity.CMSUser.Name);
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
        [CheckPermission(PermissionList.ProjectConfigEdit)]
        public async Task<JsonResult> ChangeDisabledStatus_PC(int ID)
        {
            bool success = false;
            string err = "错误，操作失败！";

            var obj = await projectConfigRepo.GetAsync(x => x.ID == ID);

            if (obj != null)
            {
                await projectConfigRepo.FindOneAndUpdateAsync(x => x.ID == obj.ID, u => u.Set(x => x.Status, Status.Freezed).Set(x => x.UpdateTime, DateTime.Now).Set(x => x.UpdatorID, Identity.CMSUser.ID).Set(x => x.Updator, Identity.CMSUser.Name), 0, Identity.CMSUser.ID, Identity.CMSUser.Name);
                success = true;
            }
            return Json(new { success = success, err = err });
        }
        #endregion

        #region APP配置
        /// <summary>
        /// APP配置
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.AppInfoList)]
        public async Task<ActionResult> AppInfoList()
        {
            return View();
        }

        [CheckPermission(PermissionList.AppInfoList)]
        public async Task<ActionResult> AppInfoListView(long? id, long? projectAppID, string jsFunc, int pageIndex = 1, int pageSize = 0)
        {
            var list = await appinfoRepo.GetList(id, projectAppID, pageIndex, pageSize);
            long count = await appinfoRepo.GetCount(id, projectAppID);
            ViewBag.pager = new Util.Pager().GetJumperForAjax(pageIndex, pageSize, (int)count, jsFunc + "({0})");

            return View(list);
        }

        [CheckPermission(PermissionList.AppInfoEdit)]
        public async Task<ActionResult> AppInfoEdit(long? id)
        {
            if (id.HasValue)
            {
                var appinfo = await appinfoRepo.GetAsync(x => x.ID == id.Value);
                ViewBag.appinfo = appinfo;
                if (appinfo.ApnsCerts != null && appinfo.ApnsCerts.Count > 0)
                {
                    for (int i = 0; i < appinfo.ApnsCerts.Count; i++)
                    {
                        var temp = appinfo.ApnsCerts[i];
                        List<string> strlist = new List<string>();
                        if (temp.CertBytes != null)
                        {
                            for (int j = 0; j < temp.CertBytes.Length; j++)
                            {
                                strlist.Add(temp.CertBytes[j].ToString());
                            }
                            var arr = string.Join(",", strlist);
                            var cer = "{\"IsSuccess\":true,\"fileContent\":[" + arr + "]}";
                            if (temp.ID == 1)
                            {
                                ViewBag.certificate1 = cer;
                            }
                            else if (temp.ID == 2)
                            {
                                ViewBag.certificate2 = cer;
                            }
                            else if (temp.ID == 3)
                            {
                                ViewBag.certificate3 = cer;
                            }
                            else if (temp.ID == 4)
                            {
                                ViewBag.certificate4 = cer;
                            }
                        }

                    }

                }
                //ViewBag.certificate = appinfo.Certificate;
            }
            ViewBag.projectapplist = await projectAppRepo.GetListAsync(x => x.Status == Enum.Status.Normal);
            return View();
        }

        [HttpPost]
        [CheckPermission(PermissionList.AppInfoEdit)]
        public async Task<JsonResult> DoSaveAppInfo(string data, string certificatelist, string certificate1, string certificate2, string certificate3, string certificate4)
        {
            bool success = false;
            string err = string.Empty;

            var mcc = JsonConvert.DeserializeObject<AppInfo>(data, settings);
            var apclist = JsonConvert.DeserializeObject<List<ApnsProviderConfig>>(certificatelist, settings);
            if (apclist != null)
            {
                apclist.ForEach(x =>
                {
                    if (x.ID == 1)
                    {
                        x.CertBytes = Certificate(certificate1);
                    }
                    else if (x.ID == 2)
                    {
                        x.CertBytes = Certificate(certificate2);
                    }
                    else if (x.ID == 3)
                    {
                        x.CertBytes = Certificate(certificate3);
                    }
                    else if (x.ID == 4)
                    {
                        x.CertBytes = Certificate(certificate4);
                    }
                });
            }

            if (mcc != null)
            {

                if (mcc.ID < 1)
                {
                    mcc.ApnsCerts = apclist;
                    mcc.Creator = Identity.CMSUser.Name;
                    mcc.CreatorID = Identity.CMSUser.ID;
                    mcc.Updator = Identity.CMSUser.Name;
                    mcc.UpdatorID = Identity.CMSUser.ID;
                    mcc.CreateTime = mcc.UpdateTime = DateTime.Now;
                    await appinfoRepo.InsertAsync(mcc);
                    success = true;
                }
                else
                {
                    var omcc = await appinfoRepo.GetAsync(x => x.ID == mcc.ID);
                    if (omcc != null)
                    {
                        var oldomcc = omcc.ToBsonDocument();
                        omcc.Name = mcc.Name;
                        omcc.OSType = mcc.OSType;
                        omcc.ProjectAppID = mcc.ProjectAppID;
                        omcc.PushKey = mcc.PushKey;
                        omcc.PushSecret = mcc.PushSecret;
                        omcc.ApnsCerts = apclist;
                        //if (!string.IsNullOrEmpty(certificate))
                        //{
                        //    string tem=certificate.Substring(33, certificate.Length -33-2);
                        //    string[] arr=tem.Split(',');
                        //    byte[] bytetemp= new byte[arr.Length];
                        //    for (int i = 0; i < arr.Length; i++)
                        //    {
                        //        bytetemp[i] = byte.Parse(arr[i]);
                        //    }
                        //    omcc.Certificate = bytetemp;
                        //}      
                        //omcc.IsDeveloper = mcc.IsDeveloper;
                        omcc.AppUrl = mcc.AppUrl;
                        omcc.UpdateDownloadUrl = mcc.UpdateDownloadUrl;
                        omcc.UpdateTime = DateTime.Now;
                        omcc.UpdatorID = Identity.CMSUser.ID;
                        omcc.Updator = Identity.CMSUser.Name;
                        await appinfoRepo.UpdateAsync(x => x.ID == omcc.ID, omcc, oldomcc);
                        success = true;
                    }
                    else
                    {
                        return Json(new { success = success, err = "参数错误，不存在该数据！" });
                    }
                }
            }
            else
            {
                return Json(new { success = success, err = "数据发生错误，请重试！" });
            }
            success = true;
            return Json(new { success = success, err = err });
        }

        private byte[] Certificate(string certificate)
        {
            if (!string.IsNullOrEmpty(certificate))
            {
                string tem = certificate.Substring(33, certificate.Length - 33 - 2);
                string[] arr = tem.Split(',');
                byte[] bytetemp = new byte[arr.Length];
                for (int i = 0; i < arr.Length; i++)
                {
                    bytetemp[i] = byte.Parse(arr[i]);
                }
                return bytetemp;
            }
            return null;
        }
        /// <summary>
        /// 修改规则状态
        /// </summary>
        /// <param name="userID"></param>
        /// <param name="status"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionList.AppInfoEdit)]
        public async Task<JsonResult> ChangeDeleteStatus_AI(int ID)
        {
            bool success = false;
            string err = "错误，操作失败！";

            var obj = await appinfoRepo.GetAsync(ID);

            if (obj != null)
            {
                await appinfoRepo.FindOneAndUpdateAsync(x => x.ID == ID, AppInfoRepo.Update.Set("Status", Status.Deleted), 0, Identity.CMSUser.ID, Identity.CMSUser.Name);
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
        [CheckPermission(PermissionList.AppInfoEdit)]
        public async Task<JsonResult> ChangeEnabledStatus_AI(int ID)
        {
            bool success = false;
            string err = "错误，操作失败！";

            var obj = await appinfoRepo.GetAsync(x => x.ID == ID);

            if (obj != null)
            {
                await appinfoRepo.FindOneAndUpdateAsync(x => x.ID == obj.ID, u => u.Set(x => x.Status, Status.Normal).Set(x => x.UpdateTime, DateTime.Now).Set(x => x.UpdatorID, Identity.CMSUser.ID).Set(x => x.Updator, Identity.CMSUser.Name), 0, Identity.CMSUser.ID, Identity.CMSUser.Name);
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
        [CheckPermission(PermissionList.AppInfoEdit)]
        public async Task<JsonResult> ChangeDisabledStatus_AI(int ID)
        {
            bool success = false;
            string err = "错误，操作失败！";

            var obj = await appinfoRepo.GetAsync(x => x.ID == ID);

            if (obj != null)
            {
                await appinfoRepo.FindOneAndUpdateAsync(x => x.ID == obj.ID, u => u.Set(x => x.Status, Status.Freezed).Set(x => x.UpdateTime, DateTime.Now).Set(x => x.UpdatorID, Identity.CMSUser.ID).Set(x => x.Updator, Identity.CMSUser.Name), 0, Identity.CMSUser.ID, Identity.CMSUser.Name);
                success = true;
            }
            return Json(new { success = success, err = err });
        }
        #endregion

        #region APP信息配置关联
        /// <summary>
        /// APP信息配置关联
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.ProjectAppList)]
        public async Task<ActionResult> ProjectAppList()
        {
            ViewBag.mallList = await mallRepo.GetListAsync(x => x.Status == Mc.Mall.Enum.Status.Normal, null, t => t.ID, SortType.Ascending);
            return View();
        }

        [CheckPermission(PermissionList.ProjectAppList)]
        public async Task<ActionResult> ProjectAppListView(long? mallID, string name, string jsFunc, int pageIndex = 1, int pageSize = 0)
        {
            ViewBag.list = await projectAppRepo.GetList(mallID, name, pageIndex, pageSize);
            long count = await projectAppRepo.GetCount(mallID, name);
            ViewBag.pager = new Util.Pager().GetJumperForAjax(pageIndex, pageSize, (int)count, jsFunc + "({0})");
            var malllist = await mallRepo.GetListAsync(x => x.Status == Mc.Mall.Enum.Status.Normal, null);
            ViewBag.mallDic = malllist != null ? malllist.ToDictionary(p => p.ID) : null;
            return View();
        }

        [CheckPermission(PermissionList.ProjectAppEdit)]
        public async Task<ActionResult> ProjectAppEdit(long? id)
        {
            if (id.HasValue)
            {
                ViewBag.projectapp = await projectAppRepo.GetAsync(x => x.ID == id);
            }
            ViewBag.projectconfiglist = await projectConfigRepo.GetListAsync(x => x.Status == Enum.Status.Normal, null, t => t.ID, SortType.Descending);
            ViewBag.mallList = await mallRepo.GetListAsync(x => x.Status == Mc.Mall.Enum.Status.Normal, null, t => t.ID, SortType.Ascending);
            return View();
        }

        [HttpPost]
        [CheckPermission(PermissionList.ProjectAppEdit)]
        public async Task<JsonResult> DoSaveProjectApp(string data)
        {
            bool success = false;
            string err = string.Empty;

            var mcc = JsonConvert.DeserializeObject<ProjectApp>(data, settings);
            if (mcc != null)
            {
                if (mcc.MallIDs != null && mcc.MallIDs.Count > 0)
                {
                    var dlist = mcc.MallIDs.Distinct().ToList();
                    if (dlist.Count != mcc.MallIDs.Count)
                    {
                        return Json(new { success = success, err = "商场配置重复！" });
                    }

                }
                if (mcc.ID < 1)
                {
                    mcc.Creator = Identity.CMSUser.Name;
                    mcc.CreatorID = Identity.CMSUser.ID;
                    mcc.Updator = Identity.CMSUser.Name;
                    mcc.UpdatorID = Identity.CMSUser.ID;
                    mcc.CreateTime = mcc.UpdateTime = DateTime.Now;
                    await projectAppRepo.InsertAsync(mcc);
                    success = true;
                }
                else
                {
                    var omcc = await projectAppRepo.GetAsync(x => x.ID == mcc.ID);
                    if (omcc != null)
                    {
                        var oldomcc = omcc.ToBsonDocument();

                        omcc.Name = mcc.Name;
                        omcc.ProjectConfigID = mcc.ProjectConfigID;
                        omcc.MallIDs = mcc.MallIDs;
                        omcc.Icon = mcc.Icon;
                        omcc.Title = mcc.Title;
                        omcc.Desc = mcc.Desc;
                        omcc.UpdateTime = DateTime.Now;
                        omcc.UpdatorID = Identity.CMSUser.ID;
                        omcc.Updator = Identity.CMSUser.Name;
                        await projectAppRepo.UpdateAsync(x => x.ID == omcc.ID, omcc, oldomcc);
                        success = true;
                    }
                    else
                    {
                        return Json(new { success = success, err = "参数错误，不存在该数据！" });
                    }
                }
            }
            else
            {
                return Json(new { success = success, err = "数据发生错误，请重试！" });
            }
            success = true;
            return Json(new { success = success, err = err });
        }

        /// <summary>
        /// 修改规则状态
        /// </summary>
        /// <param name="userID"></param>
        /// <param name="status"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionList.ProjectAppEdit)]
        public async Task<JsonResult> ChangeDeleteStatus_PA(int ID)
        {
            bool success = false;
            string err = "错误，操作失败！";

            var obj = await projectAppRepo.GetAsync(ID);

            if (obj != null)
            {
                await projectAppRepo.FindOneAndUpdateAsync(x => x.ID == ID, ProjectAppRepo.Update.Set("Status", Status.Deleted), 0, Identity.CMSUser.ID, Identity.CMSUser.Name);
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
        [CheckPermission(PermissionList.ProjectAppEdit)]
        public async Task<JsonResult> ChangeEnabledStatus_PA(int ID)
        {
            bool success = false;
            string err = "错误，操作失败！";

            var obj = await projectAppRepo.GetAsync(x => x.ID == ID);

            if (obj != null)
            {
                await projectAppRepo.FindOneAndUpdateAsync(x => x.ID == obj.ID, u => u.Set(x => x.Status, Status.Normal).Set(x => x.UpdateTime, DateTime.Now).Set(x => x.UpdatorID, Identity.CMSUser.ID).Set(x => x.Updator, Identity.CMSUser.Name), 0, Identity.CMSUser.ID, Identity.CMSUser.Name);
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
        [CheckPermission(PermissionList.ProjectAppEdit)]
        public async Task<JsonResult> ChangeDisabledStatus_PA(int ID)
        {
            bool success = false;
            string err = "错误，操作失败！";

            var obj = await projectAppRepo.GetAsync(x => x.ID == ID);

            if (obj != null)
            {
                await projectAppRepo.FindOneAndUpdateAsync(x => x.ID == obj.ID, u => u.Set(x => x.Status, Status.Freezed).Set(x => x.UpdateTime, DateTime.Now).Set(x => x.UpdatorID, Identity.CMSUser.ID).Set(x => x.Updator, Identity.CMSUser.Name), 0, Identity.CMSUser.ID, Identity.CMSUser.Name);
                success = true;
            }
            return Json(new { success = success, err = err });
        }
        #endregion

        #region APP版本配置
        /// <summary>
        /// APP版本配置列表
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.AppVersionList)]
        public async Task<ActionResult> AppVersionList()
        {
            //数据渠道来源字典
            ViewBag.DataSourceDict = Business.DataDict.DataSourceDict;
            return View();
        }

        [CheckPermission(PermissionList.AppVersionList)]
        public async Task<ActionResult> AppVersionListView(DataSource? appDataSource, string jsFunc, int pageIndex = 1, int pageSize = 0)
        {
            ViewBag.list = await appVersionRepo.GetList(appDataSource, pageIndex, pageSize);
            long count = await appVersionRepo.GetCount(appDataSource);
            ViewBag.pager = new Util.Pager().GetJumperForAjax(pageIndex, pageSize, (int)count, jsFunc + "({0})");
            //var malllist = await mallRepo.GetListAsync(x => x.Status == Mc.Mall.Enum.Status.Normal, null);
            //ViewBag.mallDic = malllist != null ? malllist.ToDictionary(p => p.ID) : null;
            return View();
        }

        [CheckPermission(PermissionList.AppVersionEdit)]
        public async Task<ActionResult> AppVersionEdit(long? id)
        {
            if (id.HasValue)
            {
                ViewBag.appversion = await appVersionRepo.GetAsync(x => x.ID == id);
            }
            ViewBag.appinfolist = await appinfoRepo.GetListAsync(x => x.Status == Enum.Status.Normal);
            ViewBag.projectapplist = await projectAppRepo.GetListAsync(x => x.Status == Enum.Status.Normal);
            //ViewBag.mallList = await mallRepo.GetListAsync(x => x.Status == Mc.Mall.Enum.Status.Normal, null, t => t.ID, SortType.Ascending);
            return View();
        }

        [HttpPost]
        [CheckPermission(PermissionList.AppVersionEdit)]
        public async Task<JsonResult> DoSaveAppVsersion(string data)
        {
            bool success = false;
            string err = string.Empty;

            var mcc = JsonConvert.DeserializeObject<AppVersion_SP>(data, settings);
            if (mcc != null)
            {
                if (mcc.ID < 1)
                {
                    mcc.Creator = Identity.CMSUser.Name;
                    mcc.CreatorID = Identity.CMSUser.ID;
                    mcc.Updator = Identity.CMSUser.Name;
                    mcc.UpdatorID = Identity.CMSUser.ID;
                    mcc.CreateTime = mcc.UpdateTime = DateTime.Now;
                    await appVersionRepo.InsertAsync(mcc);
                    success = true;
                }
                else
                {
                    var omcc = await appVersionRepo.GetAsync(x => x.ID == mcc.ID);
                    if (omcc != null)
                    {
                        var oldomcc = omcc.ToBsonDocument();

                        omcc.AppDataSource = mcc.AppDataSource;
                        omcc.ProjectAPPID = mcc.ProjectAPPID;
                        omcc.AppInfoID = mcc.AppInfoID;
                        omcc.AppInfoName = mcc.AppInfoName;
                        omcc.Version = mcc.Version;
                        omcc.VersionName = mcc.VersionName;
                        omcc.Content = mcc.Content;
                        omcc.MinVersion = mcc.MinVersion;
                        omcc.MinVersionName = mcc.MinVersionName;
                        omcc.MinContent = mcc.MinContent;
                        omcc.ApkName = mcc.ApkName;
                        omcc.URL = mcc.URL;

                        omcc.UpdateTime = DateTime.Now;
                        omcc.UpdatorID = Identity.CMSUser.ID;
                        omcc.Updator = Identity.CMSUser.Name;
                        await appVersionRepo.UpdateAsync(x => x.ID == omcc.ID, omcc, oldomcc);
                        success = true;
                    }
                    else
                    {
                        return Json(new { success = success, err = "参数错误，不存在该数据！" });
                    }
                }
            }
            else
            {
                return Json(new { success = success, err = "数据发生错误，请重试！" });
            }
            success = true;
            return Json(new { success = success, err = err });
        }

        /// <summary>
        /// 修改规则状态
        /// </summary>
        /// <param name="userID"></param>
        /// <param name="status"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionList.AppVersionEdit)]
        public async Task<JsonResult> ChangeDeleteStatus_AV(int ID)
        {
            bool success = false;
            string err = "错误，操作失败！";

            var obj = await appVersionRepo.GetAsync(ID);

            if (obj != null)
            {
                await appVersionRepo.FindOneAndUpdateAsync(x => x.ID == ID, AppVersionRepo.Update.Set("Status", Status.Deleted), 0, Identity.CMSUser.ID, Identity.CMSUser.Name);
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
        [CheckPermission(PermissionList.AppVersionEdit)]
        public async Task<JsonResult> ChangeEnabledStatus_AV(int ID)
        {
            bool success = false;
            string err = "错误，操作失败！";

            var obj = await appVersionRepo.GetAsync(x => x.ID == ID);

            if (obj != null)
            {
                await appVersionRepo.FindOneAndUpdateAsync(x => x.ID == obj.ID, u => u.Set(x => x.Status, Status.Normal), 0, Identity.CMSUser.ID, Identity.CMSUser.Name);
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
        [CheckPermission(PermissionList.AppVersionEdit)]
        public async Task<JsonResult> ChangeDisabledStatus_AV(int ID)
        {
            bool success = false;
            string err = "错误，操作失败！";

            var obj = await appVersionRepo.GetAsync(x => x.ID == ID);

            if (obj != null)
            {
                await appVersionRepo.FindOneAndUpdateAsync(x => x.ID == obj.ID, u => u.Set(x => x.Status, Status.Freezed), 0, Identity.CMSUser.ID, Identity.CMSUser.Name);
                success = true;
            }
            return Json(new { success = success, err = err });
        }
        #endregion







        /// <summary>
        /// 刷数据代码
        /// </summary>
        /// <returns></returns>
        //[HttpGet]
        //public async Task<JsonResult> DoUpdateData()
        //{

        //    await projectConfigRepo.UpdateManyAsync(x=>x.Status!=Status.Deleted, t => t.Set(x => x.Status, Status.Normal));
        //    return Json(new { success = "Success"});
        //}

    }
}