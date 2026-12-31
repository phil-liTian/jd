using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity.Exceptions;
using Mc.PayCenter.Entity.TaskModel;
using Mc.PayCenter.Enum;
using Mc.PayCenter.IProvider;
using Mc.PayCenter.IService;
using Mc.PayCenter.Protocol;
using Mc.PayCenter.Util;

namespace Mc.PayCenter.Service
{
    [DependencyIoc(typeof(IApplyBusinessService))]
    public class ApplyBusinessService : IApplyBusinessService
    {
        readonly Log _log;
        readonly ISubmitApplyMentOrderTaskRepository _taskRepository;

        readonly IShopPayAccountService _shopPayAccountService;

        readonly IJdaShopApplyMentsInfoRepository _jdaApplyMentInfoRep;

        readonly IJdaShopApplyMentOrderRepository _jdaApplyMentOrderRep;

        readonly IJdaShopApplyMentOrderStateRepository _jdaOrderStateInfoRep;

        readonly IShopApplyMentOrderRepository _shopApplyMentOrderRep;

        private Microsoft.Extensions.DependencyInjection.IServiceCollection services = null;


        public ApplyBusinessService(Microsoft.Extensions.DependencyInjection.IServiceCollection _services)
        {

            services = _services;
            _log = new Log(nameof(ApplyBusinessService));

            _taskRepository = Util.ObjectFactory.GetInstance<ISubmitApplyMentOrderTaskRepository>(_services);

            _shopPayAccountService = Util.ObjectFactory.GetInstance<IShopPayAccountService>(_services);

            _jdaApplyMentInfoRep = Util.ObjectFactory.GetInstance<IJdaShopApplyMentsInfoRepository>(_services);

            _jdaApplyMentOrderRep = Util.ObjectFactory.GetInstance<IJdaShopApplyMentOrderRepository>(_services);

            _jdaOrderStateInfoRep = Util.ObjectFactory.GetInstance<IJdaShopApplyMentOrderStateRepository>(_services);

            _shopApplyMentOrderRep = Util.ObjectFactory.GetInstance<IShopApplyMentOrderRepository>(_services);

        }
        /// <summary>
        /// 提交进件工单
        /// </summary>
        /// <param name="task"></param>
        /// <returns></returns>
        public async Task<bool> SubmitApplyMentOrderAsync(SubmitApplyMentOrderTask task)
        {
            if (task.RetryCount >= 1)
            {
                task.ErrMsg += "超出重试次数";
                await _taskRepository.InsertOrUpdateAsync(task);
                return true;
            }
            IApplyProvider provider = ObjectFactory.GetInstance<IApplyProvider>(services, task.ApplyChannel);
            if (provider == null)
            {
                task.ErrMsg += ResponseCode.ChannelNotSupportFund.Description();
                task.RetryCount += 1;
                await _taskRepository.InsertOrUpdateAsync(task);
                return false;
            }

            //获取商户账号
            var shopAccount = await _shopPayAccountService.GetNormalShopAccountById(task.ShopAccountId);
            if (shopAccount == null || shopAccount.ID <= 0)
            {
                task.ErrMsg += ResponseCode.ShopPayAccountIsError.Description();
                task.RetryCount += 1;
                await _taskRepository.InsertOrUpdateAsync(task);
                return false;
            }
            var submitResult = await provider.SubmitApplyMentOrder(shopAccount.ID, shopAccount.MallId, task.ApplyChannel);
            if (submitResult.IsSuccess)
            {
                task.ErrMsg += submitResult.Message;
                await _taskRepository.InsertOrUpdateAsync(task);
                return true;
            }
            else
            {
                task.ErrMsg += submitResult.Message;
                task.RetryCount += 1;
                await _taskRepository.InsertOrUpdateAsync(task);
                return false;
            }
        }

        /// <summary>
        /// 验证打款金额
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<PayResponse<bool>> SubmitVerifyAmount(ApplyMentVerifyAmountRequest request)
        {
            PayResponse<bool> payResponse = new PayResponse<bool>()
            {
                Code = 1,
                Data = false
            };
            if (string.IsNullOrEmpty(request.Body) || request.Id <= 0)
            {
                throw new McPayException(ResponseCode.InvalidParam, "验证打款金额");
            }
            try
            {
                if (request.ApplyChannel == ApplyChannelType.JdaWhiteBill)
                {
                    IApplyProvider provider = ObjectFactory.GetInstance<IApplyProvider>(services, ApplyChannelType.JdaWhiteBill);
                    if (provider == null)
                    {
                        throw new McPayException(ResponseCode.ChannelNotSupportFund);
                    }

                    var response = await provider.SubmitVerifyAmount(request.Id, request.MallId, ApplyChannelType.JdaWhiteBill, request.Body);

                    if (response.IsSuccess == true)
                    {
                        payResponse.Data = true;
                    }
                    else
                    {
                        payResponse.Message = response.Message;
                    }
                }
                return payResponse;
            }
            catch (Exception ex)
            {
                _log.Info("验证打款金额异常:" + ex.Message);
            }
            return payResponse;
        }


        /// <summary>
        /// 获取商户进件相关信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<PayResponse<GetAccountApplyMessageResponse>> GetAccountApplyMessage(GetAccountApplyMessageRequest request)
        {
            PayResponse<GetAccountApplyMessageResponse> result = new PayResponse<GetAccountApplyMessageResponse>()
            {
                Code = (int)ResponseCode.Success,
                Message = ResponseCode.Success.Description(),
                Data = new GetAccountApplyMessageResponse() { }
            };
            //校验参数
            if (request.PayChannel == (int)PayChannel.None || (request.ShopId < 0 && (string.IsNullOrEmpty(request.ShopNum) || string.IsNullOrEmpty(request.MchNo))))
            {
                result.Code = (int)ResponseCode.ParameterError;
                result.Message = ResponseCode.ParameterError.Description();
                return result;
            }
            var shopAccount = await _shopPayAccountService.QueryShopAccountByShopNum(request.PayChannel, request.MchNo, request.ShopNum, request.ShopId);
            if (shopAccount == null || shopAccount.ID <= 0)
            {
                result.Code = (int)ResponseCode.ShopPayAccountIsNotExist;
                result.Message = ResponseCode.ShopPayAccountIsNotExist.Description();
                return result;
            }
            //拼接进件记录Id
            ApplyChannelType applyChannel = PayChannelConvertToApplyChannel(request.PayChannel);
            string recordId = $"{shopAccount.ID}_{(int)applyChannel}";
            //查询渠道进件记录
            var applyMessage = new GetAccountApplyMessageResponse()
            {
                ApplyMentStatus = ApplyMentStatus.None
            };

            applyMessage.MallId = shopAccount.MallId;
            applyMessage.ShopId = shopAccount.ShopID;
            applyMessage.ShopState = shopAccount.ShopStatus;
            var applyRecord = await _shopPayAccountService.GetShopApplyRecordById(recordId);
            if (applyRecord != null)
            {
                applyMessage.ApplyMentStatus = applyRecord.ApplyMentStatus;
                applyMessage.ApplyMentStatusDesc = applyRecord.ApplyMentStatus.Description();
                if (applyRecord.ApplyMentStatus == ApplyMentStatus.ApplyFailed || applyRecord.ApplyMentStatus == ApplyMentStatus.Applying)
                {
                    var applyOrder = await _shopApplyMentOrderRep.GetOrderByShopAccountId(shopAccount.ID);

                    if (applyOrder != null && applyOrder.WxMerchantState == MerchantState.Rejected)
                    {
                        applyMessage.ApplyMentStatusDesc = applyOrder != null && !string.IsNullOrEmpty(applyOrder?.RejectReason) ? applyOrder.RejectReason : "";
                        applyMessage.ApplyMentStatus = ApplyMentStatus.ApplyFailed;
                    }
                }
            }
            result.Data = applyMessage;
            return result;
        }


        /// <summary>
        /// 支付渠道和进件渠道转换
        /// </summary>
        /// <param name="channel"></param>
        /// <returns></returns>
        private ApplyChannelType PayChannelConvertToApplyChannel(int channel)
        {
            ApplyChannelType applyChannel = ApplyChannelType.None;
            switch (channel)
            {
                case (int)PayChannel.JdaWhiteBill:
                    applyChannel = ApplyChannelType.JdaWhiteBill;
                    break;
                case (int)PayChannel.JdaHeLiQrPay:
                case (int)PayChannel.JdaWxPay:
                case (int)PayChannel.JdaAliPay:
                case (int)PayChannel.JdaWxMinPay:
                case (int)PayChannel.JdaUmsPay:
                    applyChannel = ApplyChannelType.JdaHeLiQrPay;
                    break;
                case (int)PayChannel.JdaHeLiPosPay:
                    applyChannel = ApplyChannelType.JdaHeLiPosPay;
                    break;

                case (int)PayChannel.WxPayNew:
                    applyChannel = ApplyChannelType.WxPayNew;
                    break;

                case (int)PayChannel.WxBusinessCirclePay:
                    applyChannel = ApplyChannelType.WxBusinessCirclePay;
                    break;
            }
            return applyChannel;
        }

        /// <summary>
        ///维护分账关系
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<PayResponse<ProfitShareRelationMaintainResponse>> SubmitAddShareProfitReceiver(ProfitShareRelationMaintainRequest request)
        {
            PayResponse<ProfitShareRelationMaintainResponse> payResponse = new PayResponse<ProfitShareRelationMaintainResponse>()
            {
                Code = 1,
                Data = new ProfitShareRelationMaintainResponse()
                {
                    AddSuccess = false
                }
            };

            if (string.IsNullOrEmpty(request.Body) || request.Id <= 0)
            {
                throw new McPayException(ResponseCode.InvalidParam, "绑定收款账号");
            }
            try
            {
                IApplyProvider provider = ObjectFactory.GetInstance<IApplyProvider>(services, request.ApplyChannel);
                if (provider == null)
                {
                    throw new McPayException(ResponseCode.ChannelNotSupportFund);
                }
                var response = await provider.SubmitAddShareProfitReceiver(request.Id, request.MallId, request.Body, request.ApplyChannel);

                if (!response.IsSuccess)
                {
                    throw new McPayException(ResponseCode.MaintainProfitShareRelationFaild, response.Message);
                }
                return payResponse;
            }
            catch (McPayException mcEx)
            {
                payResponse.Message = mcEx.Msg;
                payResponse.Code = (int)ResponseCode.MaintainProfitShareRelationFaild;
            }

            catch (Exception ex)
            {
                payResponse.Code = (int)ResponseCode.MaintainProfitShareRelationFaild;
                payResponse.Message = ex.Message;
            }
            return payResponse;
        }



        /// <summary>
        /// 上传附件
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<PayResponse<SubmitAttachUploadResult>> SubmitAttachUpload(SubmitAttachUploadRequest request)
        {
            PayResponse<SubmitAttachUploadResult> payResponse = new PayResponse<SubmitAttachUploadResult>()
            {
                Code = 1,
                Data = new SubmitAttachUploadResult()
                {
                    WxMediaId = ""
                }
            };
            if (string.IsNullOrEmpty(request.Body) || (request.Id <= 0 && request.MallId <= 0))
            {
                throw new McPayException(ResponseCode.InvalidParam, "上传附件");
            }
            try
            {
                if (request.ApplyCategories == ApplyCategories.WxBusinessCircle)
                {
                    IApplyProvider provider = ObjectFactory.GetInstance<IApplyProvider>(services, ApplyChannelType.WxBusinessCirclePay);
                    if (provider == null)
                    {
                        throw new McPayException(ResponseCode.ChannelNotSupportFund);
                    }

                    var response = await provider.AttachUpload(request.Id, request.MallId, ApplyChannelType.WxBusinessCirclePay, request.Body);

                    if (response.IsSuccess == true)
                    {
                        payResponse.Data = new SubmitAttachUploadResult()
                        {
                            WxMediaId = response.ChannelRspData
                        };
                    }
                    else
                    {
                        payResponse.Code = (int)ResponseCode.AttachUploadFaild;
                        payResponse.Message = response.Message;
                    }
                }
                return payResponse;
            }
            catch (Exception ex)
            {
                var mcEx = ex as McPayException;
                if (mcEx != null)
                {
                    payResponse.Message = mcEx.Msg;
                    payResponse.Code = (int)ResponseCode.AttachUploadFaild;
                }
                else
                {
                    payResponse.Code = (int)ResponseCode.AttachUploadFaild;
                    payResponse.Message = ex.Message;
                }
            }
            return payResponse;
        }
    }
}