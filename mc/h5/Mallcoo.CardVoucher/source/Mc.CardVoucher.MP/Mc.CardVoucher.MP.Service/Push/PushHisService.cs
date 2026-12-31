using Mc.CardVoucher.ContractModel;
using Mc.CardVoucher.ContractModel.CMS;
using Mc.CardVoucher.Entity;
using Mc.CardVoucher.Enum;
using Mc.CardVoucher.MP.Business;
using Mc.CardVoucher.MP.Repository;
using Mc.OPService.ContractModel.WxCard;
using OPCodeEnum = Mc.OPService.Code.CodeEnum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.UniqueCode.Client;
using Mc.CardVoucher.MP.Repository.Shared;
using Mc.Mall.Entity;
using Mc.ClientUser.Service.ContractModel;
using MongoDB.Repository;
using TemplateMessageService = Mc.MessageCenter.Client.Std.TemplateMessageService;
using System.Web.Configuration;
using System.Configuration;
using MongoDB.Bson;
using Mc.CardVoucher.MP.Repository.Log;

namespace Mc.CardVoucher.MP.Service
{
    /// <summary>
    /// 卡券信息服务
    /// </summary>
    public class PushHisService
    {
        #region 初始化

        ///// <summary>
        ///// 卡券信息-异步仓储
        ///// </summary>
        //private CardVoucherInfoRepositoryAsync cviRepAsync
        //{
        //    get { return RepositoryContainer.Resolve<CardVoucherInfoRepositoryAsync>(); }
        //}
        /// <summary>
        /// 卡券信息 - 异步仓储 - es
        /// </summary>
        private CardVoucherInfoRepositoryAsync_ES cviRepAsync_ES => RepositoryContainer.Resolve<CardVoucherInfoRepositoryAsync_ES>();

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

        /// <summary>
        /// 券待过期任务表 异步仓储
        /// </summary>
        private CouponExpireTaskRepository couponExpireTaskRep = RepositoryContainer.Resolve<CouponExpireTaskRepository>();

        #endregion    

        #region 券过期推送服务使用

        /// <summary>
        /// 券过期推送服务使用
        /// </summary>
        /// <param name="timespan"></param>
        /// <returns></returns>
        public async Task ExpiredCouponPush(double timespan)
        {
            var respone = await TemplateMessageService.Instance.GetSendConfigsAsync("cardvoucher", "cardexpire");
            if (respone == null || respone.Data == null || respone.Data.Count == 0)
            {
                return;
            }
            List<MessageCenter.Protocol.Std.SendConfig> sclst = respone.Data.Where(x => x.Enabled).ToList();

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
                        await ExpiredPush(date, pushdays, ctypelst, sc.MallBizNode.MallId).ConfigureAwait(false);
                    }
                }
                catch (Exception ex)
                {
                    //加入操作日志
                    await AddMongoLog(sc.MallBizNode.MallId, ex, sc, null);
                }
            }
        }

        #endregion

        private int pageSize = 10000;
        /// <summary>
        /// 过期
        /// </summary>
        /// <returns></returns>
        private async Task ExpiredPush(DateTime nowadays, int pushdays, int ctypelst, long mallID, int pageIndex = 1)
        {
            List<long> uidpushlist = new List<long>();
            var date = nowadays.AddDays(pushdays).AddSeconds(1);
            var tplst = CouponBusiness.GetTplst(ctypelst);
            //var data = await cviRepAsync.GetExpiredCouponAll(date, tplst, mallID).ConfigureAwait(false);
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
                    AddPushLog(mallID, "准备调用推送服务,推送信息如下: ", tt);

                    ressent = TemplateMessageService.Instance.Send(tt);

                    AddPushLog(mallID, "调用推送服务完成,推送信息如下: ", tt);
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
            //var a1 = await cviRepAsync.GetExpiredCouponAll(overdueTime, tplst, mallID).ConfigureAwait(false);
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

        /// <summary>
        /// 添加微信推送日志
        /// </summary>
        private void AddPushLog(long mallID, string msg, Mc.MessageCenter.Protocol.Std.TemplateMessage templateMessage)
        {
            //是否添加日志
            bool isLogAdd = Convert.ToBoolean(ConfigurationManager.AppSettings["IsPushLogAdd"]);

            //需要添加日志的mallID
            long logAddMallID = Convert.ToInt32(ConfigurationManager.AppSettings["PushLogAddMallID"]);

            if (isLogAdd && logAddMallID == mallID)
                Mallcoo.Extensions.NLogFactory.Instance.Info(msg + templateMessage.ToJson());

        }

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
