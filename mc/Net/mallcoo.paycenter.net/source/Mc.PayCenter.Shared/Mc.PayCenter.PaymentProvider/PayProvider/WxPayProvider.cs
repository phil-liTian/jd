using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.Exceptions;
using Mc.PayCenter.Entity.GoodsTag;
using Mc.PayCenter.Entity.Pay;
using Mc.PayCenter.Enum;
using Mc.PayCenter.IProvider;
using Mc.PayCenter.Protocol;
using Mc.PayCenter.ProviderEntity;
using Mc.PayCenter.SDK;
using Mc.PayCenter.SDK.McNotify;
using Mc.PayCenter.SDK.WxPay;
using Mc.PayCenter.SDK.WxPay.WxRequest;
using Mc.PayCenter.SDK.WxPay.WxResult;
using Mc.PayCenter.Util;
using MongoDB.Driver;

namespace Mc.PayCenter.PaymentProvider.Providers
{
    [DependencyIoc(typeof(IPayProvider), (int)PayChannel.WxMpPay, (int)PayChannel.WxOpenPay, (int)PayChannel.WxMin)]
    public class WxPayProvider : ProviderBase<WxPayAccount>
    {
        //查询GoodsTag最大数
        readonly int MaxExecuteNumber = 3;

        readonly IGoodsTagEnjoyFavorRollbackTaskRepository _goodsTagEnjoyFavorRollbackTaskRep;
        public WxPayProvider(Microsoft.Extensions.DependencyInjection.IServiceCollection _services) : base(new Log(nameof(WxPayProvider)), _services)
        {
            _goodsTagEnjoyFavorRollbackTaskRep = ObjectFactory.GetInstance<IGoodsTagEnjoyFavorRollbackTaskRepository>(_services);
        }

        protected override async Task<PaymentNotify> GetOrderQueryNotify(PaymentOrder order, WxPayAccount account)
        {
            //调起微信支付接口，查询订单
            var result = await WxPayUtil.OrderQuery(order, account);
            //返回成功处理
            if (result.TradeState == "SUCCESS")
            {
                var notify = result.ToPaymentNotify(order.Channel);
                return notify;
            }
            return null;
        }

        protected override async Task<PayParams> GetPayParams(PaymentOrder order, WxPayAccount account, string openid, string returnUrl, string flowId)
        {
            //新添加业务场景，支持在车场支付的时候进行开通无感支付
            var orderExtend = await _OrderExtendRepository.GetAsync(order.Id, ReadPreference.PrimaryPreferred);
            ParkingExtend extend = orderExtend.ParkingExtend;
            //商场支持无感支付，当前支付渠道是公众号支付，并且支付应用是车场，并且当前是微信服务商子商户号
            var tempBody = order.Body;//临时保存body，因为在执行完后面的步骤之后body的内容可能会被更新，导致attach字段变长
            if (extend.AllowWxNosecPay && account.Channel == (int)PayChannel.WxMpPay && order.PayTarget == 3 && account.IsSubAccount)
            {
                // #*#{"pn":"粤WAAAAA","aid":"wxbcad394b3d99dac9"}#*#
                order.Body = "#*#{\"pn\":\"" + extend.CarNumber + "\",\"aid\":\"" + account.AppId + "\"}#*#" + order.Body;
            }
            //加入敏感词替换
            order.Body = order.Body.Replace("64", "**");

            string goodsTag = "";
            long goodsConfigId = 0;

            GoodsTagConfig effectGoodsTag = null;
            try
            {
                if (orderExtend != null && orderExtend.GoodsTagExtend != null && orderExtend.GoodsTagExtend.GoodsTagConfigId > 0)
                {
                    effectGoodsTag = await _goodsTagConfigRep.GetAsync(orderExtend.GoodsTagExtend.GoodsTagConfigId);
                    goodsTag = orderExtend.GoodsTagExtend.GoodsTag;
                    goodsConfigId = orderExtend.GoodsTagExtend.GoodsTagConfigId;
                }
                else if (orderExtend != null && orderExtend.UsedFavourStatus == UsedFavourStatus.None)
                {
                    var goodsTagConfigList = await _goodsTagConfigRep.GetLatestEffectConfig(MaxExecuteNumber);

                    if (order.UserId > 0 && goodsTagConfigList != null && goodsTagConfigList.Count > 0)
                    {
                        int executeNumber = goodsTagConfigList.Count > MaxExecuteNumber ? MaxExecuteNumber : goodsTagConfigList.Count;
                        for (int i = 0; i < executeNumber; i++)
                        {
                            var goodsconfig = goodsTagConfigList[i];
                            if (goodsconfig != null)
                            {
                                if (await CheckIsCanEnjoyFavor(goodsconfig, order))
                                {
                                    effectGoodsTag = goodsconfig;
                                    goodsTag = goodsconfig.GoodsTag;
                                    goodsConfigId = goodsconfig.ID;
                                    break;
                                }
                            }
                        }
                    }
                }
            }
            catch { }

            var result = await WxPayUtil.UnifiedOrder(order, account, order.Channel, openid, goodsTag);
            //string info = PrintEventTimes(_diagTimes);
            //_log.Info(info);
            var isApp = order.Channel == (int)PayChannel.WxOpenPay;
            //如果统一下单接口调用失败，直接将错误信息返回
            if (!"SUCCESS".Equals(result.ResultCode))
            {
                _log.Info($"单号：{order.Id},统一下单，{Newtonsoft.Json.JsonConvert.SerializeObject(result)}");
                string resultMsg = result.ReturnMsg;
                //结尾以。干掉。
                if (!string.IsNullOrEmpty(result.ReturnMsg) && resultMsg.LastIndexOf("。") > 0 && result.ReturnMsg.Substring(resultMsg.Length - 1) == "。")
                {
                    resultMsg = result.ReturnMsg.Substring(0, result.ReturnMsg.Length - 1);
                }
                throw new McPayException(ResponseCode.UnifiedOrderFaild, resultMsg);
            }
            // await _wxUnifiedResultRepository.InsertAsync(result);

            try
            {
                if (goodsConfigId > 0)
                {
                    if (orderExtend.GoodsTagExtend == null || orderExtend.GoodsTagExtend.GoodsTagConfigId <= 0)
                    {
                        if (effectGoodsTag != null && effectGoodsTag.EnjoyLimit > 0)
                        {

                            string enjoykey = GetEnjoyFavorCacheKey(effectGoodsTag.ID);
                            await distributedCache.HashIncrementAsync(enjoykey, order.UserId.ToString(), 1);
                        }

                        string guid = Guid.NewGuid().ToString("N");
                        //填充订单优惠
                        var goodsTagExtend = new GoodsTagExtend()
                        {
                            GoodsTagConfigId = effectGoodsTag.ID,
                            Guid = guid,
                            GoodsTag = effectGoodsTag.GoodsTag
                        };
                        await _OrderExtendRepository.FillInGoodsTagExtend(order.Id, goodsTagExtend);

                        await _goodsTagEnjoyFavorRollbackTaskRep.InsertAsync(new GoodsTagEnjoyFavorRollbackTask
                        {
                            ID = guid,
                            Interval = 15,
                            NextExeTime = order.ExpireTime.AddSeconds(5),
                            RetryCount = 0,
                            PaymentOrderId = order.Id,
                            RefundOrderId = "",
                            Type = GoodsTagRollbackType.OrderClosed,
                            GoodsTagConfigId = goodsConfigId
                        });
                    }
                }
                else
                {
                    //变更优惠使用状态
                    await _OrderExtendRepository.UpdateGoodsTagUsedStatus(order.Id, UsedFavourStatus.NotSatisfied);
                }
            }
            catch { }

            var paramer = new WxPayParams
            {
                //ID = Guid.NewGuid().ToString("N"),
                Amount = (int)(order.Amount * 100),
                AppId = result.AppId,
                CreateTime = DateTime.Now,
                MchId = result.MchId,
                NoceStr = result.NonceStr,
                PayOrderId = order.Id,
                PrepayId = result.PrePayId,
                SignType = "MD5",
                TimeStamp = Util.Common.ConvertDateTimeInt(DateTime.Now).ToString(),
                UpdateTime = DateTime.Now
            };
            if (order.Channel == (int)PayChannel.WxMin)
            {
                //这里要用子商户小程序的appid进行签名。
                paramer.AppId = account.AppId;
            }
            //生成调起支付的签名
            paramer.MakeSign(account.PayKey, isApp, account.MchId);
            //将支付账号版本号传出，以便后续创建订单查询任务时使用
            order.PayAccountVersion = account.Version;
            order.Body = tempBody;
            return new PayParams
            {
                WxParams = new WxParams
                {
                    AppId = paramer.AppId,
                    MchId = paramer.MchId,
                    NoceStr = paramer.NoceStr,
                    PaySign = paramer.PaySign,
                    PrepayId = paramer.PrepayId,
                    SignType = paramer.SignType,
                    TimeStamp = paramer.TimeStamp,
                    Package = isApp ? "Sign=WXPay" : $"prepay_id={paramer.PrepayId}",
                },
            };
        }

        protected override async Task DoRefundQuery(RefundOrder order, WxPayAccount account)
        {
            //调用微信接口查询退款状态
            var result = await WxPayUtil.RefundQuery(order, account);
            //如果返回状态处理中，则不做处理
            if (result.RefundStatuse == "PROCESSING")
                return;
            //如果返回状态为成功，则将退款单状态改为已退并返回给应用端
            if (result.RefundStatuse == "SUCCESS")
            {
                await _payProcess.RefundCompleted(order, result.ToNotify());
                try
                {
                    await _goodsTagEnjoyFavorRollbackTaskRep.InsertAsync(new GoodsTagEnjoyFavorRollbackTask
                    {
                        ID = Guid.NewGuid().ToString("N"),
                        Interval = 15,
                        NextExeTime = DateTime.Now.AddSeconds(15),
                        RetryCount = 0,
                        PaymentOrderId = order.PayOrderId,
                        RefundOrderId = order.Id,
                        Type = GoodsTagRollbackType.Refund
                    });
                }
                catch { }

                return;
            }
            //其它状态都作退款失败处理
            await _payProcess.RefundFailed(order, result.ErrCode, result.ErrCodeDes);
        }

        protected override IPayNotify GetPayNotify(string notify, int channel)
        {
            return WxPayDataBuilder.FromXml<WechatNotify>(notify);
        }

        protected override bool ValidateTradeStatus(IPayNotify notify, out string code, out string msg)
        {
            var result = notify as WechatNotify;
            code = result.ResultCode;
            msg = result.ReturnCode;
            return result.ReturnCode == WxPayConst.SUCCESS && result.ResultCode == WxPayConst.SUCCESS;
        }

        protected override bool ValidateSign(string notify, WxPayAccount account)
        {
            //var result = WxPayDataBuilder.FromXml<WechatNotify>(notify);
            return WxPayUtil.ValidateSign(notify, account);
        }

        protected override string Succuess(WxPayAccount account)
        {
            return WxPayConst.CallbackSuccess;
        }



        protected override async Task<RefundCreateResult> DoRefund(RefundOrder order, WxPayAccount account)
        {
            //取订单支付日期
            var payOrder = await _payOrderRepository.GetAsync(order.PayOrderId);
            if (payOrder == null)
            {
                _log.Error("退款时未找到支付单,退款单号:{0},支付单号:{1}", order.Id, order.PayOrderId);
                return null;
            }
            //如果是当天的就从未结算资金退款，否则从可用余额退款
            var refundSource = payOrder.PaymentTime.Date == DateTime.Now.Date
                ? WxPayConst.FromUnsettled
                : WxPayConst.FromRecharge;
            //调起微信退款接口
            var result = await WxPayUtil.Refund(order, account, refundSource);
            //如果提示余额不足，则更改退款渠道重新发起退款
            if (result?.ResultCode == "NOTENOUGH" || result?.ErrCode == "NOTENOUGH")
            {
                //第二次退款转换退款资金来源
                refundSource = refundSource == WxPayConst.FromRecharge ? WxPayConst.FromUnsettled : WxPayConst.FromRecharge;
                result = await WxPayUtil.Refund(order, account, refundSource);
            }
            var refundResult = new RefundCreateResult { State = ResultState.Watting };
            //操作过于频繁，稍后再试
            if (result?.ErrCode == "BIZERR_NEED_RETRY")
                return refundResult;
            //退款创建成功 
            if (result?.ResultCode == WxPayConst.SUCCESS && result.ReturnCode == WxPayConst.SUCCESS)
            {
                refundResult.State = ResultState.Success;
                refundResult.TransactionId = result.TransactionId;
                return refundResult;
            }
            //如果响应为系统错误，则直接跳过，等待下一次重复执行，其它响应均视为退款失败
            if (result?.ResultCode == "SYSTEMERROR" || result?.ErrCode == "SYSTEMERROR")
                return refundResult;
            refundResult.State = ResultState.Failed;
            refundResult.ErrCode = result?.ErrCode;
            refundResult.ErrMsg = string.IsNullOrEmpty(result?.ErrCodeDes) ? result?.ReturnMsg : result.ErrCodeDes;
            return refundResult;
        }

        protected override bool ValidateRefundAccount(WxPayAccount account, WxPayAccount currentAccount, out ResponseCode code)
        {
            code = ResponseCode.Error;
            //如果账号有变更，且商户号不一致，则这笔退款单无法处理，直接作失败处理
            if (currentAccount?.Version != account.Version && currentAccount?.MchId != account.MchId)
            {
                code = ResponseCode.AccountChanged;
                return false;
            }
            //如果微信退款账号未上传退款证书，则作失败处理，因为微信退款发起请求时需要退款证书及证书密钥
            if (currentAccount?.Certificate == null)
            {
                code = ResponseCode.NoRefundCert;
                return false;
            }
            return true;
        }

        /// <summary>
        /// 校验是否能享受优惠
        /// </summary>
        /// <param name="config"></param>
        /// <param name="userId"></param>
        /// <returns></returns>
        private async Task<bool> CheckIsCanEnjoyFavor(GoodsTagConfig config, PaymentOrder order)
        {
            if (!config.AppIds.Contains(order.PayTarget))
            {
                return false;
            }
            if (config.Type == GoodsTagType.User)
            {
                string userKey = $"{order.UserId}_{config.ID}";
                if (!await _goodsTagBindUserInfoRep.Exists(userKey))
                {
                    return false;
                }
            }
            else
            {
                if (config.MallIds == null || config.MallIds.Count() <= 0 || !config.MallIds.Contains(order.MallId))
                {
                    return false;
                }
            }
            if (config.EnjoyLimit == 0)
            {
                return true;
            }
            string key = GetEnjoyFavorCacheKey(config.ID);
            string enjoyedFavorCountStr = distributedCache.HashGet(key, order.UserId.ToString());
            //已享受优惠次数
            int enjoyedFavorCount = 0;
            if (!string.IsNullOrEmpty(enjoyedFavorCountStr))
            {
                int.TryParse(enjoyedFavorCountStr, out enjoyedFavorCount);
            }
            return config.EnjoyLimit > enjoyedFavorCount;
        }

        private string GetEnjoyFavorCacheKey(long configId)
        {
            return "pay:goodstag:configId_" + configId;
        }

    }
}
