using Mc.CardVoucher.Entity;
using Mc.CardVoucher.Enum;
using Mc.CardVoucher.MP.Business;
using Mc.CardVoucher.TS.Repository;
using Mc.CardVoucher.TS.Repository.Coupon;
using Mc.CardVoucher.TS.Repository.Log;
using Mc.HF.ContractModels;
using Mc.MessageCenter.Client.Std;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.TS.Service.Expired
{
    /// <summary>
    /// 券即将过期通知用户
    /// </summary>
    public class CouponBeAboutToExpirePushService
    {
        #region GetInstance
        private static readonly Lazy<CouponBeAboutToExpirePushService> _lazy = new Lazy<CouponBeAboutToExpirePushService>(() => { return new CouponBeAboutToExpirePushService(); });
        public static CouponBeAboutToExpirePushService GetInstance
        {
            get
            {
                return _lazy.Value;
            }
        }
        #endregion

        #region 初始化

        /// <summary>
        /// 卡券信息 - 异步仓储 - es
        /// </summary>
        private CardVoucherInfoRepository_ES cviRepAsync_ES => RepositoryContainer.Resolve<CardVoucherInfoRepository_ES>();

        /// <summary>
        /// 推送仓储
        /// </summary>
        private PushHisRepository phRepAsync
        {
            get
            {
                return RepositoryContainer.Resolve<PushHisRepository>();
            }
        }

        /// <summary>
        /// 日志记录
        /// </summary>
        private OperatingLogRepositoryAsync opLogRep = RepositoryContainer.Resolve<OperatingLogRepositoryAsync>();

        #endregion    

        #region 券过期推送服务使用

        /// <summary>
        /// 券过期推送服务使用
        /// </summary>
        /// <param name="timespan"></param>
        /// <returns></returns>
        public async Task<JobResponse<string>> ExpiredCouponPush(double timespan)
        {
            var respone = await TemplateMessageService.Instance.GetSendConfigsAsync("cardvoucher", "cardexpire");
            if (respone == null || respone.Data == null || respone.Data.Count == 0)
            {
                return JobResponse.Ok(null, "未获取到消息中心配置");
            }
            List<MessageCenter.Protocol.Std.SendConfig> sclst = respone.Data.Where(x => x.Enabled).ToList();

            //总共处理的券数量
            int couponCount = 0;

            var nowTime = DateTime.Now;

            foreach (var sc in sclst)
            {
                try
                {
                    string pushtime = sc.Options["PushTime"].ToString();
                    int ctypelst = Convert.ToInt32(sc.Options["CTypelst"]);
                    int pushdays = Convert.ToInt32(sc.Options["PushDays"]);
                    var date = nowTime.Date;
                    DateTime configtime = Convert.ToDateTime(date.ToString("yyyy-MM-dd") + " " + pushtime);
                    if (nowTime.Subtract(configtime).TotalSeconds >= 0 && nowTime.Subtract(configtime).TotalSeconds < timespan / 1000)
                    {
                        couponCount += await ExpiredPush(date, pushdays, ctypelst, sc.MallBizNode.MallId).ConfigureAwait(false);
                    }
                }
                catch (Exception ex)
                {
                    //加入操作日志
                    await AddMongoLog(sc.MallBizNode.MallId, ex, sc, null);
                }
            }

            return JobResponse.Ok(null, $"本次处理完成，共处理 {couponCount} 张券");
        }

        #endregion

        /// <summary>
        /// 过期
        /// </summary>
        /// <returns></returns>
        private async Task<int> ExpiredPush(DateTime nowadays, int pushdays, int ctypelst, long mallID, int pageIndex = 1)
        {
            List<long> uidpushlist = new List<long>();
            var date = nowadays.AddDays(pushdays).AddSeconds(1);
            var tplst = CouponBusiness.GetTplst(ctypelst);
            var data = await GetExpiredCouponAll(date, tplst, mallID).ConfigureAwait(false);
            var uidlst = data.GroupBy(x => x.UserID).Select(x => x.Key).ToList();
            foreach (var item in uidlst)
            {
                var dd = await phRepAsync.GetList(item, Mc.Web.Util.Common.GetDaysNumber(), PushType.CardExpire, mallID).ConfigureAwait(false);

                if (dd.Count == 0)
                {
                    PushHis ph = new PushHis();
                    ph.UserID = item;
                    ph.MallID = mallID;
                    ph.NowaDays = Mc.Web.Util.Common.GetDaysNumber();
                    ph.PushType = PushType.CardExpire;
                    ph.PushState = PushState.Waited;
                    await phRepAsync.Add(ph).ConfigureAwait(false);
                    uidpushlist.Add(item);
                }
            }
            foreach (var uid in uidpushlist)
            {
                MessageCenter.Protocol.Std.Response ressent = null;
                Mc.MessageCenter.Protocol.Std.TemplateMessage tt = null;
                try
                {
                    var dd = data.Where(x => x.UserID == uid).ToList();
                    tt = new Mc.MessageCenter.Protocol.Std.TemplateMessage();
                    tt.BusinessModuleId = "cardvoucher";
                    tt.BusinessNodeId = "cardexpire";
                    tt.MallId = (int)mallID;
                    Dictionary<string, string> pars = new Dictionary<string, string>();
                    if (dd.Count > 1)
                    {
                        //如果内容太多，发短信时会报错
                        if (dd.Count > 4)
                        {
                            dd = dd.GetRange(0, 4);
                        }
                        pars.Add("cviid", string.Join(",", dd.Select(x => x.ID.ToString()).ToArray()));
                        pars.Add("cardname", string.Join(",", dd.Select(x => x.Name).ToArray()) + "...");
                        pars.Add("cardtype", "");
                        pars.Add("cardexptime", "");
                        pars.Add("cardoverduetime", dd.FirstOrDefault().OverdueTime.ToShortDateString());
                    }
                    else
                    {
                        pars.Add("cviid", dd.FirstOrDefault().ID.ToString());
                        pars.Add("cardname", dd.FirstOrDefault().Name);
                        pars.Add("cardtype", dd.FirstOrDefault().Type.Description());
                        pars.Add("cardexptime", dd.FirstOrDefault().EnableTime.ToShortDateString() + "-" + dd.FirstOrDefault().OverdueTime.ToShortDateString());
                        pars.Add("cardoverduetime", dd.FirstOrDefault().OverdueTime.ToShortDateString());
                    }

                    tt.Parameters = pars;
                    tt.UserId = uid;

                    #region 调用发送消息接口
                    ressent = TemplateMessageService.Instance.Send(tt);
                    #endregion

                    string responseMsgStr = "无";
                    if (ressent != null)
                    {
                        responseMsgStr = Newtonsoft.Json.JsonConvert.SerializeObject(ressent);
                    }
                    await phRepAsync.UpdatePushHisState(uid, Mc.Web.Util.Common.GetDaysNumber(), PushType.CardExpire, mallID, responseMsgStr);
                }
                catch (Exception ex)
                {
                    //加入操作日志
                    await AddMongoLog(mallID, ex, tt, ressent);
                }
            }

            return data.Count;
        }

        #region 获取即将过期的券
        /// <summary>
        /// 获取即将过期的券
        /// </summary>
        /// <param name = "overdueTime" > 过期时间 </ param >
        /// < param name="pageSize">数量</param>
        /// <param name = "minID" > 当前页最小ID[因为是倒序](首页则填写0) </ param >
        /// < returns ></ returns >
        private async Task<List<CardVoucherInfo>> GetExpiredCouponAll(DateTime overdueTime, List<int> tplst, long mallID)
        {
            List<CardVoucherInfo> allCouponList = new List<CardVoucherInfo>();
            long couponID = 0;
            for (int i = 0; i < 10; i++)
            {
                var data = await cviRepAsync_ES.GetExpiredCouponAll(overdueTime, tplst, mallID, couponID).ConfigureAwait(false);
                allCouponList.AddRange(data);
                if (data.Count < 10000) { break; }

                //开始处理下一批
                couponID = data.Max(x => x.ID);
            }

            return allCouponList;
        }
        #endregion

        #region 将报错信息保存到操作日志中
        /// <summary>
        /// 将报错信息保存到操作日志中
        /// </summary>
        /// <param name="mallID">猫酷商场ID</param>
        /// <param name="ex">错误实体</param>
        /// <param name="contentBeforeObj"></param>
        /// <param name="contentAfterObj"></param>
        /// <returns></returns>
        private async Task AddMongoLog(long mallID, Exception ex, object contentBeforeObj, object contentAfterObj)
        {
            string contentBefore = "无";
            if (contentBeforeObj != null)
            {
                contentBefore = Newtonsoft.Json.JsonConvert.SerializeObject(contentBeforeObj);
            }
            string contentAfter = "无";
            if (contentAfterObj != null)
            {
                contentAfter = Newtonsoft.Json.JsonConvert.SerializeObject(contentAfterObj);
            }
            OperatingLog log = new OperatingLog()
            {
                MallID = mallID,
                SysErrorMsg = ex.Message,
                Type = LogType.API,
                ContentBefore = contentBefore,
                ContentAfter = contentAfter,
                TableName = "过期卡券推送"
            };
            await opLogRep.Add(log);
        }
        #endregion
    }
}
