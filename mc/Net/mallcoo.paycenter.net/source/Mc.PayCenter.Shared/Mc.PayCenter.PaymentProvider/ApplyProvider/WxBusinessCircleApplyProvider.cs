using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.Apply;
using Mc.PayCenter.Entity.Exceptions;
using Mc.PayCenter.Entity.PayAccountConfig;
using Mc.PayCenter.Enum;
using Mc.PayCenter.Enum.Apply;
using Mc.PayCenter.IProvider;
using Mc.PayCenter.ProviderEntity;
using Mc.PayCenter.SDK;
using Mc.PayCenter.SDK.Apply;
using Mc.PayCenter.Util;
using MongoDB.Bson;
using MongoDB.Bson.Serialization;
using Newtonsoft.Json;
using System.Text;

namespace Mc.PayCenter.PaymentProvider.ApplyProvider
{
    /// <summary>
    /// 商圈收付通进件相关实现
    /// </summary>
    [DependencyIoc(typeof(IApplyProvider), ApplyChannelType.WxBusinessCirclePay)]
    public class WxBusinessCircleApplyProvider : BaseApplyProvider<WxBusinessApplyAccount>
    {

        protected readonly ISharingProfitReceiverRepository _sharingProfitReceiverRep;
        //微信收付通进件工单
        protected readonly IShopWxApplyMentOrderRepository _shopWxApplyMentOrderRep;
        //微信收付通进件信息
        protected readonly IShopWxApplyMentsInfoRepository _shopWxApplyMentsInfoRep;
        //进件状态表
        protected readonly IShopApplyMentOrderStateRepository _applyMentOrderStateRep;

        private Log _log = null;
        public WxBusinessCircleApplyProvider(Microsoft.Extensions.DependencyInjection.IServiceCollection _services):base(_services)
        {
            _sharingProfitReceiverRep = ObjectFactory.GetInstance<ISharingProfitReceiverRepository>(_services);

            _shopWxApplyMentOrderRep = ObjectFactory.GetInstance<IShopWxApplyMentOrderRepository>(_services);

            _shopWxApplyMentsInfoRep = ObjectFactory.GetInstance<IShopWxApplyMentsInfoRepository>(_services);

            _applyMentOrderStateRep = ObjectFactory.GetInstance<IShopApplyMentOrderStateRepository>(_services);
            //日志初始化
            _log = new Log("WxBusinessCircleApplyProvider");
        }
        /// <summary>
        /// 申请进件
        /// </summary>
        /// <param name="shopAccount"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        public override async Task<ChannelRspResult> ApplyMentOrderSubmit(ShopAccount shopAccount, WxBusinessApplyAccount account)
        {
            ChannelRspResult response = new ChannelRspResult()
            {
                IsSuccess = false
            };

            bool applySuccess = false;
            try
            {
                var applyMentInfo = await _shopWxApplyMentsInfoRep.GetInfoByAccountIdAndCategories(shopAccount.ID, ApplyCategories.WxBusinessCircle);

                if (applyMentInfo == null)
                {
                    throw new McPayException(ResponseCode.ApplyMentInfoNotFound);
                }

                //获取进件工单
                ShopWxApplyMentOrder order = await _shopWxApplyMentOrderRep.GetOrderByAccountIdAndCategories(applyMentInfo.AccountId, ApplyCategories.WxBusinessCircle);
                if (order != null && order.WxMerchantState != MerchantState.Frozen && order.WxMerchantState != MerchantState.Rejected)
                {
                    throw new McPayException(ResponseCode.ApplyMentOrderStateIsError);
                }

                var out_request_no = "Circle_MallcooApply_" + applyMentInfo.AccountId + "_" + applyMentInfo.ID;
                //调用

                MerchantState merchantState = MerchantState.Rejected;
                var result = await WxBusinessCircleApplyUtil.CreateApplyMentOrder(applyMentInfo, account);

                if (result != null)
                {
                    if (result.IsSuccess)
                    {
                        merchantState = MerchantState.Checking;
                        response.IsSuccess = true;
                        applySuccess = true;
                    }
                    shopAccount.UpdateTime = DateTime.Now;
                    shopAccount.Updator = applyMentInfo.Updator;
                    shopAccount.UpdatorId = applyMentInfo.UpdatorId;
                    await _shopPayAccountService.UpdateOneShopAccount(shopAccount);

                    #region 更新进件记录

                    //更新进件记录
                    ShopApplyRecord record = new ShopApplyRecord
                    {
                        MallId = shopAccount.MallId,
                        ShopAccountId = shopAccount.ID,
                        ShopId = shopAccount.ShopID,
                        ApplyMentStatus = ApplyMentStatus.Applying,
                        ShopShortName = applyMentInfo.MerchantName,
                        OrganizationType = (int)ReceiversType.MERCHANT_ID,
                        ApplyChannel = ApplyChannelType.WxBusinessCirclePay,
                        Name = shopAccount.ShopName,
                        AccountType = shopAccount.AccountType,
                        ChannelMerchantNum = "",
                        ChannelShopNum = "",
                        ChannelSettleNum = "",
                        ChannelMchId = "",
                        UpdateTime = DateTime.Now,
                        UpdatorId = applyMentInfo.UpdatorId,
                        Updator = applyMentInfo.Updator,
                        ID = $"{shopAccount.ID}_{(int)ApplyChannelType.WxBusinessCirclePay}"
                    };
                    await _shopPayAccountService.InsertOrUpdateChannelApplyRecord(record);
                    #endregion

                    #region 进件工单

                    //验证进件工单
                    if (order == null || order.ID <= 0)
                    {
                        order = new ShopWxApplyMentOrder
                        {
                            MallId = shopAccount.AccountType != MerchantAccountType.MallcooPlatform ? applyMentInfo.MallId : 0,
                            AccountId = applyMentInfo.AccountId,
                            ApplyMentOrderId = applySuccess ? result.out_request_no : out_request_no,
                            AccountType = shopAccount.AccountType,
                            ApplyTime = DateTime.Now,
                            ApplyUserId = applyMentInfo.UpdatorId,
                            ApplyUserName = applyMentInfo.Updator,
                            ApplyCategories = ApplyCategories.WxBusinessCircle,
                            CreateTime = DateTime.Now,
                            ChannelOrderId = applySuccess ? result.applyment_id : "",
                            OrganizationType = applyMentInfo.OrganizationType,
                            ShopId = applyMentInfo.ShopId,
                            ShopShortName = applyMentInfo.ShopShortName,
                            ShopName = applyMentInfo.StoreName,
                            UpdateTime = DateTime.Now,
                            WxMerchantState = merchantState,
                            RejectReason = applySuccess ? "" : result.message,
                            LegalPerson = applyMentInfo.LegalPerson,
                            ContactName = applyMentInfo.ContactName,
                            MerchantName = applyMentInfo.MerchantName,
                            MallShopName = applyMentInfo.MallShopName
                        };
                    }
                    else
                    {
                        order.WxMerchantState = merchantState;
                        order.UpdateTime = DateTime.Now;
                        order.ApplyUserId = applyMentInfo.UpdatorId;
                        order.ApplyUserName = applyMentInfo.Updator;
                        order.RejectReason = applySuccess ? "" : result.message;
                        order.OrganizationType = applyMentInfo.OrganizationType;
                        order.ShopShortName = applyMentInfo.ShopShortName;
                        order.ShopName = applyMentInfo.StoreName;
                        order.LegalPerson = applyMentInfo.LegalPerson;
                        order.ContactName = applyMentInfo.ContactName;
                        order.MerchantName = applyMentInfo.MerchantName;
                        order.MallShopName = applyMentInfo.MallShopName;
                        order.ApplyMentOrderId = applySuccess ? result.out_request_no : out_request_no;
                        if (applySuccess)
                        {
                            order.ChannelOrderId = result.applyment_id;
                        }
                    }

                    if (order.ID > 0)
                    {
                        //跟新进件单
                        await _shopWxApplyMentOrderRep.InsertOrUpdateAsync(order);
                    }
                    else
                    {
                        await _shopWxApplyMentOrderRep.InsertAsync(order);
                    }
                    #endregion

                    #region 进件工单状态表信息

                    //获取进件工单状态表信息
                    ShopApplyMentOrderState shopApplyMentOrderState = await _applyMentOrderStateRep.GetAsync(out_request_no);
                    if (shopApplyMentOrderState == null)
                    {
                        shopApplyMentOrderState = new ShopApplyMentOrderState
                        {
                            ID = out_request_no,
                            Channel = ApplyMentChannel.WeiXin,
                            ChannelOrderId = applySuccess ? result.applyment_id : "",
                            UpdateTime = DateTime.Now,
                            ApplymentState = merchantState,
                            CreateTime = DateTime.Now,
                            IsNeedEditVerify = true
                        };
                    }
                    else
                    {
                        shopApplyMentOrderState.UpdateTime = DateTime.Now;
                        shopApplyMentOrderState.ApplymentState = merchantState;
                        if (applySuccess)
                        {
                            shopApplyMentOrderState.ChannelOrderId = result.applyment_id;
                        }
                    }
                    shopApplyMentOrderState.FinishResult = new FinishResult();
                    shopApplyMentOrderState.RejectedResult = new RejectedResult();
                    shopApplyMentOrderState.FrozenResult = new FrozenResult();
                    shopApplyMentOrderState.SignResult = new SignResult();
                    shopApplyMentOrderState.VerifyResult = new VerifyResult();
                    await _applyMentOrderStateRep.InsertOrUpdateAsync(shopApplyMentOrderState);
                    #endregion
                }
                else
                {
                    throw new McPayException(ResponseCode.Error);
                }
            }
            catch (Exception ex)
            {
                throw new McPayException(ResponseCode.CreateApplyMentOrderFaild, ex.Message);
            }

            if (applySuccess)
            {
                response.IsSuccess = true;
            }
            return response;
        }


        /// <summary>
        /// 修改结算信息
        /// </summary>
        /// <param name="accountId"></param>
        /// <param name="account"></param>
        /// <param name="body"></param>
        /// <returns></returns>
        public override async Task<ChannelRspResult> ModifySettlement(long accountId, WxBusinessApplyAccount account, string body)
        {
            ChannelRspResult response = new ChannelRspResult()
            {
                IsSuccess = false
            };
            var request = JsonConvert.DeserializeObject<Protocol.ModifySettleMentRequest>(body);
            if (request == null)
            {
                return response;
            }
            var result = await WxBusinessCircleApplyUtil.ModifySettlement(request, account);

            if (result == null)
            {
                response.IsSuccess = true;
            }
            else
            {
                response.Message = result.message;
            }
            return response;
        }
        /// <summary>
        /// 查询进件工单状态
        /// </summary>
        /// <param name="shopAccount"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        public override async Task<QueryApplyMentStateResult> QueryApplyState(ShopAccount shopAccount, WxBusinessApplyAccount account)
        {
            QueryApplyMentStateResult response = new QueryApplyMentStateResult()
            {
                IsSuccess = false
            };

            long mchId = shopAccount.ID;
            var applyOrder = await _shopWxApplyMentOrderRep.GetOrderByAccountIdAndCategories(mchId, ApplyCategories.WxBusinessCircle);
            if (applyOrder == null || string.IsNullOrEmpty(applyOrder.ApplyMentOrderId))
            {
                _log.Info("商户支付账号:{0},商圈收付通进件工单不存在", mchId);
                response.Message = string.Format("商户支付账号:{0}，商圈收付通工单异常，{1}", mchId, ResponseCode.ApplyMentOrderNotFound.Description());
                return response;
            }
            var result = await WxBusinessCircleApplyUtil.QueryApplyMentState(applyOrder.ApplyMentOrderId, account);

            if (result.IsSuccess)
            {
                //原始状态
                var oldState = applyOrder.WxMerchantState;
                ShopApplyMentOrderState shopApplyMentOrderState = await _applyMentOrderStateRep.GetAsync(applyOrder.ApplyMentOrderId);
                if (shopApplyMentOrderState == null)
                {
                    shopApplyMentOrderState = new ShopApplyMentOrderState
                    {
                        ID = applyOrder.ApplyMentOrderId,
                        ChannelOrderId = applyOrder.ChannelOrderId,
                        Channel = ApplyMentChannel.WxCircle,
                        CreateTime = DateTime.Now,
                    };
                }
                shopApplyMentOrderState.FinishResult = new FinishResult();
                shopApplyMentOrderState.RejectedResult = new RejectedResult();
                shopApplyMentOrderState.FrozenResult = new FrozenResult();
                shopApplyMentOrderState.SignResult = new SignResult();
                shopApplyMentOrderState.VerifyResult = new VerifyResult();
                shopApplyMentOrderState.UpdateTime = DateTime.Now;
                if (result.applyment_state == "FINISH")
                {
                    //判断是否绑定分账接收方
                    string id = $"{shopAccount.ID}_{(int)ApplyChannelType.WxBusinessCirclePay}";
                    var isBinded = await _sharingProfitReceiverRep.IsExist(result.sub_mchid, account.PAccountId);
                    if (!isBinded)
                    {
                        //添加分账方
                        var resultReceivers = await WxBusinessCircleApplyUtil.ReceiversAdd(result.sub_mchid, applyOrder.MerchantName, account);
                        if (resultReceivers.IsSuccess == false)
                        {
                            response.Message = "添加分账接收方异常：" + resultReceivers.message;
                            return response;
                        }
                        //添加猫酷分账接收方
                        SharingProfitReceiver shareReceiver = new SharingProfitReceiver()
                        {
                            MallId = shopAccount.MallId,
                            PAccountId = account.PAccountId,
                            PMchNo = account.ServiceMchNo,
                            Appid = account.ServiceAppId,
                            MchNo = result.sub_mchid,
                            MchName = applyOrder.MerchantName,
                            Type = ReceiversType.MERCHANT_ID,
                            RelationType = ReceiversRelationType.PLATFORM,
                            BindState = ReceiverBindState.Binded,
                            CreateTime = DateTime.Now
                        };
                        await _sharingProfitReceiverRep.InsertAsync(shareReceiver);
                    }

                    //更新进件工单
                    applyOrder.WxMerchantState = MerchantState.Finish;
                    applyOrder.MchId = result.sub_mchid;
                    await _shopWxApplyMentOrderRep.UpdateSuccessState(applyOrder);

                    //更新进件工单状态
                    shopApplyMentOrderState.ApplymentState = MerchantState.Finish;
                    shopApplyMentOrderState.FinishResult = new FinishResult
                    {
                        CreateTime = DateTime.Now,
                        SubMchid = result.sub_mchid
                    };
                    //只有待激活得商户，需要更新支付业务状态
                    if (shopAccount.PayBusinessStatus == PayBusinessStatus.WaitActive)
                    {
                        //更改商户表支付业务状态
                        await _shopPayAccountService.SuccessDoSetShopAccount(mchId);
                    }

                    //渠道扩展信息
                    WxBusinessCirclePayExtend wxbCircleExt = new WxBusinessCirclePayExtend()
                    {
                        PlatformAccountID = account.PAccountId,
                        ChargeType = shopAccount.ChargeType.HasValue ? (ShopChargeType)shopAccount.ChargeType : ShopChargeType.Mall,
                        ShopChargeRate = shopAccount.ShopChargeRate
                    };
                    //新增商户渠道支付账号配置
                    ShopChannelPayAccountConfig channelPayAccount = new ShopChannelPayAccountConfig
                    {
                        ID = $"{mchId}_{(int)PayChannel.WxBusinessCirclePay}",
                        MallId = applyOrder.MallId,
                        MchNum = applyOrder.MchId,
                        ShopAccountId = mchId,
                        ShopID = applyOrder.ShopId,
                        Channel = (int)PayChannel.WxBusinessCirclePay,
                        CustomerNum = applyOrder.MchId,
                        UpdateTime = DateTime.Now,
                        ChannelAccountExt = wxbCircleExt.ToBsonDocument()
                    };
                    await _shopPayAccountService.UpdateShopChannelPayAccountConfig(channelPayAccount);

                    //更新进件记录
                    ShopApplyRecord record = new ShopApplyRecord
                    {
                        MallId = shopAccount.MallId,
                        ShopAccountId = shopAccount.ID,
                        ShopId = shopAccount.ShopID,
                        ApplyMentStatus = ApplyMentStatus.ApplyFinished,
                        ShopShortName = applyOrder.MerchantName,
                        OrganizationType = (int)ReceiversType.MERCHANT_ID,
                        ApplyChannel = ApplyChannelType.WxBusinessCirclePay,
                        Name = shopAccount.ShopName,
                        AccountType = shopAccount.AccountType,
                        ChannelMerchantNum = applyOrder.MchId,
                        ChannelShopNum = "",
                        ChannelSettleNum = "",
                        ChannelMchId = applyOrder.MchId,
                        UpdateTime = DateTime.Now,
                        UpdatorId = applyOrder.ApplyUserId,
                        Updator = applyOrder.ApplyUserName,
                        ID = $"{shopAccount.ID}_{(int)ApplyChannelType.WxBusinessCirclePay}"
                    };
                    await _shopPayAccountService.InsertOrUpdateChannelApplyRecord(record);


                    //获取聚合配置关联关系
                    string relationId = $"{shopAccount.ID}_{(int)ApplyCategories.WxBusinessCircle}";
                    var applyConfigRelation = await _shopPayAccountService.QueryApplyConfigRelationById(relationId);
                    if (applyConfigRelation == null)
                    {
                        //判断进件账号是否存在
                        var originalApplyAccountConfig = await _shopPayAccountService.GetApplyAccountConfig(result.sub_mchid, ApplyCategories.WxBusinessCircle);

                        if (originalApplyAccountConfig == null)
                        {
                            //获取进件信息
                            var applyMentInfo = await _shopWxApplyMentsInfoRep.GetInfoByAccountIdAndCategories(shopAccount.ID, ApplyCategories.WxBusinessCircle);

                            //渠道扩展信息
                            WxBusineseAccountExtend wxBusinessExt = new WxBusineseAccountExtend
                            {
                                AccountBank = applyMentInfo.AccountBank,
                                MerchantName = applyMentInfo.MerchantName,
                                OrganizationType = applyMentInfo.OrganizationType,
                                ContactName = applyMentInfo.ContactName,
                                ContactType = applyMentInfo.ContactType
                            };
                            string accountNumber = applyMentInfo.AccountNumber;
                            string showNumber = string.Empty;
                            if (!string.IsNullOrEmpty(accountNumber) && accountNumber.Length > 4)
                            {
                                showNumber = "****" + accountNumber.Substring(accountNumber.Length - 4, 4);
                            }
                            wxBusinessExt.BankAccountNum = showNumber;

                            //添加进件账号配置表
                            ApplyAccountConfig applyAccountConfig = new ApplyAccountConfig
                            {
                                ChannelMerchantNum = result.sub_mchid,
                                ShopDepositType = ShopDepositType.Mall,
                                ApplyCategories = ApplyCategories.WxBusinessCircle,
                                MallId = applyMentInfo.MallId,
                                UpdateTime = DateTime.Now,
                                ApplyAccountExtend = wxBusinessExt.ToBsonDocument()
                            };
                            //插入数据
                            await _shopPayAccountService.InsertOrUpdateApplyAccountConfig(applyAccountConfig);

                            //添加关联关系

                            if (applyAccountConfig.ID > 0)
                            {
                                ShopApplyConfigRelation relation = new ShopApplyConfigRelation()
                                {
                                    ID = $"{shopAccount.ID}_{(int)ApplyCategories.WxBusinessCircle}",
                                    ShopAccountId = shopAccount.ID,
                                    ApplyConfigId = applyAccountConfig.ID,
                                    MallId = applyOrder.MallId,
                                    ApplyCategories = ApplyCategories.WxBusinessCircle,
                                    UpdateTime = DateTime.Now,
                                    Updator = applyOrder.ApplyUserName,
                                    UpdatorId = applyOrder.ApplyUserId
                                };
                                //插入数据
                                await _shopPayAccountService.InsertOrUpdateShopApplyConfigRelation(relation);
                            }
                        }
                    }
                }
                else
                {
                    if (result.applyment_state == "CHECKING")
                    {
                        applyOrder.WxMerchantState = MerchantState.Checking;
                    }
                    else if (result.applyment_state == "ACCOUNT_NEED_VERIFY")
                    {
                        applyOrder.WxMerchantState = MerchantState.AccountNeedVerify;
                        shopApplyMentOrderState.ApplymentState = MerchantState.AccountNeedVerify;
                        shopApplyMentOrderState.VerifyResult = new VerifyResult
                        {
                            LegalValidationUrl = result.legal_validation_url,
                        };
                        //添加账户验证截止时间
                        if (!string.IsNullOrEmpty(result.legal_validation_url) && shopApplyMentOrderState.IsNeedEditVerify.HasValue && shopApplyMentOrderState.IsNeedEditVerify == true)
                        {
                            shopApplyMentOrderState.VerifyExpireTime = DateTime.Now.AddDays(9);
                            shopApplyMentOrderState.IsNeedEditVerify = false;
                        }

                        if (result.account_validation != null)
                        {
                            shopApplyMentOrderState.VerifyResult.AccountName = result.account_validation.account_name;
                            shopApplyMentOrderState.VerifyResult.AccountNo = result.account_validation.account_no;
                            shopApplyMentOrderState.VerifyResult.PayAmount = result.account_validation.pay_amount;
                            shopApplyMentOrderState.VerifyResult.DestinationAccountNumber = result.account_validation.destination_account_number;
                            shopApplyMentOrderState.VerifyResult.DestinationAccountName = result.account_validation.destination_account_name;
                            shopApplyMentOrderState.VerifyResult.DestinationAccountBank = result.account_validation.destination_account_bank;
                            shopApplyMentOrderState.VerifyResult.City = result.account_validation.city;
                            shopApplyMentOrderState.VerifyResult.Remark = result.account_validation.remark;
                            shopApplyMentOrderState.VerifyResult.Deadline = result.account_validation.deadline;
                        }

                    }
                    else if (result.applyment_state == "AUDITING")
                    {
                        applyOrder.WxMerchantState = MerchantState.Auditing;
                        shopApplyMentOrderState.ApplymentState = MerchantState.Auditing;
                    }
                    else if (result.applyment_state == "REJECTED")
                    {
                        applyOrder.WxMerchantState = MerchantState.Rejected;
                        shopApplyMentOrderState.ApplymentState = MerchantState.Rejected;
                        shopApplyMentOrderState.RejectedResult = new RejectedResult
                        {
                            CreateTime = DateTime.Now,
                        };
                        StringBuilder reason = new StringBuilder();
                        OrderAuditDetail detail;
                        shopApplyMentOrderState.RejectedResult.RejectedReason = new List<OrderAuditDetail>();
                        foreach (var item in result.audit_detail)
                        {
                            detail = new OrderAuditDetail();
                            detail.ParamName = item.param_name;
                            detail.RejectReason = item.reject_reason;
                            shopApplyMentOrderState.RejectedResult.RejectedReason.Add(detail);
                            reason.Append(item.reject_reason + "<br/>");
                        }
                        applyOrder.RejectReason = reason.ToString();
                    }
                    else if (result.applyment_state == "CANCELED")
                    {
                        applyOrder.WxMerchantState = MerchantState.Canceled;
                        shopApplyMentOrderState.ApplymentState = MerchantState.Canceled;
                        applyOrder.RejectReason = "此工单已被微信审核作废，请重新提交。";
                    }
                    else if (result.applyment_state == "NEED_SIGN")
                    {
                        applyOrder.WxMerchantState = MerchantState.NeedSign;
                        shopApplyMentOrderState.ApplymentState = MerchantState.NeedSign;
                        shopApplyMentOrderState.SignResult = new SignResult
                        {
                            SignUrl = result.sign_url,
                            SubMchid = result.sub_mchid,
                            CreateTime = DateTime.Now,
                        };
                    }
                    else if (result.applyment_state == "FROZEN")
                    {
                        //进件工单信息更改
                        applyOrder.WxMerchantState = MerchantState.Frozen;
                        shopApplyMentOrderState.ApplymentState = MerchantState.Frozen;
                        shopApplyMentOrderState.FrozenResult = new FrozenResult
                        {
                            CreateTime = DateTime.Now,
                            FrozenReason = new List<OrderAuditDetail>()
                        };
                        OrderAuditDetail detail;
                        StringBuilder reason = new StringBuilder();
                        foreach (var item in result.audit_detail)
                        {
                            detail = new OrderAuditDetail();
                            detail.ParamName = item.param_name;
                            detail.RejectReason = item.reject_reason;
                            shopApplyMentOrderState.FrozenResult.FrozenReason.Add(detail);
                            reason.Append(item.reject_reason);
                        }
                        applyOrder.RejectReason = reason.ToString();
                    }
                    else
                    {
                        //进件工单信息更改
                        applyOrder.WxMerchantState = MerchantState.UnKnown;
                        shopApplyMentOrderState.ApplymentState = MerchantState.UnKnown;
                        applyOrder.RejectReason = result.applyment_state+ ",未知状态，请重新提交。";
                    }
                    await _shopWxApplyMentOrderRep.UpdateApplyMentState(applyOrder);
                }
                //更新进件状态表
                await _applyMentOrderStateRep.InsertOrUpdateAsync(shopApplyMentOrderState);
            }
            else
            {
                _log.Info("商圈收付通进件状态更新异常：Id为{0},错误原因:{1}", applyOrder.ChannelOrderId, result.message);
            }
            response.IsSuccess = true;
            return response;
        }

        /// <summary>
        /// 添加分账接收方
        /// </summary>
        /// <param name="shopAccount"></param>
        /// <param name="account"></param>
        /// <param name="body"></param>
        /// <returns></returns>
        public override async Task<ChannelRspResult> AddShareProfitReceiver(ShopAccount shopAccount, string body, WxBusinessApplyAccount account)
        {
            //渠道更新结果
            ChannelRspResult response = new ChannelRspResult()
            {
                IsSuccess = false,
                Message = "绑定失败"
            };
            //获取商圈收付通添加分账接收方请求
            var wxBusinessCircleReq = BsonSerializer.Deserialize<WxAddReceiverRequest>(body);

            if (wxBusinessCircleReq == null)
            {
                response.Message = "进件材料转换失败。";
                return response;
            }
            ////拼接
            string id = $"{shopAccount.ID}_{(int)ApplyChannelType.WxBusinessCirclePay}";
            var isBinded = await _sharingProfitReceiverRep.IsExist(wxBusinessCircleReq.MchNo, account.PAccountId);

            if (!isBinded)
            {
                //添加分账方
                var resultReceivers = await WxBusinessCircleApplyUtil.ReceiversAdd(wxBusinessCircleReq.MchNo, wxBusinessCircleReq.MchName, account);
                if (resultReceivers.IsSuccess == false)
                {
                    response.Message = resultReceivers.message;
                    return response;
                }

                //添加猫酷分账接收方
                SharingProfitReceiver shareReceiver = new SharingProfitReceiver()
                {
                    MallId = shopAccount.MallId,
                    PAccountId = account.PAccountId,
                    PMchNo = account.ServiceMchNo,
                    Appid = account.ServiceAppId,
                    MchNo = wxBusinessCircleReq.MchNo,
                    MchName = wxBusinessCircleReq.MchName,
                    Type = wxBusinessCircleReq.Type,
                    RelationType = ReceiversRelationType.PLATFORM,
                    BindState = ReceiverBindState.Binded,
                    CreateTime = DateTime.Now
                };
                await _sharingProfitReceiverRep.InsertAsync(shareReceiver);
            }

            #region 添加进件记录
            //创建进件记录
            ShopApplyRecord record = new ShopApplyRecord
            {
                MallId = shopAccount.MallId,
                ShopAccountId = shopAccount.ID,
                ShopId = shopAccount.ShopID,
                ShopShortName = wxBusinessCircleReq.MchName,
                OrganizationType = (int)wxBusinessCircleReq.Type,
                Name = shopAccount.ShopName,
                AccountType = shopAccount.AccountType,
                ChannelMerchantNum = wxBusinessCircleReq.MchNo,
                ChannelShopNum = "",
                ChannelSettleNum = "",
                ChannelMchId = wxBusinessCircleReq.MchNo,
                ApplyChannel = ApplyChannelType.WxBusinessCirclePay,
                UpdateTime = DateTime.Now,
                UpdatorId = shopAccount.UpdatorId,
                Updator = shopAccount.Updator,
                ID = id,
                ApplyMentStatus = ApplyMentStatus.ApplyFinished,
            };
            await _shopPayAccountService.UpdateApplyRecord(record);
            #endregion

            #region 商户号相关信息

            //判断进件账号是否存在
            var originalApplyAccountConfig = await _shopPayAccountService.GetApplyAccountConfig(wxBusinessCircleReq.MchNo, ApplyCategories.WxBusinessCircle);
            if (originalApplyAccountConfig == null)
            {
                //渠道扩展信息
                WxBusineseCircleAccountExtend wxBusinessCircleAccountExt = new WxBusineseCircleAccountExtend
                {
                    PlatformAccountID = account.PAccountId,
                };

                //添加进件账号配置表
                ApplyAccountConfig applyAccountConfig = new ApplyAccountConfig
                {
                    ChannelMerchantNum = wxBusinessCircleReq.MchNo,
                    ShopDepositType = ShopDepositType.Mall,
                    ApplyCategories = ApplyCategories.WxBusinessCircle,
                    MallId = shopAccount.MallId,
                    UpdateTime = DateTime.Now,
                    ApplyAccountExtend = wxBusinessCircleAccountExt.ToBsonDocument()
                };
                //插入数据
                await _shopPayAccountService.InsertOrUpdateApplyAccountConfig(applyAccountConfig);

                //添加关联关系
                if (applyAccountConfig.ID > 0)
                {
                    ShopApplyConfigRelation relation = new ShopApplyConfigRelation()
                    {
                        ID = $"{shopAccount.ID}_{(int)ApplyCategories.WxBusinessCircle}",
                        ShopAccountId = shopAccount.ID,
                        ApplyConfigId = applyAccountConfig.ID,
                        MallId = shopAccount.MallId,
                        ApplyCategories = ApplyCategories.WxBusinessCircle,
                        UpdateTime = DateTime.Now,
                        Updator = shopAccount.Updator,
                        UpdatorId = shopAccount.UpdatorId
                    };
                    //插入数据
                    await _shopPayAccountService.InsertOrUpdateShopApplyConfigRelation(relation);
                }
            }
            else
            {
                //添加关联关系
                ShopApplyConfigRelation relation = new ShopApplyConfigRelation()
                {
                    ID = $"{shopAccount.ID}_{(int)ApplyCategories.WxBusinessCircle}",
                    ShopAccountId = shopAccount.ID,
                    ApplyConfigId = originalApplyAccountConfig.ID,
                    MallId = shopAccount.MallId,
                    ApplyCategories = ApplyCategories.WxBusinessCircle,
                    UpdateTime = DateTime.Now,
                    Updator = shopAccount.Updator,
                    UpdatorId = shopAccount.UpdatorId
                };
                //插入数据
                await _shopPayAccountService.InsertOrUpdateShopApplyConfigRelation(relation);
            }


            //添加商户渠道支付账号配置表
            WxBusinessCirclePayExtend wxBusinessCircleExtend = new WxBusinessCirclePayExtend();
            //新增商户渠道支付账号配置
            ShopChannelPayAccountConfig channelPayAccount = new ShopChannelPayAccountConfig
            {

                ID = $"{shopAccount.ID}_{(int)PayChannel.WxBusinessCirclePay}",
                MallId = shopAccount.MallId,
                MchNum = wxBusinessCircleReq.MchNo,
                ShopAccountId = shopAccount.ID,
                ShopID = shopAccount.ShopID,
                Channel = (int)PayChannel.WxBusinessCirclePay,
                ShopNum = "",
                CustomerNum = wxBusinessCircleReq.MchNo,
                SettleNum = "",
                UpdateTime = DateTime.Now,
                ChannelAccountExt = wxBusinessCircleExtend.ToBsonDocument()
            };
            await _shopPayAccountService.UpdateShopChannelPayAccountConfig(channelPayAccount);

            #endregion

            //只有待激活得商户，需要更新支付业务状态
            if (shopAccount.PayBusinessStatus == PayBusinessStatus.WaitActive)
            {
                //更改商户表支付业务状态
                await _shopPayAccountService.SuccessDoSetShopAccount(shopAccount.ID);
            }

            response.IsSuccess = true;
            return response;
        }
        /// <summary>
        /// 附件上传
        /// </summary>
        /// <param name="shopAccount"></param>
        /// <param name="account"></param>
        /// <param name="body"></param>
        /// <returns></returns>
        public override async Task<ChannelRspResult> AttachUpload(ShopAccount shopAccount, WxBusinessApplyAccount account, string body)
        {
            ChannelRspResult response = new ChannelRspResult()
            {
                IsSuccess = false
            };
            var result = await WxBusinessCircleApplyUtil.WxMediaUpload(body, account);
            if (result!=null && result.IsSuccess && !string.IsNullOrEmpty(result.media_id))
            {
                response.IsSuccess = true;
                response.ChannelRspData = result.media_id;
            }
            else
            {
                response.Message = result.message ?? "上传失败，请重新上传。";
            }
            return response;
        }
        /// <summary>
        /// 查询结算信息
        /// </summary>
        /// <param name="accountId"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        public override async Task<ChannelRspResult> QuerySettlementInfo(long accountId, WxBusinessApplyAccount account)
        {
            ChannelRspResult response = new ChannelRspResult()
            {
                IsSuccess = false
            };
            //拼接配置Id
            string channelConfigId = $"{accountId}_{(int)PayChannel.WxBusinessCirclePay}";
            var channelPayAccountConfig = await _shopPayAccountService.GetChannelPayAccountConfigById(channelConfigId);
            //微信商户号
            string wxMchId = channelPayAccountConfig != null ? channelPayAccountConfig.MchNum : "";
            var result = await WxBusinessCircleApplyUtil.QuerySettlementInfo(wxMchId, account);

            if (result.IsSuccess)
            {
                if (!string.IsNullOrEmpty(result.verify_result))
                {

                    //获取进件工单
                    ShopWxApplyMentOrder order = await _shopWxApplyMentOrderRep.GetOrderByAccountIdAndCategories(accountId, ApplyCategories.WxBusinessCircle);

                    //申请进件信息
                    var applyMentInfo = await _shopWxApplyMentsInfoRep.GetInfoByAccountIdAndCategories(accountId, ApplyCategories.WxBusinessCircle);

                    if (result.verify_result == "VERIFY_FAIL")
                    {
                        order.SettleMentAuditDetail = "系统汇款失败，该账户无法发起提现，请检查修改。";
                        order.SettleMentStatus = ModifySettlementStatus.Failed;

                        //修改进件工单，结算信息状态
                        await _shopWxApplyMentOrderRep.UpdateSettleMentStatus(order);

                        applyMentInfo.SettleMentStatus = ModifySettlementStatus.Failed;
                        applyMentInfo.SettleMentAuditDetail = "系统汇款失败，该账户无法发起提现，请检查修改。";
                        //修改进件信息结算信息状态
                        await _shopWxApplyMentsInfoRep.UpdateSettleMentStatus(applyMentInfo);
                        response.IsSuccess = true;
                        return response;
                    }
                    else if (result.verify_result == "VERIFY_SUCCESS")
                    {
                        order.SettleMentAuditDetail = "系统成功汇款，该账户可正常发起提现。";
                        order.SettleMentStatus = ModifySettlementStatus.Success;
                        //修改进件工单，结算信息状态
                        await _shopWxApplyMentOrderRep.UpdateSettleMentStatus(order);

                        applyMentInfo.SettleMentStatus = ModifySettlementStatus.Success;
                        applyMentInfo.SettleMentAuditDetail = "系统成功汇款，该账户可正常发起提现。";
                        //修改进件信息结算信息状态
                        await _shopWxApplyMentsInfoRep.UpdateSettleMentStatus(applyMentInfo);

                        response.IsSuccess = true;
                        return response;
                    }
                    else
                    {
                        response.Message += "汇款验证中";
                        response.IsSuccess = false;
                        return response;
                    }
                    //VERIFYING  汇款验证中，不改变值
                }


            }
            else
            {
                response.Message = result.message;
            }
            return response;
        }



        #region 暂时不用

        public override Task<ChannelRspResult> ApplyWhiteBillSign(long accountId, WxBusinessApplyAccount account)
        {
            throw new NotImplementedException();
        }

        public override async Task QueryAddtionalProductApplyState(ShopAccount shopAccount, WxBusinessApplyAccount account)
        {
            throw new NotImplementedException();
        }

        public override Task<ChannelRspResult> QuerySignInfo(long accountId, WxBusinessApplyAccount account)
        {
            throw new NotImplementedException();
        }

        public override Task<ChannelRspResult> QuerySubMchId(long accountId, WxBusinessApplyAccount account)
        {
            throw new NotImplementedException();
        }

        public override Task<ChannelRspResult> SubmitAddtionalProduct(ShopAccount shopAccount, WxBusinessApplyAccount account)
        {
            throw new NotImplementedException();
        }

        public override Task<ChannelRspResult> SubmitVerifyAmount(long accountId, WxBusinessApplyAccount account, string body)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// 根据产品类型获取二级商编
        /// </summary>
        /// <param name="accountId"></param>
        /// <param name="productType"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        public override Task<ChannelRspResult> QuerySubMchIdByProductType(long accountId, string productType, WxBusinessApplyAccount account)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// 同步增开进件工单
        /// </summary>
        /// <param name="accountId"></param>
        /// <param name="mallId"></param>
        /// <param name="channel">同步渠道</param>
        /// <returns></returns>
        public override Task<ChannelRspResult> SyncAddtionalOpenOrder(long accountId)
        {
            throw new NotImplementedException();
        }


        #endregion

    }
}
