using Mc.ClientUser.Entity;
using Mc.ClientUser.Entity.Bonus;
using Mc.ClientUser.Enum;
using Mc.ClientUser.MP.WebSite.Filters;
using Mc.ClientUser.MP.WebSite.Util;
using Mc.ClientUser.Repository;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Driver;
using MongoDB.Repository;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Security;
using System.Runtime.Serialization;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace Mc.ClientUser.MP.WebSite.Controllers
{
    public class CrmOneUpgradeThreeController : BaseController
    {
        #region 仓储

        private CrmOneUpgradeThreeSettingRepo crmOneUpgradeThreeSettingRepo
        {
            get
            {
                return RepositoryContainer.Resolve<CrmOneUpgradeThreeSettingRepo>();
            }
        }
        private MallRepo mallRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallRepo>();
            }
        }

        private MallGroupRepo mallGroupRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallGroupRepo>();
            }
        }

        private MallCardSettingRepo mallCardSettingRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallCardSettingRepo>();
            }
        }

        private UserBusinessPoolRepo userBusinessPoolRepo
        {
            get
            {
                return RepositoryContainer.Resolve<UserBusinessPoolRepo>();
            }
        }


        private BonusClearRuleRepo bonusClearRuleRepo
        {
            get
            {
                return RepositoryContainer.Resolve<BonusClearRuleRepo>();
            }
        }

        private GradeChangeRuleV2Repo gradeChangeRuleV2Repo
        {
            get
            {
                return RepositoryContainer.Resolve<GradeChangeRuleV2Repo>();
            }
        }
       
        #endregion

        [CheckPermission(PermissionList.CrmOneUpgradeThreeList)]
        public async Task<ActionResult> CrmOneUpgradeThreeList()
        {
            //CrmOneUpgradeThreeSetting obj = new CrmOneUpgradeThreeSetting {
            //    CreateTime = DateTime.Now,
            //    Creator = "",
            //    CreatorID = 0,
            //    CRMType = 1,
            //    MallID = 10270,
            //    MallName = "口碑付费会员测试",
            //    Remark="",
            //    Status=Mall.Enum.Status.Normal,
            //    UpgradeSpeed=0,
            //    UpgradeStatus=0,
            //    UpgradeDetails="",
            //};
            //await crmOneUpgradeThreeSettingRepo.InsertAsync(obj);
            return View();
        }
        [CheckPermission(PermissionList.CrmOneUpgradeThreeList)]
        public async Task<ActionResult> CrmOneUpgradeThreeListView(string keywords, string crmType, string upStatus, string jsFunc, int pageIndex = 1, int pageSize = 20)
        {
            List<long> mallIDList = null;
            //如果不是管理员和内部用户的时候，需要有MallID权限
            bool isPermissionList = (Identity.CMSUser.IdentityType != MPUserIdentity.Enum.CMSUserType.InnerUser) && !CheckLoginUtil.IsSupperAdmin(Identity.CMSUser.ID);
            if (isPermissionList)
            {
                if (Identity.CMSUser.MallIDList != null && Identity.CMSUser.MallIDList.Count > 0)
                {
                    mallIDList = Identity.CMSUser.MallIDList;
                }
                else
                {
                    return View();
                }
            }

            List<CrmOneUpgradeThreeSetting> list = await crmOneUpgradeThreeSettingRepo.GetList(keywords, crmType, upStatus, mallIDList, pageIndex, pageSize);
            var count = await crmOneUpgradeThreeSettingRepo.GetCount(keywords, crmType, upStatus, mallIDList);
            ViewBag.pager = new Util.Pager().GetJumperForAjax(pageIndex, pageSize, (int)count, jsFunc + "({0})");
            return View(list);
        }

        [CheckPermission(PermissionList.CrmOneUpgradeThreeDetail)]
        public async Task<ActionResult> CrmOneUpgradeThreeDetail(long id)
        {
            CrmOneUpgradeThreeSetting crmOneUpgradeThreeSetting = await crmOneUpgradeThreeSettingRepo.GetAsync(id);
            if (crmOneUpgradeThreeSetting != null)
            {
                List<long> mallIDList = null;
                //如果不是管理员和内部用户的时候，需要有MallID权限
                bool isPermissionList = (Identity.CMSUser.IdentityType != MPUserIdentity.Enum.CMSUserType.InnerUser) && !CheckLoginUtil.IsSupperAdmin(Identity.CMSUser.ID);
                if (isPermissionList)
                {
                    if (Identity.CMSUser.MallIDList != null && Identity.CMSUser.MallIDList.Count > 0)
                    {
                        mallIDList = Identity.CMSUser.MallIDList;
                        if (!mallIDList.Contains(crmOneUpgradeThreeSetting.MallID))
                        {
                            return Util.CommonBLL.GotoError(1, "无权限");
                        }
                    }
                    else
                    {
                        return Util.CommonBLL.GotoError(1, "无权限");
                    }
                }
                
                var mallCardSetting = await mallCardSettingRepo.GetAsync(g => g.MallID == crmOneUpgradeThreeSetting.MallID);
                if (mallCardSetting == null)
                {
                    return Util.CommonBLL.GotoError(1, "参数错误");
                }

                var myIsUpgradeDetail =await GetIsUpgradeDetail(mallCardSetting, crmOneUpgradeThreeSetting);

                ViewBag.IsUpgrade = myIsUpgradeDetail.Item1;
                ViewBag.FiscalTime = myIsUpgradeDetail.Item2?.ToString("yyyy-MM-dd HH:mm:ss")??null;
                ViewBag.BonusClearRuleList = myIsUpgradeDetail.Item3;
                ViewBag.DeGradeTimeCondition = myIsUpgradeDetail.Item4;
                ViewBag.crmOneUpgradeThreeSetting = crmOneUpgradeThreeSetting;
            }
            else
            {
                return Util.CommonBLL.GotoError(1, "参数错误");
            }
            return View();
        }
        private async Task<Tuple<bool, DateTime?, List<BonusClearRule>, bool>> GetIsUpgradeDetail(MallCardSetting mallCardSetting, CrmOneUpgradeThreeSetting crmOneUpgradeThreeSetting)
        {
            DateTime? dtFiscalTime = null;
            if (crmOneUpgradeThreeSetting.UpgradeStatus != 0)
            {
                return Tuple.Create(false, dtFiscalTime, new List<BonusClearRule>(), true); ;
            }
            bool isUpgrade = true;

            DateTime currtime = DateTime.Now.Date;

            if (mallCardSetting.FiscalStartMonth == 0)
            {
                mallCardSetting.FiscalStartMonth = 1;
            }
            var gradeChangeRuleList = await gradeChangeRuleV2Repo.GetListAsync(g => g.MallID == crmOneUpgradeThreeSetting.MallID && g.GradeType == GradeType.Degrade && g.Status == Mall.Enum.Status.Normal && g.GradeConditionList != null);
            if (mallCardSetting.IsCardAutoDegrade && gradeChangeRuleList?.Count > 0)
            {
                List<GradeChangeRuleV2.GradeCondition> listGradeCondition = gradeChangeRuleList.SelectMany(s => s.GradeConditionList.Where(w => w.DeGradeTimeCondition == DeGradeTimeCondition.FiscalYear)).ToList();

                List<GradeChangeRuleV2.GradeCondition> listGradeCondition2 = gradeChangeRuleList.SelectMany(s => s.GradeConditionList.Where(w => w.DeGradeTimeCondition != DeGradeTimeCondition.FiscalYear)).ToList();

                if (listGradeCondition?.Count > 0 && listGradeCondition2?.Count > 0)
                {
                    return Tuple.Create(false, dtFiscalTime, new List<BonusClearRule>(), false); ;
                }
                if (listGradeCondition?.Count > 0)
                {
                    dtFiscalTime = Convert.ToDateTime($"{DateTime.Now.Year}-{mallCardSetting.FiscalStartMonth}-1");
                    if (dtFiscalTime < DateTime.Now.Date)
                    {
                        dtFiscalTime = dtFiscalTime.Value.AddYears(1);
                    }
                    if (currtime >= dtFiscalTime.Value.AddDays(-1) && currtime <= dtFiscalTime)
                    {
                        isUpgrade = false;
                        mallCardSetting = null;
                    }
                }
            }

            var bonusClearRuleList = await bonusClearRuleRepo.GetListAsync(g => g.MallID == crmOneUpgradeThreeSetting.MallID && g.Status == Mall.Enum.Status.Normal);
            if (bonusClearRuleList?.Count > 0)
            {
                foreach (var bonusClearRule in bonusClearRuleList)
                {
                    var clearTime = Convert.ToDateTime($"{DateTime.Now.Year}-{bonusClearRule.ClearTime.Month}-{bonusClearRule.ClearTime.Day}");
                    if (clearTime < DateTime.Now.Date)
                    {
                        clearTime = clearTime.AddYears(1);
                    }
                    bonusClearRule.ClearTime = clearTime;

                    if (currtime >= clearTime.AddDays(-7) && currtime <= clearTime)
                    {
                        isUpgrade = false;
                    }
                }
            }
            else
            {
                bonusClearRuleList = new List<BonusClearRule>();
            }
            return Tuple.Create(isUpgrade, dtFiscalTime, bonusClearRuleList, true);
        }
       
        [CheckPermission(PermissionList.CrmOneUpgradeThreeDetail)]
        public async Task<JsonResult> CrmOneUpgradeThreeSave(long id)
        {
            //if (WebConfig.EnvironmentType == "2")
            //{
            //    bool isGetTimeSpan = GetTimeSpan($"{DateTime.Now.Hour}:{DateTime.Now.Minute}");
            //    if (!isGetTimeSpan)
            //    {
            //        return Json(new { code = 500, err = "升级时间为0点到6点之间" });
            //    }
            //}

            CrmOneUpgradeThreeSetting crmOneUpgradeThreeSetting = await crmOneUpgradeThreeSettingRepo.GetAsync(id);
        


            if (crmOneUpgradeThreeSetting != null)
            {
                List<long> mallIDList = null;
                //如果不是管理员和内部用户的时候，需要有MallID权限
                bool isPermissionList = (Identity.CMSUser.IdentityType != MPUserIdentity.Enum.CMSUserType.InnerUser) && !CheckLoginUtil.IsSupperAdmin(Identity.CMSUser.ID);
                if (isPermissionList)
                {
                    if (Identity.CMSUser.MallIDList != null && Identity.CMSUser.MallIDList.Count > 0)
                    {
                        mallIDList = Identity.CMSUser.MallIDList;
                        if (!mallIDList.Contains(crmOneUpgradeThreeSetting.MallID))
                        {
                            return Json(new { code = 500, err = "无权限" });
                        }
                    }
                    else
                    {
                        return Json(new { code = 500, err = "无权限" });
                    }
                }


                var mallItem = await mallRepo.GetAsync(crmOneUpgradeThreeSetting.MallID);
                if (mallItem == null || mallItem.GroupID == null)
                {
                    return Json(new { code = 500, err = "参数错误" });
                }
                var mallCardSetting = await mallCardSettingRepo.GetAsync(g => g.MallID == mallItem.ID);
                if (mallCardSetting == null)
                {
                    return Json(new { code = 500, err = "参数错误" });
                }

                var myIsUpgradeDetail = await GetIsUpgradeDetail(mallCardSetting, crmOneUpgradeThreeSetting);
                if (!myIsUpgradeDetail.Item1)
                {
                    return Json(new { code = 500, err = "不在升级的时间范围内" });
                }
                if (!myIsUpgradeDetail.Item4)
                {
                    return Json(new { code = 500, err = "会员降级规则里，时间范围不能同时选择“财年”和“自变更为当前等级之日起”" });
                }

                var mallGroup = await mallGroupRepo.GetAsync(mallItem.GroupID.Value);
                if (mallGroup == null)
                {
                    return Json(new { code = 500, err = "参数错误" });
                }
                if (mallCardSetting.CRMType != 1)
                {
                    return Json(new { code = 500, err = "MallCardSetting CRMType 不是单商场类型不能迁移" });
                }

                bool myIsCardAutoDegrade = mallCardSetting.IsCardAutoDegrade;

                if (crmOneUpgradeThreeSetting.UpgradeStatus != 0 && crmOneUpgradeThreeSetting.CRMType != 1)
                {
                    return Json(new { code = 500, err = "此类型不需要升级" });
                }
                else
                {
                    Task t = new Task(async () =>
                      {
                          System.Text.StringBuilder dbDesc = new System.Text.StringBuilder();
                          dbDesc.Append($"{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")} 开始切断流量<br />");
                          await crmOneUpgradeThreeSettingRepo.UpdateOneAsync(u => u.ID == id, CrmOneUpgradeThreeSettingRepo.Update.Set(s => s.UpdatorID, Identity.CMSUser.ID).Set(s => s.Updator, Identity.CMSUser.Name).Set(s => s.UpgradeDetails, dbDesc.ToString()).Set(s => s.UpgradeStatus, 1).Set(s => s.UpdateTime, DateTime.Now).Set(s => s.UpgradeSpeed, 5));

                          #region 调用切断流量接口                        

                          dbDesc.Append($"{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")} 流量切断中<br />");
                          var myBlowmall = await BlowmallCallApi(mallItem.ID);//调用api
                          if (myBlowmall.Code == 1)//熔断成功
                          {
                              //当降级开关打开的时候，先关闭
                              if (myIsCardAutoDegrade)
                              {
                                  await mallCardSettingRepo.UpdateOneAsync(u => u.ID == mallCardSetting.ID, MallCardSettingRepo.Update.Set(s => s.IsCardAutoDegrade, false));
                              }


                              await crmOneUpgradeThreeSettingRepo.UpdateOneAsync(u => u.ID == id, CrmOneUpgradeThreeSettingRepo.Update.Set(s => s.UpgradeDetails, dbDesc.ToString()).Set(s => s.UpdateTime, DateTime.Now).Set(s => s.UpgradeSpeed, 5));

                              dbDesc.Append($"{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")} 已关闭流量入口<br />");
                              await crmOneUpgradeThreeSettingRepo.UpdateOneAsync(u => u.ID == id, CrmOneUpgradeThreeSettingRepo.Update.Set(s => s.UpgradeDetails, dbDesc.ToString()).Set(s => s.UpdateTime, DateTime.Now).Set(s => s.UpgradeSpeed, 20));

                              dbDesc.Append($"{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")} 等待10分钟<br />");
                              await crmOneUpgradeThreeSettingRepo.UpdateOneAsync(u => u.ID == id, CrmOneUpgradeThreeSettingRepo.Update.Set(s => s.UpgradeDetails, dbDesc.ToString()).Set(s => s.UpdateTime, DateTime.Now).Set(s => s.UpgradeSpeed, 30));
                              //等待10分钟
                              System.Threading.Thread.Sleep((10 * 60 * 1000));

                              dbDesc.Append($"{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")} 业务数据已进入新版云CRM3.0的数据库中<br />");
                              await crmOneUpgradeThreeSettingRepo.UpdateOneAsync(u => u.ID == id, CrmOneUpgradeThreeSettingRepo.Update.Set(s => s.UpgradeDetails, dbDesc.ToString()).Set(s => s.UpdateTime, DateTime.Now).Set(s => s.UpgradeSpeed, 70));

                              dbDesc.Append($"{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")} 程序开始自动修改CRM类型<br />");
                              await crmOneUpgradeThreeSettingRepo.UpdateOneAsync(u => u.ID == id, CrmOneUpgradeThreeSettingRepo.Update.Set(s => s.UpgradeDetails, dbDesc.ToString()).Set(s => s.UpdateTime, DateTime.Now).Set(s => s.UpgradeSpeed, 85));

                              #region 修改CRM类型
                              dbDesc.Append($"{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")} CRM类型修改中<br />");
                              await crmOneUpgradeThreeSettingRepo.UpdateOneAsync(u => u.ID == id, CrmOneUpgradeThreeSettingRepo.Update.Set(s => s.UpgradeDetails, dbDesc.ToString()).Set(s => s.UpdateTime, DateTime.Now).Set(s => s.UpgradeSpeed, 85));

                              await mallCardSettingRepo.UpdateOneAsync(g => g.ID == mallCardSetting.ID, MallCardSettingRepo.Update.Set(s => s.UpdatorID, Identity.CMSUser.ID).Set(s => s.Updator, Identity.CMSUser.Name).Set(s => s.CRMType, 6).Set(s => s.UpdateTime, DateTime.Now).Set(s => s.Updator, "crm1.0 升级 crm3.0"));

                              await mallGroupRepo.UpdateOneAsync(g => g.ID == mallGroup.ID, MallGroupRepo.Update.Set(s => s.UpdatorID, Identity.CMSUser.ID).Set(s => s.Updator, Identity.CMSUser.Name).Set(s => s.CRMType, Mall.Enum.CRMType.CloudGroupCRM3).Set(s=>s.GroupBonusType, Mall.Enum.GroupBonusType.SingleGroupBonus).Set(s => s.UpdateTime, DateTime.Now).Set(s => s.Updator, "crm1.0 升级 crm3.0"));

                              dbDesc.Append($"{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")} CRM类型修改完毕<br />");
                              await crmOneUpgradeThreeSettingRepo.UpdateOneAsync(u => u.ID == id, CrmOneUpgradeThreeSettingRepo.Update.Set(s => s.UpgradeDetails, dbDesc.ToString()).Set(s => s.CRMType, 6).Set(s => s.UpdateTime, DateTime.Now).Set(s => s.UpgradeSpeed, 90));
                              #endregion

                              //当降级开关打开的时候，还原
                              if (myIsCardAutoDegrade)
                              {
                                  await mallCardSettingRepo.UpdateOneAsync(u => u.ID == mallCardSetting.ID, MallCardSettingRepo.Update.Set(s => s.IsCardAutoDegrade, myIsCardAutoDegrade));
                              }

                              //修改crmType 等待3分钟
                              System.Threading.Thread.Sleep((3 * 60 * 1000));

                              #region 关闭熔断
                              dbDesc.Append($"{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")} 关闭熔断<br />");

                              var myCancleblowmall = await CancleblowmallCallApi(mallItem.ID);//调用api

                              await crmOneUpgradeThreeSettingRepo.UpdateOneAsync(u => u.ID == id, CrmOneUpgradeThreeSettingRepo.Update.Set(s => s.UpgradeDetails, dbDesc.ToString()).Set(s => s.UpdateTime, DateTime.Now).Set(s => s.UpgradeSpeed, 96));
                              dbDesc.Append($"{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")} 开启移动端流量进入<br />");
                              await crmOneUpgradeThreeSettingRepo.UpdateOneAsync(u => u.ID == id, CrmOneUpgradeThreeSettingRepo.Update.Set(s => s.UpgradeDetails, dbDesc.ToString()).Set(s => s.UpdateTime, DateTime.Now).Set(s => s.UpgradeSpeed, 98));
                              dbDesc.Append($"{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")} 升级完成<br />");
                              await crmOneUpgradeThreeSettingRepo.UpdateOneAsync(u => u.ID == id, CrmOneUpgradeThreeSettingRepo.Update.Set(s => s.UpdatorID, Identity.CMSUser.ID).Set(s => s.Updator, Identity.CMSUser.Name).Set(s => s.UpgradeStatus, 2).Set(s => s.UpgradeDetails, dbDesc.ToString()).Set(s => s.UpdateTime, DateTime.Now).Set(s => s.UpgradeSpeed, 100));

                              //if (myCancleblowmall.Code == 1)
                              //{
                              //    await crmOneUpgradeThreeSettingRepo.UpdateOneAsync(u => u.ID == id, CrmOneUpgradeThreeSettingRepo.Update.Set(s => s.UpgradeDetails, dbDesc.ToString()).Set(s => s.UpdateTime, DateTime.Now).Set(s => s.UpgradeSpeed, 96));
                              //    dbDesc.Append($"{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")} 开启移动端流量进入<br />");
                              //    await crmOneUpgradeThreeSettingRepo.UpdateOneAsync(u => u.ID == id, CrmOneUpgradeThreeSettingRepo.Update.Set(s => s.UpgradeDetails, dbDesc.ToString()).Set(s => s.UpdateTime, DateTime.Now).Set(s => s.UpgradeSpeed, 98));
                              //    dbDesc.Append($"{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")} 升级完成<br />");
                              //    await crmOneUpgradeThreeSettingRepo.UpdateOneAsync(u => u.ID == id, CrmOneUpgradeThreeSettingRepo.Update.Set(s => s.UpdatorID, Identity.CMSUser.ID).Set(s => s.Updator, Identity.CMSUser.Name).Set(s => s.UpgradeStatus, 2).Set(s => s.UpgradeDetails, dbDesc.ToString()).Set(s => s.UpdateTime, DateTime.Now).Set(s => s.UpgradeSpeed, 100));
                              //}
                              //else
                              //{
                              //    dbDesc.Append($"{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")} 关闭熔断失败<br />");
                              //    dbDesc.Append($"{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")} 失败Message：{myBlowmall.Message}<br />");
                              //    await crmOneUpgradeThreeSettingRepo.UpdateOneAsync(u => u.ID == id, CrmOneUpgradeThreeSettingRepo.Update.Set(s => s.UpgradeDetails, dbDesc.ToString()).Set(s => s.UpdateTime, DateTime.Now).Set(s => s.UpgradeStatus, 3).Set(s => s.UpgradeSpeed, 100));
                              //}
                              

                              #endregion

                          }
                          else//熔断失败
                          {
                              dbDesc.Append($"{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")} 熔断流量失败<br />");
                              dbDesc.Append($"{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")} 失败Message：{myBlowmall.Message}<br />");
                              await crmOneUpgradeThreeSettingRepo.UpdateOneAsync(u => u.ID == id, CrmOneUpgradeThreeSettingRepo.Update.Set(s => s.UpgradeDetails, dbDesc.ToString()).Set(s => s.UpdateTime, DateTime.Now).Set(s => s.UpgradeStatus, 3).Set(s => s.UpgradeSpeed, 100));
                          }
                          #endregion
                      });
                    t.Start();
                }
            }
            else
            {
                return Json(new { code = 500, err = "参数错误" });
            }
            return Json(new { code = 200, err = "成功" });
        }
        private bool GetTimeSpan(string timeStr)
        {
            //判断当前时间是否在工作时间段内
            string _strWorkingDayAM = "00:00";
            string _strWorkingDayPM = "06:00";
            TimeSpan dspWorkingDayAM = DateTime.Parse(_strWorkingDayAM).TimeOfDay;
            TimeSpan dspWorkingDayPM = DateTime.Parse(_strWorkingDayPM).TimeOfDay;

            DateTime t1 = Convert.ToDateTime(timeStr);

            TimeSpan dspNow = t1.TimeOfDay;
            if (dspNow > dspWorkingDayAM && dspNow < dspWorkingDayPM)
            {
                return true;
            }
            return false;
        }


        [CheckPermission(PermissionList.CrmOneUpgradeThreeDetail)]
        public async Task<JsonResult> GetCrmOneUpgradeThree(long id)
        {
            CrmOneUpgradeThreeSetting crmOneUpgradeThreeSetting = await crmOneUpgradeThreeSettingRepo.GetAsync(id);
            if (crmOneUpgradeThreeSetting != null)
            {
                return Json(new { code = 200, err = "成功", data = crmOneUpgradeThreeSetting });
            }
            else
            {
                return Json(new { code = 500, err = "参数错误" });
            }
        }


        /// <summary>
        /// 验证Detail
        /// </summary>
        /// <param name="mid"></param>
        /// <returns></returns>
        //[CheckPermission(PermissionList.CrmOneUpgradeThreeDetail)]
        public async Task<ActionResult> CrmOneUpgradeThreeCheckingDetail(long mid)
        {
            var myCrmOneUpgradeThreeSetting = await crmOneUpgradeThreeSettingRepo.GetAsync(g => g.MallID == mid && g.Status == Mall.Enum.Status.Normal);
            List<long> mallIDList = null;
            //如果不是管理员和内部用户的时候，需要有MallID权限
            bool isPermissionList = (Identity.CMSUser.IdentityType != MPUserIdentity.Enum.CMSUserType.InnerUser) && !CheckLoginUtil.IsSupperAdmin(Identity.CMSUser.ID);
            if (isPermissionList)
            {
                if (Identity.CMSUser.MallIDList != null && Identity.CMSUser.MallIDList.Count > 0)
                {
                    mallIDList = Identity.CMSUser.MallIDList;
                    if (!mallIDList.Contains(mid))
                    {
                        return Util.CommonBLL.GotoError(1, "无权限");
                    }
                }
                else
                {
                    return Util.CommonBLL.GotoError(1, "无权限");
                }
            }

            var userBusinessBonusPool = await userBusinessPoolRepo.GetAsync(g => g.IDList.Contains(mid) && (g.BusinessType == Mc.ClientUser.Enum.BusinessType.BonusPool || g.BusinessType == Mc.ClientUser.Enum.BusinessType.MemberBonusPool) && g.Status == Mc.Mall.Enum.Status.Normal);

            var userBusinessMemberPool = await userBusinessPoolRepo.GetAsync(g => g.IDList.Contains(mid) && (g.BusinessType == Mc.ClientUser.Enum.BusinessType.MemberPool || g.BusinessType == Mc.ClientUser.Enum.BusinessType.MemberBonusPool) && g.Status == Mc.Mall.Enum.Status.Normal);
            ViewBag.mallid = mid;
            ViewBag.userBusinessBonusPool = userBusinessBonusPool;
            ViewBag.userBusinessMemberPool = userBusinessMemberPool;
            ViewBag.CrmOneUpgradeThreeSetting = myCrmOneUpgradeThreeSetting;

            return View();
        }

        private async Task<ApiResultResponeModel> BlowmallCallApi(long mallID)
        {
            string userServiceUrl = WebConfig.SiteDomain_UserCenterSevice.TrimEnd('/')+ "/mall/blowmall";
            ApiResultRespone<ApiResultResponeModel> apiRel =await PostAsync<ApiResultResponeModel>(userServiceUrl, "{\"MallID\":" + mallID + "}");
            if (apiRel.Code != 200 || apiRel.Result == null)
            {
                ApiResultResponeModel rel = new ApiResultResponeModel { };
                rel.Code = -1;
                rel.Message = apiRel.Message;
                return rel;
            }
            return apiRel.Result;
        }

        private async Task<ApiResultResponeModel> CancleblowmallCallApi(long mallID)
        {
            string userServiceUrl = WebConfig.SiteDomain_UserCenterSevice.TrimEnd('/') + "/mall/cancleblowmall";
            ApiResultRespone<ApiResultResponeModel> apiRel = await PostAsync<ApiResultResponeModel>(userServiceUrl, "{\"MallID\":" + mallID + "}");
            if (apiRel.Code != 200 || apiRel.Result == null)
            {
                ApiResultResponeModel rel = new ApiResultResponeModel { };
                rel.Code = -1;
                rel.Message = apiRel.Message;
                return rel;
            }
            return apiRel.Result;
        }

        #region PostAsync 请求

        /// <summary>
        /// PostAsync 请求
        /// </summary>
        /// <param name="url"></param>
        /// <param name="postData">post数据</param>
        /// <returns></returns>
        private async Task<ApiResultRespone<T>> PostAsync<T>(string url, string postData = "", Dictionary<string, string> dicionary = null, string mediaType = "application/json") where T : class,new()
        {
            ApiResultRespone<T> res = new ApiResultRespone<T>();
            HttpClient httpClient = null;
            try
            {
                if (url.StartsWith("https"))
                {
                    System.Net.ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12 | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls;
                    ServicePointManager.ServerCertificateValidationCallback = Callback;
                }

                HttpContent httpContent = new StringContent(postData, Encoding.UTF8, "text/html");
                if (!string.IsNullOrEmpty(mediaType))
                {
                    httpContent.Headers.ContentType = new MediaTypeHeaderValue(mediaType);
                }

                httpContent.Headers.ContentType.CharSet = "utf-8";
                httpClient = new HttpClient { Timeout = TimeSpan.FromHours(72) };
                if (dicionary != null)
                {
                    foreach (KeyValuePair<string, string> dn in dicionary)
                    {
                        httpClient.DefaultRequestHeaders.Add(dn.Key, dn.Value);
                    }
                }
                HttpResponseMessage response = await httpClient.PostAsync(url, httpContent);
                if (response.StatusCode == System.Net.HttpStatusCode.OK)
                {
                    try
                    {
                        T objt = await response.Content.ReadAsAsync<T>();
                        return new ApiResultRespone<T>() { Code = (int)response.StatusCode, Result = objt };
                    }
                    catch (Exception e)
                    {
                        string result = await response.Content.ReadAsStringAsync();
                        return new ApiResultRespone<T>() { Code = (int)response.StatusCode, Message = result + "\r\n" + e.Message };
                    }
                }
                else
                {
                    string result = await response.Content.ReadAsStringAsync();
                    return new ApiResultRespone<T>() { Code = (int)response.StatusCode, Message = result };
                }
            }
            catch (Exception ex)
            {
                return new ApiResultRespone<T>() { Code = 500, Message = ex.Message };
            }
            finally
            {
                httpClient?.Dispose();
            }
        }

        /// <summary>
        /// 为了通过证书验证，总是返回true
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="certificate"></param>
        /// <param name="chain"></param>
        /// <param name="sslPolicyErrors"></param>
        /// <returns></returns>
        private static bool Callback(object sender, X509Certificate certificate, X509Chain chain, SslPolicyErrors sslPolicyErrors)
        {
            return true;
        }

        #endregion
    }
    internal class ApiResultRespone<T>
    {
        public int Code { get; set; }
        public string Message { get; set; }

        public T Result { get; set; }
    }
    [DataContract]
    internal class ApiResultResponeModel
    {
        /// <summary>
        /// 代码编号
        /// </summary>
        [DataMember(Name = "m")]
        public int Code { get; set; }

        [DataMember(Name = "e")]
        public string Message { get; set; }
    }
}