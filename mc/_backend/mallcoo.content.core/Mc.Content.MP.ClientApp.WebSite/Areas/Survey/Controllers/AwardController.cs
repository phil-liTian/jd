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
using System.Text.RegularExpressions;
using Mc.Mall.Entity;
using Mc.Mall.Enum;
using Mc.Content.MP.Repository.Base;
using MongoDB.Bson;
using MongoDB.Driver;
using Microsoft.AspNetCore.Mvc;
using Mc.Content.Entity;
using Mc.CouponCenter.Enum;
using ReceiveState = Mc.CouponCenter.Enum.ReceiveState;
using Mc.Content.MP.ClientApp.WebSite.Util;

namespace Mc.Content.MP.WebSite.Areas.Survey.Controllers
{
    [Area("Survey")]
    public class AwardController : BaseController
    {
        private AwardRecordRepo awardRecordRepo => RepositoryContainer.Resolve<AwardRecordRepo>();

        private SurveyRepo surveyRepo => RepositoryContainer.Resolve<SurveyRepo>();
        ExportExcelRepo exportExcelRepo = RepositoryContainer.Resolve<ExportExcelRepo>();

        private AccountRepo accountRepo => RepositoryContainer.Resolve<AccountRepo>();

        [CheckPermission(PermissionList.SurveyList)]
        public ActionResult List(long mallId, long sid, string wid)
        {
            ViewBag.ShowNotice = true;
            ViewBag.MallID = mallId;
            ViewBag.SID = sid;
            ViewBag.WenJuanID = wid;
            return View();
        }

        [CheckPermission(PermissionList.SurveyList)]
        public async Task<PartialViewResult> ListView(long mallId, long sid, string wid, DateTime? StartTime, DateTime? EndTime, string jsFunc, string nickName, string mobile, string cardNo, int pageIndex = 1, int pageSize = 10)
        {
            try
            {
                var account = await accountRepo.GetAsync(mallId);
                ViewBag.UserName = account.UserName;
                ViewBag.WenJuanID = wid;
                if (EndTime.HasValue)
                {
                    EndTime = EndTime.Value.AddDays(1);
                }
                var list = awardRecordRepo.GetList(mallId, sid, StartTime, EndTime, nickName, mobile, cardNo, pageIndex, pageSize);
                var count = awardRecordRepo.GetListCount(mallId, sid, StartTime, EndTime, nickName, mobile, cardNo);
                await Task.WhenAll(list, count);

                ViewBag.pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)count.Result, jsFunc + "({0})");
                return PartialView(list.Result);
            }
            catch (Exception)
            {
                return PartialView(null);
            }
        }

        /// <summary>
        /// 日志
        /// </summary>
        /// <param name="rid"></param>
        /// <returns></returns>
        public async Task<ActionResult> LogView(string rid)
        {
            var recordlog = await awardRecordRepo.GetByID(rid);
            ViewBag.Survey = await surveyRepo.GetAsync(recordlog.SurveyID);
            return View(recordlog);
        }

        /// <summary>
        /// 重新发送
        /// </summary>
        /// <param name="rid"></param>
        /// <param name="type">1：积分 2：券 3：游戏</param>
        /// <returns></returns>
        public async Task<JsonResult> ReSend(string rid, int type)
        {
            try {
                var recordlog = await awardRecordRepo.GetByID(rid);
                var logMessages = (recordlog.Remark ?? "").Split('|').ToList();
                if (logMessages.Count < 2)
                {
                    logMessages.Add("");
                }
                if (logMessages.Count < 3)
                {
                    logMessages.Add("");
                }
                var survey = await surveyRepo.GetAsync(recordlog.SurveyID);
                if (survey == null)
                {
                    return JsonResult(new { m = 0, msg = "问卷不存在!" });
                }
                var m = 1;
                var message = "无效的请求!";

                if (type == 1)//积分
                {
                    if (recordlog.IsBonusSuccess != -1)
                    {
                        return JsonResult(new { m = 0, msg = "已送积分或不能享受该权益!" });
                    }
                    // 送积分
                    var bonusResult = await ClientUser.Service.Client.APIClient.GetInstance.ModifyVipBonusAsync(new ClientUser.Service.ContractModel.BonusPostRequest
                    {
                        Bonus = survey.Bonus,
                        BonusAction = ClientUser.Enum.BonusAction.Question,
                        BonusTime = DateTime.Now,
                        CreatorID = Identity.CMSUser.ID,
                        Creator = Identity.CMSUser.Name,
                        MallID = survey.MallID,
                        Reason = "回答问卷赠送积分",
                        UserID = recordlog.UID,
                        Cost = 0,
                        Pwd = string.Empty,
                        RefID = $"survey-{survey.ID}{recordlog.UID}",
                    });
                    if (bonusResult.Code != 1 && bonusResult.Code != 3)
                    {
                        logMessages[0] = logMessages[0] + "</br>" + "赠送积分失败：" + bonusResult.Message;
                        m = 0;
                        message = "赠送积分失败：" + bonusResult.Message;
                    }
                    else
                    {
                        recordlog.Bonus = survey.Bonus;
                        recordlog.IsBonusSuccess = 1;
                        logMessages[0] = logMessages[0] + "</br>" + "赠送积分成功：积分 - " + survey.Bonus;
                        if (!string.IsNullOrEmpty(bonusResult.Message))
                        {
                            logMessages[0] = logMessages[0] + "," + bonusResult.Message;
                        }
                        m = 1;
                    }
                }
                else if (type == 2)
                {
                    if (recordlog.IsVoucherSuccess != -1)
                    {
                        return JsonResult(new { m = 0, msg = "已送券或不能享受该权益" });
                    }
                    // 送券
                    var mallCard = await ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new ClientUser.Service.ContractModel.MallCardGetRequest
                    {
                        MallID = survey.MallID,
                        UserID = recordlog.UID
                    });
                    var userList = new List<Coupon.API.ContractModel.DTO.V1.OperatingCoupon.SendCoupon_UserInfo>();
                    for (int i = 0; i < survey.Voucher.CountPerPerson; i++)
                    {
                        userList.Add(new Coupon.API.ContractModel.DTO.V1.OperatingCoupon.SendCoupon_UserInfo
                        {
                            CardNo = mallCard?.Data?.CardNo,
                            Mobile = mallCard?.Data?.Mobile,
                            PICMID = survey.Voucher.PutInVoucherID,
                            TraceID = $"survey-{survey.Voucher.PutInVoucherID}{recordlog.UID}{i}",
                            UserID = recordlog.UID,
                            UserName = mallCard?.Data?.UserName
                        });
                    }
                    var sendCoupon = new Coupon.API.ContractModel.DTO.V1.OperatingCoupon.SendCouponParam
                    {
                        ChangeChannel = CouponChangeChannelV2.Questionnaire,
                        IsAllSuccess = true,
                        MallID = survey.MallID,
                        ReceiveState = ReceiveState.Receive,
                        UserList = userList,
                        ChangePlatform = CouponChangePlatformV2.Web
                    };
                    var couponResult = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.SendCoupon(sendCoupon);

                    if (couponResult.Code != Coupon.API.ClientCode.APIClientCode.Success)
                    {
                        logMessages[2] = logMessages[2] + "</br>" + "赠送券失败：" + couponResult.Data.FirstOrDefault()?.CodeMsg;
                        m = 0;
                        message = "赠送券失败：" + couponResult.Message;
                    }
                    else
                    {
                        recordlog.IsVoucherSuccess = 1;
                        recordlog.Voucher = survey.Voucher;
                        logMessages[2] = logMessages[2] + "</br>" + string.Format("赠送券成功：名称 - {0},编码 - {1},数量 - {2}", survey.Voucher.VorcherName, survey.Voucher.VoucherNo, survey.Voucher.CountPerPerson);
                        await surveyRepo.UpdateRemainCount(survey.ID, -survey.Voucher.CountPerPerson);
                        m = 1;
                    }
                }
                else if (type == 3)
                {
                    if (recordlog.IsLotterySuccess != -1)
                    {
                        return JsonResult(new { m = 0, msg = "已送游戏机会或不能享受该权益" });
                    }

                    // 送游戏机会
                    //Regex reg = new Regex(@"(?:^|\?|&)BIID=(.*)(?:&|$)");
                    //var match = reg.Match(survey.Lottery.URL.ToUpper()).Value;
                    //var lotteryID = match.Substring(match.IndexOf("=") + 1);
                    var lotteryID = GetQueryString("BIID", survey.Lottery.URL.ToUpper());
                    var lotteryResult = await SendGameChance(survey.MallID, lotteryID, recordlog.UID, survey.Lottery.Chance);
                    if (!lotteryResult.Item1)
                    {
                        logMessages[1] = logMessages[1] + "</br>" + "赠送抽奖机会失败：" + lotteryResult.Item2;
                        m = 0;
                        message = "赠送抽奖机会失败：" + lotteryResult.Item2;
                    }
                    else
                    {
                        recordlog.IsLotterySuccess = 1;
                        recordlog.Lottery = survey.Lottery;
                        logMessages[1] = logMessages[1] + "</br>" + string.Format("赠送抽奖机会成功：名称 - {0},链接 - {1},机会 - {2}", survey.Lottery.Name, survey.Lottery.URL, survey.Lottery.Chance);
                        m = 1;
                    }
                }
                // 更新日志信息
                recordlog.Remark = string.Join("|", logMessages);
                await awardRecordRepo.UpdateOneAsync(e => e.ID == recordlog.ID, recordlog);
                return JsonResult(new { m = m, msg = message });
            } catch (Exception e) {

                return JsonResult(new { m = 0, msg = e.Message });
            }
            
        }


        public static async Task<Tuple<bool, string>> SendGameChance(long mid, string gameID, long uid, string count)
        {
            var isSuccess = true;
            string msg = null;
            if (Convert.ToInt64(gameID) <= 0 || Convert.ToInt32(count) <= 0)
            {
                msg = "送游戏机会配置错误";
                isSuccess = false;
            }

            try
            {
                var lotteryChance = await Mc.Lottery.Service.Client.APIClient.GetInstance.AddUserChance(new Lottery.ContractModel.DTO.AddUserChanceParam { BiID = Convert.ToInt64(gameID), ChanceType = Lottery.Enum.ChanceType.Questionnaire, Count = Convert.ToInt32(count), MallID = mid, UserID = uid });
                if (lotteryChance.Code != Lottery.Enum.Code.Success)
                {
                    return new Tuple<bool, string>(false, lotteryChance.Message);
                }
                return new Tuple<bool, string>(true, null);
            }
            catch (Exception ex)
            {
                msg = ex.StackTrace;
                isSuccess = false;
            }
            return new Tuple<bool, string>(isSuccess, msg);
        }


        public async Task<JsonResult> Export(long mallId, long sid, string wid, DateTime? StartTime, DateTime? EndTime, string nickName, string mobile, string cardNo)
        {

            if (mallId <= 0)
            {
                mallId = Identity.MallID;
            }
            try
            {
                string folder = "Temp/Award/";
                var list = await  awardRecordRepo.GetListExport(mallId, sid, StartTime, EndTime, nickName, mobile, cardNo);
                if (list != null && list.Count > 0)
                {
                    //导出Excel文件
                    var title = "问卷领奖列表";
                    DateTime dt = DateTime.Now;
                    string filePath = Server.MapPath(folder + title + dt.ToString("yyyyMMddHHmmss") + "/");

                    string fileName = dt.ToString("yyyyMMddHHmmss") + "-[1].xls";

                    Mc.Web.Util.ExcelHelper.ExportExcel(ExcelUtil.GetAwardExcelDataTable(list), filePath, fileName);
                    
                    if (System.IO.Directory.Exists(filePath) && System.IO.Directory.GetFiles(filePath, "*.xls").Length > 0)
                    {
                        string errStr = "";
                        bool issure = Mc.Web.Util.Zip.ZipFile(filePath, Server.MapPath(folder) + title + dt.ToString("yyyyMMddHHmmss"), out errStr, title + dt.ToString("yyyyMMddHHmmss"));
                        if (!issure)
                        {
                            return JsonResult(new { success = false, mess = "导出失败，请重试" });
                        }
                        //删除临时导出目录
                        if (System.IO.Directory.Exists(filePath)) //如果存在这个文件夹删除之 
                        {
                            System.IO.Directory.Delete(filePath, true); //删除已空文件夹                 
                        }
                        var downloadurl = WebConfig.SiteDomain_Current + folder + title + dt.ToString("yyyyMMddHHmmss") + ".zip";
                          
                        return JsonResult(new { success = true, mess = "请等待一段时间后去下载中心下载",url= downloadurl });
                    }
                    else
                    {
                        return JsonResult(new { success = false, mess = "导出失败，请重试" });
                    }
                }
                else
                {
                    return JsonResult(new { success = false, mess = "导出失败，请重试" });
                }
            }
            catch (Exception ex)
            {
                return JsonResult(new { success = false, mess = "导出失败，请重试" });
            }
        }

        /// <summary>
        /// 在URL地址中获取参数
        /// </summary>
        /// <param name="name"></param>
        /// <param name="url"></param>
        /// <returns></returns>
        public string GetQueryString(string name, string url)
        {
            System.Text.RegularExpressions.Regex re = new System.Text.RegularExpressions.Regex(@"(^|&)?(\w+)=([^&]+)(&|$)?", System.Text.RegularExpressions.RegexOptions.Compiled);
            System.Text.RegularExpressions.MatchCollection mc = re.Matches(url);
            foreach (System.Text.RegularExpressions.Match m in mc)
            {
                if (m.Result("$2").Equals(name))
                {
                    return m.Result("$3");
                }
            }
            return "";
        }


    }
}