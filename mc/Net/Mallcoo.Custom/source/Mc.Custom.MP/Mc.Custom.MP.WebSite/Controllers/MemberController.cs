using Mc.ClientUser.Service.ContractModel;
using Mc.Custom.BIAPIClient.ContractModel;
using Mc.Custom.MP.Business;
using Mc.Custom.MP.WebSite.Filters;
using Mc.Custom.MP.WebSite.Models.Member;
using Mc.Custom.MP.WebSite.Util;
using Mc.Mall.Code;
using Mc.MVip.Contract.Model;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace Mc.Custom.MP.WebSite.Controllers
{
    public class MemberController : BaseController<BFCCustombusiness>
    {
        #region 定制会员查询
        // GET: Member
        [CheckPermission(PermissionList.QueryMemberDetail)]
        public ActionResult MemberDetail(long mallID)
        {
            ViewBag.MallID = mallID;
            return View();
        }
        [CheckPermission(PermissionList.QueryMemberDetail)]
        public async Task<ActionResult> MemberDetailView(int searchType, string searchStr, long mallID)
        {
            var member = new MemberDetailModel();
            try
            {
                if (searchType == 1)
                {
                    var cardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new MallCardGetRequest
                    {
                        MallID = mallID,
                        Mobile = searchStr
                    });
                    if (cardRes.Code != 1)
                    {
                        member.IsSuccess = false;
                        member.Message = $"{(searchType == 1 ? "手机号" : searchType == 2 ? "会员卡号" : "")}[{searchStr}]:{cardRes.Message}";
                        return View(member);
                    }
                    member.CardNo = cardRes.Data.CardNo;
                    member.Mobile = cardRes.Data.Mobile;
                    member.UID = cardRes.Data.UID;
                    member.Bonus = cardRes.Data.Bonus;
                }
                else if (searchType == 2)
                {
                    var cardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new MallCardGetRequest
                    {
                        MallID = mallID,
                        CardNO = searchStr
                    });
                    if (cardRes.Code != 1)
                    {
                        member.IsSuccess = false;
                        member.Message = $"{(searchType == 1 ? "手机号" : searchType == 2 ? "会员卡号" : "")}[{searchStr}]:{cardRes.Message}";
                        return View(member);
                    }
                    member.CardNo = cardRes.Data.CardNo;
                    member.Mobile = cardRes.Data.Mobile;
                    member.UID = cardRes.Data.UID;
                    member.Bonus = cardRes.Data.Bonus;
                }
                else
                {
                    member.IsSuccess = false;
                    member.Message = $"参数错误";
                    return View(member);
                }

                var userRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserForOpenAsync(new GetUserForOpenRequest
                {
                    MallID = mallID,
                    UID = member.UID
                });
                if (userRes.Code != 1)
                {
                    member.IsSuccess = false;
                    member.Message = $"{(searchType == 1 ? "手机号" : searchType == 2 ? "会员卡号" : "")}[{searchStr}]:{userRes.Message}";
                    return View(member);
                }
                member.UserName = userRes.Data.UserName;
                member.Birthday = userRes.Data.Birthday;
                member.Gender = userRes.Data.Gender;
                member.Email = userRes.Data.Email;
                member.Address = userRes.Data.Address;
                member.MallCardApplyTime = userRes.Data.MallCardApplyTime;
                member.Credentials = userRes.Data.Credentials;
                member.CredentialsType = userRes.Data.CredentialsType;
                member.Remark1 = userRes.Data.Remark1?.ToString();
                member.Remark2 = userRes.Data.Remark2?.ToString();
                var cardConfigRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMemberCardConfigAsync(new MemberCardConfigRequest()
                {
                    MallID = mallID,
                });
                if (cardConfigRes.Code != 1)
                {
                    member.IsSuccess = false;
                    member.Message = $"{(searchType == 1 ? "手机号" : searchType == 2 ? "会员卡号" : "")}[{searchStr}]:{cardConfigRes.Message}";
                    return View(member);
                }
                member.CardConfigs = cardConfigRes.Data;
                var conditionRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardUpConditionAsync(new GradeMarginConditionModelRequest
                {
                    MallID = mallID,
                    UserID = member.UID
                });
                if (conditionRes.Code != 1)
                {
                    member.IsSuccess = false;
                    member.Message = $"{(searchType == 1 ? "手机号" : searchType == 2 ? "会员卡号" : "")}[{searchStr}]:{conditionRes.Message}";
                    return View(member);
                }
                var gradeConditionDeg = new List<double>();
                var list = conditionRes.Data;
                List<GradeConditionModelItem> conditionList = new List<GradeConditionModelItem>();
                if (list != null && list.GradeConditionList != null && list.GradeConditionList.Count > 0)
                {
                    foreach (var item in list.GradeConditionList)
                    {
                        var conditionTitle = string.Empty;
                        switch (item.UpGradeTimeCondition)
                        {
                            case Mc.ClientUser.Enum.UpGradeTimeCondition.AllTime:
                                if (item.UpGradeCondition == Mc.ClientUser.Enum.UpGradeCondition.BonusGreater)
                                {
                                    conditionTitle = "累计积分";
                                }
                                else if (item.UpGradeCondition == Mc.ClientUser.Enum.UpGradeCondition.MoneyGreater)
                                {
                                    conditionTitle = "累计消费";
                                }
                                break;
                            case Mc.ClientUser.Enum.UpGradeTimeCondition.CurrentDay:
                                if (item.UpGradeCondition == Mc.ClientUser.Enum.UpGradeCondition.BonusGreater)
                                {
                                    conditionTitle = "今日积分";
                                }
                                else if (item.UpGradeCondition == Mc.ClientUser.Enum.UpGradeCondition.MoneyGreater)
                                {
                                    conditionTitle = "今日消费";
                                }
                                break;
                            case Mc.ClientUser.Enum.UpGradeTimeCondition.CurrentMonth:
                                if (item.UpGradeCondition == Mc.ClientUser.Enum.UpGradeCondition.BonusGreater)
                                {
                                    conditionTitle = "本月积分";
                                }
                                else if (item.UpGradeCondition == Mc.ClientUser.Enum.UpGradeCondition.MoneyGreater)
                                {
                                    conditionTitle = "本月消费";
                                }
                                break;
                            case Mc.ClientUser.Enum.UpGradeTimeCondition.CurrentTotalYear:
                                if (item.UpGradeCondition == Mc.ClientUser.Enum.UpGradeCondition.BonusGreater)
                                {

                                    conditionTitle = "自升级之日起" + item.GradeYearCondition.GetDesc() + "内积分";
                                }
                                else if (item.UpGradeCondition == Mc.ClientUser.Enum.UpGradeCondition.MoneyGreater)
                                {
                                    conditionTitle = "自升级之日起" + item.GradeYearCondition.GetDesc() + "内消费";
                                }
                                break;
                            case Mc.ClientUser.Enum.UpGradeTimeCondition.FiscalYear:
                                if (item.UpGradeCondition == Mc.ClientUser.Enum.UpGradeCondition.BonusGreater)
                                {
                                    conditionTitle = "本财年积分";
                                }
                                else if (item.UpGradeCondition == Mc.ClientUser.Enum.UpGradeCondition.MoneyGreater)
                                {
                                    conditionTitle = "本财年消费";
                                }
                                break;
                            case Mc.ClientUser.Enum.UpGradeTimeCondition.ForThreeMonth:
                                if (item.UpGradeCondition == Mc.ClientUser.Enum.UpGradeCondition.BonusGreater)
                                {
                                    conditionTitle = "连续三个月积分";
                                }
                                else if (item.UpGradeCondition == Mc.ClientUser.Enum.UpGradeCondition.MoneyGreater)
                                {
                                    conditionTitle = "连续三个月消费";
                                }
                                break;
                            case Mc.ClientUser.Enum.UpGradeTimeCondition.RecentlyOneNinetyDays:
                                if (item.UpGradeCondition == Mc.ClientUser.Enum.UpGradeCondition.BonusGreater)
                                {
                                    conditionTitle = "最近90天积分";
                                }
                                else if (item.UpGradeCondition == Mc.ClientUser.Enum.UpGradeCondition.MoneyGreater)
                                {
                                    conditionTitle = "最近90天消费";
                                }
                                break;
                            case Mc.ClientUser.Enum.UpGradeTimeCondition.RecentlyOneThirtyDays:
                                if (item.UpGradeCondition == Mc.ClientUser.Enum.UpGradeCondition.BonusGreater)
                                {
                                    conditionTitle = "最近30天积分";
                                }
                                else if (item.UpGradeCondition == Mc.ClientUser.Enum.UpGradeCondition.MoneyGreater)
                                {
                                    conditionTitle = "最近30天消费";
                                }
                                break;
                            case Mc.ClientUser.Enum.UpGradeTimeCondition.RecentlyOneYear:
                                if (item.UpGradeCondition == Mc.ClientUser.Enum.UpGradeCondition.BonusGreater)
                                {
                                    conditionTitle = "最近一年积分";
                                }
                                else if (item.UpGradeCondition == Mc.ClientUser.Enum.UpGradeCondition.MoneyGreater)
                                {
                                    conditionTitle = "最近一年消费";
                                }
                                break;
                            case Mc.ClientUser.Enum.UpGradeTimeCondition.TotalYear:
                                if (item.UpGradeCondition == Mc.ClientUser.Enum.UpGradeCondition.BonusGreater)
                                {
                                    conditionTitle = "办卡之日起" + item.GradeYearCondition.GetDesc() + "内积分";
                                }
                                else if (item.UpGradeCondition == Mc.ClientUser.Enum.UpGradeCondition.MoneyGreater)
                                {
                                    conditionTitle = "办卡之日起" + item.GradeYearCondition.GetDesc() + "内消费";
                                }
                                break;
                        }

                        GradeConditionModelItem condition = new GradeConditionModelItem();
                        if (item.UpGradeCondition == Mc.ClientUser.Enum.UpGradeCondition.BonusGreater)
                        {
                            condition.ConditionValue = "还需" + item.ConditionValue + "积分";
                        }
                        else if (item.UpGradeCondition == Mc.ClientUser.Enum.UpGradeCondition.MoneyGreater)
                        {
                            condition.ConditionValue = "还需" + item.ConditionValue + "元";
                        }
                        //condition.ConditionValue = item.ConditionValue;
                        condition.ConditionTitle = conditionTitle;
                        condition.ProgressRate = item.ProgressRate;
                        conditionList.Add(condition);
                        var degrees = item.ProgressRate;
                        var end = -((2 * Math.PI) / 360) * degrees;
                        gradeConditionDeg.Add(end);
                    }
                }
                member.GradeConditionDeg = gradeConditionDeg;
                member.MemberCardName = conditionRes.Data.MemberCardName;
                member.MemberCardID = conditionRes.Data.MemberCardID;
                member.CurrentMemberCardName = conditionRes.Data.CurrentMemberCardName;
                member.CurrentMemberCardID = conditionRes.Data.CurrentMemberCardID;
                member.GradeConditionList = conditionList;
                member.IsSuccess = true;

                #region BI获取数据
                //获取BI接口配置
                var biRequestConfig = await BIBusiness.GetBIRequestConfig(mallID, "MemberConsumeTotal");
                if (biRequestConfig == null)
                {
                    throw new NotSupportedException("未配置当前请求【MemberConsumeTotal】");
                }
                var birequest = new BIRequest()
                {
                    ProjectId = biRequestConfig.ProjectId,
                    APIId = biRequestConfig.APIID,
                    Action = biRequestConfig.Action,
                    StartDate = DateTime.Now.ToString("yyyy - MM - dd HH: mm:ss"),
                    EndDate = DateTime.Now.ToString("yyyy - MM - dd HH: mm:ss"),
                    APIType = biRequestConfig.APIType,
                };
                var conditions = new List<Mc.Custom.BIAPIClient.ContractModel.BIConditionModel>()
            {
                new Mc.Custom.BIAPIClient.ContractModel.BIConditionModel{
                    Code = "membercard_no",
                    Operator = "equals",
                    Type = "string",
                    Values = new List<string> { member.CardNo },

                },
            };
                birequest.SetCondition(conditions);
                try
                {
                    //数据
                    var MemberConsumeTotal = await BIBusiness.BIAPI_New<BIMemberConsumeTotal, BIRequest>(birequest);

                    member.PaymentAmountSum = MemberConsumeTotal?.Sum(x => x.payment_amount_sum_25001).ToString() ?? "--";
                }
                catch (Exception)
                {

                    member.PaymentAmountSum = "--";
                }
                var usertag = await Mc.Custom.BIAPIClient.APIClient.GetInstance.BITagsList(new BITagsRequest()
                {
                    MallID = mallID,
                    Uid = member.UID
                });
                if (usertag.status == 1)
                {
                    ViewBag.UserTag = usertag.tags.Where(x => x.tag_category == "自定义标签").ToList();

                }
                else
                {
                    ViewBag.UserTag = new List<BITagsModel>();
                }
                #endregion
                return View(member);
            }
            catch (Exception ex)
            {
                member.IsSuccess = false;
                member.Message = $"{(searchType == 1 ? "手机号" : searchType == 2 ? "会员卡号" : "")}[{searchStr}]:{ex.Message}";
                return View(member);
            }

        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="Status"></param>
        /// <param name="gID"></param>
        /// <returns></returns>
        public async Task<JsonResult> GetMemberDetail(string mobile, string CardNo, long mallID)
        {
            try
            {
                var member = new MemberDetailModel();
                var cardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new MallCardGetRequest
                {
                    MallID = mallID,
                    CardNO = CardNo,
                    Mobile = mobile
                });
                if (cardRes.Code != 1)
                {
                    return Json(new { success = false });
                }
                member.CardNo = cardRes.Data.CardNo;
                member.Mobile = cardRes.Data.Mobile;

                var userRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserForOpenAsync(new GetUserForOpenRequest
                {
                    MallID = mallID,
                    UID = cardRes.Data.UID
                });
                if (userRes.Code != 1)
                {
                    return Json(new { success = false });
                }
                member.UserName = userRes.Data.UserName;
                member.Birthday = userRes.Data.Birthday;
                member.Gender = userRes.Data.Gender;
                member.Email = userRes.Data.Email;
                member.Address = userRes.Data.Address;
                var cardConfigRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMemberCardConfigAsync(new MemberCardConfigRequest()
                {
                    MallID = mallID,
                });
                if (cardConfigRes.Code != 1)
                {
                    return Json(new { success = false });
                }
                member.CardConfigs = cardConfigRes.Data;
                var conditionRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardUpConditionAsync(new GradeMarginConditionModelRequest
                {
                    MallID = mallID,
                    UserID = cardRes.Data.UID
                });
                if (conditionRes.Code != 1)
                {
                    return Json(new { success = false });
                }
                var gradeConditionDeg = new List<double>();
                if (conditionRes.Data.GradeConditionList != null && conditionRes.Data.GradeConditionList.Count > 0)
                {
                    foreach (var item in conditionRes.Data.GradeConditionList)
                    {
                        var degrees = item.ProgressRate;
                        var end = -((2 * Math.PI) / 360) * degrees;
                        gradeConditionDeg.Add(end);
                    };
                }
                member.GradeConditionDeg = gradeConditionDeg;
                member.MemberCardName = conditionRes.Data.MemberCardName;
                member.MemberCardID = conditionRes.Data.MemberCardID;
                member.CurrentMemberCardName = conditionRes.Data.CurrentMemberCardName;
                member.CurrentMemberCardID = conditionRes.Data.CurrentMemberCardID;
                // member.GradeConditionList = conditionRes.Data.GradeConditionList;
                return Json(new { success = true });
            }
            catch (Exception ex)
            {

                return Json(new { success = false, err = ex.Message });
            }

        }
        #endregion

        #region 定制会员便签对应权益 (BFC 黑卡)

        #region 黑卡 会员权益列表
        //[CheckPermission(PermissionList.CustomBirthdayGiftCouponList)]
        public ActionResult Rights(long mallID = 10232, long groupID = 6)
        {
            ViewBag.MallID = mallID;
            ViewBag.GroupID = groupID;
            return View();
        }
        public async Task<ActionResult> RightsView(long MallID, long? ID, string Title, string jsFunc, int pageIndex = 1, int pageSize = 10)
        {
            var listRet = await baseBusiness.GetRightsList(MallID, Title, ID, pageIndex, pageSize);
            var pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)listRet.Item2, jsFunc + "({0})");
            ViewBag.pager = pager;
            return View(listRet.Item1);
        }
        #endregion

        #region 增加 修改 黑卡会员权益
        //[CheckPermission(PermissionList.CustomBirthdayGiftCouponAdd)]
        public async Task<ActionResult> EditRights(long mallID, long groupID = 6, long rid = 0)
        {
            ViewBag.MallID = mallID;
            ViewBag.GroupID = groupID;

            Entity.BFC.BlackCardRights result = null;
            if (rid > 0)
            {
                result = await baseBusiness.GetRightsByID(rid);
            }
            if (result == null)
            {
                result = new Entity.BFC.BlackCardRights();
            }
            return View(result);
        }
        #endregion

        #region 会员标签 权益组
        //[CheckPermission(PermissionList.CustomBirthdayGiftCouponList)]
        public ActionResult TagRights(long mallID = 10232, long groupID = 6)
        {
            ViewBag.MallID = mallID;
            ViewBag.GroupID = groupID;
            return View();
        }
        public async Task<ActionResult> TagRightsView(long MallID, string TagTitle, long? TagID, long? RID, string jsFunc, int pageIndex = 1, int pageSize = 10)
        {
            var listRet = await baseBusiness.GetTagRightsList(MallID, TagTitle, TagID, RID, pageIndex, pageSize);
            var pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)listRet.Item2, jsFunc + "({0})");
            ViewBag.pager = pager;
            return View(listRet.Item1);
        }
        #endregion

        #region 添加标签对应权益
        public async Task<ActionResult> EditTagRights(long mallID = 10232, long tID = 0)
        {
            ViewBag.MallID = mallID;
            var mallTags = await ClientUser.Service.Client.APIClient.GetInstance.GetMemberTagListAsync(new ClientUser.Service.ContractModel.GetMemberTagListRequest
            {
                MallID = mallID,
            });
            if (mallTags.Code == 1 && mallTags.Data != null)
            {
                ViewBag.TagList = mallTags.Data;//.ToDictionary(o => o.ID, p => p.TagName);
            }
            else
            {
                ViewBag.TagList = new List<Mc.ClientUser.Service.ContractModel.MemberTagCModel>();
            }

            List<List<Entity.BFC.BlackCardRights>> c = new List<List<Entity.BFC.BlackCardRights>>();



            Entity.BFC.BlackCardTagRights tagRights = null;
            if (tID <= 0)
            {
                tagRights = new Entity.BFC.BlackCardTagRights();
                //新增直接可以使用新版
                return View("EditTagRightsV2", tagRights);
            }
            else
            {
                var tagResult = await baseBusiness.GetTagRightsByID(tID);
                if (tagResult != null)
                {
                    tagRights = tagResult;
                    List<List<Entity.BFC.BlackCardRights>> classifyRights = new List<List<Entity.BFC.BlackCardRights>>();

                    if (tagRights.ClassifyRights != null)
                    {
                        //TODO
                        foreach (var item in tagRights.ClassifyRights)
                        {
                            var rightsArray = await baseBusiness.GetRightsByIDs(item.RightsID);
                            classifyRights.Add(rightsArray);
                        }
                        ViewBag.RightsClassify = classifyRights;
                        return View("EditTagRightsV2", tagRights);
                    }
                    var rightsList = await baseBusiness.GetRightsByIDs(tagResult.RightsID);
                    ViewBag.RightsList = rightsList;
                }
                else
                {
                    tagRights = new Entity.BFC.BlackCardTagRights();
                    //新增直接可以使用新版
                    return View("EditTagRightsV2", tagRights);
                }

            }
            return View(tagRights);
        }

        //权益 选择页
        public async Task<ActionResult> SelectRightsView(long MallID, string jsFunc, int pageIndex = 1, int pageSize = 10)
        {
            var listRet = await baseBusiness.GetRightsList(MallID, null, null, pageIndex, pageSize);
            var pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)listRet.Item2, jsFunc + "({0})");
            var itemList = listRet.Item1.Select(o => new Entity.BFC.BlackCardRights()
            {
                ID = o.ID,
                Title = o.Title,
                Icon = o.Icon,
                Updator = o.Updator,
                UpdateTime = o.UpdateTime,
                Creator = o.Creator,
                CreateTime = o.CreateTime,
            }).ToList();
            ViewBag.RightsList = JsonConvert.SerializeObject(itemList);
            ViewBag.pager = pager;
            return View(listRet.Item1);
        }

        #endregion

        #region 保存会员权益
        //[CheckPermission(PermissionList.CityMembershipRightsEdit)]
        [ValidateInput(false)]
        [HttpPost]
        public async Task<JsonResult> SaveMemberRights(Entity.BFC.BlackCardRights sumbited)
        {
            sumbited.Content = Server.UrlDecode(sumbited.Content);
            sumbited.Content_EN = Server.UrlDecode(sumbited.Content_EN);
            var result = await baseBusiness.SaveMemberRights(sumbited);
            return Json(new { success = result.Item1, err = result.Item2 });
        }
        #endregion

        #region 删除会员标签权益
        //[CheckPermission(PermissionList.CityMembershipRightsEdit)]
        [HttpPost]
        public async Task<JsonResult> DelRightsRow(long RID)
        {
            var result = await baseBusiness.DelRightsRow(RID);
            return Json(new { success = result.Item1, err = result.Item2 });
        }
        #endregion

        #region 保存会员标签权益
        //[CheckPermission(PermissionList.CityMembershipRightsEdit)]
        [ValidateInput(false)]
        [HttpPost]
        public async Task<JsonResult> SaveMemberTagRights(Entity.BFC.BlackCardTagRights sumbited)
        {
            var result = await baseBusiness.SaveMemberTagRights(sumbited);
            return Json(new { success = result.Item1, err = result.Item2 });
        }
        #endregion


        #region 删除会员标签权益
        //[CheckPermission(PermissionList.CityMembershipRightsEdit)]
        [HttpPost]
        public async Task<JsonResult> DelTagRightsRow(long TID)
        {
            var result = await baseBusiness.DelTagRightsRow(TID);
            return Json(new { success = result.Item1, err = result.Item2 });
        }
        #endregion

        #endregion

    }
}