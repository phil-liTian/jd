using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.PayCenter.Util;
using Mc.PayCenter.Enum;
using Mc.PayCenter.Entity;
using Mc.PayCenter.Protocol;
using Mc.PayCenter.SDK;
using Mc.PayCenter.SDK.McNotify;
using Mc.PayCenter.Entity.Pay;
using Mc.PayCenter.SDK.CmbPay;
using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.IService;
using Mc.PayCenter.ProviderEntity;
using Mc.PayCenter.IProvider;

namespace Mc.PayCenter.PaymentProvider.Providers
{
    /// <summary>
    /// 招行银行一网通支付
    /// </summary>
    [DependencyIoc(typeof(IPayProvider), (int)PayChannel.CmbPay)]
    public class CmbPayprovider : ProviderBase<CmbPayAccount>
    {
        protected readonly ICmbUserRepository cmbRep;
        protected readonly ICmbUserSyncTaskRepository taskRep;
        protected readonly IPayAccountService _payAccountService;

        public CmbPayprovider(Microsoft.Extensions.DependencyInjection.IServiceCollection _services) : base(new Log(nameof(CmbPayprovider)),_services)
        {
            cmbRep = ObjectFactory.GetInstance<ICmbUserRepository>(_services);
            taskRep = ObjectFactory.GetInstance<ICmbUserSyncTaskRepository>(_services);
            _payAccountService = ObjectFactory.GetInstance<IPayAccountService>(_services);
        }

        /// <summary>
        /// 获取支付参数
        /// </summary>
        /// <param name="order"></param>
        /// <param name="account"></param>
        /// <param name="openid"></param>
        /// <param name="returnUrl"></param>
        /// <returns></returns>
        protected override async Task<PayParams> GetPayParams(PaymentOrder order, CmbPayAccount account, string openid, string returnUrl, string flowId)
        {
            var submitHtml = CmbPayUtil.UnifiedOrder(account, order, returnUrl);
            PayParams result = new Protocol.PayParams()
            {
                CmbParams = new CmbParams()
                {
                    SubmitHtml = submitHtml
                }
            };
            return result;
        }

        ///// <summary>
        ///// 查询用户是否已经签约
        ///// </summary>
        ///// <param name="request"></param>
        ///// <returns></returns>
        //public async Task<PayResponse<CmbCheckSignResponse>> CheckSign(CmbCheckSignRequest request)
        //{
        //    PayResponse<CmbCheckSignResponse> result = new PayResponse<CmbCheckSignResponse>();
        //    result.Data = new CmbCheckSignResponse();
        //    if (request.MallID < 1 || request.UserID < 1)
        //    {
        //        result.Code = -1;
        //        result.Message = "参数错误";
        //        return result;
        //    }
        //    var user = await cmbRep.GetUser(request.MallID, request.UserID);
        //    result.Code = 1;
        //    result.Data.HasSign = user != null;
        //    return result;
        //}

        ///// <summary>
        ///// 获取签约字符串
        ///// </summary>
        ///// <param name="request"></param>
        ///// <returns></returns>
        //public async Task<PayResponse<UserSignResponse>> GetSignHtml(UserSignRequest request)
        //{
        //    PayResponse<UserSignResponse> result = new PayResponse<UserSignResponse>();
        //    string accountid = await _payAccountService.GetAccountId(request.MallID, 1, new Dictionary<string, string>());
        //    var payAccount = await _payAccountService.GetPayAccount(accountid);
        //    if (payAccount == null)
        //    {
        //        result.Code = -1;
        //        result.Message = "支付账号未找到";
        //        return result;
        //    }
        //    var account = await _payAccountService.GetPayAccount<CmbPayAccount>(accountid, PayChannel.CmbPay, "");
        //    string html = CmbPayUtil.UserSign(account, request.MallID, accountid, payAccount.Version.ToString(), request.UserId.ToString(), request.ReturnUrl);
        //    result.Code = 1;
        //    result.Data = new UserSignResponse()
        //    {
        //        SubmitHtml = html
        //    };
        //    return result;
        //}

        ///// <summary>
        ///// 招行支付回调，存入临时表中，并进行
        ///// </summary>
        ///// <param name="notify"></param>
        ///// <returns></returns>
        //public async Task<string> UserSignCallback(string notify)
        //{
        //    var result = CmbDataBuilder.ConvertFromJson<UserSignNotify>(notify);
        //    //成功签约通知附加参数为空，直接返回成功
        //    if (string.IsNullOrEmpty(result.noticeData.noticePara))
        //    {
        //        return "success";
        //    }
        //    var account = await _payAccountService.GetPayAccountByVersion<CmbPayAccount>(result.GetAccountId(), PayChannel.CmbPay, result.GetAccountVersion(), "");
        //    if (!CmbPayUtil.VerifySign(notify, account.PublicKey))//验签没有通过
        //    {
        //        return "fail";
        //    }
        //    var mallid = Convert.ToInt64(result.GetMallId());
        //    //用户ID转换
        //    long userId = 0;
        //    //招行未登录协议不记录,userId是随机字符串，直接返回成功
        //    if (!long.TryParse(result.noticeData.userID, out userId))
        //    {
        //        return "success";
        //    }
        //    //先判断用户有没有签约过
        //    bool isHas = (await cmbRep.GetUser(mallid, userId)) != null;
        //    if (isHas)
        //    {
        //        return "success";
        //    }
        //    //记录签约
        //    CmbUser user = new CmbUser()
        //    {
        //        AgrNo = result.noticeData.agrNo,
        //        MallId = mallid,
        //        MerchantSerialNo = result.noticeData.merchantNo,
        //        UserId = Convert.ToInt64(result.noticeData.userID)
        //    };
        //    await cmbRep.AddOne(user);

        //    //加入同步业务系统任务
        //    CmbUserSyncTask task = new CmbUserSyncTask()
        //    {
        //        MallId = mallid,
        //        UserId = Convert.ToInt64(result.noticeData.userID),
        //        State = NotifyState.Watting,//未同步
        //    };
        //    await taskRep.AddTask(task);
        //    return "success";
        //}

        /// <summary>
        /// 更新公钥
        /// </summary>
        /// <param name="account"></param>
        /// <returns></returns>
        public async Task<string> GetNewPubKey(CmbPayAccount account)
        {
            return await CmbPayUtil.UpdatePublicKey(account);
        }

        /// <summary>
        /// 进行退款
        /// </summary>
        /// <param name="order"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        protected override async Task<RefundCreateResult> DoRefund(RefundOrder order, CmbPayAccount account)
        {
            //取出支付单信息
            var paymentOrder = await _payOrderRepository.GetAsync(order.PayOrderId);
            var result = await CmbPayUtil.Refund(order, account, paymentOrder);
            var refundResult = new RefundCreateResult { State = ResultState.Watting };
            if (result.rspData.rspCode == "SUC0000")//支付成功
            {
                refundResult.State = ResultState.Success;
                refundResult.TransactionId = result.rspData.bankSerialNo;
            }
            else
            {
                refundResult.State = ResultState.Failed;
                refundResult.ErrCode = result.rspData.rspCode;
                refundResult.ErrMsg = result.rspData.rspMsg;
            }
            return refundResult;
        }

        /// <summary>
        /// 退款接口
        /// </summary>
        /// <param name="order"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        protected override async Task DoRefundQuery(RefundOrder order, CmbPayAccount account)
        {
            var result = await CmbPayUtil.RefundQuery(order, account);
            bool state = false;
            RefundOrderQueryResultEntity entity = null;
            if (Convert.ToInt32(result.rspData.dataCount) > 0 && !string.IsNullOrEmpty(result.rspData.dataList))
            {
                var list = CmbDataBuilder.ConvertToList(result.rspData.dataList);
                if (list.Any(l => l.bankSerialNo == order.RefundTransactionId))
                {
                    entity = list.FirstOrDefault(l => l.bankSerialNo == order.RefundTransactionId);
                    if (entity.orderStatus == "210")
                    {
                        state = true;
                    }
                }
            }
            if (state)
            {
                RefundNotify notify = new RefundNotify()
                {
                    AppId = "",
                    Buyer = account.MerchantNo,
                    RefundNo = entity.bankSerialNo,
                    RefundAmount = Convert.ToDecimal(entity.amount),
                    TimeEnd = DateTime.ParseExact(entity.bankDate + entity.bankTime, "yyyyMMddHHmmss", System.Globalization.CultureInfo.CurrentCulture),
                    TransactionId = entity.bankSerialNo,
                };
                await _payProcess.RefundCompleted(order, notify);
                return;
            }
            //其余情况直接return
            return;

        }

        /// <summary>
        /// 查询订单支付结果
        /// </summary>
        /// <param name="order"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        protected override async Task<PaymentNotify> GetOrderQueryNotify(PaymentOrder order, CmbPayAccount account)
        {
            var result = await CmbPayUtil.OrderQuery(order, account);
            if (result.rspData.rspCode == "SUC0000" && result.rspData.orderStatus == "0")
            {
                PaymentNotify notify = new PaymentNotify()
                {
                    SellerId = result.rspData.branchNo,
                    Buyer = "",
                    OutTradeNo = result.rspData.bankSerialNo,
                    TimeEnd = DateTime.ParseExact(result.rspData.bankDate + result.rspData.bankTime, "yyyyMMddHHmmss", System.Globalization.CultureInfo.CurrentCulture),
                    TransactionId = result.rspData.bankSerialNo,
                    TradeState = result.rspData.orderStatus,
                    Channel = (int)PayChannel.CmbPay
                };
                return notify;
            }
            return null;
        }

        /// <summary>
        /// 解析回调内容
        /// </summary>
        /// <param name="notify"></param>
        /// <returns></returns>
        protected override IPayNotify GetPayNotify(string notify,int channel)
        {
            return CmbDataBuilder.ConvertFromJson<CmbPayNotice>(notify);
        }


        /// <summary>
        /// 成功回调显示内容
        /// </summary>
        /// <param name="account"></param>
        /// <returns></returns>
        protected override string Succuess(CmbPayAccount account)
        {
            return "true";
        }

        /// <summary>
        /// 退款之前的判断逻辑
        /// </summary>
        /// <param name="account"></param>
        /// <param name="currentAccount"></param>
        /// <param name="code"></param>
        /// <returns></returns>
        protected override bool ValidateRefundAccount(CmbPayAccount account, CmbPayAccount currentAccount, out ResponseCode code)
        {
            code = ResponseCode.Error;
            //如果账号有变更，且商户号不一致，则这笔退款单无法处理，直接作失败处理
            if (currentAccount?.Version != account.Version && currentAccount?.MerchantNo != account.MerchantNo)
            {
                code = ResponseCode.AccountChanged;
                return false;
            }
            //退款验证删除操作员密码和操作员号的验证
            return true;
        }

        /// <summary>
        /// 验证签名
        /// </summary>
        /// <param name="notify"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        protected override bool ValidateSign(string notify, CmbPayAccount account)
        {
            return CmbPayUtil.VerifySign(notify, account.PublicKey);
        }

        /// <summary>
        /// 验证支付状态
        /// </summary>
        /// <param name="notify"></param>
        /// <param name="code"></param>
        /// <param name="msg"></param>
        /// <returns></returns>
        protected override bool ValidateTradeStatus(IPayNotify notify, out string code, out string msg)
        {
            //返回 HTTP Status Code 200，表示成功接收。否则表示未成功
            code = "httpStatus Code:200";
            msg = "支付成功";
            return true;
        }
    }
}
