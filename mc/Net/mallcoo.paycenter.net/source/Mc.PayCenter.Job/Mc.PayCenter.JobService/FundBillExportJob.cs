using Mc.ClientUser.Enum;
using Mc.Mall.Code;
using Mc.PayCenter.Data;
using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Data.MongoRepositorys.Fund;
using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.Fund;
using Mc.PayCenter.Entity.PayChannels;
using Mc.PayCenter.Enum;
using Mc.PayCenter.IService;
using Mc.PayCenter.JobService.ExportProviders;
using Mc.PayCenter.Util;
using MongoDB.Bson.Serialization;
using MongoDB.Driver;
using Newtonsoft.Json;
using NPOI.POIFS.Properties;
using Quartz;
using System.Data;
using System.Text;

namespace Mc.PayCenter.JobService
{
    [DisallowConcurrentExecution]
    public class FundBillExportJob : DistributeJob
    {
        Log _log;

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

        /// <summary>
        /// 压缩文件名称
        /// </summary>
        private string YaSuoFileName = string.Empty;


        static bool _isExecuting = false;

        readonly IExportTaskRepository _exportRepo;//导出任务

        readonly IFundTradeBillRepository _tradeBillRep;
        readonly IShopAccountRepository _shopAccountRep;//商户账号
        readonly IFundDetailExportTaskRepository _fundDetailExportTaskRep;

        readonly IMerchantFundFlowBillRepository _merchantFlowBillRep;//商户资金账单
        protected readonly IShopPayAccountService _shopPayAccountService;
        readonly IJdAMerchantFundFlowBillRepository _jdaMerchantFlowBillRep;//聚合商户资金账单

        protected IJdaShopApplyMentOrderRepository _jdaApplyMentOrderRep;   //聚合进件工单
        private readonly IPayChannelRepository payChannelRepository;

        protected ISharingProfitOrderRepository _sharingProfitOrderRep;

        private readonly IShopMallPayChannelConfigRepository _mallShopPayChannelConfigRep;

        private readonly IAppAccountRepository _appAccountRep;

        private readonly ISubsidyOrderRepository _subsidyOrderRep;

        private readonly IPaymentOrderRepository _paymentOrderRep;

        //发送邮箱相关配置
        static readonly string serverHost = GlobalConfigContainerUtil.Instance().BillEmailServerHost;          //smtp.exmail.qq.com
        static readonly string mailAddressPwd = GlobalConfigContainerUtil.Instance().BillMailAddressPwd;       //Mmsend123.
        static readonly string mailAddress = GlobalConfigContainerUtil.Instance().BillMailAddress;             //Info@mallcoo.cn

        static readonly string senderId = GlobalConfigContainerUtil.Instance().EmailSenderId;

        //邮件服务客户端
        private readonly IEmailClientWrap _emailClientWrap;

        public FundBillExportJob()
        {
            var _services = GlobalAppContext.ServicesCollection;
            _exportRepo = ObjectFactory.GetInstance<IExportTaskRepository>(_services);
            _tradeBillRep = ObjectFactory.GetInstance<IFundTradeBillRepository>(_services);
            _shopAccountRep = ObjectFactory.GetInstance<IShopAccountRepository>(_services);

            _fundDetailExportTaskRep = ObjectFactory.GetInstance<IFundDetailExportTaskRepository>(_services);
            _merchantFlowBillRep = ObjectFactory.GetInstance<IMerchantFundFlowBillRepository>(_services);
            _log = new Log(nameof(FundBillExportJob));
            _shopPayAccountService = ObjectFactory.GetInstance<IShopPayAccountService>(_services);
            _jdaMerchantFlowBillRep = ObjectFactory.GetInstance<IJdAMerchantFundFlowBillRepository>(_services);

            _jdaApplyMentOrderRep = ObjectFactory.GetInstance<IJdaShopApplyMentOrderRepository>(_services);
            payChannelRepository = ObjectFactory.GetInstance<IPayChannelRepository>(_services);

            //分账单
            _sharingProfitOrderRep = ObjectFactory.GetInstance<ISharingProfitOrderRepository>(_services);
            //
            _mallShopPayChannelConfigRep = ObjectFactory.GetInstance<IShopMallPayChannelConfigRepository>(_services);

            _appAccountRep = ObjectFactory.GetInstance<IAppAccountRepository>(_services);
            _emailClientWrap = ObjectFactory.GetInstance<IEmailClientWrap>(_services);
            _subsidyOrderRep = ObjectFactory.GetInstance<ISubsidyOrderRepository>(_services);
            _paymentOrderRep = ObjectFactory.GetInstance<IPaymentOrderRepository>(_services);
        }

        public override async Task DistributeExecute(IJobExecutionContext context)
        {
            if (_isExecuting)
                return;
            _isExecuting = true;

            try
            {
                var list = await _fundDetailExportTaskRep.GetListAsync(x => x.Status == Enum.ExportAcquireStatus.Queue);
                var channelInfoList = await payChannelRepository.GetListAsync(null);
                if (list.Count > 0)
                {
                    foreach (var item in list)
                    {
                        #region 查询条件
                        //根据条件查询
                        if (item.ShopId <= 0 || item.TimeRangeType != ExportTimeRangeType.AllTime && (item.BeginTime == DateTime.MinValue || item.EndTime == DateTime.MinValue || item.BeginTime > item.EndTime))
                        {
                            await ModifyTask(id: item.ID, status: Enum.ExportAcquireStatus.Failure, desc: "没有查询条件");
                            continue;
                        }
                        //检查此任务是否已经执行过
                        if (await CheckExportIn(item.ID))
                        {
                            continue;
                        }
                        ///更改任务状态为导出中...
                        await ModifyTask(id: item.ID, status: Enum.ExportAcquireStatus.AcquireIn, desc: "");

                        DateTime dt = DateTime.Now;
                        SaveRelativePath = dt.Year + "/" + dt.Month + "/" + dt.Day + "/" + item.ShopId + "/";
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

                        switch (item.BillExportTaskType)
                        {
                            case Enum.BillExportTaskType.TradeBill:
                                #region  交易账单
                                await DownLoadFundTradeBill(item, channelInfoList);
                                #endregion
                                break;
                            case Enum.BillExportTaskType.MerchantFundFlowBill:
                                #region 商户资金账单
                                await DownLoadMerchantFundFlowBill(item, channelInfoList);
                                #endregion
                                break;

                            case Enum.BillExportTaskType.WbcCharge:
                                #region 手续费账单
                                await DownLoadWxbCircleChargeBill(item, channelInfoList);
                                #endregion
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



        #region 下载微信账单相关

        #region   交易账单

        /// <summary>
        /// 微信交易单
        /// </summary>
        /// <param name="item"></param>
        /// <returns></returns>
        private async Task DownLoadFundTradeBill(FundDetailExportTask task, List<PayChannelInfo> payChannelInfoList)
        {

            //获取支付账号
            var shopAccount = await _shopAccountRep.GetAccountByShopId(task.ShopId);
            if (shopAccount == null)
            {
                await ModifyTask(id: task.ID, status: Enum.ExportAcquireStatus.Failure, desc: ResponseCode.ShopAccountIsNotExist.Description());
                return;
            }

            string configId = $"{shopAccount.ID}_{(int)PayChannel.WxPayNew}";
            var wxShopPayAccount = await _shopPayAccountService.GetChannelPayAccountConfigById(configId);

            if (!string.IsNullOrEmpty(wxShopPayAccount.MchNum))
            {
                //查询记录条数
                long count = await _tradeBillRep.GetCountAsync(wxShopPayAccount.MchNum, task.BeginTime, task.EndTime);

                if (count == 0)
                {
                    await ModifyTask(id: task.ID, status: Enum.ExportAcquireStatus.Failure, desc: "当前查询条件下无任何数据");
                    return;
                }
                //判断数据是否超过啦上限
                if (count > ConfigHelper.MaxExportCount)
                {
                    var itemDesc = "当前查询条件下得到的数据数量为：[" + count + "],已经超出导出数据最大值上限!";
                    await ModifyTask(id: task.ID, status: Enum.ExportAcquireStatus.Failure, desc: itemDesc);
                    return;
                }
                //取得获取数据的次数
                int PageSize = Convert.ToInt32(Math.Ceiling(Convert.ToDouble(count) / Convert.ToDouble(ConfigHelper.SingleQueryCount)));
                string filePrefixName = "微信收付通" + task.BeginTime.ToString("yyyy-MM-dd") + "_" + task.EndTime.ToString("yyyy-MM-dd") + "交易明细";
                string fileName = string.Empty;
                #region 生成Excel
                try
                {
                    for (int i = 0; i < PageSize; i++)
                    {
                        var tradeList = await _tradeBillRep.GetBillPage(wxShopPayAccount.MchNum, task.BeginTime, task.EndTime, pageIndex: i + 1, pageSize: ConfigHelper.SingleQueryCount);
                        if (tradeList == null || tradeList.Count() == 0)
                        {
                            var itemDesc = "当前查询条件下无任何数据";
                            await ModifyTask(id: task.ID, status: Enum.ExportAcquireStatus.Failure, desc: itemDesc);
                            break;
                        }

                        fileName = filePrefixName + "-[" + i + "].xls";
                        var dataTable = DownLoadTradeBillDataTable(tradeList.ToList());
                        //导出Excel
                        Mc.Web.Util.ExcelHelper.ExportExcel(dataTable, TempPath, fileName);

                        fileName = string.Empty;
                    }
                    if (!IsFileXlsExits())
                    {
                        var itemDesc = "生成失败，异常原因：【服务器异常】";
                        await ModifyTask(id: task.ID, status: Enum.ExportAcquireStatus.Failure, desc: itemDesc);
                        return;
                    }
                    //对生成的Excel进行压缩，并取得压缩后的文件名称
                    string errStr = "";
                    var _fileName = DateTime.Now.ToString("yyyyMMddHHmmss");
                    if (!System.IO.Directory.Exists(SaveAbsolutePath))
                    {
                        Directory.CreateDirectory(SaveAbsolutePath);
                    }

                    string filePath = SaveAbsolutePath + _fileName;

                    bool issure = Mc.Web.Util.Zip.ZipFile(TempPath, filePath, out errStr, "");
                    if (!issure)
                    {
                        _log.Error($"压缩文件出错：{errStr}");
                        var itemDesc = "压缩文件出错";
                        await ModifyTask(id: task.ID, status: Enum.ExportAcquireStatus.Failure, desc: itemDesc);
                        return;
                    }
                    //删除临时导出目录
                    DeleteFolder(TempPath);
                    //修改导出状态
                    var _downLoadUrl = ConfigHelper.DownloadExportSiteUrl + SaveRelativePath + _fileName + ".zip";
                    //await Success(id: task.ID, downloadUrl: _downLoadUrl, desc: "导出成功");

                    //发送邮件
                    SendEmail(filePath + ".zip", task, count, payChannelInfoList, filePrefixName + ".zip");
                }
                catch (Exception ex)
                {
                    _log.Error(ex);
                    try
                    {
                        var itemDesc = ex.Message;
                        await ModifyTask(id: task.ID, status: Enum.ExportAcquireStatus.Failure, desc: itemDesc);
                        return;
                    }
                    catch
                    {
                        //igrone
                    }
                }
                #endregion

            }
        }

        /// <summary>
        /// 获取交易账单表格
        /// </summary>
        /// <param name="list"></param>
        /// <returns></returns>
        private DataTable DownLoadTradeBillDataTable(List<FundTradeBill> list)
        {
            DataTable table = new DataTable();
            #region 加载表格内容
            table.Columns.Add("交易时间", typeof(string));
            table.Columns.Add("公众账号ID", typeof(string));
            table.Columns.Add("商户号", typeof(string));
            table.Columns.Add("特约商户号", typeof(string));
            table.Columns.Add("设备号", typeof(string));
            table.Columns.Add("微信订单号", typeof(string));
            table.Columns.Add("商户订单号", typeof(string));
            table.Columns.Add("用户标识", typeof(string));
            table.Columns.Add("交易类型", typeof(string));
            table.Columns.Add("交易状态", typeof(string));
            table.Columns.Add("付款银行", typeof(string));
            table.Columns.Add("货币种类", typeof(string));
            table.Columns.Add("应结订单金额", typeof(string));
            table.Columns.Add("代金券金额", typeof(string));
            table.Columns.Add("微信退款单号", typeof(string));
            table.Columns.Add("商户退款单号", typeof(string));

            table.Columns.Add("退款金额", typeof(string));
            table.Columns.Add("充值券退款金额", typeof(string));
            table.Columns.Add("退款类型", typeof(string));
            table.Columns.Add("退款状态", typeof(string));
            table.Columns.Add("商品名称", typeof(string));
            table.Columns.Add("商户数据包", typeof(string));
            table.Columns.Add("手续费", typeof(string));
            table.Columns.Add("费率", typeof(string));
            table.Columns.Add("订单金额", typeof(string));
            table.Columns.Add("申请退款金额", typeof(string));
            table.Columns.Add("费率备注", typeof(string));
            foreach (var item in list)
            {
                DataRow row = table.NewRow();
                row["交易时间"] = item.TradeTime;
                row["公众账号ID"] = item.AppId;
                row["商户号"] = item.MchId;
                row["特约商户号"] = item.SubMchid;
                row["设备号"] = item.DeviceId;
                row["微信订单号"] = item.TransactionId;
                row["商户订单号"] = item.OutTradNo;
                row["用户标识"] = item.OpenId;
                row["交易类型"] = item.TradeType;
                row["交易状态"] = item.TradeState;
                row["付款银行"] = item.BankType;
                row["货币种类"] = item.FeeType;
                row["应结订单金额"] = item.SettlementTotalFee;
                row["代金券金额"] = item.CouponFee;
                row["微信退款单号"] = item.RefundId;
                row["商户退款单号"] = item.OutRefundNo;
                row["退款金额"] = item.SettlementRefundFee;
                row["充值券退款金额"] = item.CouponRefundFee;
                row["退款类型"] = item.RefundType;
                row["退款状态"] = item.RefundStatus;
                row["商品名称"] = item.GoodsName;
                row["商户数据包"] = item.Attach;
                row["手续费"] = item.Fee;
                row["费率"] = item.Rate;
                row["订单金额"] = item.TotalFee;
                row["申请退款金额"] = item.ApplyRefundFee;
                row["费率备注"] = item.RateNote;
                table.Rows.Add(row);
            }
            #endregion
            return table;
        }




        #endregion

        #region 下载商户资金账单
        /// <summary>
        /// 下载商户资金账单
        /// </summary>
        /// <param name="task"></param>
        /// <returns></returns>
        private async Task DownLoadMerchantFundFlowBill(FundDetailExportTask task, List<PayChannelInfo> payChannelInfoList)
        {
            string merchantNum = "";

            //获取支付账号
            var shopAccount = await _shopPayAccountService.GetNormalShopAccountByShopId(task.ShopId);
            if (shopAccount != null)
            {
                long billQueryCount = 0;

                string filePrefixName = "";
                if (task.Channel == (int)PayChannel.WxPayNew)
                {

                    string configId = $"{shopAccount.ID}_{(int)PayChannel.WxPayNew}";
                    var wxShopPayAccount = await _shopPayAccountService.GetChannelPayAccountConfigById(configId);

                    if (wxShopPayAccount == null || string.IsNullOrEmpty(wxShopPayAccount.MchNum))
                    {
                        await ModifyTask(id: task.ID, status: ExportAcquireStatus.Failure, desc: ResponseCode.ShopPayAccountIsNotExist.Description());
                        return;
                    }
                    merchantNum = wxShopPayAccount.MchNum;
                    //查询记录条数
                    billQueryCount = await _merchantFlowBillRep.GetCountAsync(merchantNum, task.BeginTime, task.EndTime);
                    //文件前缀
                    filePrefixName = "微信收付通" + task.BeginTime.ToString("yyyy-MM-dd") + "_" + task.EndTime.ToString("yyyy-MM-dd") + "资金明细";
                }
                else if (task.Channel == (int)PayChannel.JdAggregate)
                {

                    var jdApplyOrder = await _jdaApplyMentOrderRep.GetOrderByShopAccountId(shopAccount.ID);

                    if (jdApplyOrder == null || string.IsNullOrEmpty(jdApplyOrder.ChannelOrderId))
                    {
                        await ModifyTask(id: task.ID, status: ExportAcquireStatus.Failure, desc: ResponseCode.ShopPayAccountIsNotExist.Description());
                        return;
                    }
                    merchantNum = jdApplyOrder.ChannelOrderId;
                    //查询记录条数
                    billQueryCount = await _jdaMerchantFlowBillRep.GetCountAsync(merchantNum, task.BeginTime, task.EndTime);
                    //文件前缀
                    filePrefixName = "聚合支付" + task.BeginTime.ToString("yyyy-MM-dd") + "_" + task.EndTime.ToString("yyyy-MM-dd") + "资金明细";
                }
                else if (task.Channel == (int)PayChannel.AllInSharing)
                {
                    string configId = $"{shopAccount.ID}_{(int)PayChannel.AllInSharing}";
                    var allInShopPayAccount = await _shopPayAccountService.GetChannelPayAccountConfigById(configId);

                    if (allInShopPayAccount == null || string.IsNullOrEmpty(allInShopPayAccount.MchNum))
                    {
                        await ModifyTask(id: task.ID, status: ExportAcquireStatus.Failure, desc: ResponseCode.ShopPayAccountIsNotExist.Description());
                        return;
                    }
                    merchantNum = allInShopPayAccount.MchNum;

                    //查询记录条数(分账单+补差单)

                    billQueryCount = await _sharingProfitOrderRep.GetCountByMchIdChannelTime(shopAccount.ID, PayChannel.AllInSharing, task.BeginTime.ToString("yyyy-MM-dd"), task.EndTime.ToString("yyyy-MM-dd"));
                    billQueryCount += await _subsidyOrderRep.GetCountByMchIdAndChannel(shopAccount.ID, PayChannel.AllInSharing, task.BeginTime.ToString("yyyy-MM-dd"), task.EndTime.ToString("yyyy-MM-dd"));

                    filePrefixName = $"通联支付分账" + task.BeginTime.ToString("yyyy-MM-dd") + "_" + task.EndTime.ToString("yyyy-MM-dd") + "资金明细";
                }

                if (billQueryCount == 0)
                {
                    await ModifyTask(id: task.ID, status: Enum.ExportAcquireStatus.Failure, desc: "当前查询条件下无任何数据");
                    return;
                }
                //判断数据是否超过啦上限
                if (billQueryCount > ConfigHelper.MaxExportCount)
                {
                    var itemDesc = "当前查询条件下得到的数据数量为：[" + billQueryCount + "],已经超出导出数据最大值上限!";
                    await ModifyTask(id: task.ID, status: Enum.ExportAcquireStatus.Failure, desc: itemDesc);
                    return;
                }
                //取得获取数据的次数
                int PageSize = Convert.ToInt32(Math.Ceiling(Convert.ToDouble(billQueryCount) / Convert.ToDouble(ConfigHelper.SingleQueryCount)));
                string fileName = string.Empty;

                #region 生成Excel
                try
                {
                    for (int i = 0; i < PageSize; i++)
                    {

                        //文件名
                        fileName = filePrefixName + "-[" + i + "].csv";
                        StringBuilder sb = new StringBuilder();

                        if (task.Channel == (int)PayChannel.WxPayNew)
                        {
                            var merchantFlowBillList = await _merchantFlowBillRep.GetBillPage(merchantNum, task.BeginTime, task.EndTime, pageIndex: i + 1, pageSize: ConfigHelper.SingleQueryCount);
                            if (merchantFlowBillList == null || merchantFlowBillList.Count() == 0)
                            {
                                var itemDesc = "当前查询条件下无任何数据";
                                await ModifyTask(id: task.ID, status: Enum.ExportAcquireStatus.Failure, desc: itemDesc);
                                break;
                            }
                            sb.AppendLine("﻿记账时间,微信支付业务单号,资金流水单号,业务名称,业务类型,收支类型,收支金额(元),账户结余(元),资金变更提交申请人,退款手续费(注：退款手续费不参与实际商户资金流转，不影响对账结果),备注,业务凭证号,电商二级商户号,账户类型");

                            var incomeList = merchantFlowBillList.Where(a => a.InoutType.Trim() == "收入").ToList();
                            var paymentList = merchantFlowBillList.Where(a => a.InoutType.Trim() == "支出").ToList();
                            var income = incomeList.Count > 0 ? incomeList.Sum(a => a.InoutFee) : 0;
                            var payment = paymentList.Count > 0 ? paymentList.Sum(a => a.InoutFee) : 0;

                            foreach (var item in merchantFlowBillList)
                            {
                                //var account = appAccounts.FirstOrDefault(a => a.ID == item.PayTarget);
                                //var amount = item.TradeType == TradeType.Income ? item.Amount : -item.Amount;
                                sb.AppendFormat("=\"{0}\",", item.TradeTime.ToString("yyyy-MM-dd HH:mm:ss"));
                                sb.AppendFormat("=\"{0}\",", item.PaymentNumber);
                                sb.AppendFormat("=\"{0}\",", item.TransactionId);
                                sb.AppendFormat("=\"{0}\",", item.BusinessName);
                                sb.AppendFormat("=\"{0}\",", item.BusinessType);
                                sb.AppendFormat("=\"{0}\",", item.InoutType);
                                sb.AppendFormat("=\"{0}\",", item.InoutFee);
                                sb.AppendFormat("=\"{0}\",", item.BalanceFee);
                                sb.AppendFormat("=\"{0}\",", item.Applicant);

                                //退款手续费
                                string refundCharge = "0.00元";
                                if (item.BusinessType.Trim() == "退款" && item.InoutType.Trim() == "支出" && item.Remarks.IndexOf("含手续费") > 0)
                                {
                                    // "Remarks": "退款总金额0.01元;含手续费0.00元"  Remarks样式
                                    var refundRemarkList = item.Remarks.Replace("`", "").Split(new string[] { ";" }, StringSplitOptions.None).ToList();
                                    //获取退款手续费文案
                                    string remarksRefund = refundRemarkList.Where(p => p.Contains("含手续费")).FirstOrDefault();
                                    //获取退款手续费
                                    refundCharge = remarksRefund.Substring(4);
                                }
                                sb.AppendFormat("=\"{0}\",", refundCharge);

                                sb.AppendFormat("=\"{0}\",", item.Remarks);
                                sb.AppendFormat("=\"{0}\",", item.VoucherNumber);
                                sb.AppendFormat("=\"{0}\",", item.MchId);
                                sb.AppendFormat("{0}\r\n", item.AccountType);
                            }
                            sb.AppendLine("﻿资金流水总笔数(笔),收入笔数(笔),收入金额(元),支出笔数(笔),支出金额(元)");

                            sb.AppendFormat("=\"{0}\",", merchantFlowBillList.Count.ToString());
                            sb.AppendFormat("=\"{0}\",", incomeList.Count.ToString());
                            sb.AppendFormat("=\"{0}\",", income);
                            sb.AppendFormat("=\"{0}\",", paymentList.Count.ToString());
                            sb.AppendFormat("{0}\r\n", payment);
                        }
                        else if (task.Channel == (int)PayChannel.JdAggregate)
                        {
                            var jdaMerchantFlowBillList = await _jdaMerchantFlowBillRep.GetBillPage(merchantNum, task.BeginTime, task.EndTime, pageIndex: i + 1, pageSize: ConfigHelper.SingleQueryCount);
                            if (jdaMerchantFlowBillList == null || jdaMerchantFlowBillList.Count() == 0)
                            {
                                var itemDesc = "当前查询条件下无任何数据";
                                await ModifyTask(id: task.ID, status: Enum.ExportAcquireStatus.Failure, desc: itemDesc);
                                break;
                            }
                            sb.AppendLine("﻿商户编号/分账发起方,商户名称,订单完成时间,支付类型,流水号,订单号,退款订单号,订单状态,订单金额,平台补贴金额,商户优惠金额,退款金额,实收金额,交易手续费,可结算金额,收银员,台牌,店铺编号,店铺名称,付款备注,收款备注,分账类型,分账总金额,分账参与方和金额,分账状态,结算手续费收取方,分账退款参与方和金额,代金券类型,代金券金额,优惠详情,商户订单号,白条分期数,白条息费");

                            foreach (var item in jdaMerchantFlowBillList)
                            {
                                sb.AppendFormat("=\"{0}\",", item.CustomerNum);
                                sb.AppendFormat("=\"{0}\",", item.MerchantName);
                                sb.AppendFormat("=\"{0}\",", item.CompleteTime.ToString("yyyy-MM-dd HH:mm:ss"));
                                sb.AppendFormat("=\"{0}\",", item.PayType);
                                sb.AppendFormat("=\"{0}\",", item.TransactionId);
                                sb.AppendFormat("=\"{0}\",", item.OrderNum);
                                sb.AppendFormat("=\"{0}\",", item.RefundOrderNum);
                                sb.AppendFormat("=\"{0}\",", item.OrderStatus);
                                sb.AppendFormat("=\"{0}\",", item.OrderAmount);

                                sb.AppendFormat("=\"{0}\",", item.PlatformSubsidyAmount);
                                sb.AppendFormat("=\"{0}\",", item.MerchantDiscountAmount);
                                sb.AppendFormat("=\"{0}\",", item.RefundAmount);
                                sb.AppendFormat("=\"{0}\",", item.Amount);
                                sb.AppendFormat("=\"{0}\",", item.TradeFee);
                                sb.AppendFormat("=\"{0}\",", item.SettleableAmount);
                                sb.AppendFormat("=\"{0}\",", item.Cashier);
                                sb.AppendFormat("=\"{0}\",", item.Taipai);
                                sb.AppendFormat("=\"{0}\",", item.ShopNum);
                                sb.AppendFormat("=\"{0}\",", item.ShopName);
                                sb.AppendFormat("=\"{0}\",", item.PaymentRemarks);
                                sb.AppendFormat("=\"{0}\",", item.CollectionRemarks);
                                sb.AppendFormat("=\"{0}\",", item.ShareType);

                                sb.AppendFormat("=\"{0}\",", item.ShareTotalAmount);

                                sb.AppendFormat("=\"{0}\",", item.ShareDetail);
                                sb.AppendFormat("=\"{0}\",", item.ShareStatus);
                                sb.AppendFormat("=\"{0}\",", item.SettlementFeeCollector);
                                sb.AppendFormat("=\"{0}\",", item.ShareRefundDetail);
                                sb.AppendFormat("=\"{0}\",", item.CouponType);
                                sb.AppendFormat("=\"{0}\",", item.CouponAmount);
                                sb.AppendFormat("=\"{0}\",", item.DiscountDetail);
                                sb.AppendFormat("=\"{0}\",", item.RequestNum);
                                sb.AppendFormat("=\"{0}\",", item.WhiteBillStages);
                                sb.AppendFormat("{0}\r\n", item.WhiteBillFee);
                            }
                        }
                        else if (task.Channel == (int)PayChannel.AllInSharing)
                        {
                            sb = await GetAllInSharingExportBuilder(shopAccount.ID, task);
                        }
                        var text = sb.ToString();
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

                        fileName = string.Empty;
                    }
                    if (!IsFileCsvExits())
                    {
                        var itemDesc = "生成失败，异常原因：【服务器异常】";
                        await ModifyTask(id: task.ID, status: Enum.ExportAcquireStatus.Failure, desc: itemDesc);
                        return;
                    }
                    //对生成的Excel进行压缩，并取得压缩后的文件名称
                    string errStr = "";
                    var _fileName = task.ShopId.ToString() + DateTime.Now.ToString("yyyyMMddHHmmss");
                    if (!System.IO.Directory.Exists(SaveAbsolutePath))
                    {
                        Directory.CreateDirectory(SaveAbsolutePath);
                    }

                    string filePath = SaveAbsolutePath + _fileName;

                    bool issure = Mc.Web.Util.Zip.ZipFile(TempPath, filePath, out errStr, "");
                    if (!issure)
                    {
                        _log.Error($"压缩文件出错：{errStr}");
                        var itemDesc = "压缩文件出错";
                        await ModifyTask(id: task.ID, status: Enum.ExportAcquireStatus.Failure, desc: itemDesc);
                        return;
                    }
                    //删除临时导出目录
                    DeleteFolder(TempPath);


                    //上传文件至Upload3站点
                    var uploadResult = Mc.MultiMedia.Upload.Client.Core.PubUtil.UpLoadFile(ExportConst.Site_Upload, "public", filePath + ".zip");

                    if (string.IsNullOrEmpty(uploadResult.Item1))
                    {
                        string channelDetailName = payChannelInfoList.FirstOrDefault(l => l.EnumValue == task.Channel)?.DetailName;
                        //别名
                        string ossFileName = channelDetailName + task.BeginTime.ToString("yyyy-MM-dd") + "_" + task.EndTime.ToString("yyyy-MM-dd") + "资金明细.zip";
                        ////修改导出状态
                        var _downLoadUrl = uploadResult.Item2 + "?alias=" + System.Web.HttpUtility.UrlEncode(ossFileName);
                        //发送邮件
                        SendEmail(_downLoadUrl, task, billQueryCount, payChannelInfoList, filePrefixName + ".zip");
                    }
                    else
                    {
                        await ModifyTask(id: task.ID, status: Enum.ExportAcquireStatus.Failure, desc: $"文件上传OSS失败：{uploadResult.Item1}");
                    }
                }
                catch (Exception ex)
                {
                    _log.Error(ex);
                    try
                    {
                        var itemDesc = ex.Message;
                        await ModifyTask(id: task.ID, status: Enum.ExportAcquireStatus.Failure, desc: itemDesc);
                        return;
                    }
                    catch
                    {
                        //igrone
                    }
                }
                #endregion
            }
        }

        /// <summary>
        ///通联分账导出
        /// </summary>
        /// <param name="shopAccountId"></param>
        /// <param name="task"></param>
        /// <returns></returns>
        private async Task<StringBuilder> GetAllInSharingExportBuilder(long shopAccountId, FundDetailExportTask task)
        {
            //分账单
            var sharingOrderList = await _sharingProfitOrderRep.GetByMchIdChannelTime(shopAccountId, PayChannel.AllInSharing, task.BeginTime.ToString("yyyy-MM-dd"), task.EndTime.ToString("yyyy-MM-dd"));

            //补差单
            var subsidyOrderList = await _subsidyOrderRep.GetByMchIdAndChannel(shopAccountId, PayChannel.AllInSharing, task.BeginTime.ToString("yyyy-MM-dd"), task.EndTime.ToString("yyyy-MM-dd"));
            var payOrderIds = subsidyOrderList.Select(x => x.PayOrderId).Distinct().ToList();
            List<PaymentOrder> payOrderList = (await _paymentOrderRep.GetOrdersByNo(payOrderIds)).ToList();

            StringBuilder sb = new StringBuilder();
            sb.AppendLine("﻿业务订单号,支付中心支付单号,支付渠道支付单号,支付中心分账单号/补差单号,成功分账/补差流水单号,支付渠道分账单号,类型,收款商户号,金额,状态,完成时间");
            foreach (var sharingOrder in sharingOrderList)
            {
                sb.AppendFormat("=\"{0}\",", sharingOrder.ShareOrderNo);
                sb.AppendFormat("=\"{0}\",", sharingOrder.PayOrderId);
                sb.AppendFormat("=\"{0}\",", sharingOrder.TransactionId);
                sb.AppendFormat("=\"{0}\",", sharingOrder.ID);
                sb.AppendFormat("=\"{0}\",", sharingOrder.ShareProfitFlowId);
                sb.AppendFormat("=\"{0}\",", sharingOrder.ShareFlowId);
                sb.AppendFormat("=\"{0}\",", "通联支付");
                sb.AppendFormat("=\"{0}\",", sharingOrder.MchNo);
                sb.AppendFormat("=\"{0}\",", sharingOrder.RefundableAmonut / 100.0);
                sb.AppendFormat("=\"{0}\",", sharingOrder.ShareStatus.GetDesc());
                sb.AppendFormat("{0}\r\n", (sharingOrder.FinishTime == default(DateTime) ? "" : sharingOrder.FinishTime.ToString("yyyy-MM-dd HH:mm:ss")));
            }

            foreach (var item in subsidyOrderList)
            {
                var payOrder = payOrderList.FirstOrDefault(x => x.Id == item.PayOrderId) ?? new PaymentOrder();
                sb.AppendFormat("=\"{0}\",", payOrder.OrderNo);
                sb.AppendFormat("=\"{0}\",", payOrder.Id);
                sb.AppendFormat("=\"{0}\",", payOrder.TransactionId);
                sb.AppendFormat("=\"{0}\",", item.ID);
                sb.AppendFormat("=\"{0}\",", item.SubsidyProfitFlowId);
                sb.AppendFormat("=\"{0}\",", item.SubsidyOrderNo);
                sb.AppendFormat("=\"{0}\",", "通联支付");
                sb.AppendFormat("=\"{0}\",", item.RecMchNo);
                sb.AppendFormat("=\"{0}\",", item.CanReturnSubsidyAmount / 100.0);
                sb.AppendFormat("=\"{0}\",", item.SubsidyCombineStatus.GetDesc());
                sb.AppendFormat("{0}\r\n", (item.SubsidyCombineCompleteTime == default(DateTime) ? "" : item.SubsidyCombineCompleteTime.ToString("yyyy-MM-dd HH:mm:ss")));
            }
            int totalCount = sharingOrderList.Count + subsidyOrderList.Count;
            decimal totalAmount = Convert.ToDecimal(sharingOrderList.Where(x => x.ShareStatus == SharingProfitStatus.Finished && x.ShareType != ProfitShareType.TradeCharge).Sum(x => x.RefundableAmonut) / 100.0) 
                + Convert.ToDecimal(subsidyOrderList.Where(x => x.SubsidyCombineStatus == SubsidyCombineStatus.SubsidySucces).Sum(x => x.CanReturnSubsidyAmount) / 100.0);
            sb.AppendLine("﻿资金流水总笔数(笔),收入金额(元)");
            sb.AppendFormat("=\"{0}\",", totalCount);
            sb.AppendFormat("{0}\r\n", totalAmount);
            return sb;
        }

        /// <summary>
        /// 商户资金账单
        /// </summary>
        /// <param name="list"></param>
        /// <returns></returns>
        private void DownLoadMerchantFundFlowBillDataTable(List<MerchantFundFlowBill> list)
        {
            StringBuilder sb = new StringBuilder();

            sb.AppendLine("﻿记账时间,微信支付业务单号,资金流水单号,业务名称,业务类型,收支类型,收支金额(元),账户结余(元),资金变更提交申请人,备注,业务凭证号,电商二级商户号,账户类型");

            var incomeList = list.Where(a => a.InoutType.Trim() == "收入").ToList();
            var paymentList = list.Where(a => a.InoutType.Trim() == "支出").ToList();
            var income = incomeList.Count > 0 ? incomeList.Sum(a => a.InoutFee) : 0;
            var payment = paymentList.Count > 0 ? paymentList.Sum(a => a.InoutFee) : 0;

            foreach (var item in list)
            {
                //var account = appAccounts.FirstOrDefault(a => a.ID == item.PayTarget);
                //var amount = item.TradeType == TradeType.Income ? item.Amount : -item.Amount;
                sb.AppendFormat("=\"{0}\",", item.TradeTime.ToString("yyyy-MM-dd HH:mm:ss"));
                sb.AppendFormat("=\"{0}\",", item.PaymentNumber);
                sb.AppendFormat("=\"{0}\",", item.TransactionId);
                sb.AppendFormat("=\"{0}\",", item.BusinessName);
                sb.AppendFormat("=\"{0}\",", item.BusinessType);
                sb.AppendFormat("=\"{0}\",", item.InoutType);
                sb.AppendFormat("=\"{0}\",", item.InoutFee);
                sb.AppendFormat("=\"{0}\",", item.BalanceFee);
                sb.AppendFormat("=\"{0}\",", item.Applicant);
                sb.AppendFormat("=\"{0}\",", item.Remarks);
                sb.AppendFormat("=\"{0}\",", item.VoucherNumber);
                sb.AppendFormat("=\"{0}\",", item.MchId);
                sb.AppendFormat("{0}\r\n", item.AccountType);
            }
            sb.AppendLine("﻿资金流水总笔数(笔),收入笔数(笔),收入金额(元),支出笔数(笔),支出金额(元)");
            sb.AppendLine(list.Count.ToString());

            sb.AppendFormat("=\"{0}\",", list.Count.ToString());
            sb.AppendFormat("=\"{0}\",", incomeList.Count.ToString());
            sb.AppendFormat("=\"{0}\",", income);
            sb.AppendFormat("=\"{0}\",", paymentList.Count.ToString());
            sb.AppendFormat("{0}\r\n", payment);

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
        }

        #endregion

        #region 资金账单待补充

        #endregion

        #endregion


        #region 下载商圈收付通手续费账单
        /// <summary>
        /// 下载商圈收付通手续费账单
        /// </summary>
        /// <param name="task"></param>
        /// <param name="payChannelInfoList"></param>
        /// <returns></returns>
        private async Task DownLoadWxbCircleChargeBill(FundDetailExportTask task, List<PayChannelInfo> payChannelInfoList)
        {
            //获取支付账号
            var shopAccount = await _shopPayAccountService.GetNormalShopAccountByShopId(task.ShopId);
            if (shopAccount != null)
            {
                //取商场收款账号信息
                string mallConfigId = $"{task.MallId}_{(int)ApplyCategories.WxBusinessCircle}";
                var wxbCirclePayConfig = await _mallShopPayChannelConfigRep.GetAsync(mallConfigId);
                WxbCirclePayBaseExt wxbCircleExt = BsonSerializer.Deserialize<WxbCirclePayBaseExt>(wxbCirclePayConfig.Extend);
                int refundPeriod = 0;
                //开票是否开启
                bool invoiceEnabled = false;

                List<InvoiceStatus> statusList = new List<InvoiceStatus>();
                string queryStatusStr = "";
                var model = new WxbCircleChargeExt();

                if (wxbCircleExt != null && wxbCircleExt.InvoiceEnabled)
                {
                    invoiceEnabled = true;
                    if (!string.IsNullOrEmpty(task.FilterExp))
                    {
                        model = JsonConvert.DeserializeObject<WxbCircleChargeExt>(task.FilterExp);
                        if (model.Status != QueryInvoiceStatus.None)
                        {
                            var status = GetInvoiceStatus(model.Status);
                            statusList.Add(status);
                            if (status == InvoiceStatus.NotInvoiced)
                            {
                                refundPeriod = wxbCircleExt.RefundPeriod;
                            }
                        }
                        queryStatusStr = model.Status.Description();
                    }
                }

                long billQueryCount = 0;
                //文件前缀
                string filePrefixName = "";
                //时间范围显示
                string timeRangeDesc = "";
                //开始时间
                string beginTimeStr = "";
                //结束时间
                string endTimeStr = "";

                if (task.Channel == (int)PayChannel.WxBusinessCirclePay)
                {
                    filePrefixName = "微信商圈收付通";

                    if (task.TimeRangeType == ExportTimeRangeType.AllTime)
                    {
                        //文件前缀
                        filePrefixName += "全部时间";
                        //时间范围
                        timeRangeDesc = "全部时间";
                    }
                    else
                    {
                        beginTimeStr = task.BeginTime.ToString("yyyy-MM-dd");
                        endTimeStr = task.EndTime.ToString("yyyy-MM-dd");
                        //文件前缀
                        filePrefixName += "指定时间";

                        if (task.TimeRangeType == ExportTimeRangeType.MonthSpan || task.TimeRangeType == ExportTimeRangeType.WholeMonthPeriod)
                        {
                            timeRangeDesc = task.BeginTime.ToString("yyyy.MM") + "_" + task.EndTime.ToString("yyyy.MM");
                        }
                        else
                        {
                            timeRangeDesc = task.BeginTime.ToString("yyyy.MM.dd") + "_" + task.EndTime.ToString("yyyy.MM.dd");
                        }
                    }
                    //查询记录条数
                    billQueryCount = await _sharingProfitOrderRep.GetCountAsyncV2(shopAccount.ID, (int)PayChannel.WxBusinessCirclePay
                        , beginTimeStr, endTimeStr, refundPeriod, model.Status);
                }

                if (billQueryCount == 0)
                {
                    await ModifyTask(id: task.ID, status: Enum.ExportAcquireStatus.Failure, desc: "当前查询条件下无任何数据");
                    return;
                }
                //判断数据是否超过啦上限
                if (billQueryCount > ConfigHelper.MaxExportCount)
                {
                    var itemDesc = "当前查询条件下得到的数据数量为：[" + billQueryCount + "],已经超出导出数据最大值上限!";
                    await ModifyTask(id: task.ID, status: Enum.ExportAcquireStatus.Failure, desc: itemDesc);
                    return;
                }

                if (invoiceEnabled)
                {
                    filePrefixName += queryStatusStr;
                }
                filePrefixName += "交易手续费账单";

                //取得获取数据的次数
                int PageSize = Convert.ToInt32(Math.Ceiling(Convert.ToDouble(billQueryCount) / Convert.ToDouble(ConfigHelper.SingleQueryCount)));
                string fileName = string.Empty;

                #region 生成Excel
                try
                {
                    for (int i = 0; i < PageSize; i++)
                    {
                        //文件名
                        fileName = filePrefixName + "-[" + i + "].csv";
                        StringBuilder sb = new StringBuilder();

                        var billList = await _sharingProfitOrderRep.GetOrdersByMchIdAndPayTimeV2(shopAccount.ID, (int)PayChannel.WxBusinessCirclePay
                             , beginTimeStr, endTimeStr, refundPeriod, i + 1, ConfigHelper.SingleQueryCount, model.Status);
                        if (billList == null || billList.Count() == 0)
                        {
                            var itemDesc = "当前查询条件下无任何数据";
                            await ModifyTask(id: task.ID, status: Enum.ExportAcquireStatus.Failure, desc: itemDesc);
                            break;
                        }
                        //查询应用类型数据
                        var idlist = billList.Select(x => x.PayTarget).Distinct().ToList();
                        var appAcountList = await _appAccountRep.GetListByIDListAsync(idlist: idlist);
                        var text = GetWxbCircleChargeBillDownLoadContent(billList, appAcountList, refundPeriod, invoiceEnabled);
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

                        fileName = string.Empty;
                    }
                    if (!IsFileCsvExits())
                    {
                        var itemDesc = "生成失败，异常原因：【服务器异常】";
                        await ModifyTask(id: task.ID, status: Enum.ExportAcquireStatus.Failure, desc: itemDesc);
                        return;
                    }
                    //对生成的Excel进行压缩，并取得压缩后的文件名称
                    string errStr = "";
                    var _fileName = task.ShopId.ToString() + DateTime.Now.ToString("yyyyMMddHHmmss");
                    if (!System.IO.Directory.Exists(SaveAbsolutePath))
                    {
                        Directory.CreateDirectory(SaveAbsolutePath);
                    }

                    string filePath = SaveAbsolutePath + _fileName;

                    bool issure = Mc.Web.Util.Zip.ZipFile(TempPath, filePath, out errStr, "");
                    if (!issure)
                    {
                        _log.Error($"压缩文件出错：{errStr}");
                        var itemDesc = "压缩文件出错";
                        await ModifyTask(id: task.ID, status: Enum.ExportAcquireStatus.Failure, desc: itemDesc);
                        return;
                    }
                    //删除临时导出目录
                    DeleteFolder(TempPath);

                    //上传文件至Upload3站点
                    var uploadResult = Mc.MultiMedia.Upload.Client.Core.PubUtil.UpLoadFile(ExportConst.Site_Upload, "public", filePath + ".zip");

                    if (string.IsNullOrEmpty(uploadResult.Item1))
                    {
                        string channelDetailName = payChannelInfoList.FirstOrDefault(l => l.EnumValue == task.Channel)?.DetailName;
                        //别名
                        string ossFileName = channelDetailName + timeRangeDesc + queryStatusStr + "交易手续费账单.zip";
                        ////修改导出状态
                        var _downLoadUrl = uploadResult.Item2 + "?alias=" + System.Web.HttpUtility.UrlEncode(ossFileName);
                        //发送手续费邮件
                        SendChargeEmail(_downLoadUrl, task, billQueryCount, payChannelInfoList, channelDetailName,
                            timeRangeDesc, queryStatusStr);


                        await Success(id: task.ID, downloadUrl: _downLoadUrl, desc: "导出成功");
                    }
                    else
                    {
                        await ModifyTask(id: task.ID, status: Enum.ExportAcquireStatus.Failure, desc: $"文件上传OSS失败：{uploadResult.Item1}");
                    }

                }
                catch (Exception ex)
                {
                    _log.Error(ex);
                    try
                    {
                        var itemDesc = ex.Message;
                        await ModifyTask(id: task.ID, status: Enum.ExportAcquireStatus.Failure, desc: itemDesc);
                        return;
                    }
                    catch
                    {
                        //igrone
                    }
                }
                #endregion
            }
        }

        /// <summary>
        /// 获取商圈收付通账单导出内容
        /// </summary>
        /// <param name="list"></param>
        /// <param name="appAcountList"></param>
        /// <returns></returns>
        private string GetWxbCircleChargeBillDownLoadContent(List<SharingProfitOrder> list, List<Entity.App.AppAccount> appAcountList, int refundPeriod, bool invoiceEnabled)
        {
            StringBuilder sb = new StringBuilder();

            sb.AppendLine("﻿业务,所属支付单号,开票状态,金额,交易时间");
            //查询应用类型数据
            var idlist = list.Select(x => x.PayTarget).Distinct().ToList();

            foreach (var item in list)
            {
                var appAcountName = "";
                var appEntity = appAcountList.Find(x => x.ID == item.PayTarget);
                if (appEntity != null)
                {
                    appAcountName = appEntity.Name;
                };
                string statusDesc = "";

                if (invoiceEnabled)
                {
                    QueryInvoiceStatus queryInvoiceStatus = GetQueryInvoiceStatus(item,
                    refundPeriod, item.InvoiceStatus);

                    statusDesc = queryInvoiceStatus.Description();
                }

                sb.AppendFormat("=\"{0}\",", appAcountName);
                sb.AppendFormat("=\"{0}\",", item.PayOrderId);
                sb.AppendFormat("=\"{0}\",", statusDesc);
                sb.AppendFormat("=\"{0}\",", Convert.ToDecimal(item.RefundableAmonut * 0.01));
                sb.AppendFormat("=\"{0}\",", item.PayTime.ToString("yyyy-MM-dd HH:mm:ss"));
                sb.AppendLine("﻿");
            }
            sb.AppendLine("﻿");
            sb.AppendLine("﻿笔数,合计金额(元)");
            sb.AppendFormat("=\"{0}\",", list.Count.ToString());
            sb.AppendFormat("=\"{0}\",", Convert.ToDecimal(list.Sum(p => p.RefundableAmonut) * 0.01).ToString());
            var text = sb.ToString();
            return text;
        }

        #endregion



        #region 发送邮件


        /// <summary>
        /// 
        /// </summary>
        /// <param name="filePath"></param>
        /// <param name="task"></param>
        /// <param name="mailSubject"></param>
        /// <param name="mailBody"></param>
        /// <param name="fileName"></param>
        /// <param name="receiveEmail"></param>
        /// <param name="attachList"></param>
        public BillExportResult SendEmail(string filePath, FundDetailExportTask task, string mailSubject, string mailBody,
            string fileName, string receiveEmail, List<string> attachList)
        {
            try
            {
                //发送邮件
                if (EmailHelper.SendEmailSSL(mailAddress, receiveEmail, null, mailSubject, mailBody, mailAddressPwd, serverHost, true, attachList))
                {
                    return new BillExportResult { IsSuccess = true, Msg = "发送成功" };
                }
                else
                {
                    return new BillExportResult { IsSuccess = true, Msg = "发送失败" };
                }
            }
            catch (Exception ex)
            {
                return new BillExportResult { IsSuccess = true, Msg = ex.Message };
            }
        }



        /// <summary>
        /// 发送邮件
        /// </summary>
        /// <param name="filePath"></param>
        /// <param name="task"></param>
        /// <param name="recordCount"></param>
        /// <param name="fileName"></param>
        public async void SendChargeEmail(string filePath, FundDetailExportTask task, long recordCount, List<PayChannelInfo> payChannelInfoList, string channelDetailName, string timeRangeDesc, string statusDesc)
        {
            try
            {
                //判断收件地址
                if (!string.IsNullOrEmpty(task.ReceiveEmail))
                {
                    StringBuilder sbContent = new StringBuilder();
                    //主题
                    string subject = channelDetailName + timeRangeDesc + statusDesc + "交易手续费账单";

                    string beginTrHtml = "<span style=\"color: rgb(51, 51, 51); font-family: 黑体; font-size: 14px; font-variant-numeric: normal; font-variant-east-asian: normal; line-height: normal; background-color: rgb(255, 255, 255);\">";
                    string endTrHtml = "</span><br>";
                    sbContent.AppendFormat("{0}获取内容：交易手续费账单{1}", beginTrHtml, endTrHtml);
                    sbContent.AppendFormat("{0}获取商户：{1} {2}{3}", beginTrHtml, task.MallName, task.ShopName, endTrHtml);
                    sbContent.AppendFormat("{0}获取账户：{1}{2}", beginTrHtml, channelDetailName, endTrHtml);
                    sbContent.AppendFormat("{0}操作人：{1}{2}", beginTrHtml, task.ApplyAccount, endTrHtml);
                    sbContent.AppendFormat("{0}获取时间：{1}{2}", beginTrHtml, task.CreateTime.ToString("yyyy-MM-dd HH:mm:ss"), endTrHtml);
                    sbContent.AppendFormat("{0}获取时间段：{1}{2}", beginTrHtml, timeRangeDesc, endTrHtml);
                    sbContent.AppendFormat("{0}获取条数：{1}条{2}", beginTrHtml, recordCount, endTrHtml);


                    var contentStr = sbContent.ToString() + "<span style=\"color: rgb(51, 51, 51); font-family: 黑体; font-size: 14px; font-variant-numeric: normal; font-variant-east-asian: normal; line-height: normal; background-color: rgb(255, 255, 255);\"><a href=\"" + filePath + "\" class=\"\" style=\"font-family: 黑体; font-size: 14px; font-variant-numeric: normal; font-variant-east-asian: normal; line-height: normal; white-space: normal; background-color: rgb(255, 255, 255); text-decoration-line: none !important;\">点击下载" + subject + "</a></span>";

                    //发送邮件
                    var sendResponse = await _emailClientWrap.SendEmailAsync(task.ReceiveEmail, subject, contentStr, int.Parse(senderId));

                    if (sendResponse.Code == 1)
                    {
                        await Success(id: task.ID, downloadUrl: filePath, desc: "发送成功");
                    }
                    else
                    {
                        await ModifyTask(id: task.ID, status: Enum.ExportAcquireStatus.SendFailed, desc: "发送失败");
                    }
                }
                else
                {
                    await ModifyTask(id: task.ID, status: Enum.ExportAcquireStatus.SendFailed, desc: "发送失败");
                }
            }
            catch (Exception ex)
            {
                await ModifyTask(id: task.ID, status: Enum.ExportAcquireStatus.SendFailed, desc: ex.Message);
            }
        }




        /// <summary>
        /// 发送邮件
        /// </summary>
        /// <param name="filePath"></param>
        /// <param name="task"></param>
        /// <param name="recordCount"></param>
        /// <param name="fileName"></param>
        public async void SendEmail(string filePath, FundDetailExportTask task, long recordCount, List<PayChannelInfo> payChannelInfoList, string fileName = "资金明细.zip")
        {
            try
            {
                string channelDetailName = payChannelInfoList.FirstOrDefault(l => l.EnumValue == task.Channel)?.DetailName;

                //判断收件地址
                if (!string.IsNullOrEmpty(task.ReceiveEmail))
                {
                    StringBuilder sbContent = new StringBuilder();
                    //主题
                    string subject = channelDetailName + task.BeginTime.ToString("yyyy-MM-dd") + "_" + task.EndTime.ToString("yyyy-MM-dd") + "资金明细";
                    string beginTrHtml = "<span style=\"color: rgb(51, 51, 51); font-family: 黑体; font-size: 14px; font-variant-numeric: normal; font-variant-east-asian: normal; line-height: normal; background-color: rgb(255, 255, 255);\">";
                    string endTrHtml = "</span><br>";
                    sbContent.AppendFormat("{0}获取内容：账户资金明细{1}", beginTrHtml, endTrHtml);
                    sbContent.AppendFormat("{0}获取商户：{1} {2}{3}", beginTrHtml, task.MallName, task.ShopName, endTrHtml);
                    sbContent.AppendFormat("{0}获取账户：{1}{2}", beginTrHtml, channelDetailName, endTrHtml);
                    sbContent.AppendFormat("{0}操作人：{1}{2}", beginTrHtml, task.ApplyAccount, endTrHtml);
                    sbContent.AppendFormat("{0}获取时间：{1}{2}", beginTrHtml, task.CreateTime.ToString("yyyy-MM-dd HH:mm:ss"), endTrHtml);
                    sbContent.AppendFormat("{0}获取时间段：{1}_{2}{3}", beginTrHtml, task.BeginTime.ToString("yyyy-MM-dd"), task.EndTime.ToString("yyyy-MM-dd"), endTrHtml);
                    sbContent.AppendFormat("{0}获取条数：{1}条{2}", beginTrHtml, recordCount, endTrHtml);


                    var contentStr = sbContent.ToString() + "<span style=\"color: rgb(51, 51, 51); font-family: 黑体; font-size: 14px; font-variant-numeric: normal; font-variant-east-asian: normal; line-height: normal; background-color: rgb(255, 255, 255);\"><a href=\"" + filePath + "\" class=\"\" style=\"font-family: 黑体; font-size: 14px; font-variant-numeric: normal; font-variant-east-asian: normal; line-height: normal; white-space: normal; background-color: rgb(255, 255, 255); text-decoration-line: none !important;\">点击下载" + subject + "</a></span>";

                    //发送邮件
                    var sendResponse = await _emailClientWrap.SendEmailAsync(task.ReceiveEmail, subject, contentStr, int.Parse(senderId));

                    if (sendResponse.Code == 1)
                    {
                        await Success(id: task.ID, downloadUrl: filePath, desc: "发送成功");
                    }
                    else
                    {
                        await ModifyTask(id: task.ID, status: Enum.ExportAcquireStatus.SendFailed, desc: "发送失败");
                    }
                }
                else
                {
                    await ModifyTask(id: task.ID, status: Enum.ExportAcquireStatus.SendFailed, desc: "发送失败");
                }
            }
            catch (Exception ex)
            {
                await ModifyTask(id: task.ID, status: Enum.ExportAcquireStatus.SendFailed, desc: ex.Message);
            }
        }
        #endregion


        #region 公用方法


        /// <summary>
        /// 判断文件是否已经生成
        /// </summary>
        /// <returns></returns>
        private bool IsFileXlsExits()
        {
            return System.IO.Directory.Exists(TempPath) && System.IO.Directory.GetFiles(TempPath, "*.xls").Length > 0;
        }

        private bool IsFileCsvExits()
        {
            return System.IO.Directory.Exists(TempPath) && System.IO.Directory.GetFiles(TempPath, "*.csv").Length > 0;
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
        private async Task ModifyTask(long id, Enum.ExportAcquireStatus status, string desc)
        {
            UpdateDefinitionBuilder<FundDetailExportTask> Update = new UpdateDefinitionBuilder<FundDetailExportTask>();
            if (!string.IsNullOrEmpty(desc))
            {
                var update = Update.Set(x => x.Status, status).Set(x => x.ErrorMsg, desc);
                await _fundDetailExportTaskRep.FindOneAndUpdateAsync(filterExp: x => x.ID == id, update: update);
            }
            else
            {
                var update = Update.Set(x => x.Status, status);
                await _fundDetailExportTaskRep.FindOneAndUpdateAsync(filterExp: x => x.ID == id, update: update);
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
            UpdateDefinitionBuilder<FundDetailExportTask> Update = new UpdateDefinitionBuilder<FundDetailExportTask>();
            var update = Update.Set(x => x.Status, ExportAcquireStatus.SendSuccess)
                               .Set(x => x.Desc, desc)
                               .Set(nameof(FundDetailExportTask.DownloadUrl), downloadUrl)
                               .Set(nameof(FundDetailExportTask.ExportInTime), DateTime.Now);

            await _fundDetailExportTaskRep.FindOneAndUpdateAsync(filterExp: x => x.ID == id, update: update);
        }

        /// <summary>
        /// 判断该任务是否已经执行
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        private async Task<bool> CheckExportIn(long id)
        {
            var entity = await _fundDetailExportTaskRep.GetAsync(id: id);
            if (entity != null && entity.Status == Enum.ExportAcquireStatus.Queue)
            {
                return false;
            }
            else
            {
                return true;
            }
        }


        /// <summary>
        /// 获取开票状态
        /// </summary>
        /// <param name="status"></param>
        /// <returns></returns>
        private InvoiceStatus GetInvoiceStatus(QueryInvoiceStatus status)
        {
            InvoiceStatus invoiceStatus = new InvoiceStatus();
            switch (status)
            {
                case QueryInvoiceStatus.CanInvoiced:
                case QueryInvoiceStatus.LockInvoice:
                    invoiceStatus = InvoiceStatus.NotInvoiced;
                    break;
                case QueryInvoiceStatus.Invoicing:
                    invoiceStatus = InvoiceStatus.Invoicing;
                    break;
                case QueryInvoiceStatus.Invoiced:
                    invoiceStatus = InvoiceStatus.Invoiced;
                    break;
            }
            return invoiceStatus;
        }

        /// <summary>
        /// 获取开票查询状态
        /// </summary>
        /// <param name="order"></param>
        /// <param name="refundPeriod"></param>
        /// <param name="status"></param>
        /// <returns></returns>
        private QueryInvoiceStatus GetQueryInvoiceStatus(SharingProfitOrder order, int refundPeriod, InvoiceStatus status)
        {
            QueryInvoiceStatus queryInvoiceStatus = new QueryInvoiceStatus();

            if (status == InvoiceStatus.Invoicing)
            {
                queryInvoiceStatus = QueryInvoiceStatus.Invoicing;
            }
            else if (status == InvoiceStatus.Invoiced)
            {
                queryInvoiceStatus = QueryInvoiceStatus.Invoiced;
            }
            else
            {
                if (order.FinishSharingTime < DateTime.Now.AddDays(-refundPeriod))
                {
                    queryInvoiceStatus = QueryInvoiceStatus.CanInvoiced;
                }
                else
                {
                    queryInvoiceStatus = QueryInvoiceStatus.LockInvoice;
                }
            }
            return queryInvoiceStatus;
        }

        #endregion
    }


    public class BillExportResult
    {
        public bool IsSuccess { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string Msg { get; set; }
    }

    public class WxbCircleChargeExt
    {
        /// <summary>
        /// 开票状态
        /// </summary>
        public QueryInvoiceStatus Status { get; set; }
    }
}
