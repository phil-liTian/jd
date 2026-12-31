
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Content.Entity.Survey;
using Mc.Content.ClientApp.Service.ContractModel;
using Mc.ClientUser.Service.ContractModel;
using System.Text.RegularExpressions;
using Mc.Content.ClientApp.Repository;
using Mc.CouponCenter.Enum;
using Mc.Content.ClientApp.MQService.MQ;
using Mc.Survey.Business;

namespace Mc.Content.ClientApp.Service
{
    public class SurveyService
    {
        private AccountRepo accountRepo = new AccountRepo();
        private AwardRecordRepo awardRecordRepo = new AwardRecordRepo();
        private SurveyRepo surveyRepo = new SurveyRepo();
        /// <summary>
        /// 问答地址
        /// </summary>
        /// <param name="mallcooUser">用户ID</param>
        /// <param name="wenJuanID">问卷ID</param>
        /// <param name="redirect_uri">重定向地址</param>
        /// <returns></returns>
        public string GetSurveyUrl(string mallcooUser, string wenJuanID, string redirect_uri)
        {
            return WenJuanInterface.GetSurveyUrl(mallcooUser, wenJuanID, redirect_uri);
        }

        public async Task<bool> IsAnswered(long mallcooUser, string wenJuanID, long mallid, int ds = 3)
        {
            var account = await accountRepo.GetAsync(mallid);
            if (account == null)
            {
                return false;
            }

            var url = WenJuanInterface.Detail(mallcooUser, wenJuanID, account.UserName);
            var result = await Mc.Survey.Client.WenJuanWangAPIClient.GetInstance.GetWenJuanDetail(url);
            if (!string.IsNullOrWhiteSpace(result) && result.Contains("status"))
            {
                var jobj = Newtonsoft.Json.JsonConvert.DeserializeObject(result) as JToken;
                return jobj.Value<string>("status") == "成功完成";
            }
            return false;
        }

        public async Task<Mc.Content.ClientApp.Service.ContractModel.ResponseModel<GetAwardResponse>> GetAward(long mallcooUser, string wenJuanID, long mallid, int ds = 3)
        {
            var res = new Mc.Content.ClientApp.Service.ContractModel.ResponseModel<GetAwardResponse>();

            //问卷网账号检查
            var account = await accountRepo.GetAsync(mallid);
            if (account == null)
            {
                res.Code = 0;
                res.Message = "问卷网账号不存在";
                return res;
            }


            //用户检查
            var userReq = new UserGetRequest() { MallID = mallid, UID = mallcooUser };
            var userRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(userReq);
            if (userRes.Code != 1)
            {
                res.Code = 0;
                res.Message = "用户不存在活已冻结";
                return res;
            }

            //用户是否已答题
            var survey = await surveyRepo.GetSurveyByWenJuanID(wenJuanID);
            if (survey == null)
            {
                res.Code = 0;
                res.Message = "问卷不存在";
                return res;
            }
            var record = await awardRecordRepo.Get(mallid, survey.ID, mallcooUser);
            if (record == null)
            {
                List<string> message = new List<string>();
                AwardRecord _record = new AwardRecord();

                //查询问卷网
                var url = WenJuanInterface.Detail(mallcooUser, wenJuanID, account.UserName);
                var result = await Mc.Survey.Client.WenJuanWangAPIClient.GetInstance.GetWenJuanDetail(url);
                var isFinished = false;
                if (!string.IsNullOrWhiteSpace(result))
                {
                    if (result.Contains("status"))
                    {
                        var jobj = Newtonsoft.Json.JsonConvert.DeserializeObject(result) as JToken;
                        isFinished = jobj.Value<string>("status") == "成功完成";
                        if (!isFinished)
                        {
                            message.Add("向问卷网查询答卷状态：" + jobj.Value<string>("status"));
                        }
                    }
                    else
                    {
                        message.Add("向问卷网查询答卷状态：" + result);
                    }

                }
                else
                {
                    message.Add("向问卷网查询答卷状态时候返回为空");
                }

                MallCardGetResponse mallCard = null;

                var isBonusSuccess = 1;
                var isLotterySuccess = 1;
                var isVoucherSuccess = 1;
                var traceID = Guid.NewGuid().ToString("N");

                var isMember = true;
                #region 完成答卷
                if (isFinished)
                {
                    #region 会员基础信息
                    //会员卡信息
                    mallCard = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new MallCardGetRequest { MallID = mallid, UserID = mallcooUser, ISRealBonus = true });
                    #endregion
                    //赠送积分
                    if (survey.HasBonus)
                    {
                        try
                        {
                            var bonusResult = await Mc.ClientUser.Service.Client.APIClient.GetInstance.ModifyVipBonusAsync(new BonusPostRequest
                            {
                                Bonus = survey.Bonus,
                                BonusAction = ClientUser.Enum.BonusAction.Question,
                                BonusTime = DateTime.Now,
                                CreatorID = userRes.Data.ID,
                                Creator = userRes.Data.Name,
                                MallID = mallid,
                                Reason = "回答问卷赠送积分",
                                UserID = mallcooUser,
                                Cost = 0,
                                Pwd = string.Empty,
                                RefID = $"survey-{survey.ID}{mallcooUser}",
                            });
                            if (bonusResult.Code != 1 && bonusResult.Code != 403)
                            {
                                isBonusSuccess = -1;
                                message.Add("赠送积分失败：" + bonusResult.Message);
                            }
                            else
                            {
                                _record.Bonus = survey.Bonus;
                                if (mallCard.Code == 403 || bonusResult.Code == 403)
                                {
                                    isMember = false;
                                    message.Add($"预赠送积分成功，在有效期内开卡或绑卡后会自动发放。");
                                }
                                else
                                {
                                    message.Add("积分赠送成功。");
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            isBonusSuccess = -1;
                            message.Add("赠送积分异常：" + ex.ToString());
                        }
                    }
                    else
                    {
                        isBonusSuccess = 0;
                    }

                    //赠送游戏机会
                    if (survey.HasLottery)
                    {
                        try
                        {
                            //Regex reg = new Regex(@"(?:^|\?|&)BIID=(.*)(?:&|$)");
                            //var match = reg.Match(survey.Lottery.URL.ToUpper()).Value;
                            //var lotteryID = match.Substring(match.IndexOf("=") + 1);

                            var lotteryID = GetQueryString("BIID", survey.Lottery.URL.ToUpper());

                            var lotteryResult = await SendGameChance(mallid, lotteryID, mallcooUser, survey.Lottery.Chance);
                            if (!lotteryResult.Item1)
                            {
                                isLotterySuccess = -1;
                                message.Add("赠送抽奖机会失败：" + lotteryResult.Item2);
                            }
                            else
                            {
                                _record.Lottery = survey.Lottery;
                                message.Add(string.Format("赠送抽奖机会成功：名称 - {0},链接 - {1},机会 - {2}", survey.Lottery.Name, survey.Lottery.URL, survey.Lottery.Chance));
                            }
                        }
                        catch (Exception ex)
                        {
                            isLotterySuccess = -1;
                            message.Add("赠送抽奖机会异常：" + ex.ToString());
                        }
                    }
                    else
                    {
                        isLotterySuccess = 0;
                    }

                    //赠送券
                    if (survey.HasVoucher)
                    {
                        try
                        {
                            var userList = new List<Coupon.API.ContractModel.DTO.V1.OperatingCoupon.SendCoupon_UserInfo>();
                            for (int i = 0; i < survey.Voucher.CountPerPerson; i++)
                            {
                                userList.Add(new Coupon.API.ContractModel.DTO.V1.OperatingCoupon.SendCoupon_UserInfo
                                {
                                    CardNo = mallCard?.Data?.CardNo,
                                    Mobile = mallCard?.Data?.Mobile,
                                    NickName = userRes?.Data?.NickName,
                                    PICMID = survey.Voucher.PutInVoucherID,
                                    TraceID = $"survey-{survey.Voucher.PutInVoucherID}{mallcooUser}{i}",
                                    UserID = mallcooUser,
                                    UserName = mallCard?.Data?.UserName
                                });
                            }
                            var sendCoupon = new Coupon.API.ContractModel.DTO.V1.OperatingCoupon.SendCouponParam
                            {
                                ChangeChannel = CouponChangeChannelV2.Questionnaire,
                                IsAllSuccess = true,
                                MallID = mallid,
                                ReceiveState = ReceiveState.Receive,
                                UserList = userList
                            };

                            CouponChangePlatformV2 _s = CouponChangePlatformV2.Web;

                            switch (ds)
                            {
                                case 1:
                                    _s = CouponChangePlatformV2.Android;
                                    break;
                                case 2:
                                    _s = CouponChangePlatformV2.IOS;
                                    break;
                                case 3:
                                    _s = CouponChangePlatformV2.Web;
                                    break;
                                case 4:
                                    _s = CouponChangePlatformV2.None;
                                    break;
                                case 5:
                                    _s = CouponChangePlatformV2.WiXin;
                                    break;
                            }

                            sendCoupon.ChangePlatform = _s;
                            var couponResult = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.SendCoupon(sendCoupon);

                            if (couponResult.Code != Coupon.API.ClientCode.APIClientCode.Success)
                            {
                                isVoucherSuccess = -1;
                                message.Add("赠送券失败：" + couponResult.Data.FirstOrDefault()?.CodeMsg);
                            }
                            else
                            {
                                _record.Voucher = survey.Voucher;
                                await surveyRepo.UpdateRemainCount(survey.ID, -survey.Voucher.CountPerPerson);
                                message.Add(string.Format("赠送券成功：名称 - {0},编码 - {1},数量 - {2}", survey.Voucher.VorcherName, survey.Voucher.VoucherNo, survey.Voucher.CountPerPerson));
                            }
                        }
                        catch (Exception ex)
                        {
                            isVoucherSuccess = -1;
                            message.Add("赠送券异常：" + ex.ToString());
                        }
                    }
                    else
                    {
                        isVoucherSuccess = 0;
                    }

                    //消息推送
                    try
                    {
                        SurveyFinishedMQ.GetInstance.Publish(new MQService.Model.SurveyFinished
                        {
                            MallID = mallid,
                            UID = mallcooUser,
                            Title = survey.Title,
                            FinishedTime = DateTime.Now
                        });
                    }
                    catch
                    {
                    }

                }
                #endregion


                #region 记录
                _record.CardNo = mallCard?.Data?.CardNo;
                _record.MallID = mallid;
                _record.Mobile = userRes.Data?.Mobile;
                _record.NickName = userRes?.Data?.NickName;
                _record.Remark = string.Join(" | ", message);
                _record.SurveyID = survey.ID;
                _record.UID = mallcooUser;
                _record.TraceID = traceID;

                if (isFinished)
                {
                    _record.IsBonusSuccess = isBonusSuccess;
                    _record.IsLotterySuccess = isLotterySuccess;
                    _record.IsVoucherSuccess = isVoucherSuccess;
                    _record.IsAnswered = true;
                    await awardRecordRepo.AddAward(_record);

                    res.Data = new GetAwardResponse { Bonus = _record.Bonus, Lottery = _record.Lottery, Voucher = _record.Voucher, IsAnswered = true, IsMember = isMember };
                }
                else
                {
                    _record.IsBonusSuccess = 0;
                    _record.IsLotterySuccess = 0;
                    _record.IsVoucherSuccess = 0;
                    _record.IsAnswered = false;
                    await awardRecordRepo.AddAward(_record);

                    res.Data = new GetAwardResponse { IsAnswered = false };
                }
                #endregion

                return res;
            }
            else
            {
                res.Data = new GetAwardResponse { Bonus = record.Bonus, Lottery = record.Lottery, Voucher = record.Voucher, IsAnswered = true };
                return res;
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
                msg = ex.StackTrace+"lotteryID:"+ gameID;
                isSuccess = false;
            }
            return new Tuple<bool, string>(isSuccess, msg);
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
