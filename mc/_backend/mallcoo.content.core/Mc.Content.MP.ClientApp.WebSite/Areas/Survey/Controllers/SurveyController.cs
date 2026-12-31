using Mc.Content.MP.WebSite.Controllers;
using Mc.Content.MP.WebSite.Filters;
using Mc.Content.MP.WebSite.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Mc.Content.MP.Repository.Survey;
using System.Threading.Tasks;
using Mc.Content.Entity.Survey;
using Newtonsoft.Json;
using Mc.Survey.Business;
using Microsoft.AspNetCore.Mvc;
using Mc.CouponCenter.Enum;
using Mc.Content.Entity;

namespace Mc.Content.MP.WebSite.Areas.Survey.Controllers
{
    //[Mallcoo.PMS.Client.CheckMaint(prodCode: "YYSCSurvey")]
    [Area("Survey")]
    [Mallcoo.PMS.Client.CheckMaint(prodCode: "XTSCOMS")]
    public class SurveyController : BaseController
    {
        private SurveyRepo surveyRepo => RepositoryContainer.Resolve<SurveyRepo>();
        private AccountRepo accountRepo => RepositoryContainer.Resolve<AccountRepo>();

        [CheckPermission(PermissionList.SurveyList)]
        public async Task<ActionResult> List(long mallId)
        {
            ViewBag.ShowNotice = true;
            ViewBag.MallID = mallId;
            //商场没有创建账号时返回空
            var account = await accountRepo.GetAsync(mallId);
            if (account == null)
            {
                return View();
            }

            //将从问卷网查询来的问卷插入或更新至我们的数据库
            var listFromWenJuan = WenJuanInterface.GetList(account.UserName);
            foreach (var wenjuan in listFromWenJuan)
            {
                if (!await surveyRepo.IsExist(wenjuan.WenJuanID))
                {
                    wenjuan.Creator = Identity.CMSUser.Name;
                    wenjuan.CreatorID = Identity.CMSUser.ID;
                    wenjuan.MallID = mallId;
                    wenjuan.Url = Mc.Survey.Business.Util.WenJuanClientDomain + "/" + mallId + "/survey/Index?wid=" + wenjuan.WenJuanID;
                    wenjuan.EditUrl = WenJuanInterface.Login(account.UserName, account.Email);
                    wenjuan.StatisticsUrl = WenJuanInterface.GetChart(account.UserName, wenjuan.WenJuanID);
                    wenjuan.WenJuanUserName = account.UserName;
                    await surveyRepo.Add(wenjuan);
                }
                else
                {
                    await surveyRepo.UpdateSurvey(wenjuan);
                }
            }
            ViewBag.CanNewSurvey = Mc.Content.MP.WebSite.Util.CheckLoginUtil.IsHasPermission(Mc.Content.MP.WebSite.Util.PermissionList.SurveyAwardEdit);
            ViewBag.NewSurvey = WenJuanInterface.Create(account.UserName);
            return View();
        }

        [CheckPermission(PermissionList.SurveyList)]
        public async Task<ActionResult> ListView(long mallId, string jsFunc, int pageIndex = 1, int pageSize = 10, int isRefresh = 0)
        {
            //将从问卷网查询来的问卷插入或更新至我们的数据库
            if (isRefresh == 1)
            {
                var account = await accountRepo.GetAsync(mallId);
                var listFromWenJuan = WenJuanInterface.GetList(account.UserName);
                foreach (var wenjuan in listFromWenJuan)
                {
                    if (!await surveyRepo.IsExist(wenjuan.WenJuanID))
                    {
                        wenjuan.Creator = Identity.CMSUser.Name;
                        wenjuan.CreatorID = Identity.CMSUser.ID;
                        wenjuan.MallID = mallId;
                        wenjuan.Url = Mc.Survey.Business.Util.WenJuanClientDomain + "/" + mallId + "/survey/Index?wid=" + wenjuan.WenJuanID;
                        wenjuan.EditUrl = WenJuanInterface.Login(account.UserName, account.Email);
                        wenjuan.StatisticsUrl = WenJuanInterface.GetChart(account.UserName, wenjuan.WenJuanID);
                        wenjuan.WenJuanUserName = account.UserName;
                        await surveyRepo.Add(wenjuan);
                    }
                    else
                    {
                        await surveyRepo.UpdateSurvey(wenjuan);
                    }
                }
            }

            var list = surveyRepo.GetList(mallId, pageIndex, pageSize);
            var count = surveyRepo.GetCount(mallId);

            await Task.WhenAll(list, count);

            ViewBag.pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)count.Result, jsFunc + "({0})");
            ViewBag.MallID = mallId;
            ViewBag.CanNewSurvey = Mc.Content.MP.WebSite.Util.CheckLoginUtil.IsHasPermission(Mc.Content.MP.WebSite.Util.PermissionList.SurveyAwardEdit);
            return PartialView(list.Result);
        }

        [CheckPermission(PermissionList.SurveyAwardEdit)]
        public async Task<ActionResult> Awards(long mallId, long id)
        {
            ViewBag.ShowNotice = true;
            var survey = await surveyRepo.GetSurvey(id);
            if (survey.Voucher != null)
            {
                Coupon.API.ContractModel.DTO.V1.QueryCoupon.GetCouponRuleListParam getParam =
                    new Coupon.API.ContractModel.DTO.V1.QueryCoupon.GetCouponRuleListParam
                    {
                        GetCouponRuleInList = new List<Coupon.API.ContractModel.DTO.V1.QueryCoupon.GetCouponRuleList_In>()
                    };
                getParam.GetCouponRuleInList.Add(new Coupon.API.ContractModel.DTO.V1.QueryCoupon.GetCouponRuleList_In
                {
                    CVRID = survey.Voucher.VoucherRuleID,
                    PutInID = survey.Voucher.PutInVoucherID,
                });
                //var res = await Mc.CardVoucher.Service.Client.APIClient.GetInstance.GetCouponRuleList(couponRuleList);
                var res = await Coupon.API.Client.V1.CouponAPIClient.GetInstance.GetCouponRuleListAsync(getParam);
                if (res != null && res.Code == Coupon.API.ClientCode.APIClientCode.Success)
                {
                    survey.Voucher.StoreCount = res.Data.GetCouponRuleOutList[0].StoreCount;
                    survey.Voucher.AvailableCount = res.Data.GetCouponRuleOutList[0].StoreOverGount;
                }
            }
            return View(survey);
        }

        [CheckPermission(PermissionList.SurveyAwardEdit)]
        public async Task<JsonResult> AddawardsV2(SurveyItem data)
        {
            var survey = await surveyRepo.GetSurvey(data.ID);

            //初次投放券
            bool IsPutInCoupon = false;
            //调整投放量
            bool IsSetPutInCouponAgain = false;
            if (survey.Voucher == null && data.Voucher != null)
            {
                IsPutInCoupon = true;
            }
            else if (data.Voucher != null && survey.Voucher != null)
            {
                if (survey.Voucher.VoucherRuleID != data.Voucher.VoucherRuleID)
                {
                    IsPutInCoupon = true;
                }
                else if (survey.Voucher.Count != data.Voucher.Count)
                {
                    IsSetPutInCouponAgain = true;
                }
            }
            //首次投放
            if (IsPutInCoupon && data.HasVoucher)
            {
                var _PutInfoList_Add = new List<Mc.Coupon.API.ContractModel.DTO.V1.PutIn.PutInCouponEntity>();
                _PutInfoList_Add.Add(new Coupon.API.ContractModel.DTO.V1.PutIn.PutInCouponEntity
                {
                    CardVoucherRuleID = data.Voucher.VoucherRuleID,
                    IsEPMaxGetInfinite = true,
                    IsEDMaxGetInfinite = true,
                    PutInChannelID = 11,
                    StoreCount = data.Voucher.Count,
                    Type = CardVoucherType.ExchangeVoucher,
                    ThirdPartyID = survey.ID,
                    ThirdPartyName = survey.Title,
                    IsEPEDMaxGetInfinite = true
                });
                var CardVoucherRes = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.PutInCouponBatch(new Coupon.API.ContractModel.DTO.V1.PutIn.PutInCouponsParam
                {
                    AddPutInCoupon = _PutInfoList_Add,
                    MallID = data.MallID,
                    UserID = Identity.CMSUser.ID,
                    UserName = Identity.CMSUser.Name
                });
                if (CardVoucherRes.Code == Coupon.API.ClientCode.APIClientCode.Success)
                {
                    var voucher = CardVoucherRes.Data.ItemResult[data.ID.ToString()];
                    data.Voucher.PutInVoucherID = voucher.PutInID;
                    data.Voucher.PutInCount = data.Voucher.Count;
                    data.Voucher.RemainCount = data.Voucher.Count;
                }
                else
                {
                    return Json(new { success = false, message = CardVoucherRes.Message });
                }
            }

            //修改投放量
            if (IsSetPutInCouponAgain)
            {
                var _PutInfoList_Update = new List<Mc.Coupon.API.ContractModel.DTO.V1.PutIn.PutInCouponEntity>();
                _PutInfoList_Update.Add(new Coupon.API.ContractModel.DTO.V1.PutIn.PutInCouponEntity
                {
                    CardVoucherRuleID = data.Voucher.VoucherRuleID,
                    ID = data.Voucher.PutInVoucherID,
                    StoreCount = data.Voucher.Count - survey.Voucher.Count,
                    IsEDMaxGetInfinite = true,
                    IsEPMaxGetInfinite = true,
                    IsEPEDMaxGetInfinite = true,
                    Type =CardVoucherType.ExchangeVoucher,
                    ThirdPartyID = survey.ID,
                    ThirdPartyName = survey.Title,
                    PutInChannelID = 11
                });

                var voucherRes = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.PutInCouponBatch(new Coupon.API.ContractModel.DTO.V1.PutIn.PutInCouponsParam
                {
                    UpdatePutInCoupon = _PutInfoList_Update,
                    MallID = data.MallID,
                    UserID = Identity.CMSUser.ID,
                    UserName = Identity.CMSUser.Name
                });
                if (voucherRes.Code == Coupon.API.ClientCode.APIClientCode.Success)
                {
                    var voucher = voucherRes.Data.ItemResult[data.ID.ToString()];
                    data.Voucher.PutInCount = data.Voucher.Count;
                    data.Voucher.RemainCount = survey.Voucher.RemainCount + data.Voucher.Count - survey.Voucher.Count;
                    data.Voucher.Updater = Identity.CMSUser.Name;
                    data.Voucher.UpdaterID = Identity.CMSUser.ID;
                }
            }

            if (data.Voucher == null)
            {
                data.HasVoucher = false;
            }
            else
            {
                if (data.Voucher.EffectiveDays > 0)
                {
                    data.Voucher.EffectiveTips = DateTime.Now.ToString("yyyy.MM.dd") + "-" + DateTime.Now.AddDays(data.Voucher.EffectiveDays - 1).ToString("yyyy.MM.dd");
                }
            }
            if (data.Lottery == null)
            {
                data.HasLottery = false;
            }
            if (data.Bonus <= 0)
            {
                data.HasBonus = false;
            }


            if (survey.Lottery == null)
            {
                if (data.Lottery != null)
                {
                    data.Lottery.CreatorID = Identity.CMSUser.ID;
                    data.Lottery.Creator = Identity.CMSUser.Name;
                }
            }
            else
            {
                data.Lottery.UpdaterID = Identity.CMSUser.ID;
                data.Lottery.Updater = Identity.CMSUser.Name;
                data.Lottery.Creator = survey.Lottery.Creator;
                data.Lottery.CreatorID = survey.Lottery.CreatorID;
            }


            if (survey.Voucher == null)
            {
                if (data.Voucher != null)
                {
                    data.Voucher.CreatorID = Identity.CMSUser.ID;
                    data.Voucher.Creator = Identity.CMSUser.Name;
                }
            }
            else
            {
                data.Voucher.UpdaterID = Identity.CMSUser.ID;
                data.Voucher.Updater = Identity.CMSUser.Name;
                data.Voucher.Creator = survey.Voucher.Creator;
                data.Voucher.CreatorID = survey.Voucher.CreatorID;
            }

            await surveyRepo.UpdateAwards(data.ID, data.Voucher, data.Lottery, data.Bonus, data.HasBonus, data.HasLottery, data.HasVoucher);

            return Json(new { success = true });
        }

        public ActionResult NoPermission()
        {
            return View();
        }
    }
}