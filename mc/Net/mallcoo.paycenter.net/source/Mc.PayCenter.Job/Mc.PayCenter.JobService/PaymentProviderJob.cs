using Mc.PayCenter.Data;
using Mc.PayCenter.Data.DorisRepositorys;
using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Data.MySqlRepositorys;
using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.App;
using Mc.PayCenter.Entity.FundOversea;
using Mc.PayCenter.Entity.Models;
using Mc.PayCenter.Entity.OffLineModels;
using Mc.PayCenter.Entity.PayAccountConfig;
using Mc.PayCenter.Entity.PayChannels;
using Mc.PayCenter.Enum;
using Mc.PayCenter.Enum.FundOversea;
using Mc.PayCenter.IService;
using Mc.PayCenter.JobService.ExportProviders;
using Mc.PayCenter.Protocol;
using Mc.PayCenter.Util;
using Microsoft.Extensions.Configuration;
using MongoDB.Driver;
using Newtonsoft.Json;
using Quartz;
using System.Data;
using System.Text;

namespace Mc.PayCenter.JobService
{
    /// <summary>
    /// 支付单导出数据
    /// </summary>
    [DisallowConcurrentExecution]
    public class PaymentProviderJob : DistributeJob
    {
        readonly IPaymentOrderRepository _repository;//支付单
        readonly ITradeFlowRepository _tradeFlowRep;//支付单流水
        readonly IRefundOrderRepository _refundOrderRep;//退款单
        readonly IManualRefundFlowRepository _manualRefundFlRep;// 手动退款流水
        readonly IRefundFlowRepository _refundFlowRep;//退款流水
        readonly IExportTaskRepository _exportRepo;//导出任务
        readonly IAppAccountRepository _appCountRep;//应用类型
        readonly ITransactionFlowRepository _transactionFlowRepository;
        readonly IMallService _mallService;
        readonly IAppAccountRepository _appAccountRepository;
        readonly IManualRefundOrderRepository _manualRefundOrderRep;// 手动退款单
        readonly ICombineOrderRepository _combineOrderRep;// 支付合单
        readonly IPayOrderExtendRepository _payOrderExtendRep; //支付订单扩展表
        readonly ISubsidyOrderRepository subsidyOrderRepository;//补差订单表
        readonly ISubsidyReturnOrderRepository subsidyReturnOrderRepository;//补差回退订单表
        readonly IPayAccountConfigRepository payAccountConfigRepository;
        readonly IShopAccountRepository shopAccountRepository;
        readonly IPlatformAccountRepository platformAccountRepository;
        readonly IFinishSharingOrderRepository finishSharingOrderRepository;

        readonly ISharingProfitReturnOrderRepository _sharingProfitReturnOrderRepository; //分账回退单
        readonly ISharingProfitOrderRepository _sharingProfitOrderRepository; //分账单
        readonly IPayChannelRepository payChannelRepository;

        readonly IShopChannelPayAccountConfigRepository _shopChannelPayAccountConfigRep; //商户渠道支付账号仓储


        readonly IShopApplyMentOrderRepository _applyMentOrderRep; //微信电商收付通进件工单
        readonly IShopWxApplyMentOrderRepository _shopWxApplyMentOrderRep;  //微信商圈收付通进件工单


        readonly IPlatformAccountRepository _platformAccountRep;  //平台账号


        readonly IShopApplyMentOrderStateRepository _shopApplyMentOrderStateRepo;  //工单进件状态

        readonly IFundOverseaPayOrderRepository _fundOverseaPayOrderRep;  //资金出境单

        readonly IOffLineConsumeOrderRepository _offLineConsumeOrderRep;  //消费积分
        readonly IOffLineConsumeOrderDorisRepository _offLineConsumeOrdeDorisrRep;
        readonly IOffLineConsumeRefundOrderRepository _offLineConsumeRefundOrderRep;

        Log _log;
        readonly IConfiguration _configuration;
        //每次取数据限制条件
        static readonly int QueryLimit = 1000;

        /// <summary>
        /// 导出文件存放目录（临时目录）
        /// </summary>
        private string TempPath = string.Empty;

        /// <summary>
        /// 存储目录(相对路径)
        /// </summary>
        private string SaveRelativePath = string.Empty;

        /// <summary>
        /// 存储目录(绝对路径)
        /// </summary>
        private string SaveAbsolutePath = string.Empty;

        private string YaSuoFileName = string.Empty;
        static bool _isExecuting = false;

        /// <summary>
        /// 压缩文件后缀
        /// </summary>
        static readonly string UnZipFilePostfix = ".rar";

        public PaymentProviderJob()
        {
            var _services = GlobalAppContext.ServicesCollection;
            _repository = ObjectFactory.GetInstance<IPaymentOrderRepository>(_services);
            _tradeFlowRep = ObjectFactory.GetInstance<ITradeFlowRepository>(_services);
            _refundOrderRep = ObjectFactory.GetInstance<IRefundOrderRepository>(_services);
            _refundFlowRep = ObjectFactory.GetInstance<IRefundFlowRepository>(_services);
            _manualRefundFlRep = ObjectFactory.GetInstance<IManualRefundFlowRepository>(_services);
            _exportRepo = ObjectFactory.GetInstance<IExportTaskRepository>(_services);
            _appCountRep = ObjectFactory.GetInstance<IAppAccountRepository>(_services);
            _transactionFlowRepository = ObjectFactory.GetInstance<ITransactionFlowRepository>(_services);
            _mallService = ObjectFactory.GetInstance<IMallService>(_services);
            _appAccountRepository = ObjectFactory.GetInstance<IAppAccountRepository>(_services);
            _manualRefundOrderRep = ObjectFactory.GetInstance<IManualRefundOrderRepository>(_services);
            _combineOrderRep = ObjectFactory.GetInstance<ICombineOrderRepository>(_services);
            _payOrderExtendRep = ObjectFactory.GetInstance<IPayOrderExtendRepository>(_services);
            subsidyOrderRepository = ObjectFactory.GetInstance<ISubsidyOrderRepository>(_services);
            subsidyReturnOrderRepository = ObjectFactory.GetInstance<ISubsidyReturnOrderRepository>(_services);
            payAccountConfigRepository = ObjectFactory.GetInstance<IPayAccountConfigRepository>(_services);
            shopAccountRepository = ObjectFactory.GetInstance<IShopAccountRepository>(_services);
            platformAccountRepository = ObjectFactory.GetInstance<IPlatformAccountRepository>(_services);
            finishSharingOrderRepository = ObjectFactory.GetInstance<IFinishSharingOrderRepository>(_services);
            _sharingProfitReturnOrderRepository = ObjectFactory.GetInstance<ISharingProfitReturnOrderRepository>(_services);
            _sharingProfitOrderRepository = ObjectFactory.GetInstance<ISharingProfitOrderRepository>(_services);
            payChannelRepository = ObjectFactory.GetInstance<IPayChannelRepository>(_services);
            _shopChannelPayAccountConfigRep = ObjectFactory.GetInstance<IShopChannelPayAccountConfigRepository>(_services);
            _log = new Log(nameof(PaymentProviderJob));
            _configuration = ObjectFactory.GetInstance<IConfiguration>(_services);

            _applyMentOrderRep = ObjectFactory.GetInstance<IShopApplyMentOrderRepository>(_services);
            _shopWxApplyMentOrderRep = ObjectFactory.GetInstance<IShopWxApplyMentOrderRepository>(_services);
            _platformAccountRep = ObjectFactory.GetInstance<IPlatformAccountRepository>(_services);
            _shopApplyMentOrderStateRepo = ObjectFactory.GetInstance<IShopApplyMentOrderStateRepository>(_services);
            _fundOverseaPayOrderRep = ObjectFactory.GetInstance<IFundOverseaPayOrderRepository>(_services);

            _offLineConsumeOrderRep = ObjectFactory.GetInstance<IOffLineConsumeOrderRepository>(_services);
            _offLineConsumeOrdeDorisrRep = ObjectFactory.GetInstance<IOffLineConsumeOrderDorisRepository>(_services);
            _offLineConsumeRefundOrderRep = ObjectFactory.GetInstance<IOffLineConsumeRefundOrderRepository>(_services);
        }

        /// <summary>
        /// 执行方法
        /// </summary>
        /// <param name="context"></param>
        public override async Task DistributeExecute(IJobExecutionContext context)
        {
            if (_isExecuting)
                return;
            _isExecuting = true;
            try
            {
                var list = await _exportRepo.GetListAsync(x => x.Status == Enum.ExportTaskStatus.Queue &&
                                x.ExportTaskType != ExportTaskType.OfflineOrder && x.ExportTaskType != ExportTaskType.OfflineRefund);
                //这边添加对支付渠道的取出，注意现在的支付渠道没有删除的概念
                var payChannelInfoList = await payChannelRepository.GetListAsync(null);
                if (list.Count > 0)
                {
                    foreach (var item in list)
                    {
                        #region 查询条件
                        //根据条件查询
                        if (string.IsNullOrEmpty(item.FilterExp))
                        {
                            await ModifyTask(id: item.ID, status: Enum.ExportTaskStatus.Failure, desc: "没有查询条件");
                            continue;
                        }
                        //检查此任务是否已经执行过
                        if (await CheckExportIn(item.ID))
                        {
                            continue;
                        }
                        ///更改任务状态为导出中...
                        await ModifyTask(id: item.ID, status: Enum.ExportTaskStatus.ExportIn, desc: "");

                        DateTime dt = DateTime.Now;
                        SaveRelativePath = dt.Year + "/" + dt.Month + "/" + dt.Day + "/" + item.UID + "/";
                        SaveAbsolutePath = ConfigHelper.ExportPath;
                        TempPath = ConfigHelper.ExportPath + SaveRelativePath;
                        //压缩文件名称
                        YaSuoFileName = Mc.Util.GUDIHelper.GetBy16();
                        //获取存储目录的相对路径
                        SaveRelativePath += "PayCenter/Release/" + YaSuoFileName + "/";
                        //获取存储目录的绝对路径
                        SaveAbsolutePath += SaveRelativePath;
                        //获取导出文件临时存放路径
                        TempPath += "PayCenter/" + YaSuoFileName + "/";
                        #endregion

                        #region 导出类型判断

                        switch (item.ExportTaskType)
                        {
                            case Enum.ExportTaskType.PaymentOrdersList:
                                #region 支付单
                                await DownLoadPayMentOrder(item, payChannelInfoList);
                                #endregion
                                break;
                            case Enum.ExportTaskType.TradeFlowList:
                                await DownLoadTradeFlow(item, payChannelInfoList);
                                break;
                            case Enum.ExportTaskType.RefundOrderList:
                                await DownLoadRefundOrder(item, payChannelInfoList);
                                break;
                            case Enum.ExportTaskType.RefundFlowList:
                                await DownLoadRefundFlow(item, payChannelInfoList);
                                break;
                            case ExportTaskType.ManualRefundFlowList:
                                await DownLoadManualRefundFlow(item);
                                break;
                            case ExportTaskType.TransactionFlowList:
                                await DownLoadTransactionFlow(item, payChannelInfoList);
                                break;
                            case ExportTaskType.ManualRefundOrderList:
                                await DownLoadManualRefundOrder(item, payChannelInfoList);
                                break;
                            case ExportTaskType.CombinePaymentOrderList:
                                await DownLoadCombineOrder(item, payChannelInfoList);
                                break;
                            case ExportTaskType.SubsidyOrderList:
                                await DownloadSubsidyOrder(item);
                                break;
                            case ExportTaskType.OfflineOrder:
                            case ExportTaskType.OfflineRefund:
                                break;
                            case ExportTaskType.SharingOrderList:
                                await DownloadShareOrder(item, payChannelInfoList);
                                break;
                            case ExportTaskType.SharingReturnOrderList:
                                await DownloadShareReturnOrder(item, payChannelInfoList);
                                break;

                            case ExportTaskType.ApplyMentOrderList:
                                await DownloadApplyMentOrder(item);
                                break;

                            case ExportTaskType.FundOverseaOrderList:
                                await DownloadFundOverseaOrder(item);
                                break;
                            case ExportTaskType.OfflineConsumeList:
                                await DownloadOfflineConsume(item);
                                break;
                        }

                        #endregion

                    }
                }
            }
            catch (Exception ex)
            {
                _log.Error(ex);
            }
            finally
            {
                _isExecuting = false;
            }

        }

        private async Task DownLoadTransactionFlow(ExportTask task, List<PayChannelInfo> payChannelInfoList)
        {
            SearchTransactionFlowModel entity = JsonConvert.DeserializeObject<SearchTransactionFlowModel>(task.FilterExp);
            var list =
                await
                    _transactionFlowRepository.GetListAsync(entity.MallId, entity.PayTarget, entity.TradeType,
                        entity.Channel, entity.StartTime.GetValueOrDefault(), entity.EndTime.GetValueOrDefault().AddDays(1));
            var mallName = await _mallService.GetMallNameById(entity.MallId);

            list.ForEach(f =>
            {
                f.PayChannel = GetChannelName(f.PayChannel, payChannelInfoList);
            });
            //所有应用账号
            var appAccounts = await _appAccountRepository.GetAll();
            var incomeList = list.Where(a => a.TradeType == TradeType.Income).ToList();
            var paymentList = list.Where(a => a.TradeType == TradeType.Payment).ToList();
            var income = incomeList.Count > 0 ? incomeList.Sum(a => a.Amount) : 0;
            var payment = paymentList.Count > 0 ? paymentList.Sum(a => a.Amount) : 0;
            var total = income - payment;
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("mallcoo支付中心账单导出");
            sb.AppendLine(mallName + entity.MallId);
            sb.AppendFormat("起始日期：[{0}]    终止日期：[{1}]\r\n", entity.StartTime.GetValueOrDefault().ToString("yyyy年MM月dd日 00:00:00"), entity.EndTime.GetValueOrDefault().AddDays(1).ToString("yyyy年MM月dd日 00:00:00"));
            sb.AppendLine("#-------------------------------------财务明细-------------------------------------");
            sb.AppendLine("第三方流水,交易渠道,交易单号,应用类型,收款账号,付款人,交易时间,交易类型,交易金额");
            foreach (var item in list)
            {
                var account = appAccounts.FirstOrDefault(a => a.ID == item.PayTarget);
                var amount = item.TradeType == TradeType.Income ? item.Amount : -item.Amount;
                sb.AppendFormat("=\"{0}\",", item.TransactionId);
                sb.AppendFormat("=\"{0}\",", item.PayChannel);
                sb.AppendFormat("=\"{0}\",", item.OrderNo);
                sb.AppendFormat("=\"{0}\",", account?.Name ?? item.PayTarget.ToString());
                sb.AppendFormat("=\"{0}\",", item.SellerId);
                sb.AppendFormat("=\"{0}\",", item.Buyer);
                sb.AppendFormat("=\"{0}\",", item.TradeTime.ToString("yyyy-MM-dd HH:mm:ss"));
                sb.AppendFormat("=\"{0}\",", item.TradeType.Description());
                sb.AppendFormat("{0}\r\n", amount);
            }
            sb.AppendLine("#-------------------------------------收支总计-------------------------------------");
            sb.AppendFormat("收入合计：{0}笔，共{1}元\r\n", incomeList.Count, income);
            sb.AppendFormat("支出合计：{0}笔，共{1}元\r\n", paymentList.Count, payment);
            sb.AppendFormat("净收入合计：共{0}元\r\n", total);
            sb.AppendFormat("导出时间：[{0}]", DateTime.Now.ToString("yyyy年MM月dd日 HH:mm:ss"));
            var text = sb.ToString();
            var fileName = DateTime.Now.ToString("yyyyMMddHHmmss") + ".csv";
            var path = Path.Combine(TempPath, fileName);
            try
            {
                if (!Directory.Exists(TempPath))
                    Directory.CreateDirectory(TempPath);
                File.WriteAllText(path, text, Encoding.UTF8);
            }
            catch (Exception ex)
            {
                _log.Error(ex);
            }
            string errStr;
            if (!Directory.Exists(SaveAbsolutePath))
                Directory.CreateDirectory(SaveAbsolutePath);
            bool issure = Mc.PayCenter.Util.UnZipUtil.CreateUnZipFile(TempPath, SaveAbsolutePath + fileName, UnZipFilePostfix, out errStr, "");
            if (!issure)
            {
                _log.Error($"压缩文件出错：{errStr}");
                var itemDesc = "压缩文件出错";
                await ModifyTask(id: task.ID, status: Enum.ExportTaskStatus.Failure, desc: itemDesc);
                return;
            }
            //删除临时导出目录
            DeleteFolder(TempPath);

            //上传文件至Upload3站点
            var uploadResult = Mc.MultiMedia.Upload.Client.Core.PubUtil.UpLoadFile(ExportConst.Site_Upload, "PayCenter", SaveAbsolutePath + fileName + UnZipFilePostfix);

            if (string.IsNullOrEmpty(uploadResult.Item1))
            {
                var ossFileName = "交易流水_" + DateTime.Now.ToString("yyyyMMddHHmmss") + UnZipFilePostfix;
                ////修改导出状态
                var _downLoadUrl = uploadResult.Item2 + "?alias=" + System.Web.HttpUtility.UrlEncode(ossFileName);
                await Success(id: task.ID, downloadUrl: _downLoadUrl, desc: "导出成功");
            }
            else
            {
                _log.Error($"文件上传OSS失败：{uploadResult.Item1}");
                throw new Exception("文件上传OSS失败");
            }
        }

        string GetChannelName(string channel, List<PayChannelInfo> payChannelInfoList)
        {
            int channelInt;
            if (!int.TryParse(channel, out channelInt))
                return channel;
            return payChannelInfoList.FirstOrDefault(l => l.EnumValue == channelInt)?.DetailName;
        }

        #region 支付单
        /// <summary>
        /// 支付单导出
        /// </summary>
        /// <param name="item"></param>
        /// <returns></returns>
        private async Task DownLoadPayMentOrder(ExportTask item, List<PayChannelInfo> payChannelInfoList)
        {
            SearchPaymentOrderModel entity = JsonConvert.DeserializeObject<SearchPaymentOrderModel>(item.FilterExp); ;
            //取出accountId,给entity
            var payAccounts = await payAccountConfigRepository.GetListAsync(a => a.MallId == entity.MallID);

            //转换渠道
            List<PayChannel> payChannels = new List<PayChannel>();
            if (!string.IsNullOrEmpty(entity.Channel) && entity.Channel != "0")
            {
                var ary = entity.Channel.Split(',');
                foreach (var c in ary)
                {
                    int chan;
                    if (int.TryParse(c, out chan))
                    {
                        payChannels.Add((PayChannel)chan);
                    }
                }
            }
            var accountId = string.Empty;
            //通过收款方查询accountId
            if (!string.IsNullOrEmpty(entity.Payee))
            {
                //先去查payAccountConfig
                var payAccount = payAccounts.FirstOrDefault(l => l.DisplayName == entity.Payee);
                if (payAccount != null)
                {
                    accountId = payAccount.ID;
                }
                else
                {
                    long platformAccountId = 0;
                    var platformAccount = await platformAccountRepository.GetPlatformAccountByMallIdAsync(entity.MallID);
                    if (platformAccount != null && platformAccount.ID > 0)
                    {
                        platformAccountId = platformAccount.ID;
                    }

                    var shopAccount = await shopAccountRepository.GetShopAccountByShopName(entity.MallID, entity.Payee, platformAccountId);
                    if (shopAccount != null)
                    {
                        accountId = "ISV" + "_" + entity.MallID + "_" + shopAccount.ID;
                    }
                }
                if (string.IsNullOrEmpty(accountId))
                {
                    await ModifyTask(id: item.ID, status: Enum.ExportTaskStatus.Failure, desc: "当前查询条件下无任何数据");
                    return;
                }
            }
            entity.AccountId = accountId;
            //查询总的订单量
            long count = await _repository.CountAsync(entity);
            if (count == 0)
            {
                await ModifyTask(id: item.ID, status: Enum.ExportTaskStatus.Failure, desc: "当前查询条件下无任何数据");
                return;
            }
            //判断数据是否超过啦上限
            if (count > ConfigHelper.MaxExportCount)
            {
                var itemDesc = "当前查询条件下得到的数据数量为：[" + count + "],已经超出导出数据最大值上限!";
                await ModifyTask(id: item.ID, status: Enum.ExportTaskStatus.Failure, desc: itemDesc);
                return;
            }
            string fileName = string.Empty;

            #region 生成Excel
            try
            {

                #region    获取执行月份
                DateTime startQueryTime = entity.StartPaymentTime.Value;
                DateTime endQueryTime = entity.EndPaymentTime.Value;

                int months = 12 * (endQueryTime.Year - startQueryTime.Year) + (endQueryTime.Month - startQueryTime.Month);
                Dictionary<string, DateTime> monthTimeList = new Dictionary<string, DateTime>();

                if (months <= 0)
                {
                    monthTimeList.Add(startQueryTime.ToString("yyyy-MM-dd HH:mm"), endQueryTime);
                }
                else
                {
                    //后台时间处理
                    //if (entity.StartPaymentTime.HasValue)
                    //{
                    //    whereSb.Append(" and CreateTime>@StartTime ");
                    //    paramer.Add("@StartTime", entity.StartPaymentTime);
                    //}
                    //if (entity.EndPaymentTime.HasValue)
                    //{
                    //    whereSb.Append(" and CreateTime<@EndTime ");
                    //    paramer.Add("@EndTime", entity.EndPaymentTime);
                    //}

                    //有可能选择的不是每个月的第一天
                    monthTimeList.Add(startQueryTime.ToString("yyyy-MM-dd HH:mm:ss"), DateTime.Parse(startQueryTime.AddMonths(1).ToString("yyyy-MM") + "-01" + " 00:00:00"));
                    for (int monthIndex = 1; monthIndex <= months; monthIndex++)
                    {
                        string key = startQueryTime.AddMonths(monthIndex).ToString("yyyy-MM") + "-01" + " 00:00:00";

                        if (monthIndex == months)
                        {
                            monthTimeList.Add(key, endQueryTime);
                        }
                        else
                        {
                            //startQueryTime  2.15号的数据，   03.01 00:00:00到04.01 00:00:00号数据
                            monthTimeList.Add(key, DateTime.Parse(startQueryTime.AddMonths(monthIndex + 1).ToString("yyyy-MM") + "-01" + " 00:00:00"));
                        }
                    }
                }

                #endregion


                #region 生成Excel

                //查询页码
                int queryPageIndex = 0;
                List<PaymentOrder> paymentOrderList = new List<PaymentOrder>();
                List<PayOrderExtend> orederExtendList = new List<PayOrderExtend>();

                //多出的支付单表以及支付单扩展表
                List<PaymentOrder> paymentOrderRemainList = new List<PaymentOrder>();
                List<PayOrderExtend> orederExtendRemainList = new List<PayOrderExtend>();

                //资金出境列表
                List<FundOverseaPayOrder> fundOverseaOrderList = new List<FundOverseaPayOrder>();

                //工作表页数
                int sheetPageIndex = 0;
                //每次查询数量
                long querylistCount = 0;
                //导出实际订单总数
                long totalRealOrdersCount = 0;

                //查询月份下标
                int monthQueryIndex = 0;
                //是否最后一个月
                bool isLastMonth = false;
                //是否最后一次查询
                bool isTheLastQuery = false;


                foreach (var itemDic in monthTimeList)
                {
                    //替换每个月，月初以及月末的查询时间
                    entity.StartPaymentTime = DateTime.Parse(itemDic.Key);
                    entity.EndPaymentTime = itemDic.Value;

                    //初始化查询页码
                    queryPageIndex = 1;

                    //查询月份下标自增
                    monthQueryIndex++;
                    //月份校验
                    if (monthQueryIndex == monthTimeList.Count)
                    {
                        isLastMonth = true;
                    }

                    do
                    {
                        //分页查询订单
                        var orders = await _repository.GetPage(entity, QueryLimit, queryPageIndex);
                        if (orders != null && orders.Count() > 0)
                        {
                            //获取支付单扩展表
                            var orederExtends = new List<PayOrderExtend>();
                            List<string> orderIdList = orders.Select(o => o.Id).Distinct().ToList();
                            const int batchSize = 100;
                            for (int i = 0; i < orderIdList.Count; i += batchSize)
                            {
                                var batchIdList = orderIdList.Skip(i).Take(batchSize).ToList();
                                // 串行：等待当前批次完成后再查下一批
                                var batchResult = await _payOrderExtendRep.GetByIds(batchIdList);
                                orederExtends.AddRange(batchResult);
                            }
                            //查询数量赋值
                            querylistCount = orders.Count();
                            //导出实际订单统计
                            totalRealOrdersCount += querylistCount;

                            //最后一个月，并且是最后一次查询
                            if (isLastMonth && querylistCount < QueryLimit)
                            {
                                isTheLastQuery = true;
                            }

                            //不足单张表格最大导出量，直接添加
                            if (ConfigHelper.SingleQueryCount >= paymentOrderList.Count + orders.Count())
                            {
                                paymentOrderList.AddRange(orders);
                                if (orederExtends != null && orederExtends.Count > 0)
                                {
                                    orederExtendList.AddRange(orederExtends);
                                }
                            }
                            else
                            {
                                //导出单张表格的最大量SingleQueryCount，补足最大量
                                int rangeLength = ConfigHelper.SingleQueryCount - paymentOrderList.Count;
                                var orderNeedLisit = orders.ToList().GetRange(0, rangeLength);
                                paymentOrderList.AddRange(orderNeedLisit);

                                //处理订单扩展表
                                var orderNeedIds = orderNeedLisit.Select(o => o.Id).Distinct().ToList();
                                var orederExtendNeedList = orederExtends.Where(p => orderNeedIds.Contains(p.ID)).ToList();
                                orederExtendList.AddRange(orederExtendNeedList);

                                //剩余的支付订单表
                                var currentRemainOrderList = orders.ToList().GetRange(rangeLength, orders.Count() - rangeLength);
                                paymentOrderRemainList.AddRange(currentRemainOrderList);
                                //处理剩余的订单扩展表
                                var currentRemainOrderIds = currentRemainOrderList.Select(o => o.Id).Distinct().ToList();
                                var currentRemainOrderExtendList = orederExtends.Where(p => currentRemainOrderIds.Contains(p.ID)).ToList();
                                orederExtendRemainList.AddRange(currentRemainOrderExtendList);

                            }
                            //凑够单张Excel最大数据量或者订单量和总数据一致（最后一页），可以进行导出
                            if (paymentOrderList != null && paymentOrderList.Count == ConfigHelper.SingleQueryCount || totalRealOrdersCount == count || isTheLastQuery)
                            {

                                List<AppAccount> appCountList = new List<AppAccount>();
                                List<int> appCountIDList = paymentOrderList.Select(o => o.PayTarget).Distinct().ToList();
                                if (appCountIDList.Count > 0)
                                {
                                    appCountList = await _appCountRep.GetListAsync(x => appCountIDList.Contains(x.ID));
                                }

                                List<string> orderIds = paymentOrderList.Select(o => o.Id).Distinct().ToList();
                                var subsidyOrders = await subsidyOrderRepository.GetSubsidyOrders(orderIds);

                                var refundOrders = new List<RefundOrder>();
                                for (int i = 0; i < orderIds.Count; i += QueryLimit)
                                {
                                    int batchCount = Math.Min(QueryLimit, orderIds.Count - i);
                                    var batchIds = orderIds.GetRange(i, batchCount);
                                    var batchRefundOrders = await _refundOrderRep.GetRefundOrderByOrderIds(batchIds);
                                    if (batchRefundOrders != null)
                                        refundOrders.AddRange(batchRefundOrders);
                                }

                                var mchIds = orederExtendList.Where(m => m.SharingExtend != null).Select(m => m.SharingExtend.MchId).ToList();
                                var shopAccounts = await shopAccountRepository.GetListAsync(l => mchIds.Contains(l.ID));
                                var finishOrders = await finishSharingOrderRepository.GetFinishSharingOrders(orderIds) ?? new List<FinishSharingOrder>();

                                //资金出境单列表
                                fundOverseaOrderList = await _fundOverseaPayOrderRep.GetOrdersByPayOrderIds(orderIds) ?? new List<FundOverseaPayOrder>();

                                //页码数
                                sheetPageIndex = sheetPageIndex + 1;

                                //Excel文件名称
                                fileName = DateTime.Now.ToString("yyyyMMddHHmmss") + "-[" + sheetPageIndex + "].xls";

                                var dataTable = DownLoadPayMentOrderDataTable(paymentOrderList, appCountList, orederExtendList, subsidyOrders, refundOrders, payAccounts, shopAccounts, finishOrders, payChannelInfoList, fundOverseaOrderList);
                                //导出Excel
                                Mc.Web.Util.ExcelHelper.ExportExcel(dataTable, TempPath, fileName);

                                fileName = string.Empty;

                                paymentOrderList = new List<PaymentOrder>();
                                orederExtendList = new List<PayOrderExtend>();

                                if (paymentOrderRemainList != null && paymentOrderRemainList.Count > 0)
                                {
                                    paymentOrderList.AddRange(paymentOrderRemainList);
                                    orederExtendList.AddRange(orederExtendRemainList);
                                }
                                paymentOrderRemainList = new List<PaymentOrder>();
                                orederExtendRemainList = new List<PayOrderExtend>();
                            }
                        }
                        else
                        {
                            querylistCount = 0;
                        }
                        //查询页面增加
                        queryPageIndex++;
                    } while (querylistCount == QueryLimit);
                }
                #endregion


                if (!IsFileExits())
                {
                    var itemDesc = "生成失败，异常原因：【服务器异常】";
                    await ModifyTask(id: item.ID, status: Enum.ExportTaskStatus.Failure, desc: itemDesc);
                    return;
                }
                //对生成的Excel进行压缩，并取得压缩后的文件名称
                string errStr = "";
                var _fileName = DateTime.Now.ToString("yyyyMMddHHmmss");
                if (!System.IO.Directory.Exists(SaveAbsolutePath))
                {
                    Directory.CreateDirectory(SaveAbsolutePath);
                }

                bool issure = Mc.PayCenter.Util.UnZipUtil.CreateUnZipFile(TempPath, SaveAbsolutePath + _fileName, UnZipFilePostfix, out errStr, "");
                if (!issure)
                {
                    _log.Error($"压缩文件出错：{errStr}");
                    var itemDesc = "压缩文件出错";
                    await ModifyTask(id: item.ID, status: Enum.ExportTaskStatus.Failure, desc: itemDesc);
                    return;
                }
                //删除临时导出目录
                DeleteFolder(TempPath);

                //上传文件至Upload3站点
                var uploadResult = Mc.MultiMedia.Upload.Client.Core.PubUtil.UpLoadFile(ExportConst.Site_Upload, "PayCenter", SaveAbsolutePath + _fileName + UnZipFilePostfix);

                if (string.IsNullOrEmpty(uploadResult.Item1))
                {
                    var ossFileName = "支付单_" + DateTime.Now.ToString("yyyyMMddHHmmss") + UnZipFilePostfix;
                    ////修改导出状态
                    var _downLoadUrl = uploadResult.Item2 + "?alias=" + System.Web.HttpUtility.UrlEncode(ossFileName);
                    await Success(id: item.ID, downloadUrl: _downLoadUrl, desc: "导出成功");
                }
                else
                {
                    _log.Error($"文件上传OSS失败：{uploadResult.Item1}");
                    throw new Exception("文件上传OSS失败");
                }
            }
            catch (Exception ex)
            {
                _log.Error(ex);
                try
                {
                    var itemDesc = ex.Message;
                    await ModifyTask(id: item.ID, status: Enum.ExportTaskStatus.Failure, desc: itemDesc);
                    return;
                }
                catch
                {
                    //igrone
                }
            }
            #endregion

        }
        /// <summary>
        /// 生成数据table
        /// </summary>
        /// <param name="payMentOrderList">支付单实体</param>
        /// <param name="acountList">应用类型集合</param>
        /// <returns></returns>
        private DataTable DownLoadPayMentOrderDataTable(List<PaymentOrder> payMentOrderList, List<AppAccount> acountList, List<PayOrderExtend> payOrderExtendlist, List<SubsidyOrder> subsidyOrders, List<RefundOrder> refundOrders, List<PayAccountConfig> payAccounts,
            List<ShopAccount> shopAccounts, List<FinishSharingOrder> finishOrders, List<PayChannelInfo> payChannelInfoList, List<FundOverseaPayOrder> fundOverseaOrderList)
        {
            DataTable table = new DataTable();
            table.Columns.Add("支付中心订单号", typeof(string));
            table.Columns.Add("所属支付合单号", typeof(string));
            table.Columns.Add("业务订单号", typeof(string));
            table.Columns.Add("支付渠道", typeof(string));
            table.Columns.Add("支付渠道收款账号", typeof(string));
            table.Columns.Add("支付渠道订单号", typeof(string));

            table.Columns.Add("需分账", typeof(string));
            table.Columns.Add("需补差", typeof(string));
            table.Columns.Add("需冻结", typeof(string));
            table.Columns.Add("需出境", typeof(string));


            table.Columns.Add("支付业务", typeof(string));
            table.Columns.Add("商品信息", typeof(string));
            table.Columns.Add("支付金额（元）", typeof(string));
            table.Columns.Add("可退金额（元）", typeof(string));
            table.Columns.Add("补差金额（元）", typeof(string));

            table.Columns.Add("收款方", typeof(string));
            table.Columns.Add("冻结状态", typeof(string));
            table.Columns.Add("支付状态", typeof(string));
            table.Columns.Add("创建时间", typeof(string));
            table.Columns.Add("支付时间", typeof(string));
            table.Columns.Add("退款情况", typeof(string));

            foreach (var item in payMentOrderList)
            {
                var acountName = "";
                if (acountList != null && acountList.Count > 0)
                {
                    var accountEn = acountList.Find(x => x.ID == item.PayTarget);
                    if (accountEn != null)
                    {
                        acountName = accountEn.Name;
                    }
                }

                var orderExtend = new PayOrderExtend();
                if (payOrderExtendlist != null && payOrderExtendlist.Count > 0)
                {
                    orderExtend = payOrderExtendlist.Find(x => x.ID == item.Id);

                }

                var subsidyOrder = subsidyOrders.FirstOrDefault(l => l.PayOrderId == item.Id);
                var refundOrder = refundOrders.FirstOrDefault(l => l.PayOrderId == item.Id);
                var finishOrder = finishOrders.FirstOrDefault(l => l.PayOrderId == item.Id);

                var fundOverseaOrder = fundOverseaOrderList.Where(p => p.PaymentOrderId == item.Id).FirstOrDefault();

                DataRow row = table.NewRow();
                row["支付中心订单号"] = item.Id;
                row["所属支付合单号"] = item.CombineOrderId;
                row["业务订单号"] = item.OrderNo;
                row["支付渠道"] = payChannelInfoList.FirstOrDefault(l => l.EnumValue == item.Channel)?.DetailName;
                if (item.SharingChannel == PayChannel.AllInSharing)
                {
                    row["支付渠道"] += "(通联)";
                }
                row["支付渠道订单号"] = item.TransactionId;
                row["需分账"] = "否";
                row["需补差"] = (orderExtend?.SubsidyExtend != null && orderExtend?.SubsidyExtend?.SubsidyAmount > 0) ? "是" : "否";
                row["需冻结"] = (orderExtend?.SharingExtend != null && orderExtend?.SharingExtend?.NeedFreeze == true) ? "是" : "否";
                row["需出境"] = fundOverseaOrder != null ? "是" : "否";

                row["支付业务"] = acountName;
                row["商品信息"] = orderExtend?.ExtendString;
                row["支付金额（元）"] = item.Amount;
                row["可退金额（元）"] = item.RefundableAmonut;
                row["补差金额（元）"] = orderExtend?.SubsidyExtend != null && orderExtend?.SubsidyExtend?.SubsidyAmount > 0 ? orderExtend?.SubsidyExtend?.SubsidyAmount / 100.0 : 0;

                //显示收款方的逻辑
                var payeeName = string.Empty;
                var payaccount = payAccounts.FirstOrDefault(l => l.ID == item.AccountId);
                ShopAccount shopAccount = null;
                if (orderExtend?.SharingExtend != null)
                {
                    shopAccount = shopAccounts.FirstOrDefault(l => l.ID == orderExtend.SharingExtend.MchId);
                }
                if (payaccount != null)
                {
                    payeeName = payaccount.DisplayName;
                }
                else
                {
                    payeeName = shopAccount != null ? shopAccount.ShopName : "--";
                }

                row["收款方"] = payeeName;
                row["支付渠道收款账号"] = item.SellerId;

                string freezeStatus = string.Empty;
                if (orderExtend?.SharingExtend != null && (orderExtend.SharingExtend.NeedFreeze | (orderExtend.SubsidyExtend != null && orderExtend.SubsidyExtend.NeedSubsidy)))
                {
                    if (finishOrder != null && finishOrder.SharingStatus == SharingStatus.FINISHED)
                    {
                        //如果是自动解冻，在自动解冻之后，订单显示无需冻结
                        if (!orderExtend.SharingExtend.NeedFreeze)
                        {
                            freezeStatus = "无需冻结";
                        }
                        else
                        {
                            freezeStatus = "已解冻";
                        }
                    }
                    else
                    {
                        freezeStatus = "未解冻";
                    }
                }
                else
                {
                    freezeStatus = "无需冻结";
                }

                row["冻结状态"] = freezeStatus;
                row["支付状态"] = item.PayState.Description();
                row["创建时间"] = item.CreateTime == DateTime.MinValue ? "" : item.CreateTime.ToString("yyyy-MM-dd HH:mm:ss");
                row["支付时间"] = item.PaymentTime == DateTime.MinValue ? "" : item.PaymentTime.ToString("yyyy-MM-dd HH:mm:ss");
                row["退款情况"] = refundOrder != null ? "有退款" : "无退款";

                table.Rows.Add(row);
            }
            return table;

        }

        #endregion

        #region 支付单流水
        /// <summary>
        /// 支付成功流水
        /// </summary>
        /// <param name="item"></param>
        /// <returns></returns>
        private async Task DownLoadTradeFlow(ExportTask item, List<PayChannelInfo> payChannelInfoList)
        {
            SearchTradeFlowModel entity = JsonConvert.DeserializeObject<SearchTradeFlowModel>(item.FilterExp);
            //Expression<Func<TradeFlow, bool>> joinExp = PredicateBuilderExp.True<TradeFlow>();

            //查询记录条数
            long count = await _tradeFlowRep.CountAsync(entity);
            if (count == 0)
            {
                await ModifyTask(id: item.ID, status: Enum.ExportTaskStatus.Failure, desc: "当前查询条件下无任何数据");
                return;
            }
            //判断数据是否超过啦上限
            if (count > ConfigHelper.MaxExportCount)
            {
                var itemDesc = "当前查询条件下得到的数据数量为：[" + count + "],已经超出导出数据最大值上限!";
                await ModifyTask(id: item.ID, status: Enum.ExportTaskStatus.Failure, desc: itemDesc);
                return;
            }
            //取得获取数据的次数
            int PageSize = Convert.ToInt32(Math.Ceiling(Convert.ToDouble(count) / Convert.ToDouble(ConfigHelper.SingleQueryCount)));
            string fileName = string.Empty;
            #region 生成Excel
            try
            {
                for (int i = 0; i < PageSize; i++)
                {
                    var paymentList = await _tradeFlowRep.GetPage(entity, pageIndex: i + 1, pageSize: ConfigHelper.SingleQueryCount);
                    if (paymentList == null || paymentList.Count() == 0)
                    {
                        var itemDesc = "当前查询条件下无任何数据";
                        await ModifyTask(id: item.ID, status: Enum.ExportTaskStatus.Failure, desc: itemDesc);
                        break;
                    }
                    List<AppAccount> appCountList = new List<AppAccount>();
                    List<int> appCountIDList = paymentList.Select(o => o.PayTarget).ToList();
                    if (appCountIDList.Count > 0)
                    {
                        appCountList = await _appCountRep.GetListAsync(x => appCountIDList.Contains(x.ID));
                    }
                    //Excel文件名称
                    fileName = DateTime.Now.ToString("yyyyMMddHHmmss") + "-[" + i + "].xls";
                    var dataTable = DownLoadTradeFlowDataTable(paymentList.ToList(), appCountList, payChannelInfoList);
                    //导出Excel
                    Mc.Web.Util.ExcelHelper.ExportExcel(dataTable, TempPath, fileName);

                    fileName = string.Empty;
                }
                if (!IsFileExits())
                {
                    var itemDesc = "生成失败，异常原因：【服务器异常】";
                    await ModifyTask(id: item.ID, status: Enum.ExportTaskStatus.Failure, desc: itemDesc);
                    return;
                }
                //对生成的Excel进行压缩，并取得压缩后的文件名称
                string errStr = "";
                var _fileName = DateTime.Now.ToString("yyyyMMddHHmmss");
                if (!System.IO.Directory.Exists(SaveAbsolutePath))
                {
                    Directory.CreateDirectory(SaveAbsolutePath);
                }
                bool issure = Mc.PayCenter.Util.UnZipUtil.CreateUnZipFile(TempPath, SaveAbsolutePath + _fileName, UnZipFilePostfix, out errStr, "");
                if (!issure)
                {
                    _log.Error($"压缩文件出错：{errStr}");
                    var itemDesc = "压缩文件出错";
                    await ModifyTask(id: item.ID, status: Enum.ExportTaskStatus.Failure, desc: itemDesc);
                    return;
                }
                //删除临时导出目录
                DeleteFolder(TempPath);

                //上传文件至Upload3站点
                var uploadResult = Mc.MultiMedia.Upload.Client.Core.PubUtil.UpLoadFile(ExportConst.Site_Upload, "PayCenter", SaveAbsolutePath + _fileName + UnZipFilePostfix);

                if (string.IsNullOrEmpty(uploadResult.Item1))
                {
                    var ossFileName = "支付成功流水_" + DateTime.Now.ToString("yyyyMMddHHmmss") + UnZipFilePostfix;
                    //修改导出状态
                    var _downLoadUrl = uploadResult.Item2 + "?alias=" + System.Web.HttpUtility.UrlEncode(ossFileName);
                    await Success(id: item.ID, downloadUrl: _downLoadUrl, desc: "导出成功");
                }
                else
                {
                    _log.Error($"文件上传OSS失败：{uploadResult.Item1}");
                    throw new Exception("文件上传OSS失败");
                }
            }
            catch (Exception ex)
            {
                _log.Error(ex);
                try
                {
                    var itemDesc = ex.Message;
                    await ModifyTask(id: item.ID, status: Enum.ExportTaskStatus.Failure, desc: itemDesc);
                    return;
                }
                catch
                {
                    //igrone
                }
            }
            #endregion
        }

        /// <summary>
        /// 交易成功流水
        /// </summary>
        /// <param name="list">支付成功流水list</param>
        /// <param name="appList">应用类型</param>
        /// <returns></returns>
        private DataTable DownLoadTradeFlowDataTable(List<TradeFlow> list, List<AppAccount> appList, List<PayChannelInfo> payChannelInfoList)
        {
            DataTable table = new DataTable();
            table.Columns.Add("支付单Id", typeof(string));
            table.Columns.Add("订单号", typeof(string));
            table.Columns.Add("第三方Id", typeof(string));
            table.Columns.Add("交易金额", typeof(string));
            table.Columns.Add("支付渠道", typeof(string));
            table.Columns.Add("应用类型", typeof(string));
            table.Columns.Add("收款帐号", typeof(string));
            table.Columns.Add("付款人", typeof(string));
            table.Columns.Add("交易状态", typeof(string));
            table.Columns.Add("交易时间", typeof(string));
            foreach (var item in list)
            {
                var acountName = "";
                if (appList != null && appList.Count > 0)
                {
                    var accountEn = appList.Find(x => x.ID == item.PayTarget);
                    if (accountEn != null)
                    {
                        acountName = accountEn.Name;
                    }
                }
                DataRow row = table.NewRow();
                row["支付单Id"] = item.PayOrderId;
                row["订单号"] = item.OrderNo;
                row["第三方Id"] = item.TransactionId;
                row["交易金额"] = item.Amount;
                row["支付渠道"] = payChannelInfoList.FirstOrDefault(l => l.EnumValue == item.PayChannel)?.DetailName;
                row["应用类型"] = acountName;
                row["收款帐号"] = item.SellerId;
                row["付款人"] = item.Buyer;
                row["交易状态"] = item.TradeState;
                row["交易时间"] = item.TradeTime == DateTime.MinValue ? "" : item.TradeTime.ToString("yyyy-MM-dd HH:mm:ss");
                table.Rows.Add(row);
            }
            return table;
        }

        #endregion

        #region 退款单

        /// <summary>
        /// 退款单导出
        /// </summary>
        /// <param name="item"></param>
        /// <returns></returns>
        private async Task DownLoadRefundOrder(ExportTask item, List<PayChannelInfo> payChannelInfoList)
        {
            SearchRefundOrderModel entity = JsonConvert.DeserializeObject<SearchRefundOrderModel>(item.FilterExp);
            //查询记录条数
            long count = await _refundOrderRep.CountAsync(entity);
            if (count == 0)
            {
                await ModifyTask(id: item.ID, status: Enum.ExportTaskStatus.Failure, desc: "当前查询条件下无任何数据");
                return;
            }
            //判断数据是否超过啦上限
            if (count > ConfigHelper.MaxExportCount)
            {
                var itemDesc = "当前查询条件下得到的数据数量为：[" + count + "],已经超出导出数据最大值上限!";
                await ModifyTask(id: item.ID, status: Enum.ExportTaskStatus.Failure, desc: itemDesc);
                return;
            }
            //取得获取数据的次数
            int PageSize = Convert.ToInt32(Math.Ceiling(Convert.ToDouble(count) / Convert.ToDouble(ConfigHelper.SingleQueryCount)));
            string fileName = string.Empty;
            #region 生成Excel
            try
            {
                for (int i = 0; i < PageSize; i++)
                {
                    var paymentList = await _refundOrderRep.GetPage(entity, ConfigHelper.SingleQueryCount, i + 1);//predicate: joinExp, sort: x => x.Id, isPage: true, pageIndex: i, pageSize: ConfigHelper.SingleQueryCount);
                    if (paymentList == null || !paymentList.Any())
                    {
                        var itemDesc = "当前查询条件下无任何数据";
                        await ModifyTask(id: item.ID, status: Enum.ExportTaskStatus.Failure, desc: itemDesc);
                        break;
                    }
                    List<AppAccount> appCountList = new List<AppAccount>();
                    List<int> appCountIDList = paymentList.Select(o => o.PayTarget).ToList();
                    if (appCountIDList.Count > 0)
                    {
                        appCountList = await _appCountRep.GetListAsync(x => appCountIDList.Contains(x.ID));
                    }

                    //取出补差回退数据
                    var subsidyOrders = await subsidyReturnOrderRepository.GetSubsidyReturnOrderList(paymentList.Select(l => l.Id).ToList());


                    //Excel文件名称
                    fileName = DateTime.Now.ToString("yyyyMMddHHmmss") + "-[" + i + "].xls";
                    var dataTable = DownLoadRefundOrderDataTable(paymentList.ToList(), appCountList, subsidyOrders, payChannelInfoList);
                    //导出Excel
                    Mc.Web.Util.ExcelHelper.ExportExcel(dataTable, TempPath, fileName);

                    fileName = string.Empty;
                }
                if (!IsFileExits())
                {
                    var itemDesc = "生成失败，异常原因：【服务器异常】";
                    await ModifyTask(id: item.ID, status: Enum.ExportTaskStatus.Failure, desc: itemDesc);
                    return;
                }
                //对生成的Excel进行压缩，并取得压缩后的文件名称
                string errStr = "";
                var _fileName = DateTime.Now.ToString("yyyyMMddHHmmss");
                if (!System.IO.Directory.Exists(SaveAbsolutePath))
                {
                    Directory.CreateDirectory(SaveAbsolutePath);
                }
                bool issure = Mc.PayCenter.Util.UnZipUtil.CreateUnZipFile(TempPath, SaveAbsolutePath + _fileName, UnZipFilePostfix, out errStr, "");
                if (!issure)
                {
                    _log.Error($"压缩文件出错：{errStr}");
                    var itemDesc = "压缩文件出错";
                    await ModifyTask(id: item.ID, status: Enum.ExportTaskStatus.Failure, desc: itemDesc);
                    return;
                }
                //删除临时导出目录
                DeleteFolder(TempPath);

                //上传文件至Upload3站点
                var uploadResult = Mc.MultiMedia.Upload.Client.Core.PubUtil.UpLoadFile(ExportConst.Site_Upload, "PayCenter", SaveAbsolutePath + _fileName + UnZipFilePostfix);
                if (string.IsNullOrEmpty(uploadResult.Item1))
                {
                    var ossFileName = "退款单_" + DateTime.Now.ToString("yyyyMMddHHmmss") + UnZipFilePostfix;
                    ////修改导出状态
                    var _downLoadUrl = uploadResult.Item2 + "?alias=" + System.Web.HttpUtility.UrlEncode(ossFileName);
                    await Success(id: item.ID, downloadUrl: _downLoadUrl, desc: "导出成功");
                }
                else
                {
                    _log.Error($"文件上传OSS失败：{uploadResult.Item1}");
                    throw new Exception("文件上传OSS失败");
                }
            }
            catch (Exception ex)
            {
                _log.Error(ex);
                try
                {
                    var itemDesc = ex.Message;
                    await ModifyTask(id: item.ID, status: Enum.ExportTaskStatus.Failure, desc: itemDesc);
                    return;
                }
                catch
                {
                    //igrone
                }
            }
            #endregion

        }
        /// <summary>
        /// 生成数据table
        /// </summary>
        /// <param name="payMentOrderList">支付单实体</param>
        /// <param name="acountList">应用类型集合</param>
        /// <returns></returns>
        private DataTable DownLoadRefundOrderDataTable(List<Entity.RefundOrder> payMentOrderList, List<AppAccount> acountList, List<SubsidyReturnOrder> subsidyReturnOrders, List<PayChannelInfo> payChannelInfoList)
        {
            DataTable table = new DataTable();
            table.Columns.Add("支付中心退款订单号", typeof(string));
            table.Columns.Add("支付渠道退款单号", typeof(string));
            table.Columns.Add("业务退款单号", typeof(string));
            table.Columns.Add("支付中心支付单号", typeof(string));

            table.Columns.Add("业务订单号", typeof(string));
            table.Columns.Add("退款金额", typeof(string));
            table.Columns.Add("补差退回金额（元）", typeof(string));
            table.Columns.Add("支付渠道", typeof(string));
            table.Columns.Add("应用类型", typeof(string));
            table.Columns.Add("退款状态", typeof(string));
            table.Columns.Add("补差退回状态", typeof(string));
            table.Columns.Add("创建时间", typeof(string));
            table.Columns.Add("退款原因", typeof(string));
            foreach (var item in payMentOrderList)
            {
                var acountName = "";
                if (acountList != null && acountList.Count > 0)
                {
                    var accountEn = acountList.Find(x => x.ID == item.PayTarget);
                    if (accountEn != null)
                    {
                        acountName = accountEn.Name;
                    }
                }

                //补差回退订单
                SubsidyReturnOrder subsidyReturnOrder = subsidyReturnOrders.FirstOrDefault(l => l.RefundOrderId == item.Id);

                DataRow row = table.NewRow();
                row["支付中心退款订单号"] = item.Id;
                row["支付渠道退款单号"] = item.TransactionId;
                row["业务退款单号"] = item.RefundNo;
                row["支付中心支付单号"] = item.PayOrderId;

                row["业务订单号"] = item.OrderNo;

                row["退款金额"] = item.RefundAmount;
                row["补差退回金额（元）"] = (subsidyReturnOrder != null && subsidyReturnOrder.ReturnAmount != 0) ? (subsidyReturnOrder.ReturnAmount / 100.0).ToString() : "-";
                row["支付渠道"] = payChannelInfoList.FirstOrDefault(l => l.EnumValue == item.Channel)?.DetailName;
                if (item.SharingChannel == PayChannel.AllInSharing)
                {
                    row["支付渠道"] += "(通联)";
                }
                row["应用类型"] = acountName;
                row["退款状态"] = item.State.Description();
                row["补差退回状态"] = subsidyReturnOrder != null ? subsidyReturnOrder.GetSubsidyReturnStatus().Description() : "";
                row["创建时间"] = item.CreateTime.ToString("yyyy-MM-dd HH:mm:ss");
                row["退款原因"] = item.RefundDes;
                table.Rows.Add(row);
            }
            return table;

        }

        #endregion

        #region 退款流水

        /// <summary>
        /// 退款单导出
        /// </summary>
        /// <param name="item"></param>
        /// <returns></returns>
        private async Task DownLoadRefundFlow(ExportTask item, List<PayChannelInfo> payChannelInfoList)
        {
            SearchRefundFlowModel entity = JsonConvert.DeserializeObject<SearchRefundFlowModel>(item.FilterExp);
            //Expression<Func<RefundFlow, bool>> joinExp = PredicateBuilderExp.True<RefundFlow>();
            #region 拼接查询条件
            //if (!string.IsNullOrEmpty(entity.ID))
            //{
            //    joinExp = joinExp.And(x => x.Id == entity.ID);
            //}
            //joinExp = joinExp.And(x => x.MallId == entity.MallID);

            //if (!string.IsNullOrEmpty(entity.RefundOrderId))
            //{
            //    joinExp = joinExp.And(x => x.RefundOrderId == entity.RefundOrderId);
            //}
            //if ((int)entity.Channel > 0)
            //{
            //    joinExp = joinExp.And(x => x.PayChannel == entity.Channel);
            //}
            //if (entity.PayTarget > 0)
            //{
            //    joinExp = joinExp.And(x => x.PayTarget == entity.PayTarget);
            //}
            //if (entity.StartRefundTime.HasValue)
            //{
            //    joinExp = joinExp.And(x => x.RefundTime >= entity.StartRefundTime.Value);
            //}
            //if (entity.EndRefundTime.HasValue)
            //{
            //    joinExp = joinExp.And(x => x.RefundTime <= entity.EndRefundTime);
            //}

            #endregion
            //查询记录条数
            long count = await _refundFlowRep.CountAsync(entity);
            if (count == 0)
            {
                await ModifyTask(id: item.ID, status: Enum.ExportTaskStatus.Failure, desc: "当前查询条件下无任何数据");
                return;
            }
            //判断数据是否超过啦上限
            if (count > ConfigHelper.MaxExportCount)
            {
                var itemDesc = "当前查询条件下得到的数据数量为：[" + count + "],已经超出导出数据最大值上限!";
                await ModifyTask(id: item.ID, status: Enum.ExportTaskStatus.Failure, desc: itemDesc);
                return;
            }
            //取得获取数据的次数
            int PageSize = Convert.ToInt32(Math.Ceiling(Convert.ToDouble(count) / Convert.ToDouble(ConfigHelper.SingleQueryCount)));
            string fileName = string.Empty;
            #region 生成Excel
            try
            {
                for (int i = 0; i < PageSize; i++)
                {
                    var paymentList = await _refundFlowRep.GetPage(entity, ConfigHelper.SingleQueryCount, i + 1);//predicate: joinExp, sort: x => x.Id, isPage: true, pageIndex: i, pageSize: ConfigHelper.SingleQueryCount);
                    if (paymentList == null || !paymentList.Any())
                    {
                        var itemDesc = "当前查询条件下无任何数据";
                        await ModifyTask(id: item.ID, status: Enum.ExportTaskStatus.Failure, desc: itemDesc);
                        break;
                    }
                    List<AppAccount> appCountList = new List<AppAccount>();
                    List<int> appCountIDList = paymentList.Select(o => o.PayTarget).ToList();
                    if (appCountIDList.Count > 0)
                    {
                        appCountList = await _appCountRep.GetListAsync(x => appCountIDList.Contains(x.ID));
                    }
                    //Excel文件名称
                    fileName = DateTime.Now.ToString("yyyyMMddHHmmss") + "-[" + i + "].xls";
                    var dataTable = DownLoadRefundFlowDataTable(paymentList.ToList(), appCountList, payChannelInfoList);
                    //导出Excel
                    Mc.Web.Util.ExcelHelper.ExportExcel(dataTable, TempPath, fileName);

                    fileName = string.Empty;
                }
                if (!IsFileExits())
                {
                    var itemDesc = "生成失败，异常原因：【服务器异常】";
                    await ModifyTask(id: item.ID, status: Enum.ExportTaskStatus.Failure, desc: itemDesc);
                    return;
                }
                //对生成的Excel进行压缩，并取得压缩后的文件名称
                string errStr = "";
                var _fileName = DateTime.Now.ToString("yyyyMMddHHmmss");
                if (!System.IO.Directory.Exists(SaveAbsolutePath))
                {
                    Directory.CreateDirectory(SaveAbsolutePath);
                }
                bool issure = Mc.PayCenter.Util.UnZipUtil.CreateUnZipFile(TempPath, SaveAbsolutePath + _fileName, UnZipFilePostfix, out errStr, "");
                if (!issure)
                {
                    _log.Error($"压缩文件出错：{errStr}");
                    var itemDesc = "压缩文件出错";
                    await ModifyTask(id: item.ID, status: Enum.ExportTaskStatus.Failure, desc: itemDesc);
                    return;
                }
                //删除临时导出目录
                DeleteFolder(TempPath);

                //上传文件至Upload3站点
                var uploadResult = Mc.MultiMedia.Upload.Client.Core.PubUtil.UpLoadFile(ExportConst.Site_Upload, "PayCenter", SaveAbsolutePath + _fileName + UnZipFilePostfix);

                if (string.IsNullOrEmpty(uploadResult.Item1))
                {
                    var ossFileName = "退款流水_" + DateTime.Now.ToString("yyyyMMddHHmmss") + UnZipFilePostfix;
                    ////修改导出状态
                    var _downLoadUrl = uploadResult.Item2 + "?alias=" + System.Web.HttpUtility.UrlEncode(ossFileName);
                    await Success(id: item.ID, downloadUrl: _downLoadUrl, desc: "导出成功");
                }
                else
                {
                    _log.Error($"文件上传OSS失败：{uploadResult.Item1}");
                    throw new Exception("文件上传OSS失败");
                }
            }
            catch (Exception ex)
            {
                _log.Error(ex);
                try
                {
                    var itemDesc = ex.Message;
                    await ModifyTask(id: item.ID, status: Enum.ExportTaskStatus.Failure, desc: itemDesc);
                    return;
                }
                catch
                {
                    //igrone
                }
            }
            #endregion

        }
        /// <summary>
        /// 生成数据table
        /// </summary>
        /// <param name="payMentOrderList">支付单实体</param>
        /// <param name="acountList">应用类型集合</param>
        /// <returns></returns>
        private DataTable DownLoadRefundFlowDataTable(List<RefundFlow> payMentOrderList, List<AppAccount> acountList, List<PayChannelInfo> payChannelInfoList)
        {
            DataTable table = new DataTable();
            table.Columns.Add("退款单ID", typeof(string));
            table.Columns.Add("退款金额", typeof(string));
            table.Columns.Add("申请金额", typeof(string));
            table.Columns.Add("退款渠道", typeof(string));
            table.Columns.Add("应用类型", typeof(string));
            table.Columns.Add("付款人", typeof(string));
            table.Columns.Add("交易状态", typeof(string));
            table.Columns.Add("退款时间", typeof(string));
            foreach (var item in payMentOrderList)
            {
                var acountName = "";
                if (acountList != null && acountList.Count > 0)
                {
                    var accountEn = acountList.Find(x => x.ID == item.PayTarget);
                    if (accountEn != null)
                    {
                        acountName = accountEn.Name;
                    }
                }
                DataRow row = table.NewRow();
                row["退款单ID"] = item.RefundOrderId;
                row["退款金额"] = item.RefundAmount;
                row["申请金额"] = item.ReplyAmount;
                row["退款渠道"] = payChannelInfoList.FirstOrDefault(l => l.EnumValue == item.PayChannel)?.DetailName;
                row["应用类型"] = acountName;
                row["付款人"] = item.Buyer;
                row["交易状态"] = item.TradeState;
                row["退款时间"] = item.RefundTime == DateTime.MinValue ? "" : item.RefundTime.ToString("yyyy-MM-dd HH:mm:ss");
                table.Rows.Add(row);
            }
            return table;

        }

        #endregion

        #region 手动退款流水

        private async Task DownLoadManualRefundFlow(ExportTask item)
        {
            SearchManualRefundFlowModel entity = JsonConvert.DeserializeObject<SearchManualRefundFlowModel>(item.FilterExp);
            //查询记录条数
            long count = await _manualRefundFlRep.CountAsync(entity);
            if (count == 0)
            {
                await ModifyTask(id: item.ID, status: Enum.ExportTaskStatus.Failure, desc: "当前查询条件下无任何数据");
                return;
            }
            //判断数据是否超过啦上限
            if (count > ConfigHelper.MaxExportCount)
            {
                var itemDesc = "当前查询条件下得到的数据数量为：[" + count + "],已经超出导出数据最大值上限!";
                await ModifyTask(id: item.ID, status: Enum.ExportTaskStatus.Failure, desc: itemDesc);
                return;
            }
            //取得获取数据的次数
            int PageSize = Convert.ToInt32(Math.Ceiling(Convert.ToDouble(count) / Convert.ToDouble(ConfigHelper.SingleQueryCount)));
            string fileName = string.Empty;
            #region 生成Excel
            try
            {
                for (int i = 0; i < PageSize; i++)
                {
                    var manualRefundFlList = await _manualRefundFlRep.GetPage(entity, ConfigHelper.SingleQueryCount, i + 1);//predicate: joinExp, sort: x => x.Id, isPage: true, pageIndex: i, pageSize: ConfigHelper.SingleQueryCount);
                    if (manualRefundFlList == null || !manualRefundFlList.Any())
                    {
                        var itemDesc = "当前查询条件下无任何数据";
                        await ModifyTask(id: item.ID, status: Enum.ExportTaskStatus.Failure, desc: itemDesc);
                        break;
                    }
                    List<AppAccount> appCountList = new List<AppAccount>();
                    List<int> appCountIDList = manualRefundFlList.Select(o => o.AppId).ToList();
                    if (appCountIDList.Count > 0)
                    {
                        appCountList = await _appCountRep.GetListAsync(x => appCountIDList.Contains(x.ID));
                    }
                    //Excel文件名称
                    fileName = DateTime.Now.ToString("yyyyMMddHHmmss") + "-[" + i + "].xls";
                    var dataTable = DownLoaManualdRefundFlowDataTable(manualRefundFlList.ToList(), appCountList);
                    //导出Excel
                    Mc.Web.Util.ExcelHelper.ExportExcel(dataTable, TempPath, fileName);

                    fileName = string.Empty;
                }
                if (!IsFileExits())
                {
                    var itemDesc = "生成失败，异常原因：【服务器异常】";
                    await ModifyTask(id: item.ID, status: Enum.ExportTaskStatus.Failure, desc: itemDesc);
                    return;
                }
                //对生成的Excel进行压缩，并取得压缩后的文件名称
                string errStr = "";
                var _fileName = DateTime.Now.ToString("yyyyMMddHHmmss");
                if (!System.IO.Directory.Exists(SaveAbsolutePath))
                {
                    Directory.CreateDirectory(SaveAbsolutePath);
                }
                bool issure = Mc.PayCenter.Util.UnZipUtil.CreateUnZipFile(TempPath, SaveAbsolutePath + _fileName, UnZipFilePostfix, out errStr, "");
                if (!issure)
                {
                    _log.Error($"压缩文件出错：{errStr}");
                    var itemDesc = "压缩文件出错";
                    await ModifyTask(id: item.ID, status: Enum.ExportTaskStatus.Failure, desc: itemDesc);
                    return;
                }
                //删除临时导出目录
                DeleteFolder(TempPath);

                //上传文件至Upload3站点
                var uploadResult = Mc.MultiMedia.Upload.Client.Core.PubUtil.UpLoadFile(ExportConst.Site_Upload, "PayCenter", SaveAbsolutePath + _fileName + UnZipFilePostfix);

                if (string.IsNullOrEmpty(uploadResult.Item1))
                {
                    var ossFileName = "手动退款单流水_" + DateTime.Now.ToString("yyyyMMddHHmmss") + UnZipFilePostfix;
                    ////修改导出状态
                    var _downLoadUrl = uploadResult.Item2 + "?alias=" + System.Web.HttpUtility.UrlEncode(ossFileName);
                    await Success(id: item.ID, downloadUrl: _downLoadUrl, desc: "导出成功");
                }
                else
                {
                    _log.Error($"文件上传OSS失败：{uploadResult.Item1}");
                    throw new Exception("文件上传OSS失败");
                }
            }
            catch (Exception ex)
            {
                _log.Error(ex);
                try
                {
                    var itemDesc = ex.Message;
                    await ModifyTask(id: item.ID, status: Enum.ExportTaskStatus.Failure, desc: itemDesc);
                    return;
                }
                catch
                {
                    //igrone
                }
            }
            #endregion
        }

        /// <summary>
        /// 生成数据table
        /// </summary>
        /// <param name="payMentOrderList">支付单实体</param>
        /// <param name="acountList">应用类型集合</param>
        /// <returns></returns>
        private DataTable DownLoaManualdRefundFlowDataTable(List<ManualRefundFlow> payMentOrderList, List<AppAccount> acountList)
        {
            DataTable table = new DataTable();
            table.Columns.Add("退款单号", typeof(string));
            table.Columns.Add("应用系统", typeof(string));
            table.Columns.Add("支付单号", typeof(string));
            table.Columns.Add("第三方单号", typeof(string));
            table.Columns.Add("订单金额", typeof(string));
            table.Columns.Add("退款金额", typeof(string));
            table.Columns.Add("退款渠道", typeof(string));
            table.Columns.Add("退款账号", typeof(string));
            table.Columns.Add("退款时间", typeof(string));
            foreach (var item in payMentOrderList)
            {
                var acountName = "";
                if (acountList != null && acountList.Count > 0)
                {
                    var accountEn = acountList.Find(x => x.ID == item.AppId);
                    if (accountEn != null)
                    {
                        acountName = accountEn.Name;
                    }
                }
                DataRow row = table.NewRow();
                row["退款单号"] = item.Id;
                row["应用系统"] = acountName;
                row["支付单号"] = item.OrderNo;
                row["第三方单号"] = item.RefundTransactionId;
                row["订单金额"] = item.OrderAmount;
                row["退款金额"] = item.RefundAmount;
                row["退款渠道"] = item.Channel;
                row["退款账号"] = item.RefundSeller;
                row["退款时间"] = item.RefundTime == DateTime.MinValue ? "" : item.RefundTime.ToString("yyyy-MM-dd HH:mm:ss");
                table.Rows.Add(row);
            }
            return table;

        }



        #endregion 

        #region 手动退款单

        private async Task DownLoadManualRefundOrder(ExportTask item, List<PayChannelInfo> payChannelInfoList)
        {
            SearchManualRefundOrderModel entity = JsonConvert.DeserializeObject<SearchManualRefundOrderModel>(item.FilterExp);
            //查询记录条数
            long count = await _manualRefundOrderRep.ExportCountAsync(entity);
            if (count == 0)
            {
                await ModifyTask(id: item.ID, status: Enum.ExportTaskStatus.Failure, desc: "当前查询条件下无任何数据");
                return;
            }
            //判断数据是否超过啦上限
            if (count > ConfigHelper.MaxExportCount)
            {
                var itemDesc = "当前查询条件下得到的数据数量为：[" + count + "],已经超出导出数据最大值上限!";
                await ModifyTask(id: item.ID, status: Enum.ExportTaskStatus.Failure, desc: itemDesc);
                return;
            }
            //取得获取数据的次数
            int PageSize = Convert.ToInt32(Math.Ceiling(Convert.ToDouble(count) / Convert.ToDouble(ConfigHelper.SingleQueryCount)));
            string fileName = string.Empty;
            #region 生成Excel
            try
            {
                for (int i = 0; i < PageSize; i++)
                {
                    var manualRefundOrderList = await _manualRefundOrderRep.ExportGetPage(entity, ConfigHelper.SingleQueryCount, i + 1);
                    if (manualRefundOrderList == null || !manualRefundOrderList.Any())
                    {
                        var itemDesc = "当前查询条件下无任何数据";
                        await ModifyTask(id: item.ID, status: Enum.ExportTaskStatus.Failure, desc: itemDesc);
                        break;
                    }
                    List<AppAccount> appCountList = new List<AppAccount>();
                    List<int> aids = manualRefundOrderList.Select(o => o.PayTarget).ToList();
                    if (aids.Count > 0)
                    {
                        appCountList = await _appCountRep.GetListAsync(x => aids.Contains(x.ID));
                    }
                    //Excel文件名称
                    fileName = DateTime.Now.ToString("yyyyMMddHHmmss") + "-[" + i + "].xls";
                    var dataTable = DownLoadManualRefundOrderDataTable(manualRefundOrderList.ToList(), appCountList, payChannelInfoList);
                    //导出Excel
                    Mc.Web.Util.ExcelHelper.ExportExcel(dataTable, TempPath, fileName);

                    fileName = string.Empty;
                }
                if (!IsFileExits())
                {
                    var itemDesc = "生成失败，异常原因：【服务器异常】";
                    await ModifyTask(id: item.ID, status: Enum.ExportTaskStatus.Failure, desc: itemDesc);
                    return;
                }
                //对生成的Excel进行压缩，并取得压缩后的文件名称
                string errStr = "";
                var _fileName = DateTime.Now.ToString("yyyyMMddHHmmss");
                if (!System.IO.Directory.Exists(SaveAbsolutePath))
                {
                    Directory.CreateDirectory(SaveAbsolutePath);
                }
                bool issure = Mc.PayCenter.Util.UnZipUtil.CreateUnZipFile(TempPath, SaveAbsolutePath + _fileName, UnZipFilePostfix, out errStr, "");
                if (!issure)
                {
                    _log.Error($"压缩文件出错：{errStr}");
                    var itemDesc = "压缩文件出错";
                    await ModifyTask(id: item.ID, status: Enum.ExportTaskStatus.Failure, desc: itemDesc);
                    return;
                }
                //删除临时导出目录
                DeleteFolder(TempPath);

                //上传文件至Upload3站点
                var uploadResult = Mc.MultiMedia.Upload.Client.Core.PubUtil.UpLoadFile(ExportConst.Site_Upload, "PayCenter", SaveAbsolutePath + _fileName + UnZipFilePostfix);

                if (string.IsNullOrEmpty(uploadResult.Item1))
                {
                    var ossFileName = "手动退款单_" + DateTime.Now.ToString("yyyyMMddHHmmss") + UnZipFilePostfix;
                    ////修改导出状态
                    var _downLoadUrl = uploadResult.Item2 + "?alias=" + System.Web.HttpUtility.UrlEncode(ossFileName);
                    await Success(id: item.ID, downloadUrl: _downLoadUrl, desc: "导出成功");
                }
                else
                {
                    _log.Error($"文件上传OSS失败：{uploadResult.Item1}");
                    throw new Exception("文件上传OSS失败");
                }
            }
            catch (Exception ex)
            {
                _log.Error(ex);
                try
                {
                    var itemDesc = ex.Message;
                    await ModifyTask(id: item.ID, status: Enum.ExportTaskStatus.Failure, desc: itemDesc);
                    return;
                }
                catch
                {
                    //igrone
                }
            }
            #endregion
        }

        /// <summary>
        /// 生成数据table
        /// </summary>
        /// <param name="payMentOrderList">支付单实体</param>
        /// <param name="acountList">应用类型集合</param>
        /// <returns></returns>
        private DataTable DownLoadManualRefundOrderDataTable(List<ManualRefundOrder> list, List<AppAccount> accounts, List<PayChannelInfo> payChannelInfoList)
        {
            DataTable table = new DataTable();
            table.Columns.Add("支付单号", typeof(string));
            table.Columns.Add("第三方支付单号", typeof(string));
            table.Columns.Add("支付账号", typeof(string));
            table.Columns.Add("支付渠道", typeof(string));
            table.Columns.Add("支付金额", typeof(string));
            table.Columns.Add("退款单号", typeof(string));
            table.Columns.Add("退款金额", typeof(string));
            table.Columns.Add("退款原因", typeof(string));
            table.Columns.Add("退款失败原因", typeof(string));
            table.Columns.Add("商家账号", typeof(string));
            table.Columns.Add("应用类型", typeof(string));
            table.Columns.Add("付款人手机号", typeof(string));
            table.Columns.Add("处理成功", typeof(string));
            table.Columns.Add("买家账号", typeof(string));
            table.Columns.Add("退款流水号", typeof(string));
            table.Columns.Add("退款渠道", typeof(string));
            table.Columns.Add("退款账号", typeof(string));
            table.Columns.Add("处理时间", typeof(string));
            table.Columns.Add("备注", typeof(string));
            foreach (var order in list)
            {
                var account = accounts.FirstOrDefault(a => a.ID == order.PayTarget);
                var row = table.NewRow();
                row["退款单号"] = order.Id;
                row["第三方支付单号"] = order.TransactionId;
                row["退款金额"] = $"{order.RefundAmount}元";
                row["支付单号"] = order.OrderNo;
                row["支付金额"] = $"{order.OrderAmount}元";
                row["支付渠道"] = payChannelInfoList.FirstOrDefault(l => l.EnumValue == order.Channel)?.DetailName;
                row["商家账号"] = order.SellerId;
                row["应用类型"] = account?.Name ?? "";
                row["付款人手机号"] = order.UserPhone;
                row["退款原因"] = order.RefundReson;
                row["退款失败原因"] = order.RefundFailDes;
                row["处理成功"] = "Y";
                row["退款流水号"] = "";
                row["退款渠道"] = "";
                row["退款账号"] = "";
                row["处理时间"] = "";
                row["备注"] = "";
                row["支付账号"] = order.ReciveThirdId;
                row["买家账号"] = "";
                table.Rows.Add(row);
            }
            return table;

        }



        #endregion 

        #region 公用方法

        /// <summary>
        /// 判断文件是否已经生成
        /// </summary>
        /// <returns></returns>
        private bool IsFileExits()
        {
            return System.IO.Directory.Exists(TempPath) && System.IO.Directory.GetFiles(TempPath, "*.xls").Length > 0;
        }

        /// <summary>
        /// 删除文件夹
        /// </summary>
        /// <param name="dir"></param>
        private void DeleteFolder(string dir)
        {
            if (Directory.Exists(dir)) //如果存在这个文件夹删除之 
            {
                foreach (string d in Directory.GetFileSystemEntries(dir))
                {
                    if (System.IO.File.Exists(d))
                        System.IO.File.Delete(d); //直接删除其中的文件                        
                    else
                        DeleteFolder(d); //递归删除子文件夹 
                }
                Directory.Delete(dir, true); //删除已空文件夹                 
            }
        }

        /// <summary>
        /// 修改任务状态以及描述
        /// </summary>
        /// <param name="id"></param>
        /// <param name="status"></param>
        /// <param name="desc"></param>
        /// <returns></returns>
        private async Task ModifyTask(long id, Enum.ExportTaskStatus status, string desc)
        {
            UpdateDefinitionBuilder<ExportTask> Update = new UpdateDefinitionBuilder<ExportTask>();
            if (!string.IsNullOrEmpty(desc))
            {
                var update = Update.Set(x => x.Status, status).Set(x => x.Desc, desc);
                await _exportRepo.FindOneAndUpdateAsync(filterExp: x => x.ID == id, update: update);
            }
            else
            {
                var update = Update.Set(x => x.Status, status);
                await _exportRepo.FindOneAndUpdateAsync(filterExp: x => x.ID == id, update: update);
            }
        }

        /// <summary>
        /// 成功
        /// </summary>
        /// <param name="id"></param>
        /// <param name="downloadUrl"></param>
        /// <param name="desc"></param>
        /// <returns></returns>
        private async Task Success(long id, string downloadUrl, string desc)
        {
            UpdateDefinitionBuilder<ExportTask> Update = new UpdateDefinitionBuilder<ExportTask>();
            var update = Update.Set(x => x.Status, ExportTaskStatus.ExportSuccess).Set(x => x.Desc, desc).Set(nameof(ExportTask.DownloadUrl), downloadUrl).Set(nameof(ExportTask.ExportInTime), DateTime.Now);

            await _exportRepo.FindOneAndUpdateAsync(filterExp: x => x.ID == id, update: update);
        }

        /// <summary>
        /// 判断该任务是否已经执行
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        private async Task<bool> CheckExportIn(long id)
        {
            var entity = await _exportRepo.GetAsync(id: id);
            if (entity != null && entity.Status == Enum.ExportTaskStatus.Queue)
            {
                return false;
            }
            else
            {
                return true;
            }
        }

        #endregion



        #region 支付合单
        /// <summary>
        /// 支付合单导出
        /// </summary>
        /// <param name="item"></param>
        /// <returns></returns>
        private async Task DownLoadCombineOrder(ExportTask item, List<PayChannelInfo> payChannelInfoList)
        {
            SearchCombineOrderModel entity = JsonConvert.DeserializeObject<SearchCombineOrderModel>(item.FilterExp);
            //查询记录条数
            long count = await _combineOrderRep.CountAsync(entity);
            if (count == 0)
            {
                await ModifyTask(id: item.ID, status: Enum.ExportTaskStatus.Failure, desc: "当前查询条件下无任何数据");
                return;
            }
            //判断数据是否超过啦上限
            if (count > ConfigHelper.MaxExportCount)
            {
                var itemDesc = "当前查询条件下得到的数据数量为：[" + count + "],已经超出导出数据最大值上限!";
                await ModifyTask(id: item.ID, status: Enum.ExportTaskStatus.Failure, desc: itemDesc);
                return;
            }
            //取得获取数据的次数
            int PageSize = Convert.ToInt32(Math.Ceiling(Convert.ToDouble(count) / Convert.ToDouble(ConfigHelper.SingleQueryCount)));
            string fileName = string.Empty;
            #region 生成Excel
            try
            {
                for (int i = 0; i < PageSize; i++)
                {
                    var combineOrderList = await _combineOrderRep.GetPage(entity, ConfigHelper.SingleQueryCount, i + 1);//predicate: joinExp, sort: x => x.Id, isPage: true, pageIndex: i, pageSize: ConfigHelper.SingleQueryCount);
                    if (combineOrderList == null || !combineOrderList.Any())
                    {
                        var itemDesc = "当前查询条件下无任何数据";
                        await ModifyTask(id: item.ID, status: Enum.ExportTaskStatus.Failure, desc: itemDesc);
                        break;
                    }
                    List<AppAccount> appCountList = new List<AppAccount>();
                    List<int> appCountIDList = combineOrderList.Select(o => o.PayTarget).ToList();
                    if (appCountIDList.Count > 0)
                    {
                        appCountList = await _appCountRep.GetListAsync(x => appCountIDList.Contains(x.ID));
                    }
                    //Excel文件名称
                    fileName = DateTime.Now.ToString("yyyyMMddHHmmss") + "-[" + i + "].xls";
                    var dataTable = DownLoadCombineOrderDataTable(combineOrderList.ToList(), appCountList, payChannelInfoList);
                    //导出Excel
                    Mc.Web.Util.ExcelHelper.ExportExcel(dataTable, TempPath, fileName);

                    fileName = string.Empty;
                }
                if (!IsFileExits())
                {
                    var itemDesc = "生成失败，异常原因：【服务器异常】";
                    await ModifyTask(id: item.ID, status: Enum.ExportTaskStatus.Failure, desc: itemDesc);
                    return;
                }
                //对生成的Excel进行压缩，并取得压缩后的文件名称
                string errStr = "";
                var _fileName = DateTime.Now.ToString("yyyyMMddHHmmss");
                if (!System.IO.Directory.Exists(SaveAbsolutePath))
                {
                    Directory.CreateDirectory(SaveAbsolutePath);
                }
                bool issure = Mc.PayCenter.Util.UnZipUtil.CreateUnZipFile(TempPath, SaveAbsolutePath + _fileName, UnZipFilePostfix, out errStr, "");
                if (!issure)
                {
                    _log.Error($"压缩文件出错：{errStr}");
                    var itemDesc = "压缩文件出错";
                    await ModifyTask(id: item.ID, status: Enum.ExportTaskStatus.Failure, desc: itemDesc);
                    return;
                }
                //删除临时导出目录
                DeleteFolder(TempPath);

                //上传文件至Upload3站点
                var uploadResult = Mc.MultiMedia.Upload.Client.Core.PubUtil.UpLoadFile(ExportConst.Site_Upload, "PayCenter", SaveAbsolutePath + _fileName + UnZipFilePostfix);

                if (string.IsNullOrEmpty(uploadResult.Item1))
                {
                    var ossFileName = "支付合单_" + DateTime.Now.ToString("yyyyMMddHHmmss") + UnZipFilePostfix;
                    ////修改导出状态
                    var _downLoadUrl = uploadResult.Item2 + "?alias=" + System.Web.HttpUtility.UrlEncode(ossFileName);
                    await Success(id: item.ID, downloadUrl: _downLoadUrl, desc: "导出成功");
                }
                else
                {
                    _log.Error($"文件上传OSS失败：{uploadResult.Item1}");
                    throw new Exception("文件上传OSS失败");
                }
            }
            catch (Exception ex)
            {
                _log.Error(ex);
                try
                {
                    var itemDesc = ex.Message;
                    await ModifyTask(id: item.ID, status: Enum.ExportTaskStatus.Failure, desc: itemDesc);
                    return;
                }
                catch
                {
                    //igrone
                }
            }
            #endregion

        }
        /// <summary>
        /// 生成数据table
        /// </summary>
        /// <param name="combineOrderList">支付合单实体</param>
        /// <param name="acountList">应用类型集合</param>
        /// <returns></returns>
        private DataTable DownLoadCombineOrderDataTable(List<CombinePaymentOrder> combineOrderList, List<AppAccount> acountList, List<PayChannelInfo> payChannelInfoList)
        {
            DataTable table = new DataTable();
            table.Columns.Add("支付合单号", typeof(string));
            table.Columns.Add("订单号", typeof(string));
            table.Columns.Add("支付渠道", typeof(string));
            table.Columns.Add("应用类型", typeof(string));
            table.Columns.Add("支付状态", typeof(string));
            table.Columns.Add("支付金额", typeof(string));
            table.Columns.Add("跳转页面", typeof(string));
            table.Columns.Add("支付时间", typeof(string));
            foreach (var item in combineOrderList)
            {
                var acountName = "";
                if (acountList != null && acountList.Count > 0)
                {
                    var accountEn = acountList.Find(x => x.ID == item.PayTarget);
                    if (accountEn != null)
                    {
                        acountName = accountEn.Name;
                    }
                }
                DataRow row = table.NewRow();
                row["支付合单号"] = item.Id;
                row["订单号"] = item.CombineOrderNo;
                row["支付渠道"] = payChannelInfoList.FirstOrDefault(l => l.EnumValue == item.Channel)?.DetailName;
                row["应用类型"] = acountName;
                row["支付状态"] = item.PayState.Description();
                row["支付金额"] = item.TotalAmount;
                row["跳转页面"] = item.ReturnUrl;
                row["支付时间"] = item.PaymentTime == DateTime.MinValue ? "" : item.PaymentTime.ToString("yyyy-MM-dd HH:mm:ss");
                table.Rows.Add(row);
            }
            return table;

        }

        #endregion

        #region 补差订单导出

        /// <summary>
        /// 补差订单导出
        /// </summary>
        /// <param name="item"></param>
        /// <returns></returns>
        private async Task DownloadSubsidyOrder(ExportTask item)
        {
            SearchSubsidyOrderModel entity = JsonConvert.DeserializeObject<SearchSubsidyOrderModel>(item.FilterExp);
            //查询记录条数
            SubsidyOrder condition = new SubsidyOrder()
            {
                ID = entity.SubsidyId,
                SubsidyOrderNo = entity.SubsidyOrderNo,
                PayOrderId = entity.PayOrderId,
                SubMchId = entity.MchId,
                MallId = entity.MallId
            };
            long count = await subsidyOrderRepository.GetTotalCount(condition, entity.Status, entity.StartCreateTime, entity.EndCreateTime);
            if (count == 0)
            {
                await ModifyTask(id: item.ID, status: Enum.ExportTaskStatus.Failure, desc: "当前查询条件下无任何数据");
                return;
            }
            //判断数据是否超过啦上限
            if (count > ConfigHelper.MaxExportCount)
            {
                var itemDesc = "当前查询条件下得到的数据数量为：[" + count + "],已经超出导出数据最大值上限!";
                await ModifyTask(id: item.ID, status: Enum.ExportTaskStatus.Failure, desc: itemDesc);
                return;
            }
            //取得获取数据的次数
            int PageSize = Convert.ToInt32(Math.Ceiling(Convert.ToDouble(count) / Convert.ToDouble(ConfigHelper.SingleQueryCount)));
            string fileName = string.Empty;
            #region 生成Excel
            try
            {
                for (int i = 0; i < PageSize; i++)
                {
                    var subsidyOrderList = await subsidyOrderRepository.GetPage(condition, i + 1, ConfigHelper.SingleQueryCount, entity.Status, entity.StartCreateTime, entity.EndCreateTime);
                    if (subsidyOrderList == null || !subsidyOrderList.Any())
                    {
                        var itemDesc = "当前查询条件下无任何数据";
                        await ModifyTask(id: item.ID, status: Enum.ExportTaskStatus.Failure, desc: itemDesc);
                        break;
                    }

                    List<PayOrderExtend> orederExtends = new List<PayOrderExtend>();
                    //获取所有的去重orderIds
                    List<string> orderIds = subsidyOrderList.Select(o => o.PayOrderId).Distinct().ToList();
                    if (orderIds != null && orderIds.Count > 0)
                    {
                        //本次执行长度
                        int currentIndexLength = Convert.ToInt32(Math.Ceiling(Convert.ToDouble(orderIds.Count) / Convert.ToDouble(QueryLimit)));

                        for (int index = 1; index <= currentIndexLength; index++)
                        {
                            var indexOrderIds = orderIds.Skip(QueryLimit * (index - 1)).Take(QueryLimit).ToList();
                            if (indexOrderIds != null && indexOrderIds.Count > 0)
                            {
                                var currentOrederExtends = await _payOrderExtendRep.GetByIds(indexOrderIds);
                                if (currentOrederExtends != null && currentOrederExtends.Count > 0)
                                {
                                    orederExtends.AddRange(currentOrederExtends);
                                }
                            }
                        }
                    }

                    //Excel文件名称
                    fileName = DateTime.Now.ToString("yyyyMMddHHmmss") + "-[" + i + "].xls";
                    var dataTable = MakeSubsidyOrderTable(subsidyOrderList.ToList(), orederExtends);
                    //导出Excel
                    Mc.Web.Util.ExcelHelper.ExportExcel(dataTable, TempPath, fileName);

                    fileName = string.Empty;
                }
                if (!IsFileExits())
                {
                    var itemDesc = "生成失败，异常原因：【服务器异常】";
                    await ModifyTask(id: item.ID, status: Enum.ExportTaskStatus.Failure, desc: itemDesc);
                    return;
                }
                //对生成的Excel进行压缩，并取得压缩后的文件名称
                string errStr = "";
                var _fileName = DateTime.Now.ToString("yyyyMMddHHmmss");
                if (!System.IO.Directory.Exists(SaveAbsolutePath))
                {
                    Directory.CreateDirectory(SaveAbsolutePath);
                }
                bool issure = Mc.PayCenter.Util.UnZipUtil.CreateUnZipFile(TempPath, SaveAbsolutePath + _fileName, UnZipFilePostfix, out errStr, "");
                if (!issure)
                {
                    _log.Error($"压缩文件出错：{errStr}");
                    var itemDesc = "压缩文件出错";
                    await ModifyTask(id: item.ID, status: Enum.ExportTaskStatus.Failure, desc: itemDesc);
                    return;
                }
                //删除临时导出目录
                DeleteFolder(TempPath);

                //上传文件至Upload3站点
                var uploadResult = Mc.MultiMedia.Upload.Client.Core.PubUtil.UpLoadFile(ExportConst.Site_Upload, "PayCenter", SaveAbsolutePath + _fileName + UnZipFilePostfix);

                if (string.IsNullOrEmpty(uploadResult.Item1))
                {
                    var ossFileName = "补差订单_" + DateTime.Now.ToString("yyyyMMddHHmmss") + UnZipFilePostfix;
                    ////修改导出状态
                    var _downLoadUrl = uploadResult.Item2 + "?alias=" + System.Web.HttpUtility.UrlEncode(ossFileName);
                    await Success(id: item.ID, downloadUrl: _downLoadUrl, desc: "导出成功");
                }
                else
                {
                    _log.Error($"文件上传OSS失败：{uploadResult.Item1}");
                    throw new Exception("文件上传OSS失败");
                }
            }
            catch (Exception ex)
            {
                _log.Error(ex);
                try
                {
                    var itemDesc = ex.Message;
                    await ModifyTask(id: item.ID, status: Enum.ExportTaskStatus.Failure, desc: itemDesc);
                    return;
                }
                catch
                {
                    //igrone
                }
            }
            #endregion

        }


        /// <summary>
        /// 生成数据table
        /// </summary>
        /// <param name="payMentOrderList">支付单实体</param>
        /// <param name="acountList">应用类型集合</param>
        /// <returns></returns>
        private DataTable MakeSubsidyOrderTable(List<SubsidyOrder> subsidyOrders, List<PayOrderExtend> payOrderExtendlist)
        {
            DataTable table = new DataTable();
            table.Columns.Add("支付中心补差订单号", typeof(string));
            table.Columns.Add("支付渠道补差订单号", typeof(string));
            table.Columns.Add("所属支付订单号", typeof(string));
            table.Columns.Add("补差方商户号", typeof(string));
            table.Columns.Add("补差金额(元)", typeof(string));
            table.Columns.Add("可退补差金额(元)", typeof(string));
            table.Columns.Add("创建时间", typeof(string));
            table.Columns.Add("补差时间", typeof(string));
            table.Columns.Add("补差状态", typeof(string));


            foreach (var subsidyOrder in subsidyOrders)
            {
                PayOrderExtend orderExt = new PayOrderExtend();
                if (payOrderExtendlist != null && payOrderExtendlist.Count > 0)
                {
                    orderExt = payOrderExtendlist.Find(x => x.ID == subsidyOrder.PayOrderId);
                }
                DataRow row = table.NewRow();
                row["支付中心补差订单号"] = subsidyOrder.ID;
                row["支付渠道补差订单号"] = subsidyOrder.SubsidyOrderNo ?? "";
                row["所属支付订单号"] = subsidyOrder.PayOrderId;
                row["补差方商户号"] = subsidyOrder.SPMchNo;
                row["补差金额(元)"] = subsidyOrder.Amount / 100.0;
                row["可退补差金额(元)"] = orderExt.SubsidyExtend != null ? orderExt.SubsidyExtend.SubsidyReturnableAmonut / 100.0 : 0;
                row["补差时间"] = subsidyOrder.CreateTime.ToString("yyyy-MM-dd HH:mm:ss");
                row["补差时间"] = subsidyOrder.UpdateTime.ToString("yyyy-MM-dd HH:mm:ss");
                var subsidyState = "补差失败";
                if (subsidyOrder.SharingChannel == PayChannel.AllInSharing)
                {
                    subsidyState = "待补差";
                    if (subsidyOrder.SubsidyCombineStatus == SubsidyCombineStatus.Subsiding)
                    {
                        subsidyState = "补差中";
                    }
                    else if (subsidyOrder.SubsidyCombineStatus == SubsidyCombineStatus.SubsidyFail)
                    {
                        subsidyState = "补差失败";
                    }
                    else if (subsidyOrder.SubsidyCombineStatus == SubsidyCombineStatus.SubsidySucces)
                    {
                        subsidyState = "补差成功";
                    }
                }
                else
                {
                    var channelSubsidyState = (int)subsidyOrder.PayChannelSubsidy.SubsidiesStatus;
                    var settlementState = (int)subsidyOrder.SettlementSubsidy.SubsidyDataStatus;
                    if (settlementState == 6 || channelSubsidyState > 1)
                    {
                        subsidyState = "补差失败";
                    }
                    else if (settlementState == 4 && channelSubsidyState == 1)
                    {
                        subsidyState = "补差成功";
                    }
                    //补差中
                    else
                    {
                        subsidyState = "补差中";
                    }
                }
                row["补差状态"] = subsidyState;
                table.Rows.Add(row);
            }
            return table;
        }
        #endregion



        #region 分账单导出

        /// <summary>
        /// 补差订单导出
        /// </summary>
        /// <param name="item"></param>
        /// <returns></returns>
        private async Task DownloadShareOrder(ExportTask item, List<PayChannelInfo> payChannelInfoList)
        {
            SearchShareOrderModel entity = JsonConvert.DeserializeObject<SearchShareOrderModel>(item.FilterExp);
            //查询记录条数
            SharingProfitOrder condition = new SharingProfitOrder()
            {
                MallId = entity.MallId,
                ID = entity.ShareOrderId,
                ChannelOrderId = entity.ChannelShareOrderId,
                PayOrderId = entity.PayOrderId,
                TransactionId = entity.TransactionId,
                MchNo = entity.MchNo,
                MerchantName = entity.MchName,
                ShareStatus = entity.Status,
                Channel = entity.Channel == (int)PayChannel.AllInSharing ? (int)PayChannel.None : entity.Channel,
                SharingChannel = entity.Channel == (int)PayChannel.AllInSharing ? PayChannel.AllInSharing : PayChannel.None,
                AccountType = entity.AccountType,
                ShareType = entity.ShareType
            };
            long count = await _sharingProfitOrderRepository.GetTotalCount(condition);
            if (count == 0)
            {
                await ModifyTask(id: item.ID, status: Enum.ExportTaskStatus.Failure, desc: "当前查询条件下无任何数据");
                return;
            }
            //判断数据是否超过啦上限
            if (count > ConfigHelper.MaxExportCount)
            {
                var itemDesc = "当前查询条件下得到的数据数量为：[" + count + "],已经超出导出数据最大值上限!";
                await ModifyTask(id: item.ID, status: Enum.ExportTaskStatus.Failure, desc: itemDesc);
                return;
            }
            //取得获取数据的次数
            int PageSize = Convert.ToInt32(Math.Ceiling(Convert.ToDouble(count) / Convert.ToDouble(ConfigHelper.SingleQueryCount)));
            string fileName = string.Empty;
            #region 生成Excel
            try
            {
                for (int i = 0; i < PageSize; i++)
                {
                    var shareOrderList = await _sharingProfitOrderRepository.GetPage(condition, i + 1, ConfigHelper.SingleQueryCount);
                    if (shareOrderList == null || !shareOrderList.Any())
                    {
                        var itemDesc = "当前查询条件下无任何数据";
                        await ModifyTask(id: item.ID, status: Enum.ExportTaskStatus.Failure, desc: itemDesc);
                        break;
                    }


                    //Excel文件名称
                    fileName = DateTime.Now.ToString("yyyyMMddHHmmss") + "-[" + i + "].xls";
                    var dataTable = MakeShareOrderTable(shareOrderList.ToList(), payChannelInfoList);
                    //导出Excel
                    Mc.Web.Util.ExcelHelper.ExportExcel(dataTable, TempPath, fileName);

                    fileName = string.Empty;
                }
                if (!IsFileExits())
                {
                    var itemDesc = "生成失败，异常原因：【服务器异常】";
                    await ModifyTask(id: item.ID, status: Enum.ExportTaskStatus.Failure, desc: itemDesc);
                    return;
                }
                //对生成的Excel进行压缩，并取得压缩后的文件名称
                string errStr = "";
                var _fileName = DateTime.Now.ToString("yyyyMMddHHmmss");
                if (!System.IO.Directory.Exists(SaveAbsolutePath))
                {
                    Directory.CreateDirectory(SaveAbsolutePath);
                }
                bool issure = Mc.PayCenter.Util.UnZipUtil.CreateUnZipFile(TempPath, SaveAbsolutePath + _fileName, UnZipFilePostfix, out errStr, "");
                if (!issure)
                {
                    _log.Error($"压缩文件出错：{errStr}");
                    var itemDesc = "压缩文件出错";
                    await ModifyTask(id: item.ID, status: Enum.ExportTaskStatus.Failure, desc: itemDesc);
                    return;
                }
                //删除临时导出目录
                DeleteFolder(TempPath);

                //上传文件至Upload3站点
                var uploadResult = Mc.MultiMedia.Upload.Client.Core.PubUtil.UpLoadFile(ExportConst.Site_Upload, "PayCenter", SaveAbsolutePath + _fileName + UnZipFilePostfix);

                if (string.IsNullOrEmpty(uploadResult.Item1))
                {
                    var ossFileName = "分账订单_" + DateTime.Now.ToString("yyyyMMddHHmmss") + UnZipFilePostfix;
                    ////修改导出状态
                    var _downLoadUrl = uploadResult.Item2 + "?alias=" + System.Web.HttpUtility.UrlEncode(ossFileName);
                    await Success(id: item.ID, downloadUrl: _downLoadUrl, desc: "导出成功");
                }
                else
                {
                    _log.Error($"文件上传OSS失败：{uploadResult.Item1}");
                    throw new Exception("文件上传OSS失败");
                }
            }
            catch (Exception ex)
            {
                _log.Error(ex);
                try
                {
                    var itemDesc = ex.Message;
                    await ModifyTask(id: item.ID, status: Enum.ExportTaskStatus.Failure, desc: itemDesc);
                    return;
                }
                catch
                {
                    //igrone
                }
            }
            #endregion

        }


        /// <summary>
        /// 生成数据table
        /// </summary>
        /// <param name="payMentOrderList">支付单实体</param>
        /// <param name="acountList">应用类型集合</param>
        /// <returns></returns>
        private DataTable MakeShareOrderTable(List<SharingProfitOrder> shareOrders, List<PayChannelInfo> payChannelInfoList)
        {
            DataTable table = new DataTable();
            table.Columns.Add("支付中心分账单号", typeof(string));
            table.Columns.Add("分账成功流水单号", typeof(string));
            table.Columns.Add("业务分账单号", typeof(string));
            table.Columns.Add("分账渠道单号", typeof(string));
            table.Columns.Add("分账渠道明细单号", typeof(string));
            table.Columns.Add("分账渠道", typeof(string));
            table.Columns.Add("所属支付订单号", typeof(string));
            table.Columns.Add("所属支付渠道订单号", typeof(string));
            table.Columns.Add("分账类型", typeof(string));
            table.Columns.Add("分账收款方", typeof(string));
            table.Columns.Add("分账收款商户号", typeof(string));

            table.Columns.Add("分账金额(元)", typeof(string));
            table.Columns.Add("可退分账金额(元)", typeof(string));

            table.Columns.Add("分账状态", typeof(string));
            table.Columns.Add("分账完成时间", typeof(string));


            foreach (var shareOrder in shareOrders)
            {
                DataRow row = table.NewRow();
                row["支付中心分账单号"] = shareOrder.ID;
                row["分账成功流水单号"] = shareOrder.ShareStatus == SharingProfitStatus.Finished && !string.IsNullOrEmpty(shareOrder.ShareFlowId) ?
                    shareOrder.ShareFlowId : "";
                row["业务分账单号"] = shareOrder.ShareOrderNo ?? "";
                row["分账渠道单号"] = shareOrder.ChannelOrderId ?? "";
                row["分账渠道明细单号"] = shareOrder.DetailId ?? "";
                row["分账渠道"] = payChannelInfoList.FirstOrDefault(l => l.EnumValue == shareOrder.Channel)?.DetailName;
                if (shareOrder.SharingChannel == PayChannel.AllInSharing)
                {
                    row["分账渠道"] += "（通联）";
                }
                row["所属支付订单号"] = shareOrder.PayOrderId;
                row["所属支付渠道订单号"] = shareOrder.TransactionId;
                row["分账类型"] = shareOrder.ShareType.Description();

                row["分账收款方"] = shareOrder.AccountType == MerchantAccountType.Shop ? shareOrder.MerchantName : shareOrder.AccountType.Description();
                row["分账收款商户号"] = shareOrder.MchNo;

                row["分账金额(元)"] = shareOrder.Amount / 100.0;
                row["可退分账金额(元)"] = shareOrder.RefundableAmonut / 100.0;
                row["分账状态"] = shareOrder.ShareStatus.Description();
                row["分账完成时间"] = shareOrder.FinishTime.ToString("yyyy-MM-dd HH:mm:ss");
                table.Rows.Add(row);
            }
            return table;
        }
        #endregion


        #region 分账回退单导出

        /// <summary>
        /// 补差订单导出
        /// </summary>
        /// <param name="item"></param>
        /// <returns></returns>
        private async Task DownloadShareReturnOrder(ExportTask item, List<PayChannelInfo> payChannelInfoList)
        {
            SearchShareReturnModel searchModel = JsonConvert.DeserializeObject<SearchShareReturnModel>(item.FilterExp);
            //查询记录条数
            SharingProfitReturnOrder condition = new SharingProfitReturnOrder()
            {
                ID = searchModel.ShareReturnId,
                TransactionId = searchModel.TransactionId,
                PayOrderId = searchModel.PayOrderId,
                ReturnMchNo = searchModel.ReturnMchNo,
                MallId = searchModel.MallId,
                ReturnMerchantName = searchModel.ReturnMchName,
                PayRefundOrderId = searchModel.RefundOrderId,
                ShareOrderId = searchModel.ShareOrderId,
                ReturnStatus = searchModel.Status,
                Channel = searchModel.Channel,
                ReturnType = searchModel.ShareReturnType,
                AccountType = searchModel.AccountType
            };
            long count = await _sharingProfitReturnOrderRepository.GetTotalCount(condition);
            if (count == 0)
            {
                await ModifyTask(id: item.ID, status: Enum.ExportTaskStatus.Failure, desc: "当前查询条件下无任何数据");
                return;
            }
            //判断数据是否超过啦上限
            if (count > ConfigHelper.MaxExportCount)
            {
                var itemDesc = "当前查询条件下得到的数据数量为：[" + count + "],已经超出导出数据最大值上限!";
                await ModifyTask(id: item.ID, status: Enum.ExportTaskStatus.Failure, desc: itemDesc);
                return;
            }
            //取得获取数据的次数
            int PageSize = Convert.ToInt32(Math.Ceiling(Convert.ToDouble(count) / Convert.ToDouble(ConfigHelper.SingleQueryCount)));
            string fileName = string.Empty;
            #region 生成Excel
            try
            {
                for (int i = 0; i < PageSize; i++)
                {
                    var shareReturnOrderList = await _sharingProfitReturnOrderRepository.GetPage(condition, i + 1, ConfigHelper.SingleQueryCount);
                    if (shareReturnOrderList == null || !shareReturnOrderList.Any())
                    {
                        var itemDesc = "当前查询条件下无任何数据";
                        await ModifyTask(id: item.ID, status: Enum.ExportTaskStatus.Failure, desc: itemDesc);
                        break;
                    }

                    //Excel文件名称
                    fileName = DateTime.Now.ToString("yyyyMMddHHmmss") + "-[" + i + "].xls";
                    var dataTable = MakeShareReturnOrderTable(shareReturnOrderList.ToList(), payChannelInfoList);
                    //导出Excel
                    Mc.Web.Util.ExcelHelper.ExportExcel(dataTable, TempPath, fileName);

                    fileName = string.Empty;
                }
                if (!IsFileExits())
                {
                    var itemDesc = "生成失败，异常原因：【服务器异常】";
                    await ModifyTask(id: item.ID, status: Enum.ExportTaskStatus.Failure, desc: itemDesc);
                    return;
                }
                //对生成的Excel进行压缩，并取得压缩后的文件名称
                string errStr = "";
                var _fileName = DateTime.Now.ToString("yyyyMMddHHmmss");
                if (!System.IO.Directory.Exists(SaveAbsolutePath))
                {
                    Directory.CreateDirectory(SaveAbsolutePath);
                }
                bool issure = Mc.PayCenter.Util.UnZipUtil.CreateUnZipFile(TempPath, SaveAbsolutePath + _fileName, UnZipFilePostfix, out errStr, "");
                if (!issure)
                {
                    _log.Error($"压缩文件出错：{errStr}");
                    var itemDesc = "压缩文件出错";
                    await ModifyTask(id: item.ID, status: Enum.ExportTaskStatus.Failure, desc: itemDesc);
                    return;
                }
                //删除临时导出目录
                DeleteFolder(TempPath);

                //上传文件至Upload3站点
                var uploadResult = Mc.MultiMedia.Upload.Client.Core.PubUtil.UpLoadFile(ExportConst.Site_Upload, "PayCenter", SaveAbsolutePath + _fileName + UnZipFilePostfix);

                if (string.IsNullOrEmpty(uploadResult.Item1))
                {
                    var ossFileName = "分账回退订单_" + DateTime.Now.ToString("yyyyMMddHHmmss") + UnZipFilePostfix;
                    ////修改导出状态
                    var _downLoadUrl = uploadResult.Item2 + "?alias=" + System.Web.HttpUtility.UrlEncode(ossFileName);
                    await Success(id: item.ID, downloadUrl: _downLoadUrl, desc: "导出成功");
                }
                else
                {
                    _log.Error($"文件上传OSS失败：{uploadResult.Item1}");
                    throw new Exception("文件上传OSS失败");
                }
            }
            catch (Exception ex)
            {
                _log.Error(ex);
                try
                {
                    var itemDesc = ex.Message;
                    await ModifyTask(id: item.ID, status: Enum.ExportTaskStatus.Failure, desc: itemDesc);
                    return;
                }
                catch
                {
                    //igrone
                }
            }
            #endregion

        }


        /// <summary>
        /// 生成分账回退单数据table
        /// </summary>
        /// <param name="payMentOrderList">支付单实体</param>
        /// <param name="acountList">应用类型集合</param>
        /// <returns></returns>
        private DataTable MakeShareReturnOrderTable(List<SharingProfitReturnOrder> shareReturnOrders, List<PayChannelInfo> payChannelInfoList)
        {
            DataTable table = new DataTable();
            table.Columns.Add("支付中心分账单号", typeof(string));
            table.Columns.Add("支付中心分账退款单号", typeof(string));
            table.Columns.Add("所属支付中心退款单号", typeof(string));
            table.Columns.Add("分账渠道", typeof(string));

            table.Columns.Add("所属支付订单号", typeof(string));
            table.Columns.Add("所属支付渠道订单号", typeof(string));
            table.Columns.Add("分账退款类型", typeof(string));
            table.Columns.Add("分账退款方", typeof(string));
            table.Columns.Add("分账退款商户号", typeof(string));
            table.Columns.Add("退款金额(元)", typeof(string));
            table.Columns.Add("分账回退完成时间", typeof(string));
            table.Columns.Add("分账状态", typeof(string));

            foreach (var shareReturnOrder in shareReturnOrders)
            {
                DataRow row = table.NewRow();
                row["支付中心分账单号"] = shareReturnOrder.ShareOrderId;
                row["支付中心分账退款单号"] = shareReturnOrder.ID ?? "";
                row["所属支付中心退款单号"] = shareReturnOrder.PayRefundOrderId;

                row["分账渠道"] = payChannelInfoList.FirstOrDefault(l => l.EnumValue == shareReturnOrder.Channel)?.DetailName;
                row["所属支付订单号"] = shareReturnOrder.PayOrderId ?? "";
                row["所属支付渠道订单号"] = shareReturnOrder.TransactionId;

                row["分账退款类型"] = shareReturnOrder.ReturnType.Description();
                row["分账退款方"] = shareReturnOrder.AccountType == MerchantAccountType.Shop ? shareReturnOrder.ReturnMerchantName : shareReturnOrder.AccountType.Description();
                row["分账退款商户号"] = shareReturnOrder.ReturnMchNo;

                row["退款金额(元)"] = shareReturnOrder.ReturnAmount > 0 ? shareReturnOrder.ReturnAmount / 100.0 : 0;
                row["分账回退完成时间"] = shareReturnOrder.FinishTime.ToString("yyyy-MM-dd HH:mm:ss");
                row["分账状态"] = shareReturnOrder.ReturnStatus.Description();
                table.Rows.Add(row);
            }
            return table;
        }
        #endregion

        #region 进件工单导出


        private async Task DownloadApplyMentOrder(ExportTask item)
        {
            SearchApplyMentOrderModel model = JsonConvert.DeserializeObject<SearchApplyMentOrderModel>(item.FilterExp);
            //工单数量
            long count = 0;
            //导出文件前缀
            var ossFileName = "";
            //电商平台账号Id
            long platformAccountId = 0;

            if (model.Channel == ((int)ApplyCategories.WxBusiness).ToString())
            {
                ossFileName = "微信电商收付通工单_" + DateTime.Now.ToString("yyyyMMddHHmmss") + UnZipFilePostfix;

                var platformAccount = await _platformAccountRep.GetPlatformAccountByApplyCategory(0, model.MallId, ApplyCategories.WxBusiness);

                if (platformAccount != null && platformAccount.ID > 0 && (!platformAccount.BusinessType.HasValue || platformAccount.BusinessType == ApplyCategories.WxBusiness))
                {
                    platformAccountId = platformAccount.ID;
                }
                count = await _applyMentOrderRep.GetTotalCount(model.MallId, platformAccountId, model.ApplyMentOrderId, model.ShopName, model.ShopId, model.MchId, model.AccountType, model.WxMerchantState
                , model.OrgType, model.ApplyStartTime, model.ApplyEndTime, model.ApplyUserName, model.Channel, model.ShopAccountId);
            }
            else
            {
                ossFileName = "微信商圈收付通工单_" + DateTime.Now.ToString("yyyyMMddHHmmss") + UnZipFilePostfix;

                var platformAccount = await _platformAccountRep.GetPlatformAccountByApplyCategory(0, model.MallId, ApplyCategories.WxBusinessCircle);
                if (platformAccount != null && platformAccount.ID > 0 && platformAccount.BusinessType == ApplyCategories.WxBusinessCircle)
                {
                    platformAccountId = platformAccount.ID;
                }
                count = await _shopWxApplyMentOrderRep.GetTotalCount(model.MallId, platformAccountId, model.ApplyMentOrderId, model.ShopName, model.ShopId, model.MchId,
                             model.AccountType, model.WxMerchantState, model.OrgType, model.ApplyStartTime, model.ApplyEndTime, model.ApplyUserName, ApplyCategories.WxBusinessCircle, model.ShopAccountId);
            }
            if (count == 0)
            {
                await ModifyTask(id: item.ID, status: Enum.ExportTaskStatus.Failure, desc: "当前查询条件下无任何数据");
                return;
            }
            //判断数据是否超过啦上限
            if (count > ConfigHelper.MaxExportCount)
            {
                var itemDesc = "当前查询条件下得到的数据数量为：[" + count + "],已经超出导出数据最大值上限!";
                await ModifyTask(id: item.ID, status: Enum.ExportTaskStatus.Failure, desc: itemDesc);
                return;
            }
            //取得获取数据的次数
            int PageSize = Convert.ToInt32(Math.Ceiling(Convert.ToDouble(count) / Convert.ToDouble(ConfigHelper.SingleQueryCount)));
            string fileName = string.Empty;
            #region 生成Excel
            try
            {

                if (model.Channel == ((int)ApplyCategories.WxBusiness).ToString())
                {
                    for (int i = 0; i < PageSize; i++)
                    {
                        var wxApplyOrderList = await _applyMentOrderRep.GetPage(model.MallId, platformAccountId, model.ApplyMentOrderId, model.ShopName, model.ShopId, model.MchId, model.AccountType, model.WxMerchantState
                    , model.OrgType, model.ApplyStartTime, model.ApplyEndTime, model.ApplyUserName, model.Channel, model.ShopAccountId, i + 1, ConfigHelper.SingleQueryCount);
                        if (wxApplyOrderList == null || !wxApplyOrderList.Any())
                        {
                            var itemDesc = "当前查询条件下无任何数据";
                            await ModifyTask(id: item.ID, status: Enum.ExportTaskStatus.Failure, desc: itemDesc);
                            break;
                        }

                        //Excel文件名称
                        fileName = DateTime.Now.ToString("yyyyMMddHHmmss") + "-[" + i + "].xls";
                        //获取进件工单状态列表
                        var applyOrderStateList = await _shopApplyMentOrderStateRepo.GetByIds(wxApplyOrderList.Where(t => t.ApplyMentOrderId != null && t.ApplyMentOrderId != "").Select(p => p.ApplyMentOrderId).ToList());
                        var dataTable = MakeWxApplyMentOrderTable(wxApplyOrderList, applyOrderStateList);
                        //导出Excel
                        Mc.Web.Util.ExcelHelper.ExportExcel(dataTable, TempPath, fileName);

                        fileName = string.Empty;
                    }
                }
                else
                {
                    for (int i = 0; i < PageSize; i++)
                    {
                        var wxbcApplyOrderList = await _shopWxApplyMentOrderRep.GetWxCircleApplyOrderPage(model.MallId, platformAccountId, model.ApplyMentOrderId, model.ShopName, model.ShopId, model.MchId,
                            model.AccountType, model.WxMerchantState, model.OrgType, model.ApplyStartTime, model.ApplyEndTime, model.ApplyUserName, ApplyCategories.WxBusinessCircle, model.ShopAccountId, i + 1, ConfigHelper.SingleQueryCount);
                        if (wxbcApplyOrderList == null || !wxbcApplyOrderList.Any())
                        {
                            var itemDesc = "当前查询条件下无任何数据";
                            await ModifyTask(id: item.ID, status: Enum.ExportTaskStatus.Failure, desc: itemDesc);
                            break;
                        }
                        //Excel文件名称
                        fileName = DateTime.Now.ToString("yyyyMMddHHmmss") + "-[" + i + "].xls";
                        //获取进件工单状态列表
                        var applyOrderStateList = await _shopApplyMentOrderStateRepo.GetByIds(wxbcApplyOrderList.Where(t => t.ApplyMentOrderId != null && t.ApplyMentOrderId != "").Select(p => p.ApplyMentOrderId).ToList());
                        var dataTable = MakeWxbcApplyMentOrderTable(wxbcApplyOrderList, applyOrderStateList);
                        //导出Excel
                        Mc.Web.Util.ExcelHelper.ExportExcel(dataTable, TempPath, fileName);

                        fileName = string.Empty;
                    }
                }

                if (!IsFileExits())
                {
                    var itemDesc = "生成失败，异常原因：【服务器异常】";
                    await ModifyTask(id: item.ID, status: Enum.ExportTaskStatus.Failure, desc: itemDesc);
                    return;
                }
                //对生成的Excel进行压缩，并取得压缩后的文件名称
                string errStr = "";
                var _fileName = DateTime.Now.ToString("yyyyMMddHHmmss");
                if (!System.IO.Directory.Exists(SaveAbsolutePath))
                {
                    Directory.CreateDirectory(SaveAbsolutePath);
                }
                bool issure = Mc.PayCenter.Util.UnZipUtil.CreateUnZipFile(TempPath, SaveAbsolutePath + _fileName, UnZipFilePostfix, out errStr, "");
                if (!issure)
                {
                    _log.Error($"压缩文件出错：{errStr}");
                    var itemDesc = "压缩文件出错";
                    await ModifyTask(id: item.ID, status: Enum.ExportTaskStatus.Failure, desc: itemDesc);
                    return;
                }
                //删除临时导出目录
                DeleteFolder(TempPath);

                //上传文件至Upload3站点
                var uploadResult = Mc.MultiMedia.Upload.Client.Core.PubUtil.UpLoadFile(ExportConst.Site_Upload, "PayCenter", SaveAbsolutePath + _fileName + UnZipFilePostfix);

                if (string.IsNullOrEmpty(uploadResult.Item1))
                {
                    //修改导出状态
                    var _downLoadUrl = uploadResult.Item2 + "?alias=" + System.Web.HttpUtility.UrlEncode(ossFileName);
                    await Success(id: item.ID, downloadUrl: _downLoadUrl, desc: "导出成功");
                }
                else
                {
                    _log.Error($"文件上传OSS失败：{uploadResult.Item1}");
                    throw new Exception("文件上传OSS失败");
                }
            }
            catch (Exception ex)
            {
                _log.Error(ex);
                try
                {
                    var itemDesc = ex.Message;
                    await ModifyTask(id: item.ID, status: Enum.ExportTaskStatus.Failure, desc: itemDesc);
                    return;
                }
                catch
                {
                    //igrone
                }
            }
            #endregion

        }


        /// <summary>
        /// 生成电商收付通工单数据table
        /// </summary>
        /// <param name="payMentOrderList">支付单实体</param>
        /// <param name="acountList">应用类型集合</param>
        /// <returns></returns>
        private DataTable MakeWxApplyMentOrderTable(List<ShopApplyMentOrder> applyMentOrders, List<ShopApplyMentOrderState> applyMentOrderStateList)
        {
            DataTable table = new DataTable();
            table.Columns.Add("进件申请渠道", typeof(string));
            table.Columns.Add("进件单号", typeof(string));
            table.Columns.Add("渠道单号", typeof(string));
            table.Columns.Add("商户ID", typeof(string));

            table.Columns.Add("名称", typeof(string));
            table.Columns.Add("账号类型", typeof(string));
            table.Columns.Add("商户简称", typeof(string));
            table.Columns.Add("主体类型", typeof(string));
            table.Columns.Add("商户支付渠道号", typeof(string));
            table.Columns.Add("微信商户号状态", typeof(string));
            table.Columns.Add("进件提交时间", typeof(string));
            table.Columns.Add("申请人", typeof(string));
            table.Columns.Add("进件成功时间", typeof(string));
            table.Columns.Add("法人验证截止时间", typeof(string));
            table.Columns.Add("银行卡汇款截止时间", typeof(string));

            foreach (var applyMentOrder in applyMentOrders)
            {

                ShopApplyMentOrderState shopApplyMentOrderState = new ShopApplyMentOrderState();

                if (!string.IsNullOrEmpty(applyMentOrder.ApplyMentOrderId))
                {
                    shopApplyMentOrderState = applyMentOrderStateList.FirstOrDefault(l => l.ID == applyMentOrder.ApplyMentOrderId);
                }

                DataRow row = table.NewRow();
                row["进件申请渠道"] = applyMentOrder.Channel.Description();
                row["进件单号"] = applyMentOrder.ApplyMentOrderId ?? "";
                row["渠道单号"] = applyMentOrder.ChannelOrderId;

                row["商户ID"] = applyMentOrder.ShopID > 0 ? applyMentOrder.ShopID.ToString() : "--";
                row["名称"] = applyMentOrder.ShopName ?? "";
                row["账号类型"] = applyMentOrder.AccountType.Description();

                row["商户简称"] = applyMentOrder.ShopShortName;
                row["主体类型"] = applyMentOrder.OrganizationType.Description();
                row["商户支付渠道号"] = applyMentOrder.MchId;

                row["微信商户号状态"] = applyMentOrder.WxMerchantState.Description();
                row["进件提交时间"] = applyMentOrder.ApplyTime == DateTime.MinValue ? "" : applyMentOrder.ApplyTime.ToString("yyyy-MM-dd HH:mm:ss");
                row["申请人"] = applyMentOrder.ApplyUserName;
                row["进件成功时间"] = applyMentOrder.WxMerchantState != MerchantState.Finish || applyMentOrder.ApplySuccessTime == DateTime.MinValue ? "" : applyMentOrder.ApplySuccessTime.ToString("yyyy-MM-dd HH:mm:ss");

                if (applyMentOrder.WxMerchantState == MerchantState.AccountNeedVerify && shopApplyMentOrderState != null)
                {
                    row["法人验证截止时间"] = shopApplyMentOrderState.VerifyExpireTime != DateTime.MinValue ? shopApplyMentOrderState.VerifyExpireTime.ToString("yyyy-MM-dd HH:mm:ss") : "";
                    row["银行卡汇款截止时间"] = shopApplyMentOrderState.VerifyResult != null && !string.IsNullOrEmpty(shopApplyMentOrderState.VerifyResult.Deadline) ? shopApplyMentOrderState.VerifyResult.Deadline : "";
                }
                else
                {
                    row["法人验证截止时间"] = "";
                    row["银行卡汇款截止时间"] = "";
                }
                table.Rows.Add(row);
            }
            return table;
        }

        /// <summary>
        /// 生成微信商圈收付通进件工单表格
        /// </summary>
        /// <param name="applyMentOrders"></param>
        /// <returns></returns>
        private DataTable MakeWxbcApplyMentOrderTable(List<ShopWxApplyMentOrder> applyMentOrders, List<ShopApplyMentOrderState> applyMentOrderStateList)
        {
            DataTable table = new DataTable();
            table.Columns.Add("进件申请渠道", typeof(string));
            table.Columns.Add("进件单号", typeof(string));
            table.Columns.Add("渠道单号", typeof(string));
            table.Columns.Add("商户ID", typeof(string));

            table.Columns.Add("名称", typeof(string));
            table.Columns.Add("账号类型", typeof(string));
            table.Columns.Add("商户简称", typeof(string));
            table.Columns.Add("主体类型", typeof(string));
            table.Columns.Add("商户支付渠道号", typeof(string));
            table.Columns.Add("微信商户号状态", typeof(string));
            table.Columns.Add("进件提交时间", typeof(string));
            table.Columns.Add("申请人", typeof(string));
            table.Columns.Add("进件成功时间", typeof(string));
            table.Columns.Add("法人验证截止时间", typeof(string));
            table.Columns.Add("银行卡汇款截止时间", typeof(string));

            foreach (var applyMentOrder in applyMentOrders)
            {
                ShopApplyMentOrderState shopApplyMentOrderState = new ShopApplyMentOrderState();

                if (!string.IsNullOrEmpty(applyMentOrder.ApplyMentOrderId))
                {
                    shopApplyMentOrderState = applyMentOrderStateList.FirstOrDefault(l => l.ID == applyMentOrder.ApplyMentOrderId);
                }

                DataRow row = table.NewRow();
                row["进件申请渠道"] = applyMentOrder.ApplyCategories.Description();
                row["进件单号"] = applyMentOrder.ApplyMentOrderId ?? "";
                row["渠道单号"] = applyMentOrder.ChannelOrderId;

                row["商户ID"] = applyMentOrder.ShopId > 0 ? applyMentOrder.ShopId.ToString() : "--";
                row["名称"] = applyMentOrder.ShopName ?? "";
                row["账号类型"] = applyMentOrder.AccountType.Description();

                row["商户简称"] = applyMentOrder.ShopShortName;
                row["主体类型"] = applyMentOrder.OrganizationType.Description();
                row["商户支付渠道号"] = applyMentOrder.MchId;

                row["微信商户号状态"] = applyMentOrder.WxMerchantState.Description();
                row["进件提交时间"] = applyMentOrder.ApplyTime == DateTime.MinValue ? "" : applyMentOrder.ApplyTime.ToString("yyyy-MM-dd HH:mm:ss");
                row["申请人"] = applyMentOrder.ApplyUserName;
                row["进件成功时间"] = applyMentOrder.WxMerchantState != MerchantState.Finish || applyMentOrder.ApplySuccessTime == DateTime.MinValue ? "" : applyMentOrder.ApplySuccessTime.ToString("yyyy-MM-dd HH:mm:ss");

                if (applyMentOrder.WxMerchantState == MerchantState.AccountNeedVerify && shopApplyMentOrderState != null)
                {
                    row["法人验证截止时间"] = shopApplyMentOrderState.VerifyExpireTime != DateTime.MinValue ? shopApplyMentOrderState.VerifyExpireTime.ToString("yyyy-MM-dd HH:mm:ss") : "";
                    row["银行卡汇款截止时间"] = shopApplyMentOrderState.VerifyResult != null && !string.IsNullOrEmpty(shopApplyMentOrderState.VerifyResult.Deadline) ? shopApplyMentOrderState.VerifyResult.Deadline : "";
                }
                else
                {
                    row["法人验证截止时间"] = "";
                    row["银行卡汇款截止时间"] = "";
                }
                table.Rows.Add(row);
            }
            return table;
        }


        #endregion


        #region 资金出境单导出

        /// <summary>
        /// 资金出境单导出
        /// </summary>
        /// <param name="item"></param>
        /// <returns></returns>
        private async Task DownloadFundOverseaOrder(ExportTask item)
        {
            SearchFundOverseaModel model = JsonConvert.DeserializeObject<SearchFundOverseaModel>(item.FilterExp);

            FundOverseaPayOrder condition = new FundOverseaPayOrder()
            {
                MallId = model.MallId,
                PaymentOrderId = model.PaymentOrderId,
                TransactionId = model.TransactionId,
                FundOverseaRecordId = model.FundOverseaRecordId,
                FundOverseaOrderNo = model.FundOverseaOrderNo,
                ChannelFundOverseaId = model.ChannelFundOverseaId,
                ForeignCurrency = model.ForeignCurrency,
                MchNo = model.MchNo,
                ExchangeStartRateTime = model.ExchangeStartRateTime,
                ExchangeEndRateTime = model.ExchangeEndRateTime,
                ChargeMchNo = model.ChargeMchNo,
                ExpressInfo = new FundOverseaExpressInfo(),
                GoodsInfoList = new List<FundOverseaGoodsInfo>(),
                SellerInfo = new FundOverseaSellerInfo(),
                PayeeInfo = new FundOverseaPayeeInfo(),
                ID = model.ID,
            };

            condition.SellerInfo.OverseaBusinessName = model?.SellerInfo?.OverseaBusinessName;

            if (model.GoodsInfoList != null && model.GoodsInfoList.Count > 0 && !string.IsNullOrEmpty(model.GoodsInfoList.FirstOrDefault().GoodsName))
            {
                condition.GoodsInfoList.Add(new FundOverseaGoodsInfo()
                {
                    GoodsName = model.GoodsInfoList.FirstOrDefault().GoodsName
                });
            }

            if (!string.IsNullOrEmpty(model.ExpressInfo?.CourierNumber))
            {
                //物流信息
                condition.ExpressInfo.CourierNumber = model.ExpressInfo?.CourierNumber;
            }

            if (!string.IsNullOrEmpty(model.ExpressInfo?.ExpressCompanyName))
            {
                //物流信息
                condition.ExpressInfo.ExpressCompanyName = model.ExpressInfo?.ExpressCompanyName;
            }
            //收款人识别号
            if (!string.IsNullOrEmpty(model.PayeeInfo?.PayeeId))
            {
                //收款人识别号
                condition.PayeeInfo.PayeeId = model.PayeeInfo?.PayeeId;
            }
            //卖家信息，境外卖家经营主体名称
            if (!string.IsNullOrEmpty(model.SellerInfo?.OverseaBusinessName))
            {
                //收款人识别号
                condition.SellerInfo.OverseaBusinessName = model.SellerInfo?.OverseaBusinessName;
            }
            //查询记录条数
            long count = await _fundOverseaPayOrderRep.GetTotalCount(condition, model.QueryStatus);
            if (count == 0)
            {
                await ModifyTask(id: item.ID, status: Enum.ExportTaskStatus.Failure, desc: "当前查询条件下无任何数据");
                return;
            }
            //判断数据是否超过啦上限
            if (count > ConfigHelper.MaxExportCount)
            {
                var itemDesc = "当前查询条件下得到的数据数量为：[" + count + "],已经超出导出数据最大值上限!";
                await ModifyTask(id: item.ID, status: Enum.ExportTaskStatus.Failure, desc: itemDesc);
                return;
            }
            //取得获取数据的次数
            int PageSize = Convert.ToInt32(Math.Ceiling(Convert.ToDouble(count) / Convert.ToDouble(ConfigHelper.SingleQueryCount)));
            string fileName = string.Empty;
            #region 生成Excel
            try
            {
                for (int i = 0; i < PageSize; i++)
                {
                    var fundOverseaOrderList = await _fundOverseaPayOrderRep.GetPage(condition, model.QueryStatus, i + 1, ConfigHelper.SingleQueryCount);
                    if (fundOverseaOrderList == null || !fundOverseaOrderList.Any())
                    {
                        var itemDesc = "当前查询条件下无任何数据";
                        await ModifyTask(id: item.ID, status: Enum.ExportTaskStatus.Failure, desc: itemDesc);
                        break;
                    }
                    //获取订单扩展表
                    var orderIdList = fundOverseaOrderList.Select(p => p.PaymentOrderId).Distinct().ToList();
                    var orederExtendList = await _payOrderExtendRep.GetByIds(orderIdList);
                    //Excel文件名称
                    fileName = DateTime.Now.ToString("yyyyMMddHHmmss") + "-[" + i + "].xls";
                    var dataTable = MakeFundOverseaTable(fundOverseaOrderList.ToList(), orederExtendList);
                    //导出Excel
                    Mc.Web.Util.ExcelHelper.ExportExcel(dataTable, TempPath, fileName);

                    fileName = string.Empty;
                }
                if (!IsFileExits())
                {
                    var itemDesc = "生成失败，异常原因：【服务器异常】";
                    await ModifyTask(id: item.ID, status: Enum.ExportTaskStatus.Failure, desc: itemDesc);
                    return;
                }
                //对生成的Excel进行压缩，并取得压缩后的文件名称
                string errStr = "";
                var _fileName = DateTime.Now.ToString("yyyyMMddHHmmss");
                if (!System.IO.Directory.Exists(SaveAbsolutePath))
                {
                    Directory.CreateDirectory(SaveAbsolutePath);
                }
                bool issure = Mc.PayCenter.Util.UnZipUtil.CreateUnZipFile(TempPath, SaveAbsolutePath + _fileName, UnZipFilePostfix, out errStr, "");
                if (!issure)
                {
                    _log.Error($"压缩文件出错：{errStr}");
                    var itemDesc = "压缩文件出错";
                    await ModifyTask(id: item.ID, status: Enum.ExportTaskStatus.Failure, desc: itemDesc);
                    return;
                }
                //删除临时导出目录
                DeleteFolder(TempPath);

                //上传文件至Upload3站点
                var uploadResult = Mc.MultiMedia.Upload.Client.Core.PubUtil.UpLoadFile(ExportConst.Site_Upload, "PayCenter", SaveAbsolutePath + _fileName + UnZipFilePostfix);

                if (string.IsNullOrEmpty(uploadResult.Item1))
                {
                    var ossFileName = "资金出境单_" + DateTime.Now.ToString("yyyyMMddHHmmss") + UnZipFilePostfix;
                    ////修改导出状态
                    var _downLoadUrl = uploadResult.Item2 + "?alias=" + System.Web.HttpUtility.UrlEncode(ossFileName);
                    await Success(id: item.ID, downloadUrl: _downLoadUrl, desc: "导出成功");
                }
                else
                {
                    _log.Error($"文件上传OSS失败：{uploadResult.Item1}");
                    throw new Exception("文件上传OSS失败");
                }
            }
            catch (Exception ex)
            {
                _log.Error(ex);
                try
                {
                    var itemDesc = ex.Message;
                    await ModifyTask(id: item.ID, status: Enum.ExportTaskStatus.Failure, desc: itemDesc);
                    return;
                }
                catch
                {
                    //igrone
                }
            }
            #endregion

        }


        /// <summary>
        /// 生成资金出境单数据table
        /// </summary>
        /// <param name="payMentOrderList">支付单实体</param>
        /// <param name="acountList">应用类型集合</param>
        /// <returns></returns>
        private DataTable MakeFundOverseaTable(List<FundOverseaPayOrder> fundOverseaPayOrders, List<PayOrderExtend> payOrderExtendlist)
        {
            DataTable table = new DataTable();
            table.Columns.Add("支付中心出境单号", typeof(string));
            table.Columns.Add("支付中心订单号", typeof(string));
            table.Columns.Add("支付渠道订单号", typeof(string));
            table.Columns.Add("业务出境单号", typeof(string));
            table.Columns.Add("出境成功流水单号", typeof(string));
            table.Columns.Add("微信成功出境单号", typeof(string));

            table.Columns.Add("可出境金额（CNY）", typeof(string));
            table.Columns.Add("境外收款币种", typeof(string));
            table.Columns.Add("真实出境外币金额", typeof(string));
            table.Columns.Add("汇率", typeof(string));
            table.Columns.Add("手续费（CNY）", typeof(string));
            table.Columns.Add("手续费承担方", typeof(string));


            table.Columns.Add("购汇时间", typeof(string));
            table.Columns.Add("商品信息", typeof(string));
            table.Columns.Add("境内商户号", typeof(string));
            table.Columns.Add("卖家信息", typeof(string));
            table.Columns.Add("物流商", typeof(string));
            table.Columns.Add("物流单号", typeof(string));

            table.Columns.Add("收款人识别号", typeof(string));
            table.Columns.Add("出境状态", typeof(string));

            foreach (var fundOverseaOrder in fundOverseaPayOrders)
            {

                var orderExtend = new PayOrderExtend();
                if (payOrderExtendlist != null && payOrderExtendlist.Count > 0)
                {
                    orderExtend = payOrderExtendlist.Find(x => x.ID == fundOverseaOrder.PaymentOrderId);
                }

                DataRow row = table.NewRow();
                row["支付中心出境单号"] = fundOverseaOrder.ID;
                row["支付中心订单号"] = fundOverseaOrder.PaymentOrderId;
                row["支付渠道订单号"] = fundOverseaOrder.TransactionId ?? "";
                row["业务出境单号"] = fundOverseaOrder.FundOverseaOrderNo ?? "";


                row["出境成功流水单号"] = fundOverseaOrder?.ID;
                row["微信成功出境单号"] = fundOverseaOrder?.ChannelFundOverseaId;
                row["可出境金额（CNY）"] = fundOverseaOrder.OverseaAmount > 0 ? fundOverseaOrder.OverseaAmount / 100.0 : 0;

                row["境外收款币种"] = fundOverseaOrder.ForeignCurrency.Description();

                var foreignCurrencyFaceValue = PayCenter.Util.Const.CurrencyUnitConvertConst.GetCurrencyMaxFaceValue(fundOverseaOrder.ForeignAmount, fundOverseaOrder.ForeignCurrency);
                row["真实出境外币金额"] = foreignCurrencyFaceValue > 0 ? foreignCurrencyFaceValue.ToString() : "--";

                row["汇率"] = fundOverseaOrder.Rate > 0 ? "1:" + (fundOverseaOrder.Rate / 100000000.0) : "--";
                row["手续费（CNY）"] = fundOverseaOrder.Fee > 0 ? fundOverseaOrder.Fee / 100.0 : 0;
                row["手续费承担方"] = "";

                if (!string.IsNullOrEmpty(fundOverseaOrder.ChargeMchNo))
                {
                    row["手续费承担方"] = fundOverseaOrder.MchNo == fundOverseaOrder.ChargeMchNo ? fundOverseaOrder.ChargeMchNo : ChargeBearerType.Service.Description();
                }
                row["购汇时间"] = fundOverseaOrder.Status == FundOverseaOrderState.Success && fundOverseaOrder.ExchangeRateTime != null && fundOverseaOrder.ExchangeRateTime > DateTime.MinValue ? fundOverseaOrder.ExchangeRateTime.ToString("yyyy-MM-dd HH:mm:ss") : "";
                row["商品信息"] = fundOverseaOrder?.GoodsInfoList?.FirstOrDefault()?.GoodsName ?? "";
                row["境内商户号"] = fundOverseaOrder.MchNo;
                row["卖家信息"] = fundOverseaOrder?.SellerInfo?.OverseaBusinessName;
                row["物流商"] = fundOverseaOrder?.ExpressInfo?.ExpressCompanyName;
                row["物流单号"] = fundOverseaOrder?.ExpressInfo?.CourierNumber;
                row["收款人识别号"] = fundOverseaOrder?.PayeeInfo?.PayeeId;
                row["出境状态"] = GetFundOverseaOrderStatusDesc(fundOverseaOrder, orderExtend);
                table.Rows.Add(row);
            }
            return table;
        }



        /// <summary>
        /// 获取资金出境状态描述
        /// </summary>
        /// <param name="fundOverseaOrder"></param>
        /// <param name="orderExtend"></param>
        /// <returns></returns>
        private string GetFundOverseaOrderStatusDesc(FundOverseaPayOrder fundOverseaOrder, PayOrderExtend orderExtend)
        {
            string statusDesc = "";

            switch (fundOverseaOrder.Status)
            {
                case FundOverseaOrderState.NotApply:


                    bool isAllowEnterNextStep = true;

                    if (orderExtend != null && orderExtend.SharingExtend != null && (orderExtend.SharingExtend.NeedFreeze | orderExtend.SubsidyExtend.NeedSubsidy))
                    {
                        if (fundOverseaOrder.FinishSharingStatus != SharingStatus.FINISHED)
                        {
                            statusDesc = "待解冻";
                            isAllowEnterNextStep = false;
                        }
                    }

                    if (isAllowEnterNextStep)
                    {
                        if (fundOverseaOrder.RefundExpireTime > DateTime.Now)
                        {
                            statusDesc = "待超退款期限";
                        }
                        else
                        {
                            statusDesc = fundOverseaOrder.Status.Description();
                        }
                    }
                    break;
                case FundOverseaOrderState.Accept:
                case FundOverseaOrderState.Success:
                case FundOverseaOrderState.Fail:
                case FundOverseaOrderState.Apply:
                    statusDesc = fundOverseaOrder.Status.Description();
                    break;


            }
            return statusDesc;
        }
        #endregion

        #region 消费积分导出
        private async Task DownloadOfflineConsume(ExportTask item)
        {
            OrderListGetRequest request = JsonConvert.DeserializeObject<OrderListGetRequest>(item.FilterExp);
            //获取查询数据源配置
            string datasourceConfig = _configuration.GetValue<string>("PAY_CENTER_DORIS_SWITCH_STATE");
            //查询记录条数
            long count = 0;
            if (!string.IsNullOrEmpty(datasourceConfig) && datasourceConfig == "doris")
            {
                count = _offLineConsumeOrdeDorisrRep.CountConsumeOrder(request.MallId, request.ChannelMallId, request.UserId, request.ChannelUserId, request.ShopId, request.ChannelShopId, request.ShopName,
                       request.TradeNo, request.Status, request.PlatformType, request.ProductType, request.TradeStartTime, request.TradeEndTime,
                       request.CreateStartTime, request.CreateEndTime, request.CommitType);
            }
            else 
            {
                count = await _offLineConsumeOrderRep.CountConsumeOrder(request.MallId, request.ChannelMallId, request.UserId, request.ChannelUserId, request.ShopId, request.ChannelShopId, request.ShopName,
                       request.TradeNo, request.Status, request.PlatformType, request.ProductType, request.TradeStartTime, request.TradeEndTime,
                       request.CreateStartTime, request.CreateEndTime, request.CommitType);
            }
                 
            if (count == 0)
            {
                await ModifyTask(id: item.ID, status: Enum.ExportTaskStatus.Failure, desc: "当前查询条件下无任何数据");
                return;
            }
            //判断数据是否超过啦上限
            if (count > ConfigHelper.MaxExportCount)
            {
                var itemDesc = "当前查询条件下得到的数据数量为：[" + count + "],已经超出导出数据最大值上限!";
                await ModifyTask(id: item.ID, status: Enum.ExportTaskStatus.Failure, desc: itemDesc);
                return;
            }
            //取得获取数据的次数
            int PageSize = Convert.ToInt32(Math.Ceiling(Convert.ToDouble(count) / Convert.ToDouble(ConfigHelper.SingleQueryCount)));
            string fileName = string.Empty;
            #region 生成Excel
            try
            {
                for (int i = 0; i < PageSize; i++)
                {
                    List<OffLineConsumeOrder> offLineConsumeOrders = null;
                    if (!string.IsNullOrEmpty(datasourceConfig) && datasourceConfig == "doris")
                    {
                        offLineConsumeOrders = await _offLineConsumeOrdeDorisrRep.PageConsumeOrder(request.MallId, request.ChannelMallId, request.UserId, request.ChannelUserId, request.ShopId, request.ChannelShopId, request.ShopName,
                                               request.TradeNo, request.Status, request.PlatformType, request.ProductType, request.TradeStartTime, request.TradeEndTime,
                                               request.CreateStartTime, request.CreateEndTime, request.CommitType, ConfigHelper.SingleQueryCount, i+1);
                    }
                    else 
                    {
                        offLineConsumeOrders = await _offLineConsumeOrderRep.PageConsumeOrder(request.MallId, request.ChannelMallId, request.UserId, request.ChannelUserId, request.ShopId, request.ChannelShopId, request.ShopName,
                                               request.TradeNo, request.Status, request.PlatformType, request.ProductType, request.TradeStartTime, request.TradeEndTime,
                                               request.CreateStartTime, request.CreateEndTime, request.CommitType, ConfigHelper.SingleQueryCount, i+1);
                    }
                    if (offLineConsumeOrders == null || !offLineConsumeOrders.Any())
                    {
                        var itemDesc = "当前查询条件下无任何数据";
                        await ModifyTask(id: item.ID, status: Enum.ExportTaskStatus.Failure, desc: itemDesc);
                        break;
                    }
                    //获取消费退款积分表
                    var tradeNoList = offLineConsumeOrders.Select(x => x.TradeNo).Distinct().ToList();
                    var refundOrderList = await _offLineConsumeRefundOrderRep.GetListByTradeNoList(tradeNoList, request.MallId);
                    //Excel文件名称
                    fileName = DateTime.Now.ToString("yyyyMMddHHmmss") + "-[" + i + "].xls";
                    var dataTable = MakeOfflineConsumeTable(offLineConsumeOrders.ToList(), refundOrderList);
                    //导出Excel
                    Mc.Web.Util.ExcelHelper.ExportExcel(dataTable, TempPath, fileName);

                    fileName = string.Empty;
                }
                if (!IsFileExits())
                {
                    var itemDesc = "生成失败，异常原因：【服务器异常】";
                    await ModifyTask(id: item.ID, status: Enum.ExportTaskStatus.Failure, desc: itemDesc);
                    return;
                }
                //对生成的Excel进行压缩，并取得压缩后的文件名称
                string errStr = "";
                var _fileName = DateTime.Now.ToString("yyyyMMddHHmmss");
                if (!System.IO.Directory.Exists(SaveAbsolutePath))
                {
                    Directory.CreateDirectory(SaveAbsolutePath);
                }
                bool issure = Mc.PayCenter.Util.UnZipUtil.CreateUnZipFile(TempPath, SaveAbsolutePath + _fileName, UnZipFilePostfix, out errStr, "");
                if (!issure)
                {
                    _log.Error($"压缩文件出错：{errStr}");
                    var itemDesc = "压缩文件出错";
                    await ModifyTask(id: item.ID, status: Enum.ExportTaskStatus.Failure, desc: itemDesc);
                    return;
                }
                //删除临时导出目录
                DeleteFolder(TempPath);

                //上传文件至Upload3站点
                var uploadResult = Mc.MultiMedia.Upload.Client.Core.PubUtil.UpLoadFile(ExportConst.Site_Upload, "PayCenter", SaveAbsolutePath + _fileName + UnZipFilePostfix);

                if (string.IsNullOrEmpty(uploadResult.Item1))
                {
                    var ossFileName = "消费积分_" + DateTime.Now.ToString("yyyyMMddHHmmss") + UnZipFilePostfix;
                    ////修改导出状态
                    var _downLoadUrl = uploadResult.Item2 + "?alias=" + System.Web.HttpUtility.UrlEncode(ossFileName);
                    await Success(id: item.ID, downloadUrl: _downLoadUrl, desc: "导出成功");
                }
                else
                {
                    _log.Error($"文件上传OSS失败：{uploadResult.Item1}");
                    throw new Exception("文件上传OSS失败");
                }
            }
            catch (Exception ex)
            {
                _log.Error(ex);
                try
                {
                    var itemDesc = ex.Message;
                    await ModifyTask(id: item.ID, status: Enum.ExportTaskStatus.Failure, desc: itemDesc);
                    return;
                }
                catch
                {
                    //igrone
                }
            }
            #endregion
        }

        /// <summary>
        /// 生成消费积分单数据table
        /// </summary>
        /// <param name="offLineConsumeOrders">消费积分实体</param>
        /// <param name="refundOrderList">退款积分集合</param>
        /// <returns></returns>
        private DataTable MakeOfflineConsumeTable(List<OffLineConsumeOrder> offLineConsumeOrders, List<OffLineConsumeRefundOrder> refundOrderList)
        {
            DataTable table = new DataTable();
            table.Columns.Add("所属平台", typeof(string));
            table.Columns.Add("平台产品", typeof(string));
            table.Columns.Add("平台商场ID", typeof(string));
            table.Columns.Add("用户ID(平台)", typeof(string));
            table.Columns.Add("用户ID(商场)", typeof(string));
            table.Columns.Add("消费商户ID(平台)", typeof(string));
            table.Columns.Add("消费商户ID(商场)", typeof(string));
            table.Columns.Add("消费商户名称(商场)", typeof(string));
            table.Columns.Add("交易单号(平台)", typeof(string));
            table.Columns.Add("消费金额(元)", typeof(string));
            table.Columns.Add("退款金额合计(元)", typeof(string));
            table.Columns.Add("退款笔数(笔)", typeof(string));
            table.Columns.Add("是否为手动补录", typeof(string));

            table.Columns.Add("交易时间", typeof(string));
            table.Columns.Add("收到时间", typeof(string));
            table.Columns.Add("消费记录结果", typeof(string));
            table.Columns.Add("失败原因", typeof(string));
            foreach (var offLineConsumeOrder in offLineConsumeOrders)
            {
                DataRow row = table.NewRow();
                row["所属平台"] = offLineConsumeOrder.PlatformType.Description();
                row["平台产品"] = offLineConsumeOrder.ProductType.Description();
                row["平台商场ID"] = offLineConsumeOrder.ChannelMallId ?? "";
                row["用户ID(平台)"] = offLineConsumeOrder.ChannelUserId ?? "";
                row["用户ID(商场)"] = offLineConsumeOrder.UserId;

                row["消费商户ID(平台)"] = offLineConsumeOrder.ChannelShopId ?? "";
                row["消费商户ID(商场)"] = offLineConsumeOrder.ShopId;
                row["消费商户名称(商场)"] = offLineConsumeOrder.ShopName ?? "";

                if (offLineConsumeOrder.PayChannel == OffLinePayChannel.MeiTuanMall)
                {
                    row["交易单号(平台)"] = string.IsNullOrEmpty(offLineConsumeOrder.TradeNo) ? "" : $"{offLineConsumeOrder.ConsumeItemId}_{offLineConsumeOrder.TradeNo}";
                }
                else 
                {
                    row["交易单号(平台)"] = offLineConsumeOrder.TradeNo ?? "";
                }
                row["消费金额(元)"] = (offLineConsumeOrder.Amount * 0.01).ToString("0.00");

                var refundOrders = refundOrderList.Where(p => p.TradeNo == offLineConsumeOrder.TradeNo).ToList();
                if (refundOrders != null && refundOrders.Count > 0)
                {
                    var refundTotalAmount  = refundOrders.Where(o => o.Status == OffLineSyncStatus.Success).Sum(o => o.RefundAmount);
                    row["退款笔数(笔)"] = refundOrders.Count;
                    row["退款金额合计(元)"] = (-(refundTotalAmount * 0.01)).ToString("0.00");
                }

                if (offLineConsumeOrder.CommitType == OffLineCommitType.manual)
                {
                    row["是否为手动补录"] = "是";
                }
                else if (offLineConsumeOrder.CommitType == OffLineCommitType.Auto)
                {
                    row["是否为手动补录"] = "否";
                }
                else
                {
                    row["是否为手动补录"] = "--";
                }

                row["交易时间"] = offLineConsumeOrder.TradeTime.ToString("yyyy-MM-dd HH:mm:ss");
                row["收到时间"] = offLineConsumeOrder.CreateTime.ToString("yyyy-MM-dd HH:mm:ss");
                row["消费记录结果"] = offLineConsumeOrder.Status.Description();
                row["失败原因"] = offLineConsumeOrder.Status == OffLineSyncStatus.Failed && !string.IsNullOrEmpty(offLineConsumeOrder.FailReason) ? offLineConsumeOrder.FailReason : "--";
                table.Rows.Add(row);
            }
            return table;
        }
        #endregion
    }
}
