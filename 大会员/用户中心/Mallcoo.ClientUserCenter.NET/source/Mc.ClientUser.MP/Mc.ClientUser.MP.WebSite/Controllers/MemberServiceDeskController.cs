using Mallcoo.PMS.Client;
using MallCoo.Framework.MongoDB;
using Mc.ClientUser.Entity.AliPay;
using Mc.ClientUser.Enum;
using Mc.ClientUser.MP.WebSite.Filters;
using Mc.ClientUser.Repository;
using Mc.Mall.Entity;
using Mc.Mall.Enum;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Bson;
using Newtonsoft.Json;
using System.Net.Security;
using System.Net;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Net.Http.Headers;
using System.Runtime.Serialization;
using Mc.ClientUser.Entity.MemberServiceDesk;
using Mc.ClientUser.Entity;
using Mc.ClientUser.ViewModel;
using Mc.ClientUser.MP.Business.DataDict;
using Mc.ClientUser.MP.WebSite.Util;
using Org.BouncyCastle.Asn1.Ocsp;
using Mc.MVip.Contract.Model;
using NPOI.SS.Formula.Functions;
using NPOI.POIFS.Crypt.Dsig;
using Mc.Mall.Code;
using Mc.ClientUser.Util;
using Newtonsoft.Json.Linq;
using System.Web;
using Mc.ClientUser.MP.Business;
using Mc.ClientUser.ESRepository;
using System.Collections.Generic;
using System.Security.Policy;
using Mc.ClientUser.ThirdPartAgent.Interface;
using Mc.ClientUser.ThirdPartAgent;
using RabbitMQ.Client.Framing.Impl;


namespace Mc.ClientUser.MP.WebSite.Controllers
{
    [CheckMaint("XTSCOMS")]
    [MallPermission]
    public class MemberServiceDeskController : BaseController
    {
        #region 自定义对象
        public class CustomJumpConfigItem
        {
            /// <summary>
            /// 名称
            /// </summary>
            public string Name { get; set; }

            /// <summary>
            /// 后台地址
            /// </summary>
            public string Url { get; set; }

            /// <summary>
            /// 后台地址带入参数
            /// </summary>
            public string FieldList { get; set; }
        }
        #endregion

        #region 仓储
        MallRepo mallRepo = MongoDB.Repository.RepositoryContainer.Resolve<MallRepo>();
        MallConfigRepo mallConfigRepo = MongoDB.Repository.RepositoryContainer.Resolve<MallConfigRepo>();
        InternationalMobileCodeRepo internationalMobileCodeRepo = MongoDB.Repository.RepositoryContainer.Resolve<InternationalMobileCodeRepo>();

        MemberServiceDeskConfigRepo memberServiceDeskConfigRepo = MongoDB.Repository.RepositoryContainer.Resolve<MemberServiceDeskConfigRepo>();
        MallCardFieldsSettingRepo mallCardFieldsSettingRepo = MongoDB.Repository.RepositoryContainer.Resolve<MallCardFieldsSettingRepo>();
        UserRepo userRepo = MongoDB.Repository.RepositoryContainer.Resolve<UserRepo>();
        MemberTagRepo memberTagRepo = MongoDB.Repository.RepositoryContainer.Resolve<MemberTagRepo>();
        MallCardRepo mallCardRepo = MongoDB.Repository.RepositoryContainer.Resolve<MallCardRepo>();
        UserInfoRepo userInfoRepo = MongoDB.Repository.RepositoryContainer.Resolve<UserInfoRepo>();
        ProjectConfigRepo projectConfigRepo = MongoDB.Repository.RepositoryContainer.Resolve<ProjectConfigRepo>();

        ChangeMobileHistoryRepo changeMobileHistoryRepo = MongoDB.Repository.RepositoryContainer.Resolve<ChangeMobileHistoryRepo>();
        ChangeUserStatusHistoryRepo changeUserStatusHistoryRepo = MongoDB.Repository.RepositoryContainer.Resolve<ChangeUserStatusHistoryRepo>();
        UserSNSInfoRepo userSNSInfoRepo = MongoDB.Repository.RepositoryContainer.Resolve<UserSNSInfoRepo>();
        WXOpenidAndMimiRepo wxOpenidAndMimiRepo = MongoDB.Repository.RepositoryContainer.Resolve<WXOpenidAndMimiRepo>();
        MemberCardConfigRepo memberCardConfigRepo = MongoDB.Repository.RepositoryContainer.Resolve<MemberCardConfigRepo>();

        BonusHistoryUserRepo bonusHistoryUserRepo = MongoDB.Repository.RepositoryContainer.Resolve<BonusHistoryUserRepo>();
        UserLoginOffHistoryRepo userLoginOffHistoryRepo = MongoDB.Repository.RepositoryContainer.Resolve<UserLoginOffHistoryRepo>();
        MemberLoginOffHistoryRepo memberLoginOffHistoryRepo = MongoDB.Repository.RepositoryContainer.Resolve<MemberLoginOffHistoryRepo>();
        ConsBonusHistoryRepo consBonusHistoryRepo = MongoDB.Repository.RepositoryContainer.Resolve<ConsBonusHistoryRepo>();
        ConsumeRepo consumeRepo = MongoDB.Repository.RepositoryContainer.Resolve<ConsumeRepo>();
        BonusRemarkConfigRepo bonusRemarkConfigRepo = MongoDB.Repository.RepositoryContainer.Resolve<BonusRemarkConfigRepo>();
        DouyinUserSNSInfoRepo douyinUserSNSInfoRepo = MongoDB.Repository.RepositoryContainer.Resolve<DouyinUserSNSInfoRepo>();
        DouyinMemberCardConfigRepo douyinMemberCardConfigRepo = MongoDB.Repository.RepositoryContainer.Resolve<DouyinMemberCardConfigRepo>();
        UserDouyinAuthRecordRepo userDouyinAuthRecordRepo = MongoDB.Repository.RepositoryContainer.Resolve<UserDouyinAuthRecordRepo>();
        UserDouyinAuthRecordHistoryRepo userDouyinAuthRecordHistoryRepo = MongoDB.Repository.RepositoryContainer.Resolve<UserDouyinAuthRecordHistoryRepo>();
        MallCardSNSRepo mallCardSNSRepo = MongoDB.Repository.RepositoryContainer.Resolve<MallCardSNSRepo>();
        MeiTuanMemberPointAuthHisRepo meiTuanMemberPointAuthHisRepo = MongoDB.Repository.RepositoryContainer.Resolve<MeiTuanMemberPointAuthHisRepo>();


        #endregion

        #region 会员客服台配置

        /// <summary>
        /// 获取会员客服台
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.MemberServiceDeskConfig)]
        public async Task<ActionResult> MemberServiceDeskConfig(long mallId)
        {
            var memberServiceDeskConfig = await memberServiceDeskConfigRepo.GetAsync(t => t.MallID == mallId);

            //获取所有的用户资料字段
            var mallcardfieldssettinglist = await mallCardFieldsSettingRepo.GetListAsync();
            ViewBag.mallcardfieldssettinglist = mallcardfieldssettinglist;

            ViewBag.MemberServiceDeskConfig = memberServiceDeskConfig;
            ViewBag.MallID = mallId;
            return View();
        }


        /// <summary>
        /// 保存会员客服台配置
        /// </summary>
        /// <param name="formData">基础配置数据</param>
        /// <param name="resListData">自定义跳转业务管理</param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionList.MemberServiceDeskConfig)]
        public async Task<JsonResult> MemberServiceDeskConfigDoEdit(string formData,string visibleFieldsListData,string sensitiveFieldsListData,
            string selectBITagListData,  string resListData)
        {
            try
            {
                MemberServiceDeskConfig model = JsonConvert.DeserializeObject<MemberServiceDeskConfig>(formData, settings);
                if (!CheckLoginUtil.CheckCurrentUserHasMallPermission(model.MallID, Identity.CMSUser))
                {
                    return Json(new { success = false, err = "没有权限" });
                }

                var mallcardfieldssettinglist = await mallCardFieldsSettingRepo.GetListAsync();

                //可见用户资料管理
                List<MallCardFieldsSetting> VisibleFieldsList = new List<MallCardFieldsSetting>();
                if (!string.IsNullOrEmpty(visibleFieldsListData))
                {
                    List<string> visibleFieldsList = JsonConvert.DeserializeObject<List<string>>(visibleFieldsListData, settings);

                    if (visibleFieldsList != null && visibleFieldsList.Count > 0 && mallcardfieldssettinglist != null && mallcardfieldssettinglist.Count > 0)
                    {
                        visibleFieldsList.ForEach(x =>
                        {
                            var temp = mallcardfieldssettinglist.Where(t => t.Desc == x).FirstOrDefault();
                            if (temp != null)
                            {
                                VisibleFieldsList.Add(temp);
                            }
                        });
                    }
                }
                //脱敏可见用户资料管理
                List<MallCardFieldsSetting> SensitiveFieldsList = new List<MallCardFieldsSetting>();
                if (!string.IsNullOrEmpty(sensitiveFieldsListData))
                {
                    List<string> sensitiveFieldsList = JsonConvert.DeserializeObject<List<string>>(sensitiveFieldsListData, settings);

                    if (sensitiveFieldsList != null && sensitiveFieldsList.Count > 0 && mallcardfieldssettinglist != null && mallcardfieldssettinglist.Count > 0)
                    {
                        sensitiveFieldsList.ForEach(x =>
                        {
                            var temp = mallcardfieldssettinglist.Where(t => t.Desc == x).FirstOrDefault();
                            if (temp != null)
                            {
                                SensitiveFieldsList.Add(temp);
                            }
                        });
                    }
                }

                //自定义跳转业务管理
                List<CustomJumpConfigItem> resList = JsonConvert.DeserializeObject<List<CustomJumpConfigItem>>(resListData, settings);
                List<CustomJumpConfig> CustomJumpList = new List<CustomJumpConfig>();
                if (resList != null && resList.Count > 0)
                {
                    foreach (var item in resList)
                    {
                        List<string> FieldEnumList = item.FieldList.Split(',').ToList();

                        //名称判重
                        var itemName = item.Name.Trim();
                        var exsitByName = CustomJumpList.Exists(x => x.Name.Equals(itemName));
                        if (exsitByName) {
                            return Json(new { success = false, err ="自定义跳转业务-操作名称重复" });
                        }
                        if (string.IsNullOrEmpty(itemName))
                        {
                            return Json(new { success = false, err = "自定义跳转业务-操作名称不可为空" });
                        }

                        CustomJumpList.Add(new CustomJumpConfig()
                        {
                            Name = item.Name.Trim(),
                            Url = item.Url,
                            FieldList = FieldEnumList,
                        });
                    }
                }

                //BI标签组
                List<string> SelectBITagList = JsonConvert.DeserializeObject<List<string>>(selectBITagListData, settings);

                //编辑
                if (model.ID > 0)
                {
                    var oldModel = await memberServiceDeskConfigRepo.GetAsync(t => t.ID == model.ID);
                    if (oldModel != null)
                    {
                        if (!CheckLoginUtil.CheckCurrentUserHasMallPermission(oldModel.MallID, Identity.CMSUser))
                        {
                            return Json(new { success = false, err = "没有权限" });
                        }
                        var oldomcc = oldModel.ToBsonDocument();

                        oldModel.VisibleFieldsList = VisibleFieldsList;
                        oldModel.SensitiveFieldsList = SensitiveFieldsList;
                        oldModel.CanViewUserTag = model.CanViewUserTag;
                        oldModel.CanViewBITag = model.CanViewBITag;
                        oldModel.BIMallID = model.BIMallID;
                        oldModel.SelectBITagList = SelectBITagList;
                        oldModel.CanViewConsume = model.CanViewConsume;

                        oldModel.OperateList = model.OperateList;
                        oldModel.JumpList = model.JumpList;
                        oldModel.CustomJumpList = CustomJumpList;

                        oldModel.UpdatorID = Identity.CMSUser.ID;
                        oldModel.Updator = Identity.CMSUser.Name;
                        oldModel.UpdateTime = DateTime.Now;
                      
                        await memberServiceDeskConfigRepo.UpdateAsync(t => t.ID == oldModel.ID, oldModel, oldomcc);
                    }
                }
                else
                {
                    //新增
                    model.VisibleFieldsList = VisibleFieldsList;
                    model.SensitiveFieldsList = SensitiveFieldsList;
                    model.SelectBITagList = SelectBITagList;
                    model.CustomJumpList = CustomJumpList;

                    model.UpdatorID = model.CreatorID = Identity.CMSUser.ID; 
                    model.Updator = model.Creator = Identity.CMSUser.Name;
                    model.UpdateTime = model.CreateTime = DateTime.Now;

                    await memberServiceDeskConfigRepo.InsertAsync(model);
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, err = ex.Message });
            }

            return Json(new { success = true });
        }


        /// <summary>
        /// type
        /// 1 可见用户资料
        /// 2 脱敏可见用户资料
        /// 3 支持查看用户标签
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public ActionResult ShowField(long mallId, long? targetMallId,int type)
        {
            if (!targetMallId.HasValue || targetMallId.Value <= 0)
            {
                targetMallId = Identity.MallID;
            }
            var title = "";
            if (type == 1)
            {
                title = "可见用户资料管理";
            }
            else if (type == 2)
            {
                title = "脱敏可见用户资料管理";
            }
            else if (type == 3)
            {
                title = "BI标签组管理";
            }

            ViewBag.MallID = mallId;
            ViewBag.TargetMallId = targetMallId;
            ViewBag.Type = type;
            ViewBag.Title = title;
            return View();
        }

        public async Task<JsonResult> GetFieldItem(long targetMallId, int type)
        {
            List<string> allData = new List<string>();

            if (type == 1)
            {
                //可见用户资料管理
                var mallcardfieldssettinglist = await mallCardFieldsSettingRepo.GetListAsync(sortExp: t => t.Sort, sortType: SortType.Ascending);
                allData.AddRange(mallcardfieldssettinglist.Select(x => x.Desc).ToList());

            }
            else if (type == 2)
            {
                //脱敏可见用户资料管理
                allData.Add("姓名");
                //allData.Add("手机号");
                allData.Add("身份证");
                allData.Add("详细地址");
                allData.Add("车牌号");
                allData.Add("邮箱");
            }
            else if (type == 3)
            {
                //BI标签组管理
                //调用BI接口，获取mallId下全量标签
                var allBITagGroup =await GetAllBITagGroup_GetMallTags(targetMallId);
                allData.AddRange(allBITagGroup);
            }

            return Json(new { data = allData });
        }

        #endregion 会员客服台配置

        #region 会员客服台-操作台
        /// <summary>
        /// 获取会员客服台
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.MemberServiceDeskShow)]
        public async Task<ActionResult> MemberServiceDeskShow(long mallId, string mobile)
        {
            if (mallId <= 0)
            {
                mallId = Identity.MallID;
            }
            var memberServiceDeskConfig = await memberServiceDeskConfigRepo.GetAsync(t => t.MallID == mallId);
            if (memberServiceDeskConfig == null) memberServiceDeskConfig = new MemberServiceDeskConfig();

            //获取所有的用户资料字段
            var mallcardfieldssettinglist = await mallCardFieldsSettingRepo.GetListAsync();
            ViewBag.mallcardfieldssettinglist = mallcardfieldssettinglist;
            ViewBag.OperateList = memberServiceDeskConfig.OperateList;


            ViewBag.MallID = mallId;
            ViewBag.Mobile = mobile;
            return View();
        }

        /// <summary>
        /// 用户会员查询
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="type"></param>
        /// <param name="key"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.MemberServiceDeskShow)]
        //[HenLongThirdCrm]
        public async Task<ActionResult> MemberSearchResultView(long mallID, int type, string key)
        {
            User user = null;
            MallCard mallCard = null;
            if (mallID <= 0)
            {
                mallID = Identity.MallID;
            }
            if (string.IsNullOrEmpty(key))
            {
                return View();
            }
            var memberServiceDeskConfig = await memberServiceDeskConfigRepo.GetAsync(t => t.MallID == mallID);
            if (memberServiceDeskConfig == null) memberServiceDeskConfig = new MemberServiceDeskConfig();
            var projectconfigObj = await projectConfigRepo.GetAsync(s => s.IDList.Contains(Identity.MallID) && s.Status != Status.Deleted);
            if (projectconfigObj == null || projectconfigObj.IDList == null || projectconfigObj.IDList.Count == 0)
            {
                return View();
            }
            List<long> mallids = projectconfigObj.IDList;

            if (type == 1)
            {
                //根据手机号查询
                user = await userRepo.GetAsync(t => mallids.Contains(t.MallID) && t.Mobile == key && t.Status != Status.Deleted, sortExp: t => t.ID, sortType: SortType.Descending);
            }
            else if (type == 2)
            {
                //根据会员卡号查询
                mallCard = await mallCardRepo.GetAsync(x => x.MallID == mallID && x.CardNo == key && x.Status != Status.Deleted && x.IsBindUser == true); //冻结也可以修改会员
                if(mallCard!=null && mallCard.ID > 0)
                {
                    user = await userRepo.GetAsync(x => x.ID == mallCard.UID);
                }
            }
            else if (type == 3)
            {
                //根据用户ID查询
                long myuserID; 
                if (long.TryParse(key, out myuserID))
                {
                    user = await userRepo.GetAsync(x => x.ID == myuserID && mallids.Contains(mallID) && x.Status != Status.Deleted); //冻结也可以修改会员
                }
            }
            else if (type == 4)
            {
                //根据外部编号查询
                mallCard = await mallCardRepo.GetAsync(x => x.MallID == mallID && x.RefID == key && x.Status != Status.Deleted && x.IsBindUser == true); //冻结也可以修改会员
                if (mallCard != null && mallCard.ID > 0)
                {
                    user = await userRepo.GetAsync(x => x.ID == mallCard.UID);
                }
            }
            else if (type == 5)
            {
                //根据动态会员卡号查询
                var cardNoFromDynamicMemberNo =await MemberCardBusiness.GetMallCardNoByDynamicMemberNo(key);
                //根据会员卡号查询
                mallCard = await mallCardRepo.GetAsync(x => x.MallID == mallID && x.CardNo == cardNoFromDynamicMemberNo && x.Status != Status.Deleted && x.IsBindUser == true); //冻结也可以修改会员
                if (mallCard != null && mallCard.ID > 0)
                {
                    user = await userRepo.GetAsync(x => x.ID == mallCard.UID);
                }
            }

            if (user != null)
            {
                //查询用户资料
                var userinfo = await userInfoRepo.GetAsync(x => x.UID == user.ID);
                if (userinfo != null)
                {
                    if (userinfo.Birthday.HasValue)
                    {
                        //生日填写过的以生日为准计算年龄
                        var nowNum = 0;
                        var birNum = 0;
                        if (int.TryParse(DateTime.Now.ToString("yyyyMMdd"), out nowNum) &&
                            int.TryParse(userinfo.Birthday.Value.ToString("yyyyMMdd"), out birNum))
                        {
                            userinfo.Age = (nowNum - birNum) / 10000;
                        }
                    }
                    //出生年份有值的以出生年份为准计算年龄
                    if (userinfo.BirthorYear.HasValue && userinfo.BirthorYear.Value > 0)
                    {
                        var curYear = Convert.ToInt32(DateTime.Now.ToString("yyyy"));
                        userinfo.Age = (curYear - userinfo.BirthorYear.Value) > 0 ? (curYear - userinfo.BirthorYear.Value) : 0;
                    }
                }

                var msdUserInfoViewModelList = getViewableUserInfo(userinfo, memberServiceDeskConfig.VisibleFieldsList, memberServiceDeskConfig.SensitiveFieldsList);

                ViewBag.User = user;
                ViewBag.MSDUserInfoViewModelList = msdUserInfoViewModelList;

                //查询标签
                var viewableTagList = getViewableUserTag(mallID, userinfo, memberServiceDeskConfig);
                ViewBag.ViewableTagList = viewableTagList;

                //查询会员卡
                if (mallCard == null || mallCard.ID <= 0)
                {
                    mallCard = await mallCardRepo.GetAsync(x => x.MallID == Identity.MallID && x.UID == user.ID && x.Status != Status.Deleted && x.IsBindUser == true);
                }

            }

            //客服台自定义跳转业务操作
            var userId=user!=null?user.ID : 0;
            var mobile = user != null ? user.Mobile : String.Empty;
            var cardNo = mallCard != null ? mallCard.CardNo:String.Empty;
            var customJumplist = getCustomJumpConfig(userId, mobile, cardNo, memberServiceDeskConfig.CustomJumpList);
            ViewBag.CustomJumpList = customJumplist;

            //客服台可操作、客服台可跳转业务操作
            ViewBag.OperateList = memberServiceDeskConfig.OperateList;
            ViewBag.JumpList = memberServiceDeskConfig.JumpList;

            ViewBag.MallList = await mallRepo.GetListAsync(t => t.Status == Status.Normal, includeFieldExp: t => new { t.ID, t.Name });

            //修改手机号相关
            var mallConfig = await mallConfigRepo.GetAsync(t => t.MallID == Identity.MallID);
            ViewBag.mallConfig = mallConfig;
            if (mallConfig != null && mallConfig.IsInternationalMobileNumber)
            {
                var internationalMobileCodeList = await internationalMobileCodeRepo.GetAll();
                ViewBag.internationalMobileCodeList = internationalMobileCodeList;
            }

            ViewBag.MallCard = mallCard;
            ViewBag.MccList = await memberCardConfigRepo.GetList(mallID);
            try
            {
                var gradeCommentRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetGradeCommentConfigAsync(new Service.ContractModel.GetGradeCommentConfigRequest()
                {
                    MallID = mallID
                });

                if (gradeCommentRes.Code == CodeEnum.Success.GetValue() && gradeCommentRes.Data != null && gradeCommentRes.Data.IsOpenGradeComment)
                {
                    ViewBag.GradeCommentList = gradeCommentRes.Data.GradeCommentList;
                }
            }
            catch
            {
            }
            ViewBag.CreatorID = Identity.CMSUser.ID;
            ViewBag.Creator = Identity.CMSUser.Name;

            var bonusRemarkConfig = bonusRemarkConfigRepo.Get(x => x.MallID == mallID);
            if (bonusRemarkConfig != null)
            {
                //过滤掉不显示的
                if (bonusRemarkConfig.BonusRemarkList != null && bonusRemarkConfig.BonusRemarkList.Count > 1)
                {
                    bonusRemarkConfig.BonusRemarkList = bonusRemarkConfig.BonusRemarkList.Where(x => x.IsDisplay == 1).ToList();
                }

                if (bonusRemarkConfig.BonusKfRemarkList != null && bonusRemarkConfig.BonusKfRemarkList.Count > 1)
                {
                    bonusRemarkConfig.BonusKfRemarkList = bonusRemarkConfig.BonusKfRemarkList.Where(x => x.IsDisplay == 1).ToList();
                }
            }

            ViewBag.BonusRemarkConfig = bonusRemarkConfig;

            //客户经理
            if (user != null && user.ID > 0)
            {
                try
                {
                    var cmmRes = await Mc.CMX.Service.Client.APIClient.GetInstance.GetUserManager(new CMX.Service.ContractModel.DTO.API.V1.CM.Param.GetUserManagerRequest()
                    {
                        MallID = mallID,
                        UserID = user.ID
                    });
                    if (cmmRes.Code == CMX.Service.Code.APICode.Success && cmmRes.Data != null)
                    {
                        ViewBag.ManagerRealName = cmmRes.Data.ManagerRealName;
                    }
                }
                catch (Exception ex)
                {

                }
            }

            return View();


        }

        /// <summary>
        /// 平台ID查询会员
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="type"></param>
        /// <param name="key"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.MemberServiceDeskShow)]
        //[HenLongThirdCrm]
        public async Task<ActionResult> PlatFormSearchResultView(long mallID, int type, string key)
        {
            User user = null;
            MallCard mallCard = null;
            if (mallID <= 0)
            {
                mallID = Identity.MallID;
            }
            if (string.IsNullOrEmpty(key))
            {
                return View();
            }
            var projectconfigObj = await projectConfigRepo.GetAsync(s => s.IDList.Contains(Identity.MallID) && s.Status != Status.Deleted);

            long userId = 0;
            if (type == 1)
            {
                //根据公众号openid查询
                var userSnsInfo = await userSNSInfoRepo.GetAsync(t => t.MallID == mallID && t.OauthID == key && t.Status == Status.Normal && t.SNSEnum == SNSType.WeiXin);
                if (userSnsInfo!=null)
                {
                    userId = userSnsInfo.UserID;
                }
            }
            else if (type == 2)
            {
                //根据小程序openid查询
                var wxOpenIDAndMini = await wxOpenidAndMimiRepo.GetAsync(t => t.MallID == mallID && t.MiniOpenID == key && t.Status == Status.Normal);
                if (wxOpenIDAndMini != null)
                {
                    var userSnsInfo = await userSNSInfoRepo.GetAsync(t => t.MallID == mallID && t.OauthID == wxOpenIDAndMini.OpenID && t.Status == Status.Normal && t.SNSEnum == SNSType.WeiXin);
                    if (userSnsInfo!=null)
                    {
                        userId = userSnsInfo.UserID;
                    }
                }
            }
            else if (type == 3)
            {
                //根据支付宝UID查询
                var userSnsInfo = await userSNSInfoRepo.GetAsync(t => t.MallID == mallID && t.OauthID == key && t.Status == Status.Normal && t.SNSEnum == SNSType.AliPay);
                if (userSnsInfo != null)
                {
                    userId = userSnsInfo.UserID;
                }

            }
            else if (type == 4)
            {
                //根据云闪付userId查询
                var userSnsInfo = await userSNSInfoRepo.GetAsync(t => t.MallID == mallID && t.OauthID == key && t.Status == Status.Normal && t.SNSEnum == SNSType.Yunshanfu);
                if (userSnsInfo != null)
                {
                    userId = userSnsInfo.UserID;
                }

            }
            else if (type == 5)
            {
                //根据抖音openid查询
                var userSnsInfo = await userSNSInfoRepo.GetAsync(t => t.MallID == mallID && t.OauthID == key && t.Status == Status.Normal && t.SNSEnum == SNSType.DouyinByLaike);
                if (userSnsInfo != null)
                {
                    userId = userSnsInfo.UserID;
                }

            }
            else if (type == 6)
            {
                //根据美团/点评openid查询
                var userSnsInfo = await userSNSInfoRepo.GetAsync(t => t.MallID == mallID && t.OauthID == key && t.Status == Status.Normal && (t.SNSEnum == SNSType.MeiTuanByMT || t.SNSEnum == SNSType.MeiTuanByDP));
                if (userSnsInfo != null)
                {
                    userId = userSnsInfo.UserID;
                }
            }
            else if (type == 7)
            {
                //根据美团/点评会员卡号查询
                var mallCardSNS = await mallCardSNSRepo.GetAsync(t => t.MallID == mallID && t.RefID == key && t.Status != Status.Deleted && (t.SNSType == SNSType.MeiTuanByMT || t.SNSType == SNSType.MeiTuanByDP));
                if (mallCardSNS != null)
                {
                    userId = mallCardSNS.UserID;
                }
            }

            //根据用户ID查询
            if (userId>0)
            {
                user = await userRepo.GetAsync(x => x.ID == userId && x.Status != Status.Deleted); //冻结也可以修改会员
            }

            if (user != null && (mallCard == null || mallCard.ID <= 0))
            {
                mallCard = await mallCardRepo.GetAsync(x => x.MallID == Identity.MallID && x.UID == user.ID && x.Status != Status.Deleted && x.IsBindUser == true);
            }
            ViewBag.User = user;
            ViewBag.MallCard = mallCard;
            ViewBag.MccList = await memberCardConfigRepo.GetList(mallID);
            return View();
        }

        /// <summary>
        /// 注销日志查询
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="type"></param>
        /// <param name="key"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.MemberServiceDeskShow)]
        //[HenLongThirdCrm]
        public async Task<ActionResult> LogOffSearchResultView(long mallID, int type, string key)
        {
            if (mallID <= 0)
            {
                mallID = Identity.MallID;
            }
            if (string.IsNullOrEmpty(key))
            {
                return View();
            }

            var projectconfigObj = await projectConfigRepo.GetAsync(s => s.IDList.Contains(Identity.MallID) && s.Status != Status.Deleted);
            if (projectconfigObj == null || projectconfigObj.IDList == null || projectconfigObj.IDList.Count == 0)
            {
                return View();
            }
            List<long> mallids = projectconfigObj.IDList;

            long count = 0;
            if (type == 1)
            {
                //用户注销日志查询
                var list =await userLoginOffHistoryRepo.GetListAsync(x => mallids.Contains(x.MallID) && x.Mobile.Equals(key));
                count = list.Count();
                ViewBag.Models = list;
            }
            else if (type == 2)
            {
                //会员注销日志查询
                var list =await memberLoginOffHistoryRepo.GetListAsync(x => mallids.Contains(x.MallID) && x.Mobile.Equals(key));
                count = list.Count();
                ViewBag.Models = list;
            }

            ViewBag.Count = count;
            ViewBag.Type = type;
            return View();
        }


        /// <summary>
        /// 切换一级table[基础信息、会员卡信息、积分信息]
        /// </summary>
        [CheckPermission(PermissionList.MemberServiceDeskShow)]
        //[HenLongThirdCrm]
        public async Task<ActionResult> FirstTableView(long mallID,long userId, int type)
        {
            if (type == 1)
            {
                var mallcard =await mallCardRepo.GetAsync(x => x.MallID == Identity.MallID && x.UID == userId && x.Status!=Status.Deleted && x.IsBindUser == true);
                ViewBag.MallCard = mallcard;
                ViewBag.MallList = await mallRepo.GetListAsync(t => t.Status == Status.Normal, includeFieldExp: t => new { t.ID, t.Name });
                var userContext = await ThirdPartContext.GetUserHelper(mallID);
                var crmType = await userContext.CRMType(mallID);
                ViewBag.CrmType = crmType;
                if (crmType == 6 && mallcard != null)
                {
                    var res = await userContext.GetConsBonusSum(mallID: mallcard.MallID, UID: mallcard.UID);
                    if (res.Code == 1 && res.Data != null)
                    {
                        ViewBag.GetConsBonusSumModel = res.Data;
                    }
                }

                return View("BaseInfoView");
            }
            else if (type == 2)
            {
                var getMallCardUpDeConditionRes =await GetMallCardUpDeCondition(mallID, userId);
                ViewBag.MallCardUpConditionTitle= getMallCardUpDeConditionRes.Item1;
                ViewBag.MallCardDeConditionTitle = getMallCardUpDeConditionRes.Item2;
                return View("CardInfoView");
            }
            else if (type ==3)
            {
                var memberServiceDeskConfig = await memberServiceDeskConfigRepo.GetAsync(t => t.MallID == mallID);
                if (memberServiceDeskConfig == null) memberServiceDeskConfig = new MemberServiceDeskConfig();
                ViewBag.CanViewConsume = memberServiceDeskConfig.CanViewConsume;

                ViewBag.UserGroupID = 0;
                var mall = await mallRepo.GetAsync(x => x.ID == mallID);
                if (mall != null)
                {
                    ViewBag.UserGroupID = mall.GroupID;
                }

                return View("BonusInfoView");
            }
            else
            {
                return View();
            }
        }

        /// <summary>
        /// 获取升级进度、降保级进度
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="userId"></param>
        /// <returns></returns>
        private async Task<Tuple<string,string>> GetMallCardUpDeCondition(long mallId,long userId)
        {
            var mallCardUpConditionTitle = string.Empty;
            var mallCardDeConditionTitle = string.Empty;
            #region 获取会员升级进度
            try
            {
                var mallCardUpCondition = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardUpConditionAsync(new Service.ContractModel.GradeMarginConditionModelRequest()
                {
                    MallID = mallId,
                    UserID = userId
                });

                if (mallCardUpCondition.Code == 1)
                {
                    if (mallCardUpCondition.Data != null && mallCardUpCondition.Data.GradeConditionList != null && mallCardUpCondition.Data.GradeConditionList.Count > 0)
                    {
                        // List<ApiCModel.GradeConditionCModel> conditionList = new List<ApiCModel.GradeConditionCModel>();
                        foreach (var item in mallCardUpCondition.Data.GradeConditionList)
                        {
                            if (!string.IsNullOrEmpty(mallCardUpConditionTitle))
                            {
                                mallCardUpConditionTitle += "或者";
                            }
                            //var conditionTitle = string.Empty;
                            switch (item.UpGradeTimeCondition)
                            {
                                case UpGradeTimeCondition.AllTime:
                                    if (item.UpGradeCondition == UpGradeCondition.BonusGreater || item.UpGradeCondition == UpGradeCondition.ConsumeBonusGreater)
                                    {
                                        mallCardUpConditionTitle += "累计再获得";
                                    }
                                    else if (item.UpGradeCondition == UpGradeCondition.MoneyGreater)
                                    {
                                        mallCardUpConditionTitle += "累计再消费";
                                    }
                                    break;
                                case UpGradeTimeCondition.CurrentDay:
                                    if (item.UpGradeCondition == UpGradeCondition.BonusGreater || item.UpGradeCondition == UpGradeCondition.ConsumeBonusGreater)
                                    {
                                        mallCardUpConditionTitle += "今日再获得";
                                    }
                                    else if (item.UpGradeCondition == UpGradeCondition.MoneyGreater)
                                    {
                                        mallCardUpConditionTitle += "今日再消费";
                                    }
                                    break;
                                case UpGradeTimeCondition.CurrentMonth:
                                    if (item.UpGradeCondition == UpGradeCondition.BonusGreater || item.UpGradeCondition == UpGradeCondition.ConsumeBonusGreater)
                                    {
                                        mallCardUpConditionTitle += "本月再获得";
                                    }
                                    else if (item.UpGradeCondition == UpGradeCondition.MoneyGreater)
                                    {
                                        mallCardUpConditionTitle += "本月再消费";
                                    }
                                    break;
                                case UpGradeTimeCondition.CurrentTotalYear:
                                    if (item.UpGradeCondition == UpGradeCondition.BonusGreater || item.UpGradeCondition == UpGradeCondition.ConsumeBonusGreater)
                                    {
                                        mallCardUpConditionTitle += "自升级之日起" + item.GradeYearCondition.GetDesc() + "内再获得";
                                    }
                                    else if (item.UpGradeCondition == UpGradeCondition.MoneyGreater)
                                    {
                                        mallCardUpConditionTitle += "自升级之日起" + item.GradeYearCondition.GetDesc() + "内再消费";
                                    }
                                    break;
                                case UpGradeTimeCondition.FiscalYear:
                                    if (item.UpGradeCondition == UpGradeCondition.BonusGreater || item.UpGradeCondition == UpGradeCondition.ConsumeBonusGreater)
                                    {
                                        mallCardUpConditionTitle += "本财年再获得";
                                    }
                                    else if (item.UpGradeCondition == UpGradeCondition.MoneyGreater)
                                    {
                                        mallCardUpConditionTitle += "本财年再消费";
                                    }
                                    break;
                                case UpGradeTimeCondition.ForThreeMonth:
                                    if (item.UpGradeCondition == UpGradeCondition.BonusGreater || item.UpGradeCondition == UpGradeCondition.ConsumeBonusGreater)
                                    {
                                        mallCardUpConditionTitle += "连续三个月再获得";
                                    }
                                    else if (item.UpGradeCondition == UpGradeCondition.MoneyGreater)
                                    {
                                        mallCardUpConditionTitle += "连续三个月再消费";
                                    }
                                    break;
                                case UpGradeTimeCondition.RecentlyOne180Days:
                                    if (item.UpGradeCondition == UpGradeCondition.BonusGreater || item.UpGradeCondition == UpGradeCondition.ConsumeBonusGreater)
                                    {
                                        mallCardUpConditionTitle += "最近180天再获得";
                                    }
                                    else if (item.UpGradeCondition == UpGradeCondition.MoneyGreater)
                                    {
                                        mallCardUpConditionTitle += "最近180天再消费";
                                    }
                                    break;
                                case UpGradeTimeCondition.RecentlyOneNinetyDays:
                                    if (item.UpGradeCondition == UpGradeCondition.BonusGreater || item.UpGradeCondition == UpGradeCondition.ConsumeBonusGreater)
                                    {
                                        mallCardUpConditionTitle += "最近90天再获得";
                                    }
                                    else if (item.UpGradeCondition == UpGradeCondition.MoneyGreater)
                                    {
                                        mallCardUpConditionTitle += "最近90天再消费";
                                    }
                                    break;
                                case UpGradeTimeCondition.RecentlyOneThirtyDays:
                                    if (item.UpGradeCondition == UpGradeCondition.BonusGreater || item.UpGradeCondition == UpGradeCondition.ConsumeBonusGreater)
                                    {
                                        mallCardUpConditionTitle += "最近30天再获得";
                                    }
                                    else if (item.UpGradeCondition == UpGradeCondition.MoneyGreater)
                                    {
                                        mallCardUpConditionTitle += "最近30天再消费";
                                    }
                                    break;
                                case UpGradeTimeCondition.RecentlyOneYear:
                                    if (item.UpGradeCondition == UpGradeCondition.BonusGreater || item.UpGradeCondition == UpGradeCondition.ConsumeBonusGreater)
                                    {
                                        mallCardUpConditionTitle += "最近一年再获得";
                                    }
                                    else if (item.UpGradeCondition == UpGradeCondition.MoneyGreater)
                                    {
                                        mallCardUpConditionTitle += "最近一年再消费";
                                    }
                                    break;
                                case UpGradeTimeCondition.TotalYear:
                                    if (item.UpGradeCondition == UpGradeCondition.BonusGreater || item.UpGradeCondition == UpGradeCondition.ConsumeBonusGreater)
                                    {
                                        mallCardUpConditionTitle += "办卡之日起" + item.GradeYearCondition.GetDesc() + "内再获得";
                                    }
                                    else if (item.UpGradeCondition == UpGradeCondition.MoneyGreater)
                                    {
                                        mallCardUpConditionTitle += "办卡之日起" + item.GradeYearCondition.GetDesc() + "内再消费";
                                    }
                                    break;
                            }

                            //ApiCModel.GradeConditionCModel condition = new ApiCModel.GradeConditionCModel();
                            if (item.UpGradeCondition == UpGradeCondition.BonusGreater)
                            {
                                mallCardUpConditionTitle += "<span style='color:red;'>" + item.ConditionValue + "</span>积分值，";
                            }
                            else if (item.UpGradeCondition == UpGradeCondition.MoneyGreater)
                            {
                                mallCardUpConditionTitle += "<span style='color:red;'>" + item.ConditionValue + "</span>元，";
                            }
                            else if (item.UpGradeCondition == UpGradeCondition.ConsumeBonusGreater)
                            {
                                mallCardUpConditionTitle += "<span style='color:red;'>" + item.ConditionValue + "</span>消费积分，";
                            }
                            //condition.ConditionValue = item.ConditionValue;
                            //condition.ConditionTitle = conditionTitle;
                            //condition.ProgressRate = item.ProgressRate;
                            //conditionList.Add(condition);
                        }
                        if (!string.IsNullOrEmpty(mallCardUpConditionTitle))
                        {
                            mallCardUpConditionTitle += "升级为" + "<span style='color:red;'>" + mallCardUpCondition.Data.MemberCardName + "</span>";
                        }
                        ViewBag.MallCardUpConditionTitle = mallCardUpConditionTitle;
                        //result.Data.NextMemberCardName = list.MemberCardName;
                        //result.Data.GradeConditionList = conditionList;
                    }
                }
            }
            catch (Exception ex)
            {

            }
            #endregion
            #region 获取会员降级预计算记录
            try
            {
                var mallCardDeCondition = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardPreDeConditionAsync(new Service.ContractModel.GetMallCardPreDeConditionRequest()
                {
                    MallID = mallId,
                    UserID = userId
                });
                if (mallCardDeCondition.Code == 1 && mallCardDeCondition.Data != null && mallCardDeCondition.Data.MallCardPreDeDetailList?.Count > 0)
                {
                    var mallcardDeDetail = mallCardDeCondition.Data.MallCardPreDeDetailList[0];
                    switch (mallcardDeDetail.DeGradeTimeCondition)
                    {
                        case DeGradeTimeCondition.CurrentTotalYear:
                            mallCardDeConditionTitle += "自升级之日起" + mallcardDeDetail.GradeTimeYearCondition.GetDesc();
                            break;
                        case DeGradeTimeCondition.FiscalYear:
                            mallCardDeConditionTitle += "本财年";
                            break;
                        case DeGradeTimeCondition.RecentlyOneYear:
                            mallCardDeConditionTitle += "最近一年";
                            break;
                    };

                    switch (mallcardDeDetail.DeGradeCondition)
                    {
                        case DeGradeCondition.BonusLess:
                            mallCardDeConditionTitle += "累计获得<span style='color:red;'>" + mallcardDeDetail.MallCardConditionValue + "/" + mallcardDeDetail.ConditionValue + "</span>积分值";
                            break;
                        case DeGradeCondition.MoneyLess:
                            mallCardDeConditionTitle += "累计消费<span style='color:red;'>" + mallcardDeDetail.MallCardConditionValue + "/" + mallcardDeDetail.ConditionValue + "</span>元";
                            break;
                        case DeGradeCondition.ConsumeTimeLess:
                            mallCardDeConditionTitle += "累计消费<span style='color:red;'>" + mallcardDeDetail.MallCardConditionValue + "/" + mallcardDeDetail.ConditionValue + "</span>次";
                            break;
                        case DeGradeCondition.ConsumeBonusLess:
                            mallCardDeConditionTitle += "累计获得<span style='color:red;'>" + mallcardDeDetail.MallCardConditionValue + "/" + mallcardDeDetail.ConditionValue + "</span>消费积分";
                            break;
                    };

                    if (mallcardDeDetail.IsDe)
                    {
                        mallCardDeConditionTitle += "，保留当前等级，否则降级为" + "<span style='color:red;'>" + mallcardDeDetail.TitleAfter + "</span>";
                    }
                    else
                    {
                        mallCardDeConditionTitle += "，保留当前等级";
                    }

                    ViewBag.MallCardDeConditionTitle = mallCardDeConditionTitle;
                }
            }
            catch (Exception ex)
            {

            }
            #endregion

            return new Tuple<string, string>(mallCardUpConditionTitle, mallCardDeConditionTitle);
        }

        /// <summary>
        /// 切换二级table
        /// </summary>
        [CheckPermission(PermissionList.MemberServiceDeskShow)]
        //[HenLongThirdCrm]
        public async Task<ActionResult> SecondTableView(long mallID, long userId, int firstTableType, int secondTableType, string jsFunc, int pageIndex = 1, int pageSize = 10)
        {
            var cmsUser = Identity.CMSUser;
            if (userId <= 0)
            {
                return View();
            }

            var projectconfigObj = await projectConfigRepo.GetAsync(s => s.IDList.Contains(Identity.MallID) && s.Status != Status.Deleted);
            if (projectconfigObj != null)
            {
                //基础信息
                if (firstTableType == 1)
                {
                    //手机号变更记录
                    if (secondTableType == 1)
                    {
                        var data = await changeMobileHistoryRepo.GetListAsync(g => projectconfigObj.IDList.Contains(g.MallID) && g.UserID == userId,
                        sortExp: s => s.CreateTime, sortType: SortType.Descending);
                        ViewBag.Models = data;
                        return View("BaseInfoMobileChangeListView");
                    }
                    //用户冻结解冻记录
                    else if (secondTableType == 2)
                    {
                        var data = await changeUserStatusHistoryRepo.GetListAsync(g => projectconfigObj.IDList.Contains(g.MallID) && g.TableKeyID == userId && g.UserUpdateStatusType == UserUpdateStatusType.User,sortExp: s => s.ID, sortType: SortType.Descending);
                        ViewBag.Models = data;
                        return View("BaseInfoUserMemberFreListView");
                    }
                    //会员冻结解冻记录
                    else if (secondTableType == 3)
                    {
                        var mallcard = await mallCardRepo.GetAsync(x => x.MallID == Identity.MallID && x.UID == userId && x.Status != Status.Deleted && x.Status != Status.Deleted && x.IsBindUser == true);
                        if (mallcard != null)
                        {
                            var data = await changeUserStatusHistoryRepo.GetListAsync(g => g.MallID == mallID && g.TableKeyID == mallcard.ID && g.UserUpdateStatusType == UserUpdateStatusType.MallCard,sortExp: s => s.CreateTime, sortType: SortType.Descending);
                            ViewBag.Models = data;
                        }
                        return View("BaseInfoUserMemberFreListView");
                    }
                    //平台账号绑定信息
                    else if (secondTableType == 4)
                    {
                        var userSnsInfo = await userSNSInfoRepo.GetAsync(x => x.MallID == Identity.MallID && x.UserID == userId && x.Status == Status.Normal && x.SNSEnum == SNSType.WeiXin, sortExp: t => t.UpdateTime, sortType: SortType.Descending);
                        if (userSnsInfo != null)
                        {
                            ViewBag.openID = userSnsInfo.OauthID;
                            ViewBag.UserSNSInfo = userSnsInfo;
                            //微信openid与小程序openid关联表
                            var wxMiniList = await wxOpenidAndMimiRepo.GetListAsync(t => t.MallID == Identity.MallID && t.OpenID == userSnsInfo.OauthID && t.Status == Status.Normal);
                            ViewBag.WXOpenidAndMimiList = wxMiniList;
                        }

                        //SNS用户信息(支付宝用户)
                        var userSnsInfoByAli = await userSNSInfoRepo.GetAsync(x => x.MallID == Identity.MallID && x.UserID == userId && x.Status == Status.Normal && x.SNSEnum == SNSType.AliPay, sortExp: t => t.UpdateTime, sortType: SortType.Descending);
                        ViewBag.UserSnsInfoByAli = userSnsInfoByAli;

                        //SNS用户信息(抖音用户)
                        var userSnsInfoDouYin = await userSNSInfoRepo.GetAsync(x => x.MallID == Identity.MallID && x.UserID == userId && x.Status == Status.Normal && x.SNSEnum == SNSType.DouYin, sortExp: t => t.UpdateTime, sortType: SortType.Descending);
                        ViewBag.UserSnsInfoDouYin = userSnsInfoDouYin;

                        //SNS用户信息(美团用户)
                        var userSnsInfoMeiTuan = await userSNSInfoRepo.GetListAsync(x => x.MallID == Identity.MallID && x.UserID == userId && x.Status == Status.Normal && x.SNSEnum == SNSType.MeiTuanByMT, sortExp: t => t.UpdateTime, sortType: SortType.Descending);
                        ViewBag.UserSnsInfoMeiTuan = userSnsInfoMeiTuan;

                        //SNS用户信息(点评用户)
                        var userSnsInfoDianPing = await userSNSInfoRepo.GetListAsync(x => x.MallID == Identity.MallID && x.UserID == userId && x.Status == Status.Normal && x.SNSEnum == SNSType.MeiTuanByDP, sortExp: t => t.UpdateTime, sortType: SortType.Descending);
                        ViewBag.UserSnsInfoDianPing = userSnsInfoDianPing;

                        //美团会员卡号
                        var meituanCardSNS = await mallCardSNSRepo.GetAsync(x => x.MallID == Identity.MallID && x.UserID == userId && x.Status != Status.Deleted && x.SNSType == SNSType.MeiTuanByMT);
                        ViewBag.MeituanCardSNS = meituanCardSNS;

                        //点评会员卡号
                        var dianpingCardSNS = await mallCardSNSRepo.GetAsync(x => x.MallID == Identity.MallID && x.UserID == userId && x.Status != Status.Deleted && x.SNSType == SNSType.MeiTuanByDP);
                        ViewBag.DianpingCardSNS = dianpingCardSNS;

                        ViewBag.MeiTuanPointAuthHis = await meiTuanMemberPointAuthHisRepo.GetLatestByUserAsync(Identity.MallID, userId, SNSType.MeiTuanByMT);
                        ViewBag.DianPingPointAuthHis = await meiTuanMemberPointAuthHisRepo.GetLatestByUserAsync(Identity.MallID, userId, SNSType.MeiTuanByDP);

                        // 抖音来客绑定信息
                        var douyinUserSNSInfo = await douyinUserSNSInfoRepo.GetAsync(t => t.UserID == userId && t.MallID == Identity.MallID && t.Status == Status.Normal);
                        if (douyinUserSNSInfo == null)
                        {
                            var mallInfo = await mallRepo.GetAsync(t => t.ID == Identity.MallID);
                            // 是否是集团会员池统一配置
                            if (mallInfo != null && mallInfo.MemberPoolID != null)
                            {
                                var douyinMemberPoolConfig = await douyinMemberCardConfigRepo.GetAsync(x => x.UserBusinessID == mallInfo.MemberPoolID && x.Status == Status.Normal && x.IsOpen == true);
                                if (douyinMemberPoolConfig != null)
                                {
                                    // 是集团统一配置
                                    douyinUserSNSInfo = await douyinUserSNSInfoRepo.GetAsync(t => t.UserID == userId && t.AccountId == douyinMemberPoolConfig.AccountId && t.Status == Status.Normal);
                                }
                            }
                        }
                        ViewBag.DouyinUserSNSInfo = douyinUserSNSInfo;

                        // 抖音来客无感积分授权信息：与绑定记录同 MallID + openid + AuthType 查询，UserID 冲突则不展示
                        if (douyinUserSNSInfo != null && !string.IsNullOrWhiteSpace(douyinUserSNSInfo.OpenId))
                        {
                            var authMallId = douyinUserSNSInfo.MallID;
                            var authRecord = await userDouyinAuthRecordRepo.GetByRefAsync(authMallId, douyinUserSNSInfo.OpenId, DouyinAuthType.SelfPoints, douyinUserSNSInfo.UserID, douyinUserSNSInfo.AccountId);
                            if (authRecord != null && authRecord.UserID != 0 && authRecord.UserID != userId)
                            {
                                authRecord = null;
                            }
                            ViewBag.UserDouyinAuthRecord = authRecord;

                            DateTime? lastAuthorizedTime = null;
                            if (authRecord != null)
                            {
                                if (authRecord.AuthStatus == DouyinAuthStatus.Authorized)
                                {
                                    lastAuthorizedTime = authRecord.EventTime;
                                }
                                else
                                {
                                    // 取消后仍保留最近一次授权成功时间（PRD：取消保留最近授权时间）
                                    var lastAuthorized = await userDouyinAuthRecordHistoryRepo.GetLastAuthorizedByMallAndRefAsync(authMallId, douyinUserSNSInfo.OpenId, douyinUserSNSInfo.UserID,DouyinAuthType.SelfPoints);
                                    if (lastAuthorized != null)
                                    {
                                        lastAuthorizedTime = lastAuthorized.EventTime;
                                    }
                                }
                            }
                            ViewBag.DouyinLastAuthorizedTime = lastAuthorizedTime;
                        }

                        return View("BaseInfoSNSListView");
                    }
                    //用户资料修改记录
                    else if (secondTableType == 5)
                    {
                        var res = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserInfoChangeHistoryAsync(new Service.ContractModel.GetUserInfoChangeHistoryRequest()
                        {
                            MallID = mallID,
                            UserID = userId,
                            PageIndex = pageIndex,
                            PageSize = pageSize
                        });
                        if (res.Code == CodeEnum.Success.GetValue() && res.Data!=null)
                        {
                            var data = res.Data.List;
                            var count = res.Data.TotalCount;
                            var pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)count, "getSecondList({0})");
                            ViewBag.pager = pager;
                            ViewBag.Models = data;
                        }

                        return View("BaseInfoUserInfoChangeListView");
                    }
                    else
                    {
                        return View();
                    }
                }
                //会员卡信息
                else if (firstTableType == 2)
                {
                    //升降级记录 
                    try
                    {
                        var gradeResponse = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetGradeRecordAsync(new Service.ContractModel.GetGradeRecordRequest()
                        {
                            MallID = mallID,
                            UserID = userId
                        });
                        if (gradeResponse.Code == 1 && gradeResponse.Data?.Count > 0)
                        {
                            ViewBag.GradeRecordList = ModelConverter.ConvertObject<List<Service.ContractModel.GradeRecordCModel>, List<GradeRecord>>(gradeResponse.Data);
                        }

                        var memcardconfiglist = await memberCardConfigRepo.GetListAsync(x => x.MallID == Identity.MallID && x.Status == Status.Normal);
                        ViewBag.memcardconfiglist = memcardconfiglist;
                    }
                    catch (Exception ex)
                    {

                    }
                    return View("CardInfoGradeRecordListView");
                }
                //积分信息
                else if (firstTableType == 3)
                {
                    if (secondTableType == 1)
                    {
                        var bonusRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetBonusHistoryListAsyncV2(new Service.ContractModel.BonusHistoryCModelRequest() { MallID = Identity.MallID, UserID = userId, PageIndex = pageIndex, PageSize = pageSize });
                        if (bonusRes.Code == 1)
                        {
                            if (bonusRes.Data != null && bonusRes.Data.BonusHistoryList != null && bonusRes.Data.BonusHistoryList.Count > 0)
                            {
                                List<BonusHistoryViewModel> bhList = new List<BonusHistoryViewModel>();
                                if (cmsUser != null
                                    && cmsUser.ID > 0
                                    && cmsUser.DataPermission != null
                                    && cmsUser.DataPermission.DataControlList?.Count > 0
                                    && cmsUser.DataPermission.DataControlList.Contains(102)
                                    && cmsUser.DataPermission.IsDataControl
                                    && cmsUser.DataPermission.IsControlQuery
                                    && cmsUser.DataPermission.DataControlByMonth.HasValue)
                                {
                                    DateTime curTime = DateTime.Now;
                                    var bonusStartTime = curTime.Date.AddMonths(-cmsUser.DataPermission.DataControlByMonth.Value);
                                    var bonusList = bonusRes.Data.BonusHistoryList.Where(t => t.BonusTime >= bonusStartTime).ToList();
                                    if (bonusList?.Count > 0)
                                    {
                                        bonusList.ForEach(t => bhList.Add(new BonusHistoryViewModel()
                                        {
                                            BonusTime = t.BonusTime.HasValue ? t.BonusTime.Value.ToString("yyyy-MM-dd HH:mm:ss") : "",
                                            Bonus = Math.Round(t.Bonus, 3, MidpointRounding.AwayFromZero),
                                            Desc = t.Desc,
                                            BonusType = t.BonusType,
                                            MallName = t.MallName
                                        }));
                                    }
                                }
                                else
                                {
                                    bonusRes.Data.BonusHistoryList.ForEach(t => bhList.Add(new BonusHistoryViewModel()
                                    {
                                        BonusTime = t.BonusTime.HasValue ? t.BonusTime.Value.ToString("yyyy-MM-dd HH:mm:ss") : "",
                                        Bonus = Math.Round(t.Bonus, 3, MidpointRounding.AwayFromZero),
                                        Desc = t.Desc,
                                        BonusType = t.BonusType,
                                        MallName = t.MallName
                                    }));
                                }

                                ViewBag.Models = bhList;
                            }
                        }

                        return View("BonusInfoBHListView");
                    }
                    else if (secondTableType == 2)
                    {
                        try
                        {
                            var expiredBounsRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserExpiredBounsAsync(new Service.ContractModel.UserExpiredBounsRequest()
                            {
                                MallID = mallID,
                                UserID = userId
                            });

                            if (expiredBounsRes.Code == 1)
                            {
                                if (expiredBounsRes.Data != null)
                                {
                                    UserExpiredBounsViewModel userExpiredBouns = new UserExpiredBounsViewModel();
                                    userExpiredBouns.ClearTime = expiredBounsRes.Data.ClearTime;
                                    userExpiredBouns.RealClearTime = expiredBounsRes.Data.RealClearTime;
                                    userExpiredBouns.Bonus = expiredBounsRes.Data.Bonus;
                                    if (expiredBounsRes.Data.ExpiredBounsDetails?.Count > 0)
                                    {
                                        userExpiredBouns.ExpiredBounsDetails = new List<ExpiredBounsDetail>();
                                        expiredBounsRes.Data.ExpiredBounsDetails.ForEach(t => userExpiredBouns.ExpiredBounsDetails.Add(new ExpiredBounsDetail()
                                        {
                                            ClearTime = t.ClearTime,
                                            Bonus = Math.Round(t.Bonus, 3, MidpointRounding.AwayFromZero)
                                        }));
                                    }

                                    ViewBag.UserExpiredBouns = userExpiredBouns;
                                }
                            }
                        }
                        catch (Exception ex)
                        {

                        }
                        return View("BonusInfoBHClearListView");
                    }
                    else if (secondTableType == 3)
                    {
                        var list=await consBonusHistoryRepo.GetListWeb(mallID, 0, userId, pageIndex, pageSize);
                        var count = await consBonusHistoryRepo.GetCountWeb(mallID, 0, userId);
                        var pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)count, "getSecondList({0})");
                        ViewBag.pager = pager;
                        ViewBag.ConsBonusHistoryList = list;

                        if (list?.Count > 0)
                        {
                            var tradeIDs = list.Select(x => x.TradeID).ToList();
                            var consumeList = await consumeRepo.GetListAsync(t => tradeIDs.Contains(t.TradeID) && t.MallID == mallID, includeFieldExp: t => new { t.TotalAmount, t.TradeID });
                            ViewBag.ConsumeList = consumeList;
                        }
                        ViewBag.memberCardConfigList = await memberCardConfigRepo.GetListAsync(t => t.MallID == mallID && t.Status == Status.Normal, includeFieldExp: t => new { t.ID, t.Title });

                        return View("BonusInfoConsumeListView");
                    }
                    else if(secondTableType == 4)
                    {
                        return View("BonusInfoZsskHuiDouList");
                    }
                    return View();
                }
                else
                {
                    return Json(new { success = false, err = "仅支持基础信息、会员卡信息、积分信息" });
                }
            }

            return View();
        }

        /// <summary>
        /// 获取可见的用户资料
        /// </summary>
        /// <param name="userinfo"></param>
        /// <param name="visibleFieldsList"></param>
        /// <param name="sensitiveFieldsList"></param>
        /// <returns></returns>
        private List<MSDUserInfoViewModel> getViewableUserInfo(UserInfo userinfo, List<MallCardFieldsSetting> visibleFieldsList, List<MallCardFieldsSetting> sensitiveFieldsList)
        {
            List<MSDUserInfoViewModel> data = new List<MSDUserInfoViewModel>();
            if (visibleFieldsList == null) { return data; }
            bool isSName = false;
            bool isSIdCardNumber = false;
            bool isSMobile = false;
            bool isSHomeAddress = false;
            bool isSEmail = false;
            bool isSCarNumber = false;
            if(sensitiveFieldsList!=null && sensitiveFieldsList.Count > 0)
            {
                foreach(var item in sensitiveFieldsList)
                {
                    switch (item.Name){
                        case "UserName":
                            isSName = true; break;
                        case "IDNum":
                            isSIdCardNumber = true;  break;
                        case "??":
                            isSMobile = true; break;
                        case "Address":
                            isSHomeAddress = true; break;
                        case "Email":
                            isSEmail = true; break;
                        case "CarNO":
                            isSCarNumber = true; break;
                    }
                }
            }

            foreach (var item in visibleFieldsList)
            {
                MSDUserInfoViewModel model = new MSDUserInfoViewModel();
                model.Key = item.Desc;

                if (item.Type == MallCardFieldsType.Password) { continue;}
                if (item.Type == MallCardFieldsType.Credentials)
                {
                    var credentialsType = userinfo.CredentialsType;
                    var value = userinfo.Credentials;
                    model.Key = "证件类型";
                    model.Value = credentialsType == CredentialsType.Nil?"":credentialsType.Description();
                    data.Add(model);

                    MSDUserInfoViewModel model_2 = new MSDUserInfoViewModel();
                    model_2.Key = "证件";
                    model_2.Value = value;
                    data.Add(model_2);
                }
                else if (item.Type == MallCardFieldsType.Text || item.Type == MallCardFieldsType.VehicleNumber || item.Type == MallCardFieldsType.Area)
                {
                    var value = "";
                    if (item.OpenMallCardField == OpenMallCardField.UserName)
                    {
                        value = userinfo.UserName;
                        if (isSName && !string.IsNullOrEmpty(userinfo.UserName))
                        {
                            value = Mc.ClientUser.Util.Common.ReplaceWithSpecialChars(userinfo.UserName, 1, 0, isReplace: true);
                        }
                    }
                    else if (item.OpenMallCardField == OpenMallCardField.IDNum)
                    {
                        value = userinfo.IDNum;
                        if (isSIdCardNumber && !string.IsNullOrEmpty(userinfo.IDNum))
                        {
                            value = Mc.ClientUser.Util.Common.ReplaceWithSpecialChars(userinfo.IDNum, 3, 4, isReplace: true);
                        }
                    }
                    else if (item.OpenMallCardField == OpenMallCardField.Address)
                    {
                        value = userinfo.Address;
                        if (isSHomeAddress && !string.IsNullOrEmpty(userinfo.Address))
                        {
                            value = Mc.ClientUser.Util.Common.ReplaceWithSpecialChars(userinfo.Address, 3, 0, isReplace: true);
                        }
                    }
                    else if (item.OpenMallCardField == OpenMallCardField.Business)
                    {
                        value = userinfo.Business;
                    }
                    else if (item.OpenMallCardField == OpenMallCardField.Email)
                    {
                        value = userinfo.Email;
                        if (isSEmail && !string.IsNullOrEmpty(userinfo.Email))
                        {
                            var emailIndex = userinfo.Email.LastIndexOf("@");
                            var endEmailIndex = 0;
                            if (emailIndex != -1)
                            {
                                endEmailIndex = userinfo.Email.Length - emailIndex;
                            }
                            value = Mc.ClientUser.Util.Common.ReplaceWithSpecialChars(userinfo.Email, 3, endEmailIndex, isReplace: true);
                        }
                    }
                    else if (item.OpenMallCardField == OpenMallCardField.Wechat)
                    {
                        value = userinfo.Wechat;
                    }
                    else if (item.OpenMallCardField == OpenMallCardField.Reference)
                    {
                        value = userinfo.Reference;
                    }
                    else if (item.OpenMallCardField == OpenMallCardField.InviteCode)
                    {
                        value = userinfo.InviteCode;
                    }
                    else if (item.OpenMallCardField == OpenMallCardField.ThirdCardNo)
                    {
                        value = userinfo.ThirdCardNo;
                    }
                    else if (item.OpenMallCardField == OpenMallCardField.CarNO)
                    {
                        value = userinfo.CarNO;
                        if (isSCarNumber && !string.IsNullOrEmpty(userinfo.CarNO))
                        {
                            value = Mc.ClientUser.Util.Common.ReplaceWithSpecialChars(userinfo.CarNO, 3, 1, isReplace: true);
                        }
                    }
                    else
                    {
                        value = getRemarkValue(item, userinfo);
                    }
                    model.Value = value;
                    data.Add(model);
                }
                else if (item.Type == MallCardFieldsType.Dropdownbox || item.Type == MallCardFieldsType.Radiobutton)
                {
                    var value = "";
                    if (item.OpenMallCardField == OpenMallCardField.Gender)
                    {
                        value = userinfo.Gender.HasValue && DataDict.GenderTypeFullDicts.ContainsKey(userinfo.Gender.Value) ? DataDict.GenderTypeFullDicts[userinfo.Gender.Value] : "";
                    }
                    else if (item.OpenMallCardField == OpenMallCardField.Education)
                    {
                        value = userinfo.Education.HasValue && DataDict.EducationDicts.ContainsKey(userinfo.Education.Value) ? DataDict.EducationDicts[userinfo.Education.Value] : "";
                    }
                    else if (item.OpenMallCardField == OpenMallCardField.Marital)
                    {
                        value = userinfo.Marital.HasValue && DataDict.MaritalDicts.ContainsKey(userinfo.Marital.Value) ?  DataDict.MaritalDicts[userinfo.Marital.Value] : "";
                    }
                    else if (item.OpenMallCardField == OpenMallCardField.HasChildren)
                    {
                        value = userinfo.HasChildren.HasValue && DataDict.HasChildrenDicts.ContainsKey(userinfo.HasChildren.Value) ? DataDict.HasChildrenDicts[userinfo.HasChildren.Value] : "";
                    }
                    else if (item.OpenMallCardField == OpenMallCardField.Income)
                    {
                        value = userinfo.Income.HasValue && DataDict.IncomeDicts.ContainsKey(userinfo.Income.Value) ? DataDict.IncomeDicts[userinfo.Income.Value] : "";
                    }
                    else if (item.OpenMallCardField == OpenMallCardField.Conveyance)
                    {
                        value = userinfo.Conveyance.HasValue && DataDict.ConveyanceDicts.ContainsKey(userinfo.Conveyance.Value) ? DataDict.ConveyanceDicts[userinfo.Conveyance.Value] : "";
                    }
                    else if (item.OpenMallCardField == OpenMallCardField.IsPostal)
                    {
                        value = userinfo.IsPostal.HasValue && DataDict.IsPostalDicts.ContainsKey(userinfo.IsPostal.Value) ? DataDict.IsPostalDicts[userinfo.IsPostal.Value] : "";
                    }
                    else
                    {
                        value = getRemarkValue(item, userinfo);
                    }
                    model.Value = value;
                    data.Add(model);
                }
                else if (item.Type == MallCardFieldsType.Datepicker)
                {
                    var value = "";
                    if (item.OpenMallCardField == OpenMallCardField.Birthday)
                    {
                        value = userinfo.Birthday.HasValue ? userinfo.Birthday.Value.ToLocalTime().ToString("yyyy-MM-dd") : "";
                    }
                    else if (item.OpenMallCardField == OpenMallCardField.ChildrenBirthday1)
                    {
                        value = userinfo.ChildrenBirthday1.HasValue ? userinfo.ChildrenBirthday1.Value.ToLocalTime().ToString("yyyy-MM-dd") : "";
                    }
                    else if (item.OpenMallCardField == OpenMallCardField.ChildrenBirthday2)
                    {
                        value = userinfo.ChildrenBirthday2.HasValue ? userinfo.ChildrenBirthday2.Value.ToLocalTime().ToString("yyyy-MM-dd") : "";
                    }
                    else if (item.OpenMallCardField == OpenMallCardField.ChildrenBirthday3)
                    {
                        value = userinfo.ChildrenBirthday3.HasValue ? userinfo.ChildrenBirthday3.Value.ToLocalTime().ToString("yyyy-MM-dd") : "";
                    }
                    else
                    {
                        value = getRemarkValue(item, userinfo);
                    }
                    model.Value = value;
                    data.Add(model);
                }
                else if (item.Type == MallCardFieldsType.Number)
                {
                    var value = "";
                    if (item.OpenMallCardField == OpenMallCardField.ChildrenCount)
                    {
                        value = userinfo.ChildrenCount.ToString();
                    }
                    else if (item.OpenMallCardField == OpenMallCardField.Age)
                    {
                        value = userinfo.Age.ToString();
                    }
                    model.Value = value;
                    data.Add(model);
                }
                else if (item.Type == MallCardFieldsType.Checkbox || item.Type == MallCardFieldsType.ManyCheckBox)
                {
                    var value = "";
                    List<string> checkboxsstring = new List<string>();
                    if (item.OpenMallCardField == OpenMallCardField.Hobby && userinfo.HobbyList != null)
                    {
                        foreach (var dict in DataDict.HobbyDicts)
                        {
                            if (userinfo.HobbyList.Contains(dict.Key))
                            {
                                checkboxsstring.Add(dict.Value);
                            }
                        }
                    }
                    else if (item.OpenMallCardField == OpenMallCardField.FocusInfo && userinfo.FocusInfoList != null)
                    {
                        foreach (var dict in DataDict.FocusInfoDicts)
                        {
                            if (userinfo.FocusInfoList.Contains(dict.Key))
                            {
                                checkboxsstring.Add(dict.Value);
                            }
                        }
                    }
                    else if (item.OpenMallCardField == OpenMallCardField.AcceptInfoType && userinfo.AcceptInfoTypeList != null)
                    {
                        foreach (var dict in DataDict.AcceptInfoTypeDicts)
                        {
                            if (userinfo.AcceptInfoTypeList.Contains(dict.Key))
                            {
                                checkboxsstring.Add(dict.Value);
                            }
                        }
                    }
                    else if (item.OpenMallCardField == OpenMallCardField.ShoppingInterest && userinfo.ShoppingInterestList != null)
                    {
                        foreach (var dict in DataDict.ShoppingInterestDicts)
                        {
                            if (userinfo.ShoppingInterestList.Contains(dict.Key))
                            {
                                checkboxsstring.Add(dict.Value);
                            }
                        }
                    }
                    else if (item.OpenMallCardField == OpenMallCardField.ActiveInterest && userinfo.ActiveInterestList != null)
                    {
                        foreach (var dict in DataDict.ActiveInterestDicts)
                        {
                            if (userinfo.ActiveInterestList.Contains(dict.Key))
                            {
                                checkboxsstring.Add(dict.Value);
                            }
                        }
                    }
                    else
                    {
                        value = getRemarkValue(item, userinfo);
                    }
                    model.Value = string.Join(",", checkboxsstring);
                    data.Add(model);
                }
                else if (item.Type == MallCardFieldsType.ProCityArea)
                {
                    var remarks = "";
                    List<string> area = new List<string>();
                    if (item.OpenMallCardField == OpenMallCardField.Province)
                    {
                        remarks = userinfo.ProvincialAreas;
                    }

                    if (!string.IsNullOrEmpty(remarks))
                    {
                        try
                        {
                            var vmodel = Newtonsoft.Json.JsonConvert.DeserializeObject<Mc.ClientUser.ViewModel.ProvinceCityAreaViewModel>(remarks);
                            if (!vmodel.ProvinceID.HasValue || !vmodel.CityID.HasValue)
                            {
                                remarks = "";
                            }
                            else
                            {
                                area.Add(vmodel.Province);
                                area.Add(vmodel.City);
                                area.Add(vmodel.Districts);
                            }
                        }
                        catch { }
                    }
                    model.Value = string.Join(" ", area.Where(x => string.IsNullOrEmpty(x) == false).ToList());
                    data.Add(model);
                }
                else {
                    model.Value = getRemarkValue(item, userinfo);
                    data.Add(model);
                }
            }

            return data;
        }

        private string getRemarkValue(MallCardFieldsSetting item,UserInfo userinfo)
        {
            string value = "";
            if (item.OpenMallCardField == OpenMallCardField.Remark1)
            {
                value = userinfo.Remark1;
            }
            else if (item.OpenMallCardField == OpenMallCardField.Remark2)
            {
                value = userinfo.Remark2;
            }
            else if (item.OpenMallCardField == OpenMallCardField.Remark3)
            {
                value = userinfo.Remark3;
            }
            else if (item.OpenMallCardField == OpenMallCardField.Remark4)
            {
                value = userinfo.Remark4;
            }
            else if (item.OpenMallCardField == OpenMallCardField.Remark5)
            {
                value = userinfo.Remark5;
            }
            else if (item.OpenMallCardField == OpenMallCardField.Remark6)
            {
                value = userinfo.Remark6;
            }
            else if (item.OpenMallCardField == OpenMallCardField.Remark7)
            {
                value = userinfo.Remark7;
            }
            else if (item.OpenMallCardField == OpenMallCardField.Remark8)
            {
                value = userinfo.Remark8;
            }
            else if (item.OpenMallCardField == OpenMallCardField.Remark9)
            {
                value = userinfo.Remark9;
            }
            else if (item.OpenMallCardField == OpenMallCardField.Remark10)
            {
                value = userinfo.Remark10;
            }
            else if (item.OpenMallCardField == OpenMallCardField.Remark11)
            {
                value = userinfo.Remark11;
            }
            else if (item.OpenMallCardField == OpenMallCardField.Remark12)
            {
                value = userinfo.Remark12;
            }
            else if (item.OpenMallCardField == OpenMallCardField.Remark13)
            {
                value = userinfo.Remark13;
            }
            else if (item.OpenMallCardField == OpenMallCardField.Remark14)
            {
                value = userinfo.Remark14;
            }
            else if (item.OpenMallCardField == OpenMallCardField.Remark15)
            {
                value = userinfo.Remark15;
            }
            else if (item.OpenMallCardField == OpenMallCardField.Remark16)
            {
                value = userinfo.Remark16;
            }
            else if (item.OpenMallCardField == OpenMallCardField.Remark17)
            {
                value = userinfo.Remark17;
            }
            else if (item.OpenMallCardField == OpenMallCardField.Remark18)
            {
                value = userinfo.Remark18;
            }
            else if (item.OpenMallCardField == OpenMallCardField.Remark19)
            {
                value = userinfo.Remark19;
            }
            else if (item.OpenMallCardField == OpenMallCardField.Remark20)
            {
                value = userinfo.Remark20;
            }

            return value;
        }

        /// <summary>
        /// 获取可见的用户标签
        /// </summary>
        /// <param name="userinfo"></param>
        /// <param name="canViewUserTag"></param>
        /// <param name="canViewBITag"></param>
        /// <param name="selectBITagList"></param>
        /// <returns></returns>
        private List<string> getViewableUserTag(long mallID, UserInfo userinfo, MemberServiceDeskConfig memberServiceDeskConfig)
        {
            List<string> data = new List<string>();
            //用户标签
            if (memberServiceDeskConfig.CanViewUserTag && userinfo.MemberTagIDList!=null && userinfo.MemberTagIDList.Count>0)
            {
                var userTags = userinfo.MemberTagIDList;
                List<MemberTag> memberTagList = memberTagRepo.GetList(w => w.MallID == mallID);
                var memberTagSelectedList = memberTagList.Where(x => userinfo.MemberTagIDList.Contains(x.ID)).ToList();
                if (memberTagSelectedList.Count > 0)
                {
                    var tagNames = memberTagSelectedList.Select(x => x.TagName).ToList();
                    data.AddRange(tagNames);
                }
            }

            //BI标签
            #region 查询BI用户标签
            if (memberServiceDeskConfig.CanViewBITag && memberServiceDeskConfig.SelectBITagList != null && memberServiceDeskConfig.SelectBITagList.Count > 0)
            {
                var targetMallID = string.IsNullOrEmpty(memberServiceDeskConfig.BIMallID) ? mallID : long.Parse(memberServiceDeskConfig.BIMallID);

                var url = System.Configuration.ConfigurationManager.AppSettings["BIApi"];
                string requesturl = "Query/GetUserTags";
                string postUrl = url + requesturl;
                string postparam = "mallid=" + targetMallID + "&uid=" + userinfo.UID;

                string result = ClientUser.Util.Common.GetReponseByURL(postUrl, postparam, contentType: "application/json");
              
                if (!string.IsNullOrEmpty(result))
                {
                    JObject jodetail = JObject.Parse(result);
                    if (!string.IsNullOrEmpty(jodetail["status"].ToString()))
                    {
                        if (jodetail["status"].ToString() == "1" && !string.IsNullOrEmpty(jodetail["tags"].ToString()) && jodetail["tags"].ToString() != "[]")//成功
                        {
                            var biTagList = JsonConvert.DeserializeObject<List<BITagViewModel>>(jodetail["tags"].ToString());
                         
                            if(biTagList!=null && biTagList.Count > 0)
                            {
                                biTagList.ForEach(x =>
                                {
                                    if (memberServiceDeskConfig.SelectBITagList.Contains(x.tag_group)) 
                                    {
                                        data.Add(x.tag_name);
                                    }
                                });
                            }
                        }
                    }
                }

            }
            #endregion

            return data;
        }

        /// <summary>
        /// 获取客服台自定义跳转业务操作
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="mobile"></param>
        /// <param name="cardNo"></param>
        /// <param name="customJumpList"></param>
        /// <returns></returns>
        private List<CustomJumpConfig> getCustomJumpConfig(long userId, string mobile, string cardNo, List<CustomJumpConfig> customJumpList)
        {
            if(customJumpList==null || customJumpList.Count == 0) { return new List<CustomJumpConfig>(); }

            foreach(var item in customJumpList)
            {
                item.Url = ReplaceUrlParametersNew(item.Url, userId, mobile, cardNo);
            }

            return customJumpList;

        }

        private static string ReplaceUrlParameters(string url, long userId, string mobile,string cardNo)
        {
            try
            {
                // 创建一个 Uri 对象来解析 URL
                UriBuilder uriBuilder = new UriBuilder(url);

                // 获取原始查询字符串
                string queryString = uriBuilder.Query;

                // 解析查询字符串
                var queryValues = HttpUtility.ParseQueryString(queryString);

                if (queryValues["userId"] != null)
                {
                    queryValues["userId"] = userId.ToString();
                }
                if (queryValues["mobile"] != null)
                {
                    queryValues["mobile"] = mobile;
                }
                if (queryValues["CardNo"] != null)
                {
                    queryValues["CardNo"] = cardNo;
                }

                // 重新构建 URI 并返回新的 URL
                uriBuilder.Query = queryValues.ToString();
                return uriBuilder.ToString();
            }
            catch
            {
                return "#";
            }
        }

        private static string ReplaceUrlParametersNew(string url, long userId, string mobile, string cardNo)
        {
            try
            {
                Uri uri = new Uri(url);
                StringBuilder sb = new StringBuilder(uri.ToString());

                // 处理userId参数
                string userIdStr = userId.ToString();
                sb.Replace("{userId}", userIdStr);

                // 处理mobile参数
                string mobileStr = Uri.EscapeDataString(mobile);
                sb.Replace("{mobile}", mobileStr);

                // 处理cardNo参数
                string cardNoStr = Uri.EscapeDataString(cardNo);
                sb.Replace("{CardNo}", cardNoStr);

                return sb.ToString();
            }
            catch
            {
                return "#";
            }
        }

        public static string DesensitizeFirstChar(string input)
        {
            if (string.IsNullOrEmpty(input))
            {
                return input;
            }

            return input.Substring(0, 1) + new string('*', input.Length - 1);
        }
        public static string DesensitizeMobileNumber(string mobileNumber)
        {
            if (string.IsNullOrEmpty(mobileNumber) || mobileNumber.Length != 11)
            {
                return mobileNumber;
            }

            return new string('*', 4) + mobileNumber.Substring(3, 4) + new string('*', 4) + mobileNumber.Substring(7, 4);
        }
        public static string DesensitizeEmail(string email)
        {
            if (string.IsNullOrEmpty(email) || !email.Contains('@'))
            {
                return email;
            }

            int atIndex = email.IndexOf('@');
            return new string('*', atIndex - 1) + email.Substring(atIndex);
        }
        public static string DesensitizeCommon(string input)
        {
            if (string.IsNullOrEmpty(input))
            {
                return input;
            }

            int length = input.Length;
            char[] result = new char[length];
            int maskCount=0;

            // 根据输入字符串的长度确定脱敏规则
            if (length == 1)
            {
                // 只是一位数，不脱敏
                return input;
            }
            else if (length == 2)
            {
                // 是两位数，最后一位脱敏
                maskCount = 1;
            }
            else if (length == 3)
            {
                // 是三位数，中间一位脱敏
                maskCount = 1;
            }
            else if (length > 3 && length <= 7)
            {
                // 中间三位脱敏
                maskCount = 3;
            }
            else if (length > 7 && length <= 12)
            {
                // 中间五位脱敏
                maskCount = 5;
            }
            else if (length > 12)
            {
                // 其他长度，脱敏一半
                maskCount = (length-1)/2;
            }

            // 脱敏处理
            for (int i = 0; i < length; i++)
            {
                if (i % (length - maskCount) == maskCount - 1)
                {
                    // 如果是需要脱敏的位置，则替换为星号
                    result[i] = '*';
                }
                else
                {
                    // 否则保留原字符
                    result[i] = input[i];
                }
            }

            return new string(result);
        }
        #endregion


        #region BI 请求


        private async Task<List<string>> GetAllBITagGroup_GetMallTags(long mallID)
        {
            List<string> biGroupNameList = new List<string>();

            var allTags = await CallBIAllTagApi_GetMallTags(mallID);//调用api

            //CustomTags和DefaultTags直接取返回的group
            //ThirdPartyTags返回的没有group，只有name，且是"CRM:23年活跃会员"这种格式，其中:前CRM是组，后面是细节，取CRM为标签组
            //CustomTags,DefaultTags，ThirdPartyTags这样处理出来的group都不会出现重复

            allTags.ForEach(tag => {
                if (tag.CustomTags != null && tag.CustomTags.Count() > 0)
                {
                    tag.CustomTags.ForEach(x =>
                    {
                        if (!string.IsNullOrEmpty(x.Group))
                        {
                            biGroupNameList.Add(x.Group);
                        }
                    });
                }

                if (tag.DefaultTags != null && tag.DefaultTags.Count() > 0)
                {
                    tag.DefaultTags.ForEach(x =>
                    {
                        if (!string.IsNullOrEmpty(x.Group))
                        {
                            biGroupNameList.Add(x.Group);
                        }
                    });
                }

                if (tag.ThirdPartyTags != null && tag.ThirdPartyTags.Count() > 0)
                {
                    tag.ThirdPartyTags.ForEach(x =>
                    {
                        if (!string.IsNullOrEmpty(x.Name))
                        {
                            try
                            {
                                var group = x.Name.Split(":").ToList()[0];
                                biGroupNameList.Add(group);
                            }
                            catch { }
                        }
                    });
                }
            });

            return biGroupNameList.Distinct().ToList();
        }

        private async Task<List<GetMallTagsData>> CallBIAllTagApi_GetMallTags(long mallID)
        {
            //string userServiceUrl = WebConfig.SiteDomain_UserCenterSevice.TrimEnd('/') + "ztag/classfied";
            string biTagClassiedUrl = System.Configuration.ConfigurationManager.AppSettings["BIApi"] + "Query/GetMallTags";
            ApiResultRespone<GetMallTagsResponse> apiRel = await PostAsync<GetMallTagsResponse>(biTagClassiedUrl, "{\"mallID\":" + mallID + ",\"isShowGroup\":false}");
            if (apiRel.Code != 200 || apiRel.Result == null || apiRel.Result.Code != 1 || apiRel.Result.Data == null)
            {
                return new List<GetMallTagsData>();
            }
            return apiRel.Result.Data;
        }

        internal class ApiResultRespone<T>
        {
            public int Code { get; set; }
            public string Message { get; set; }

            public T Result { get; set; }
        }
        [DataContract]
        internal class TagClassfiedResponse
        {
            /// <summary>
            /// 代码编号
            /// </summary>
            [DataMember(Name = "code")]
            public int Code { get; set; }

            [DataMember(Name = "message")]
            public string Message { get; set; }

            [DataMember(Name = "data")]
            public TagClassfiedData Data { get; set; }
        }

        [DataContract]
        internal class TagClassfiedData
        {
            /// <summary>
            /// 自定义标签
            /// </summary>
            [DataMember(Name = "customs")]
            public List<TagClassfiedDataModel> Customs { get; set; }

            /// <summary>
            /// 预设标签
            /// </summary>
            [DataMember(Name = "defaults")]
            public List<TagClassfiedDataModel> Defaults { get; set; }

            /// <summary>
            /// 第三方标签（CRM）
            /// </summary>
            [DataMember(Name = "thirdParties")]
            public List<TagClassfiedDataModel> ThirdParties { get; set; }

            public TagClassfiedData()
            {
                this.Customs = new List<TagClassfiedDataModel>();
                this.Defaults = new List<TagClassfiedDataModel>();
                this.ThirdParties = new List<TagClassfiedDataModel>();
            }
        }

        [DataContract]
        internal class TagClassfiedDataModel
        {
            [DataMember(Name = "group")]
            public string Group { get; set; }

            [DataMember(Name = "categories")]
            public List<TagClassfiedCategory> Categories { get; set; }
        }

        [DataContract]
        internal class TagClassfiedCategory
        {
            [DataMember(Name = "category")]
            public string Category { get; set; }

            //还有其它字段，因为我们本次用不着，所以不做解析
        }

        [DataContract]
        internal class GetMallTagsResponse
        {
            /// <summary>
            /// 代码编号
            /// </summary>
            [DataMember(Name = "code")]
            public int Code { get; set; }

            [DataMember(Name = "msg")]
            public string Message { get; set; }

            [DataMember(Name = "tags")]
            public List<GetMallTagsData> Data { get; set; }
        }

        [DataContract]
        internal class GetMallTagsData
        {
            /// <summary>
            /// 自定义标签
            /// </summary>
            [DataMember(Name = "CustomTags")]
            public List<GetMallTagsDataModel> CustomTags { get; set; }

            /// <summary>
            /// 预设标签
            /// </summary>
            [DataMember(Name = "DefaultTags")]
            public List<GetMallTagsDataModel> DefaultTags { get; set; }

            /// <summary>
            /// 第三方标签（CRM）
            /// </summary>
            [DataMember(Name = "ThirdPartyTags")]
            public List<GetMallTagsDataModel> ThirdPartyTags { get; set; }

            public GetMallTagsData()
            {
                this.CustomTags = new List<GetMallTagsDataModel>();
                this.DefaultTags = new List<GetMallTagsDataModel>();
                this.ThirdPartyTags = new List<GetMallTagsDataModel>();
            }
        }

        [DataContract]
        internal class GetMallTagsDataModel
        {
            [DataMember(Name = "ExecuteCount")]
            public long ExecuteCount { get; set; }

            [DataMember(Name = "Name")]
            public string Name { get; set; }

            [DataMember(Name = "Group")]
            public string Group { get; set; }

            [DataMember(Name = "Type")]
            public string Type { get; set; }
        }


        #endregion

        #region PostAsync 请求

        /// <summary>
        /// PostAsync 请求
        /// </summary>
        /// <param name="url"></param>
        /// <param name="postData">post数据</param>
        /// <returns></returns>
        private async Task<ApiResultRespone<T>> PostAsync<T>(string url, string postData = "", Dictionary<string, string> dicionary = null, string mediaType = "application/json") where T : class, new()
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
}