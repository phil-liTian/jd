using Mc.ClientUser.Service.ContractModel;
using Mc.ClientUser.Util;
using Microsoft.AspNetCore.Mvc;

namespace Mc.ClientUser.Service.HostWeb.Controllers
{
    public class TestController : BaseApiController
    {
        [HttpGet]
        public async Task<string> Invoke()
        {
            //Thread.Sleep(1000);
            return "OK";
        }
        [HttpGet]
        public async Task<string> MallCardTest()
        {
            await TestService.MallCardTest();
            return "OK";
        }
        [HttpGet]
        public async Task<string> UserClear(long mallID, string mobile)
        {
            await TestService.UserClear(mallID, mobile);
            return "OK";
        }
        [HttpGet]
        public async Task<string> SwatProjectConfig()
        {
            await TestService.SwatProjectConfig();
            return "OK";
        }
        /// <summary>
        /// 备份User表数据到UserBac_PP表
        /// </summary>
        /// <param name="fromMallID"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<string> SwatBackUpUser(long fromMallID)
        {
            await TestService.SwatBackUpUser(fromMallID);
            return "OK";
        }
        /// <summary>
        /// 项目版商场切换到标准版商场
        /// </summary>
        /// <param name="fromMallID"></param>
        /// <param name="toMallID"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<string> TaskSwatUserAndMallCard(long fromMallID, long toMallID, bool isMallCard = true, bool isUseWX = false, bool isoff = false, bool isUser = true)
        {
            await TestService.TaskSwatUserAndMallCard(fromMallID, toMallID, isMallCard, isUseWX, isoff, isUser);
            return "OK";
        }
        /// <summary>
        /// 项目版商场切换到标准版商场
        /// </summary>
        /// <param name="fromMallID"></param>
        /// <param name="toMallID"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<string> TaskSwatUserAndMallCard2(long fromMallID, long toMallID, bool isMallCard = true, bool isUseWX = false, bool isoff = false, bool isUser = true)
        {
            await TestService.TaskSwatUserAndMallCard2(fromMallID, toMallID, isMallCard, isUseWX, isoff, isUser);
            return "OK";
        }
        /// <summary>
        /// 回滚Userbac_PP 到 User   
        /// </summary>
        /// <param name="formMallID"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<string> CancleSwatUser(long fromMallID)
        {
            await TestService.CancleSwatUser(fromMallID);
            return "OK";

        }
        [HttpGet]
        public async Task<string> SwapMallCardToUserInfo(long mallid)
        {
            await TestService.SwapMallCardToUserInfo(mallid);
            return "OK";

        }
        [HttpGet]
        public async Task<string> DeleteUserAndMallCard()
        {
            await TestService.DeleteUserAndMallCard();
            return "OK";
        }
        [HttpGet]
        public async Task<string> DeleteUserBacPP(long mallid)
        {
            await TestService.DeleteUserBacPP(mallid);
            return "OK";
        }
        [HttpPost]
        public async Task<ResponseModel> Test1(RequestModel request)
        {
            ResponseModel res = new ResponseModel();
            res.Message = "ok";
            //Thread.Sleep(15000);

            await Task.Delay(15000);
            return res;
        }

        [HttpPost]
        public ResponseModel Test2(RequestModel request)
        {
            ResponseModel res = new ResponseModel();
            res.Message = "ok2";
            //Thread.Sleep(15000);
            return res;
        }
        [HttpGet]
        public async Task<string> DeleteUser(long mallid)
        {
            await TestService.DeleteUser(mallid);
            return "OK";
        }
        [HttpGet]
        public async Task<string> GetUsers()
        {
            await TestService.GetUsers();
            return "OK";
        }
        [HttpGet]
        public async Task<string> DeleteErrMallCard()
        {
            await TestService.DeleteErrMallCard();
            return "OK";
        }
        [HttpGet]
        public async Task<string> SwapPlatForm10054()
        {
            await TestService.SwapPlatForm10054();
            return "OK";
        }

        /// <summary>
        /// 用户和会员datasource 处理
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<string> UserAndMallCardDataSource()
        {
            await TestService.UserAndMallCardDataSource();
            return "OK";
        }
        [HttpGet]
        public async Task<string> HePingSwat()
        {
            await TestService.HePingSwat();
            return "OK";
        }
        [HttpGet]
        public async Task<string> SwatWxUser()
        {
            await TestService.SwatWxUser();
            return "OK";
        }

        [HttpGet]
        public async Task<string> UpdateCheckIn()
        {
            await TestService.UPdateCheckIn();
            return "OK";
        }

        /// <summary>
        /// 烟台大悦城会员更新
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<string> Swap10028()
        {
            await TestService.Swap10028();
            return "OK";
        }

        [HttpGet]
        public async Task<string> SwapCheckinReward()
        {
            await TestService.SwapCheckinReward();
            return "OK";
        }

        [HttpGet]
        public async Task<string> UPdateMallCardUserTotalConsume(long mallID)
        {
            await TestService.UPdateMallCardUserTotalConsume(mallID);
            return "OK";
        }

        [HttpGet]
        public async Task<string> UpdateUserBonusStaticByMonthByMallID(long mallID)
        {
            await TestService.UpdateUserBonusStaticByMonthByMallID(mallID);
            return "OK";
        }

        [HttpGet]
        public async Task<string> UpdateUserConsumeStaticByMonthByMallID(long mallID)
        {
            await TestService.UpdateUserConsumeStaticByMonthByMallID(mallID);
            return "OK";
        }
        [HttpGet]
        public async Task<long> GetUserTest()
        {
            var s = await TestService.GetUserTest();
            return s;
        }
        [HttpGet]
        public async Task CheckinCheck()
        {
            await TestService.CheckinCheck();
        }
        [HttpGet]
        public async Task CheckinCheck2()
        {
            await TestService.ChekkinCheck2();
        }

        [HttpGet]
        public async Task<string> RefreshConsBonusAndUserBonusData()
        {
            await TestService.RefreshConsBonusAndUserBonusData();
            return "OK";
        }

        [HttpGet]
        public async Task<string> RefreshInsertReturnBonusRuleData()
        {
            await TestService.RefreshInsertReturnBonusRuleData();
            return "OK";
        }
        [HttpGet]
        public async Task SwapCheckInRecord(long mallID)
        {
            await TestService.SwapCheckInRecord(mallID);
        }
        [HttpGet]
        public async Task SwapGender()
        {
            await TestService.SwapGender();
        }
        [HttpGet]
        public async Task SwapCheckinRecord2()
        {
            await TestService.SwapCheckinRecord2();
        }
        /// <summary>
        /// 用户积分历史刷数据（insert计算时间）
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<string> RefreshInsertBonusHistoryUserData()
        {
            await TestService.RefreshInsertBonusHistoryUserData();
            return "OK";
        }
        [HttpGet]
        public async Task SwapRepeatUser()
        {
            await TestService.SwapRepeatUser();
        }
        [HttpGet]
        public async Task Swap10255CardNO()
        {
            await TestService.Swap10255CardNO();
        }
        [HttpGet]
        public async Task Swap10190MallCard()
        {
            await TestService.Swap10190MallCard();
        }
        [HttpGet]
        public async Task MemberCardConfigNotify(long memccid = 265)
        {
            await MemberCardConfigSerivce.MemberCardConfigNotify(new MemberCardConfigNotifyRequest() { MallID = 10140, MemberCardConfigID = memccid, Act = 2 });
        }
        [HttpGet]
        public async Task MallCardNotify()
        {
            await MemberCardConfigSerivce.MallCardNotify(new MallCardNotifyRequest() { MallID = 10008, UserID = 1192798, Act = 2 });
        }
        [HttpGet]
        public async Task MallCardInAlipay(string token)
        {
            await ThirdPartAgentOnline.CRMSubject.OpenCardinNotify(new OpenCardInNotifyRequest() { MallID = 10008, UserID = 1005407, AuthToken = token });

        }
        [HttpGet]
        public async Task SwapConsume()
        {
            await TestService.SwapConsume();
        }

        [HttpGet]
        public async Task<string> RefreshMallConfigBonusData()
        {
            await TestService.RefreshMallConfigBonusData();
            return "OK";
        }

        [HttpGet]
        public async Task<string> RefreshPosTicketBonusPhoto()
        {
            await TestService.RefreshPosTicketBonusPhoto();
            return "OK";
        }
        [HttpGet]
        public async Task<string> SwapHaixinRefID(long mallid)
        {
            await TestService.SwapHaixinRefID(mallid);
            return "OK";
        }
        [HttpGet]
        public async Task<string> LoginOut12777()
        {
            // await TestService.LoginOut12777();
            return "OK";
        }
        [HttpGet]
        public async Task<string> LoginOutBugMall20250224()
        {
            // await TestService.LoginOutBugMall20250224();
            return "OK";
        }
        [HttpGet]
        public async Task<string> FillUserIdBugMall20250305()
        {
            await TestService.FillUserIdBugMall20250305();
            return "OK";
        }
        [HttpGet]
        public async Task<string> FixUserIdBugMeiTuan20250410()
        {
            await TestService.FixUserIdBugMeiTuan20250410();
            return "OK";
        }
        //[HttpGet]
        //public async Task<string> Re10214()
        //{
        //    await TestService.Re10214();
        //    return "OK";
        //}
        [HttpGet]
        public async Task<string> SwapPosTicketBonus(string mallidstr)
        {
            await TestService.SwapPosTicketBonus(mallidstr);
            return "OK";
        }
        [HttpGet]
        public async Task<string> SwapMallcard10295()
        {
            await TestService.SwapMallcard10295();
            return "OK";
        }

        [HttpGet]
        public async Task<string> SwapMallCard10507(long cardid)
        {
            await TestService.SwapMallCard10507(cardid);
            return "OK";
        }
        [HttpGet]
        public async Task<string> TaskEBTest()
        {
            await TestService.TaskEBTest();
            return "OK";
        }
        [HttpGet]
        public async Task<string> SwapClearBonus()
        {
            await TestService.SwapClearBonus();
            return "OK";
        }
        [HttpGet]
        public async Task<string> RefreshCsTicketCteateTime()
        {
            await TestService.RefreshCsTicketCteateTime();
            return "OK";
        }
        [HttpGet]
        public async Task<string> RefreshMallCard10302()
        {
            await TestService.RefreshMallCard10302();
            return "OK";
        }
        [HttpGet]
        public async Task<string> RefreshNewUserBonus10190()
        {
            await TestService.RefreshNewUserBonus10190();
            return "OK";
        }
        [HttpGet]
        public async Task<string> RefreshMallConfigPosTicketBonusData()
        {
            await TestService.RefreshMallConfigPosTicketBonusData();
            return "OK";
        }

        [HttpGet]
        public async Task<string> RefreshMallCard10592()
        {
            await TestService.RefreshMallCard10592();
            return "OK";
        }
        [HttpGet]
        public async Task<string> RefreshMallCardRefID(long mallid)
        {
            await TestService.RefreshMallCardRefID(mallid);
            return "OK";
        }
        [HttpGet]
        public async Task<string> RefreshCRMToOnline()
        {
            await TestService.RefreshCRMToOnline();
            return "OK";
        }
        [HttpGet]
        public async Task<string> RefreshCRMToOnlineCreateTime()
        {
            await TestService.RefreshCRMToOnlineCreateTime();
            return "OK";
        }
        [HttpGet]
        public async Task<string> RepeatMallcardClear()
        {
            await TestService.RepeatMallcardClear();
            return "OK";
        }
        [HttpGet]
        public async Task<string> ClearRepeatUnderLineCRM()
        {
            await TestService.ClearRepeatUnderLineCRM();
            return "OK";
        }
        [HttpGet]
        public async Task<string> RepeatMallcardClear2()
        {
            await TestService.RepeatMallcardClear2();
            return "OK";
        }
        /// <summary>
        /// 清除线上无效会员
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<string> ClearNotExsistMallCard()
        {
            await TestService.ClearNotExsistMallCard();
            return "OK";
        }
        [HttpGet]
        public async Task<string> RecoverUser()
        {
            await TestService.RecoverUser();
            return "OK";
        }
        [HttpGet]
        public async Task<string> RefreshCreateTime()
        {
            await TestService.RefreshCreateTime();
            return "OK";
        }
        [HttpGet]
        public async Task<string> Refresh10669(long mallid, string basemallid)
        {
            await TestService.Refresh10669(mallid, basemallid);
            return "OK";
        }
        /// <summary>
        /// 新城线上积分处理
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<string> RefreshXCBonus()
        {
            await TestService.RefreshXCBonus();
            return "OK";
        }
        [HttpGet]
        public async Task<string> RemoveOpenID(long mallid, string mobile)
        {
            await TestService.RemoveOpenID(mallid, mobile);
            return "OK";
        }
        [HttpGet]
        public async Task<string> TokenCheck(string oldtoken)
        {
            await TestService.TokenCheck(oldtoken);
            return "OK";
        }
        [HttpGet]
        public async Task<string> RefreshEventBusTask()
        {
            await TestService.RefreshEventBusTask();
            return "OK";
        }
        /// <summary>
        /// 刷新新城会员激活状态
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<string> RefreshXinchengActive()
        {
            await TestService.RefreshXinchengActive();
            return "OK";
        }
        /// <summary>
        /// 刷新深万UserSNSInfo
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<string> RefreshShenWanSNS(bool isdelete = false)
        {
            await TestService.RefreshShenWanSNS(isdelete);
            return "OK";
        }
        [HttpGet]
        public async Task<double> GetClearBonusSum()
        {
            var sum = await TestService.GetClearBonusSum();
            return sum;
        }
        /// <summary>
        /// 刷新重复的手机号
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<string> RefreshRepeatMobile()
        {
            await TestService.RefreshRepeatMobile();
            return "OK";
        }

        [HttpGet]
        public async Task<string> RefreshBeiMeiBonus()
        {
            await TestService.RefreshBeiMeiBonus();
            return "OK";
        }
        [HttpGet]
        public async Task<string> Swap10923()
        {
            await TestService.Swap10923();
            return "OK";
        }
        [HttpGet]
        public async Task<string> SwapBonus()
        {
            await TestService.SwapBonus();
            return "OK";
        }
        [HttpGet]
        public async Task<string> SwapTMallCard()
        {
            await TestService.SwapTMallCard();
            return "OK";
        }
        [HttpGet]
        public async Task<string> Delete10367()
        {
            await TestService.Delete10367();
            return "OK";
        }
        /// <summary>
        /// 新天地小程序积分合并错误
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<string> SwapxtdBonus()
        {
            await TestService.SwapxtdBonusReturn();
            return "OK";
        }
        [HttpGet]
        public async Task<string> SwapxtdBonusReturn2(long aid, long rid)
        {
            await TestService.SwapxtdBonusReturn2(aid, rid);
            return "OK";
        }
        /// <summary>
        /// 长沙ifs数据检查
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<string> CheckIFS()
        {
            await TestService.CheckIFS();
            return "OK";
        }

        /// <summary>
        /// 11139 拍照积分数据写入
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<string> RefreshPosTicketBonus11139()
        {
            await TestService.RefreshPosTicketBonus11139();
            return "OK";
        }

        /// <summary>
        /// 11139 小票识别任务批量写入
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<string> addReceiptDiscernTask11139()
        {
            await TestService.addReceiptDiscernTask11139();
            return "OK";
        }

        [HttpGet]
        public async Task<string> RefreshPTBonusIsMcOutSource11139()
        {
            await TestService.RefreshPTBonusIsMcOutSource11139();
            return "OK";
        }
        [HttpGet]
        public async Task<string> RefreshMallFace10229()
        {
            await TestService.RefreshMallFace10229();
            return "OK";
        }

        [HttpGet]
        public async Task<string> RefreshReceiptVerifyTask()
        {
            await TestService.RefreshReceiptVerifyTask();
            return "OK";
        }

        [HttpGet]
        public async Task<string> InsertText(long mallID)
        {
            await TestService.InsertText(mallID);
            return "OK";
        }

        /// <summary>
        /// 测试环境生成10057消费数据
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<string> Refresh10057Consume()
        {
            var res = await Consume.Service.ConsumeService.Refresh10057Consume2();
            return res;
        }
        /// <summary>
        /// 天猫会员清洗
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<string> RefreshTmall()
        {
            await TestService.RefreshTmall();
            return "OK";
        }
        /// mini小程序openid处理
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<string> RefreshMini()
        {
            await TestService.RefreshMini();
            return "OK";
        }
        [HttpGet]
        public async Task<string> RefreshMallcardSNS()
        {
            await TestService.RefreshMallcardSNS();
            return "OK";
        }

        [HttpGet]
        public async Task<string> RefreshDouyinMallCardSNS(long mallID = 0)
        {
            return await TestService.RefreshDouyinMallCardSNS(mallID);
        }

        [HttpGet]
        public async Task<string> RefreshUserAndMallCardBy10345()
        {
            await TestService.RefreshUserAndMallCardBy10345();
            return "OK";
        }
        [HttpGet]
        public async Task<string> Refreshyintai()
        {
            await TestService.Refreshyintai();
            return "OK";
        }

        [HttpGet]
        public async Task<string> RefreshOpenIDIsNullUserSNSInfo()
        {
            await TestService.RefreshOpenIDIsNullUserSNSInfo();
            return "OK";
        }
        [HttpGet]
        public async Task<string> Check11115()
        {
            await TestService.Check11115();
            return "OK";
        }

        [HttpGet]
        public async Task<string> RefreshConsumeBonusBy11196()
        {
            await TestService.RefreshConsumeBonusBy11196();
            return "OK";
        }
        [HttpGet]
        public async Task<string> YinTai()
        {
            await TestService.YinTai();
            return "OK";
        }
        [HttpGet]
        public async Task<string> RefreshIDNum()
        {
            await TestService.RefreshIDNum();
            return "OK";
        }
        [HttpGet]
        public async Task<string> RefreshChengzhou()
        {
            await TestService.RefreshChengzhou();
            return "OK";
        }


        [HttpGet]
        public async Task<string> RefreshMallCardFieldSettings()
        {
            await TestService.RefreshMallCardFieldSettings();
            return "ok";
        }
        [HttpGet]
        public async Task<string> XTDCheck()
        {
            await TestService.XTDCheck();
            return "OK";
        }

        [HttpGet]
        public string TestUPde(string dateTime, int gyCondition)
        {
            TestService.TestUPde(dateTime, gyCondition);
            return "OK";
        }

        [HttpGet]
        public string TestUPde1(string dateTime, int gyCondition)
        {
            TestService.TestUPde1(dateTime, gyCondition);
            return "OK";
        }

        [HttpGet]
        public string TestUPde2(string dateTime, int gyCondition)
        {
            TestService.TestUPde2(dateTime, gyCondition);
            return "OK";
        }

        [HttpGet]
        public async Task<string> XTDNewCard()
        {
            await TestService.XTDNewCard();
            return "OK";
        }
        [HttpGet]
        public async Task<string> SwapAvart()
        {
            await TestService.SwapAvart();
            return "OK";
        }
        [HttpGet]
        public async Task<string> RefreshUserAgreementConfig()
        {
            await TestService.RefreshUserAgreementConfig();
            return "OK";
        }
        [HttpGet]
        public async Task<string> RefreshGiftPackageMobile()
        {
            await TestService.RefreshGiftPackageMobile();
            return "OK";
        }
        [HttpGet]
        public async Task<string> RefreshNewUserBug()
        {
            await TestService.RefreshNewUserBug();
            return "OK";
        }
        [HttpGet]
        public async Task<string> CheckMallSubGroupByProjectType()
        {
            await TestService.CheckMallSubGroupByProjectType();
            return "OK";
        }
        [HttpGet]
        public async Task<string> RefreshGroupGiftPackage()
        {
            await TestService.RefreshGroupGiftPackage();
            return "OK";
        }
        [HttpGet]
        public async Task<string> RefreshConsumePrmAndPay()
        {
            await TestService.RefreshConsumePrmAndPay();
            return "OK";
        }
        [HttpGet]
        public async Task<string> RefreshReturnBonusRule()
        {
            await TestService.RefreshReturnBonusRule();
            return "OK";
        }
        [HttpGet]
        public async Task<string> RefreshReceiptVerifyRecord()
        {
            await TestService.RefreshReceiptVerifyRecord();
            return "OK";
        }
        [HttpGet]
        public async Task<string> Refresh10471()
        {
            await TestService.Refresh10471();
            return "OK";
        }
        [HttpGet]
        public async Task<string> RefreshUserInfo()
        {
            await TestService.RefreshUserInfo();
            return "OK";
        }
        /// <summary>
        /// 刷会员卡条形二维码配置
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<string> RefreshMcSettingCodeDisplayMode()
        {
            await TestService.RefreshMcSettingCodeDisplayMode();
            return "OK";
        }
        /// <summary>
        /// 猫酷众包-回复话术刷回复类型
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<string> RefreshRVQuickReply()
        {
            await TestService.RefreshRVQuickReply();
            return "OK";
        }

        [HttpGet]
        public async Task<string> RefreshMallCardAndUser()
        {
            await TestService.RefreshMallCardAndUser();
            return "OK";
        }
        [HttpGet]
        public async Task<string> InsertRVQuickReplyV1()
        {
            await TestService.InsertRVQuickReplyV1();
            return "OK";
        }
        [HttpGet]
        public async Task<string> RefreshShopRuleConfigShopBonusType()
        {
            await TestService.RefreshShopRuleConfigShopBonusType();
            return "OK";
        }
        [HttpGet]
        public async Task<string> Refresh10057()
        {
            await TestService.Refresh10057();
            return "OK";
        }
        [HttpGet]
        public async Task<string> Refresh11391()
        {
            await TestService.Refresh11391();
            return "OK";
        }
        /// <summary>
        /// 初始化业务池
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<string> InitUserBusinessPool()
        {
            await TestService.InitUserBusinessPool();
            return "OK";
        }

        /// <summary>
        /// 消费积分审计基础错误类型创建
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<string> InsertConsBonusAuditErrorTypeBase()
        {
            await TestService.InsertConsBonusAuditErrorTypeBase();
            return "OK";
        }

        [HttpGet]
        public async Task<string> RefreshConsBonusHistory10276()
        {
            await TestService.RefreshConsBonusHistory10276();
            return "OK";
        }
        [HttpGet]
        public async Task<string> DeletBonusClear202111()
        {
            await TestService.DeletBonusClear202111();
            return "OK";
        }

        /// <summary>
        /// 刷会员资料出生年份字段
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<string> RefreshUserInfoBirthorYear()
        {
            await TestService.RefreshUserInfoBirthorYear();
            return "OK";
        }

        [HttpGet]
        public async Task<string> Refresh11647()
        {
            await TestService.Refresh11647();
            return "OK";
        }

        [HttpGet]
        public async Task<string> InsertRVQuickReplyV2()
        {
            await TestService.InsertRVQuickReplyV2();
            return "OK";
        }

        [HttpGet]
        public async Task<string> RefreshMallConfigPosTicketBonusDataV2()
        {
            await TestService.RefreshMallConfigPosTicketBonusDataV2();
            return "OK";
        }
        [HttpGet]
        public async Task<string> RefreshErrMallCardLevel()
        {
            await TestService.RefreshErrMallCardLevel();
            return "OK";
        }

        /// <summary>
        /// 激活集团会员卡测试
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<string> ActiveMallCardTest()
        {
            //var request = new MallCardGetRequest()
            //{
            //    MallID = 10308,
            //    UserID = 3941272,
            //};
            //List<int> list = new List<int>()
            //{
            //    1,2,3,4,5,6,7,8,9,10
            //};

            //Parallel.ForEach(list, new ParallelOptions { MaxDegreeOfParallelism = 10 }, (mc) =>
            //{
            //    MallCardService.GetMallCard(request).Wait();
            //});

            return "OK";
        }
        /// <summary>
        /// 线下消费同步测试接口-并行触发
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<string> CRMConsume()
        {
            List<int> list = new List<int>() { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
            var request = new UpdateCRMConsumeBonusResquestV2()
            {
                AppChannelID = "666666666",
                AppChannelName = "渣哥专业测试",
                BusinessSourceID = 1,
                BusinessSourceData = "渣哥专业测试",
                MallID = 10327,
                BonusAction = Enum.BonusAction.Cost,
                CardID = "639295",
                TradeTime = Convert.ToDateTime("2021-09-28 14:31:00"),
                PayAmount = 3000,
                Bonus = 3000,
                ShopID = 1004455,
                ShopCode = "242",
                TradeNo = "20210928142713",
                ConsumeTradeNo = "20210928142713",
                TotalAmount = 2000,
            };

            //并行执行，动态获取当前计算机上的处理数(CPU核数,最好除以2不然CPU100%)
            Parallel.ForEach(list, new ParallelOptions { MaxDegreeOfParallelism = 10 }, (mc) =>
            {
                var res = BonusService.UpdateCRMConsumeBonusV2(request).Result;
                Console.WriteLine(res.Code + "--" + res.Message);
            });

            return "OK";
        }

        /// <summary>
        /// 线下退货退积分同步测试接口-并行触发
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<string> CRMReturnConsume()
        {
            List<int> list = new List<int>() { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
            var request = new UpdateCRMConsumeBonusResquestV2()
            {
                AppChannelID = "666666666",
                AppChannelName = "渣哥专业测试",
                BusinessSourceID = 1,
                BusinessSourceData = "渣哥专业测试",
                MallID = 10327,
                BonusAction = Enum.BonusAction.Cost_Return,
                CardID = "639295",
                TradeTime = Convert.ToDateTime("2021-09-28 14:31:00"),
                PayAmount = 3000,
                ReturnAmount = 1000,
                Bonus = -1000,
                ShopID = 1004455,
                ShopCode = "242",
                TradeNo = "20210928142713",
                ConsumeTradeNo = "20210928142713",
                TotalAmount = 3000,
            };

            //并行执行，动态获取当前计算机上的处理数(CPU核数,最好除以2不然CPU100%)
            Parallel.ForEach(list, new ParallelOptions { MaxDegreeOfParallelism = 10 }, (mc) =>
            {
                var res = BonusService.UpdateCRMConsumeBonusV2(request).Result;
                Console.WriteLine(res.Code + "--" + res.Message);
            });

            return "OK";
        }

        /// <summary>
        /// PostUser-并行触发
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<string> PostUserTestParallel()
        {
            List<int> list = new List<int>() { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15, 16, 17, 18, 19, 20 };
            var request = new UserPostRequestV2()
            {
                UserPostCModel = new UserPostCModel()
                {
                    ID = 4016415,
                    MallID = 10325
                },
                UserInfo = "{\"UserName\":\"aa\",\"IDNum\":\"\",\"ThirdCardNo\":\"\",\"Gender\":\"\",\"Birthday\":\"2009-01-01\",\"CredentialsType\":\"Other\",\"Credentials\":\"aaaa\",\"MemberTagIDList\":\"\"}"
            };

            //并行执行，动态获取当前计算机上的处理数(CPU核数,最好除以2不然CPU100%)
            Parallel.ForEach(list, new ParallelOptions { MaxDegreeOfParallelism = 20 }, (mc) =>
            {
                var res = UserService.PostUser(request).Result;
                Console.WriteLine(res.Code + "--" + res.Message);
            });

            return "OK";
        }

        [HttpGet]
        public async Task ClearZhuoyueBonus()
        {
            await TestService.ClearZhuoyueBonus();
        }

        [HttpGet]
        public async Task ClearMygmBlackUser()
        {
            await TestService.ClearMygmBlackUser();
        }

        [HttpGet]
        public async Task DisableHLMemberUser()
        {
            await TestService.DisableHLMemberUser();
        }

        [HttpGet]
        public async Task AlipySNSUpgradeToGroup()
        {
            await TestService.AlipySNSUpgradeToGroup();
        }

        [HttpGet]
        public async Task<string> FormatInternationalPhoneNumber(string mobile)
        {
            var t1 = MobileUtility.FormatInternationalPhoneNumber("+85363856100");

            var t2 = MobileUtility.FormatInternationalPhoneNumber("+852999999");
            var t3 = MobileUtility.FormatInternationalPhoneNumber("+8618656059803");

            var t4 = MobileUtility.FormatInternationalPhoneNumber("++85363856100");

            var t5 = MobileUtility.FormatInternationalPhoneNumber("18656059803");

            var t6 = MobileUtility.FormatInternationalPhoneNumber("853-63856100");

            var t7 = MobileUtility.FormatInternationalPhoneNumber("85363856100");

            var z1 = MobileUtility.GetMobileDetail("+85363856100");
            var z2 = MobileUtility.GetMobileDetail("+852999999");
            var z3 = MobileUtility.GetMobileDetail("+8618656059803");
            var z4 = MobileUtility.GetMobileDetail("++85363856100");
            var z5 = MobileUtility.GetMobileDetail("18656059803");
            var z6 = MobileUtility.GetMobileDetail("853-63856100");
            var z7 = MobileUtility.GetMobileDetail("85363856100");

            return MobileUtility.FormatInternationalPhoneNumber(mobile);
        }

        [HttpGet]
        public async Task DisableZsskXZMemberUser()
        {
            await TestService.DisableZsskXZMemberUser();
        }


        [HttpGet]
        public async Task DisableZsskSHMemberUser()
        {
            await TestService.DisableZsskSHMemberUser();
        }

        [HttpGet]
        public async Task ChangeEnabledStatus_Member()
        {
            await TestService.ChangeEnabledStatus_Member();
        }

        [HttpGet]
        public async Task<string> RefreshWXOpenidAndMimiUserID(long startId)
        {
            return await TestService.RefreshWXOpenidAndMimiUserID(startId);
        }

    }
}

