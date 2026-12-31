using Mc.CardVoucher.Entity;
using Mc.CardVoucher.Enum;
using Mc.CardVoucher.MP.Business;
using Mc.CardVoucher.TS.Repository.Coupon;
using Mc.CardVoucher.TS.Repository.TaskR;
using Mc.HF.ContractModels;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.TS.Service.SendCouponInform
{
    /// <summary>
    /// 券成功领取 通知推送
    /// </summary>
    public class SendSuccessService
    {
        /// <summary>
        /// 每次获取条数
        /// </summary>
        const int _pageSize = 1000;

        /// <summary>
        /// 重复执行次数
        /// </summary>
        const int _executeCount = 1;

        #region 发送消息相关

        //有效期时间格式
        const string UseSpanDescForamt = "yyyy-MM-dd HH:mm";

        #region 发送配置ID
        //消息模块ID
        const string _businessModuleId = "cardvoucher";
        //领取成功（单张）
        const string _businessNodeId_one = "cardsinglereceive";
        //领券成功（多张）
        const string _businessNodeId_many = "cardmanyreceive";
        #endregion

        #region 发送配置实体（定时更新）
        /// <summary>
        /// 领取成功（单张） 发送配置
        /// </summary>
        private static MessageCenter.Protocol.Std.Response<List<MessageCenter.Protocol.Std.SendConfig>> scOneResponse = null;
        /// <summary>
        /// 领券成功（多张）发送配置
        /// </summary>
        private static MessageCenter.Protocol.Std.Response<List<MessageCenter.Protocol.Std.SendConfig>> scManyResponse = null;
        #endregion

        //发送配置更新时间
        private DateTime configUpdateTime;

        //多线程发放配置
        private readonly ParallelOptions parallelOptions = new ParallelOptions { MaxDegreeOfParallelism = 10 };

        #endregion

        #region GetInstance
        private static readonly Lazy<SendSuccessService> _lazy = new Lazy<SendSuccessService>(() => { return new SendSuccessService(); });
        public static SendSuccessService GetInstance
        {
            get
            {
                return _lazy.Value;
            }
        }
        private SendSuccessService() { }
        #endregion

        #region 仓储

        /// <summary>
        /// 领取通知 任务-异步仓储
        /// </summary>
        private SendCouponNoticeTaskRepositoryAsync SendCouponRep = RepositoryContainer.Resolve<SendCouponNoticeTaskRepositoryAsync>();

        /// <summary>
        /// 券表
        /// </summary>
        private CardVoucherInfoRepositoryAsync CouponRep = RepositoryContainer.Resolve<CardVoucherInfoRepositoryAsync>();

        #endregion

        #region 获取卡券发送配置
        private async Task GetConfig()
        {
            //每隔十分钟更新下卡券配置
            if (scOneResponse == null || scManyResponse == null || configUpdateTime <= DateTime.Now.AddMinutes(-10))
            {
                //领取成功（单张）
                scOneResponse = await Mc.MessageCenter.Client.Std.TemplateMessageService.Instance.GetSendConfigsAsync(_businessModuleId, _businessNodeId_one);

                //领券成功（多张）
                scManyResponse = await Mc.MessageCenter.Client.Std.TemplateMessageService.Instance.GetSendConfigsAsync(_businessModuleId, _businessNodeId_many);

                configUpdateTime = DateTime.Now;
            }
        }
        #endregion

        #region 按照商场聚合处理发送任务
        /// <summary>
        /// 按照商场聚合处理发送任务
        /// </summary>
        /// <returns></returns>
        public async Task<JobResponse<string>> Send()
        {
            var mallIDList = await SendCouponRep.GetAllMallID();
            if (mallIDList == null || mallIDList.Count == 0)
            {
                return JobResponse.Ok(null, "未获取到任何需要处理的商场");
            }


            //处理任务数量
            int count = 0;
            //开始按批次过期（一次取两个mallID）
            List<long> okMallIDList = new List<long>();
            for (int i = 0; i < mallIDList.Count; i++)
            {
                okMallIDList.Add(mallIDList[i]);
                if (okMallIDList.Count == 2 || i == (mallIDList.Count - 1))
                {
                    count += await BatchNotice(okMallIDList);
                    okMallIDList.Clear();
                }
            }

            return JobResponse.Ok(null, $"本次处理完毕，共处理 {count} 条任务");
        }
        #endregion

        #region 处理任务-发送通知
        /// <summary>
        /// 处理任务-发送通知
        /// </summary>
        /// <returns></returns>
        private async Task<int> BatchNotice(List<long> mallIDList)
        {
            //获取卡券发送配置
            await GetConfig();

            #region 获取待处理任务集合
            var taskList = await SendCouponRep.GetWait(mallIDList, _executeCount, _pageSize);
            if (taskList == null || taskList.Count == 0) { return 0; }
            #endregion

            #region 获取卡券集合
            var cviIDList = taskList.SelectMany(x => x.CVIList);
            var cviList = await CouponRep.GetListByIDs_Send(cviIDList);
            if (cviList == null || cviList.Count == 0)
            {
                await ProcessBySendConfig(taskList, string.Format("“{0}” 没有找到对应券信息", string.Join(",", cviIDList.ToArray())), "没有对应券数据，直接将当前任务处理完成");
                return 0;
            }
            #endregion

            #region 发放处理
            List<SendCouponNoticeTask> taskList_C = CloneTaskList(taskList);
            List<Task> taskAsyncList = new List<Task>(10);
            for (int i = 0; i < taskList_C.Count; i++)
            {
                taskAsyncList.Add(SendTask(cviList, taskList, taskList_C[i]));
                //控制最多10个线程
                if (taskAsyncList.Count >= 10 || i == (taskList_C.Count - 1))
                {
                    await Task.WhenAll(taskAsyncList.ToArray());
                    taskAsyncList.Clear();
                }
            }
            //.wait 和 wait 在 iis站点的 Parallel.ForEach 中使用都会有问题
            //await SendTask(cviList, taskList, taskList_C.First());
            //Parallel.ForEach(taskList_C, parallelOptions, async item =>
            //{
            //    await SendTask(cviList, taskList, item);
            //});

            //单线程同步发消息（废弃，因为如果有第三方CRM的商场会很慢，比如10026发一条要400毫秒）
            #endregion
            return taskList_C.Count;
        }

        private List<SendCouponNoticeTask> CloneTaskList(List<SendCouponNoticeTask> taskList)
        {
            string taskJson = Newtonsoft.Json.JsonConvert.SerializeObject(taskList);
            return Newtonsoft.Json.JsonConvert.DeserializeObject<List<SendCouponNoticeTask>>(taskJson);
        }
        #endregion

        /// <summary>
        /// 发券任务
        /// </summary>
        /// <param name="cviList"></param>
        /// <param name="taskList"></param>
        /// <param name="item"></param>
        /// <returns></returns>
        private async Task SendTask(List<CardVoucherInfo> cviList, List<SendCouponNoticeTask> taskList, SendCouponNoticeTask item)
        {
            try
            {
                #region 获取发送配置
                var scResult = await SendConfigByFilter(item, taskList);
                MessageCenter.Protocol.Std.SendConfig sc = scResult.Item1;
                //是否为单张领券成功（默认：是）
                bool isOne = scResult.Item2;
                if (sc == null)
                {
                    return;
                }
                #endregion
                #region 获取对应券信息
                var cviListForItem = cviList.Where(x => item.CVIList.Contains(x.ID));
                if (cviListForItem == null || cviListForItem.Count() == 0)
                {
                    await GetOKModel(item, "没有找到对应券信息", "没有找到对应券信息，直接将任务置为完成");
                    taskList.Remove(item);
                    return;
                }
                #endregion
                #region 推送券种类过滤
                var cviListForSend = await CVRTypeByFilter(sc, item, taskList, cviListForItem);
                if (cviListForSend == null || cviListForSend.Count() == 0)
                {
                    return;
                }
                #endregion
                #region 触发条件过滤
                var tfResult = await TriggerFilter(sc, item, taskList);
                if (!tfResult)
                {
                    return;
                }
                #endregion
                #region 拼接整理需要发送消息的券字典
                Dictionary<string, string> pars = GetCVIDicBySend(cviListForSend, isOne);
                #endregion
                #region 发送消息
                await SendMsg(pars, isOne, item);
                #endregion
            }
            catch (Exception ex)
            {
                await GetOKModel(item, "报错", ex.ToString());
            }
        }

        #region 发送消息
        /// <summary>
        /// 发送消息
        /// </summary>
        /// <param name="pars">需要发送的卡券字典</param>
        /// <param name="isOne">是否为单张券发放</param>
        /// <param name="item">当前任务实体</param>
        /// <returns></returns>
        private async Task SendMsg(Dictionary<string, string> pars, bool isOne, SendCouponNoticeTask item)
        {
            if (pars.Keys.Count > 0)
            {
                var msgRequest = new MessageCenter.Protocol.Std.TemplateMessage()
                {
                    BusinessModuleId = _businessModuleId,
                    BusinessNodeId = isOne ? _businessNodeId_one : _businessNodeId_many,
                    MallId = Convert.ToInt32(item.MallID),
                    UserId = item.UserID,
                    Parameters = pars
                };
                item.Request = Newtonsoft.Json.JsonConvert.SerializeObject(msgRequest);
                try
                {
                    var msgResponse = Mc.MessageCenter.Client.Std.TemplateMessageService.Instance.Send(msgRequest);
                    if (msgResponse.Success || _executeCount == 1)
                    {
                        item.IsProcess = true;
                    }
                    item.Response = Newtonsoft.Json.JsonConvert.SerializeObject(msgResponse);
                }
                catch (Exception ex)
                {
                    item.Response = ex.ToString();
                }

            }
            else
            {
                item.IsProcess = true;
                item.Request = "Parameters为空";
                item.Response = "Parameters为空，直接将任务置为完成";
            }

            //处理发放结果
            await HandleSendMsgResult(item);
        }

        /// <summary>
        /// 处理发放结果
        /// </summary>
        /// <param name="item"></param>
        /// <returns></returns>
        private async Task HandleSendMsgResult(SendCouponNoticeTask item)
        {
            item.IsLock = false;
            item.UpdateTime = DateTime.Now;

            if (item.IsProcess)
            {
                await GetOKModel(item, item.Request, item.Response);
            }
            else
            {
                await SendCouponRep.UpdateTask(item);
            }
        }
        #endregion

        #region 拼接需要发放的券数据
        /// <summary>
        /// 拼接需要发放的券数据
        /// </summary>
        /// <param name="cviListForSend">需要发放的券实体</param>
        /// <param name="isOne">是否为单张券发放</param>
        /// <returns></returns>
        private Dictionary<string, string> GetCVIDicBySend(IEnumerable<CardVoucherInfo> cviListForSend, bool isOne)
        {
            Dictionary<string, string> pars = new Dictionary<string, string>();
            if (isOne)
            {
                var cviFirst = cviListForSend.FirstOrDefault();
                pars.Add("cviid", cviFirst.ID.ToString());
                pars.Add("cardname", cviFirst.Name);
                pars.Add("cardtype", cviFirst.Type.Description());
                pars.Add("cardexptime", cviFirst.EnableTime.ToString(UseSpanDescForamt) + "-" + cviFirst.OverdueTime.ToString(UseSpanDescForamt));
                pars.Add("cardoverduetime", cviFirst.OverdueTime.ToString(UseSpanDescForamt));
                pars.Add("vcode", cviFirst.VCode);
            }
            else
            {
                StringBuilder sb_cviContent = new StringBuilder();
                var i = 0;
                foreach (var cviSend in cviListForSend)
                {
                    sb_cviContent.Append(string.Format("{0},有效期至{1}、", cviSend.Name, cviSend.OverdueTime.ToString(UseSpanDescForamt)));
                    i++;
                    //最多拼接五张券
                    if (i >= 5)
                    {
                        sb_cviContent.Append("...");
                        break;
                    }
                }
                var cviContent = sb_cviContent.ToString();
                if (!string.IsNullOrWhiteSpace(cviContent))
                {
                    cviContent = cviContent.Trim('、');
                    pars.Add("cardcontent", cviContent);
                }
            }
            return pars;
        }
        #endregion

        #region 触发条件过滤
        /// <summary>
        /// 触发条件过滤
        /// </summary>
        /// <param name="sc">发送配置</param>
        /// <param name="item">当前任务实体</param>
        /// <param name="taskList">任务集合</param>
        /// <returns></returns>
        private async Task<bool> TriggerFilter(MessageCenter.Protocol.Std.SendConfig sc, SendCouponNoticeTask item, List<SendCouponNoticeTask> taskList)
        {
            var tcString = GetTrigger(sc);
            if (string.IsNullOrWhiteSpace(tcString))
            {
                await GetOKModel(item, "没有找到触发条件", "没有找到触发条件，直接将任务置为完成");
                taskList.Remove(item);
                return false;
            }
            //枚举int值
            var tcList = tcString.Split(',');
            if (!tcList.Contains(((int)item.ChangeChannel).ToString()))
            {
                await GetOKModel(item, "不满足触发条件", "不满足触发条件，直接将任务置为完成");
                taskList.Remove(item);
                return false;
            }
            return true;
        }

        /// <summary>
        /// 获取触发器的值
        /// </summary>
        /// <param name="sc">发送配置</param>
        /// <returns></returns>
        private string GetTrigger(MessageCenter.Protocol.Std.SendConfig sc)
        {
            var tcObj = sc.Options["TriggerCondition"];
            var tcString = string.Empty;
            if (tcObj != null)
            {
                tcString = tcObj.ToString();
            }

            return tcString;
        }
        #endregion

        #region 推送券种类过滤
        /// <summary>
        /// 推送券种类过滤（没有配置的种类不需要推送）
        /// </summary>
        /// <param name="sc">发送配置</param>
        /// <param name="item">当前任务实体</param>
        /// <param name="taskList">任务集合</param>
        /// <param name="cviListForItem">券集合</param>
        /// <returns></returns>
        private async Task<IEnumerable<CardVoucherInfo>> CVRTypeByFilter(MessageCenter.Protocol.Std.SendConfig sc, SendCouponNoticeTask item
            , List<SendCouponNoticeTask> taskList, IEnumerable<CardVoucherInfo> cviListForItem)
        {
            int ctypelst = Convert.ToInt32(sc.Options["CTypelst"]);
            var typeList = CouponBusiness.GetEnumTplst(ctypelst);
            if (typeList == null || typeList.Count == 0)
            {
                await GetOKModel(item, "没有找到推送券种类配置", "没有找到推送券种类配置，直接将任务置为完成");
                taskList.Remove(item);
                return null;
            }
            var cviListForSend = cviListForItem.Where(x => typeList.Contains(x.Type));
            if (cviListForSend == null || cviListForSend.Count() == 0)
            {
                await GetOKModel(item, "不满足推送券种类要求", "不满足推送券种类要求，直接将任务置为完成");
                taskList.Remove(item);
                return null;
            }
            return cviListForSend;
        }
        #endregion

        #region 发送配置判断
        /// <summary>
        /// 获取其对应的发送配置
        /// </summary>
        /// <param name="item">任务实体</param>
        /// <param name="taskList">任务集合</param>
        /// <returns></returns>
        private async Task<Tuple<MessageCenter.Protocol.Std.SendConfig, bool>> SendConfigByFilter(SendCouponNoticeTask item, List<SendCouponNoticeTask> taskList)
        {
            MessageCenter.Protocol.Std.SendConfig sc = null;
            //是否为单张领券成功（默认：是）
            bool isOne = true;
            if (item.CVIList.Count > 1)
            {
                isOne = false;
            }
            //领券成功（多张）
            if (!isOne && scManyResponse.Success && scManyResponse.Data != null)
            {
                sc = scManyResponse.Data.FirstOrDefault(x => x.Enabled && x.MallBizNode.MallId == item.MallID);
            }
            else if (isOne && scOneResponse.Success && scOneResponse.Data != null) //领券成功（单张）
            {
                sc = scOneResponse.Data.FirstOrDefault(x => x.Enabled && x.MallBizNode.MallId == item.MallID);
            }
            if (sc == null)
            {
                await GetOKModel(item, "没有找到发送配置", "没有找到发送配置，直接将任务置为完成");
                taskList.Remove(item);
            }
            Tuple<MessageCenter.Protocol.Std.SendConfig, bool> result = new Tuple<MessageCenter.Protocol.Std.SendConfig, bool>(sc, isOne);
            return result;
        }
        #endregion

        #region 过滤掉没有对应券数据的卡券
        /// <summary>
        /// 过滤掉没有对应券数据的卡券
        /// </summary>
        /// <param name="taskList">等待发送的卡券任务集合</param>
        /// <param name="request">请求参数</param>
        /// <param name="response">返回参数</param>
        /// <returns></returns>
        private async Task ProcessBySendConfig(List<SendCouponNoticeTask> taskList, string request, string response)
        {
            if (taskList == null || taskList.Count() == 0) { return; }

            IEnumerable<SendCouponNoticeTask> whereTaskList = new List<SendCouponNoticeTask>(taskList);
            foreach (var item in whereTaskList)
            {
                await GetOKModel(item, request, response);
                taskList.Remove(item);
            }
        }
        #endregion

        #region 将任务结果置为完成
        /// <summary>
        /// 将任务结果置为完成
        /// </summary>
        /// <param name="item">任务实体</param>
        /// <param name="request">请求参数</param>
        /// <param name="response">返回参数</param>
        /// <returns></returns>
        private async Task GetOKModel(SendCouponNoticeTask item, string request, string response)
        {
            ////item.IsLock = false;
            //item.ExecuteCount += 1;
            //item.IsProcess = true;
            //item.Request = request;
            //item.Response = response;
            //item.UpdateTime = DateTime.Now;

            ////await SendCouponRep.UpdateTask(item);

            ////将任务保存到留存表中，并删除原始任务
            //var taskKeep = ModelConverter.ConvertObject<SendCouponNoticeTask, SendCouponNoticeTask_Keep>(item);
            //await SendCouponKeepRep.InsertAsync(taskKeep);

            //直接将已处理完成的任务删除
            await SendCouponRep.DeleteTask(item.ID);
        }
        #endregion
    }
}
