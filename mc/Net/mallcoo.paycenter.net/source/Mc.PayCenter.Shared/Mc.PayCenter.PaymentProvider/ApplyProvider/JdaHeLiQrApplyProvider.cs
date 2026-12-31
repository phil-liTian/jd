using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.Apply;
using Mc.PayCenter.Enum;
using Mc.PayCenter.IProvider;
using Mc.PayCenter.PaymentProvider.ApplyProvider;
using Mc.PayCenter.ProviderEntity;
using Mc.PayCenter.SDK;
using Mc.PayCenter.SDK.JdAggregate;
using Mc.PayCenter.Util;
using MongoDB.Bson;

namespace Mc.PayCenter.PaymentProvider
{
    /// <summary>
    /// 合利宝码付进件相关实现
    /// </summary>
    [DependencyIoc(typeof(IApplyProvider), ApplyChannelType.JdaHeLiQrPay)]
    public class JdaHeLiQrApplyProvider : BaseApplyProvider<JdaApplyAccount>
    {

        private Log _log = null;
        protected readonly IJdaShopApplyMentsInfoRepository _jdaApplyMentInfoRep;

        protected readonly IJdaShopAttachRecordRepository _jdaShopAttachRecordRep;

        protected IJdaShopApplyMentOrderRepository _jdaApplyMentOrderRep;

        readonly IJdaShopApplyMentOrderStateRepository _jdaOrderStateInfoRep;

        protected readonly IAddtionalOpenApplyMentTaskRepository _addtionOpenApplyTaskRep;

        protected readonly ISyncAddtionalOpenOrderTaskRepository _syncAddtionalOpenOrderTaskRep;

        public JdaHeLiQrApplyProvider(Microsoft.Extensions.DependencyInjection.IServiceCollection _services):base(_services)
        {
            _log = new Log(nameof(JdaWhiteBillApplyProvider));

            _jdaApplyMentInfoRep = ObjectFactory.GetInstance<IJdaShopApplyMentsInfoRepository>(_services);

            _jdaShopAttachRecordRep = ObjectFactory.GetInstance<IJdaShopAttachRecordRepository>(_services);

            _jdaApplyMentOrderRep = ObjectFactory.GetInstance<IJdaShopApplyMentOrderRepository>(_services);

            _jdaOrderStateInfoRep = ObjectFactory.GetInstance<IJdaShopApplyMentOrderStateRepository>(_services);

            _addtionOpenApplyTaskRep = ObjectFactory.GetInstance<IAddtionalOpenApplyMentTaskRepository>(_services);

            _syncAddtionalOpenOrderTaskRep = ObjectFactory.GetInstance<ISyncAddtionalOpenOrderTaskRepository>(_services);
        }

        /// <summary>
        /// 进件工单提交
        /// </summary>
        /// <param name="accountId"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        public override async Task<ChannelRspResult> ApplyMentOrderSubmit(ShopAccount shopAccount, JdaApplyAccount account)
        {
            //渠道更新结果
            ChannelRspResult response = new ChannelRspResult()
            {
                IsSuccess = false,
                Message = "进件失败"
            };

            long accountId = shopAccount.ID;

            //是否修改数据
            bool isModify = false;
            //是否允许提交报单
            bool isAllowSubmit = false;
            //驳回原因
            string rejectReason = "";
            //进件信息
            var applyMentInfo = await _jdaApplyMentInfoRep.GetInfoByShopAccountId(accountId);
            if (applyMentInfo == null || applyMentInfo.ID <= 0)
            {
                response.Message = ResponseCode.ApplyMentInfoNotFound.Description();
                return response;
            }

            //进件工单
            JdaShopApplyMentOrder applyOrder = await _jdaApplyMentOrderRep.GetOrderByShopAccountId(applyMentInfo.AccountId);

            if (applyOrder == null || applyOrder.ID <= 0)
            {
                response.Message = "进件工单不存在";
                return response;
            }

            MerchantState merchantState = MerchantState.INIT;
            JdAVerifyState verifyState = JdAVerifyState.Init;
            var allowStateList = new MerchantState[] { MerchantState.NOTPASS, MerchantState.INIT, MerchantState.JdCommit };
            if (applyOrder != null && !allowStateList.Contains(applyOrder.JdAMerchantState))
            {
                response.Message = "进件工单状态异常,此时状态为:" + applyOrder.JdAMerchantState.Description();
                return response;
            }
            //插入商户
            if (string.IsNullOrEmpty(applyMentInfo.CustomerNum))
            {
                var customerResult = await JdAggregatePayUtil.CreateCustomerInfo(applyMentInfo, account);

                if (customerResult.Result == "success")
                {
                    applyMentInfo.CustomerNum = customerResult?.Data?.CustomerNum;
                    isAllowSubmit = true;
                    isModify = true;
                    applyOrder.ChannelOrderId = customerResult?.Data?.CustomerNum;
                }
                else
                {
                    response.Message = customerResult?.Error?.ErrorMsg;
                    response.ChannelRspData = "";
                    rejectReason = string.Format("{0}:{1}", customerResult?.Error?.errorCode, customerResult?.Error?.ErrorMsg);
                }
            }
            else
            {
                var customerResult = await JdAggregatePayUtil.ModifyCustomerInfo(applyMentInfo, account);

                if (customerResult.Result != "success")
                {
                    response.Message = customerResult?.Error?.ErrorMsg;
                    response.ChannelRspData = "";
                    rejectReason = string.Format("{0}:{1}", customerResult?.Error?.errorCode, customerResult?.Error?.ErrorMsg);
                }
                else
                {
                    isAllowSubmit = true;
                }
            }
            //不允许提交，即修改商户信息失败
            if (!isAllowSubmit)
            {
                applyOrder.RejectReason = rejectReason;
                applyOrder.JdAMerchantState = merchantState;
                applyOrder.HeLiQrVerifyState = verifyState;
                //跟新进件单
                await _jdaApplyMentOrderRep.InsertOrUpdateAsync(applyOrder);
                return response;
            }


            //结算信息接口
            if (string.IsNullOrEmpty(applyMentInfo.SettleNum))
            {
                var SettleResult = await JdAggregatePayUtil.CreateSettleinfo(applyMentInfo, account);

                if (SettleResult.Result == "success")
                {
                    applyMentInfo.SettleNum = SettleResult?.Data?.SettleNum;
                    applyOrder.SettleNum = SettleResult?.Data?.SettleNum;
                    isModify = true;
                }
                else
                {
                    response.Message = SettleResult?.Error?.ErrorMsg;
                    response.ChannelRspData = "";
                    isAllowSubmit = false;
                    rejectReason = string.Format("{0}:{1}", SettleResult?.Error?.errorCode, SettleResult?.Error?.ErrorMsg);
                }
            }
            else
            {
                var SettleResult = await JdAggregatePayUtil.ModifySettleinfo(applyMentInfo, account);

                if (SettleResult.Result != "success")
                {
                    response.Message = SettleResult?.Error?.ErrorMsg;
                    response.ChannelRspData = "";
                    isAllowSubmit = false;
                    rejectReason = string.Format("{0}:{1}", SettleResult?.Error?.errorCode, SettleResult?.Error?.ErrorMsg);
                }
            }

            //不允许提交，即修改结算信息失败
            if (!isAllowSubmit)
            {
                applyOrder.RejectReason = rejectReason;
                applyOrder.JdAMerchantState = merchantState;
                applyOrder.HeLiQrVerifyState = verifyState;
                //更新进件单
                await _jdaApplyMentOrderRep.InsertOrUpdateAsync(applyOrder);
                //是否更新了进件信息
                if (isModify)
                {
                    //更新进件信息
                    await _jdaApplyMentInfoRep.InsertOrUpdateAsync(applyMentInfo);
                }
                return response;
            }

            //店铺信息接口
            if (string.IsNullOrEmpty(applyMentInfo.ShopNum))
            {
                var shopResult = await JdAggregatePayUtil.CreateShopInfo(applyMentInfo, account);
                if (shopResult.Result == "success")
                {
                    applyMentInfo.ShopNum = shopResult?.Data?.ShopNum;
                    isModify = true;
                    applyOrder.ShopNum = shopResult?.Data?.ShopNum;
                }
                else
                {
                    response.Message = shopResult?.Error?.ErrorMsg;
                    response.ChannelRspData = "";
                    isAllowSubmit = false;
                    rejectReason = string.Format("{0}:{1}", shopResult?.Error?.errorCode, shopResult?.Error?.ErrorMsg);
                }
            }
            else
            {
                var shopResult = await JdAggregatePayUtil.ModifyShopInfo(applyMentInfo, account);

                if (shopResult.Result != "success")
                {
                    response.Message = shopResult?.Error?.ErrorMsg;
                    response.ChannelRspData = "";
                    isAllowSubmit = false;
                    rejectReason = string.Format("{0}:{1}", shopResult?.Error?.errorCode, shopResult?.Error?.ErrorMsg);
                }
            }


            //不允许提交，即修改店铺信息失败
            if (!isAllowSubmit)
            {
                applyOrder.RejectReason = rejectReason;
                applyOrder.JdAMerchantState = merchantState;
                applyOrder.HeLiQrVerifyState = verifyState;
                //更新进件单
                await _jdaApplyMentOrderRep.InsertOrUpdateAsync(applyOrder);
                //是否更新了进件信息
                if (isModify)
                {
                    //更新进件信息
                    await _jdaApplyMentInfoRep.InsertOrUpdateAsync(applyMentInfo);
                }
                return response;
            }

            //提交附件
            try
            {
                var attachRecordList = await _jdaShopAttachRecordRep.GetWaitUploadAttachsByShopId(applyMentInfo.ShopId);

                JdaAttachInfoRequest attachInfoReq;

                var attachUpdateList = new List<AttachUpdateRecord>();

                if (attachRecordList != null && attachRecordList.Count > 0)
                {
                    foreach (var item in attachRecordList)
                    {
                        attachInfoReq = new JdaAttachInfoRequest
                        {
                            FileUrl = item.MallUrl,
                            AttachType = item.AttachType == JdAAttachType.JdBasicDepositAccount ? "PERMIT" : System.Enum.GetName(typeof(JdAAttachType), item.AttachType),
                            CustomerNum = applyMentInfo.CustomerNum,
                            AttachNum = item.AttachNum
                        };

                        if (string.IsNullOrEmpty(attachInfoReq.AttachNum))
                        {
                            var attachResult = await JdAggregatePayUtil.CreateAttachUpload(attachInfoReq, account);
                            if (attachResult.Result == "success")
                            {
                                item.AttachNum = attachResult.Data.AttachNum;
                                item.JdUrl = attachResult.Data.Url;
                                item.FileName = attachResult.Data.FileName;
                                item.Status = ApplyAttachUploadState.Success;
                                await _jdaShopAttachRecordRep.UploadAttachRecordSuccess(item);
                            }
                            else
                            {
                                response.Message += attachResult?.Error?.ErrorMsg + "\r\n";
                                continue;
                            }
                        }
                        else
                        {
                            var attachResult = await JdAggregatePayUtil.ModifyAttachInfo(attachInfoReq, account);
                            //每次更新都会重新传递一个AttachNum
                            if (attachResult.Result == "success")
                            {
                                item.AttachNum = attachResult.Data.AttachNum;
                                item.JdUrl = attachResult.Data.Url;
                                item.FileName = attachResult.Data.FileName;
                                item.Status = ApplyAttachUploadState.Success;
                                await _jdaShopAttachRecordRep.UploadAttachRecordSuccess(item);
                            }
                            else
                            {
                                response.Message += attachResult?.Error?.ErrorMsg + "\r\n";
                                continue;
                            }
                        }
                    }
                }
            }
            catch { }

            //提交报单接口
            var submitOrderResult = await JdAggregatePayUtil.CompleteApplyMent(applyMentInfo, account);

            if (submitOrderResult.Result == "success")
            {
                merchantState = (MerchantState)System.Enum.Parse(typeof(MerchantState), submitOrderResult.Data.DeclareStatus);
                response.IsSuccess = true;
                verifyState = JdAVerifyState.Applying;
            }
            else
            {
                rejectReason = string.Format("{0}:{1}", submitOrderResult?.Error?.errorCode, submitOrderResult?.Error?.ErrorMsg) + "\r\n";
            }

            //保单确认接口
            if (!applyMentInfo.IsConFirmed)
            {
                var cofirmOrderResult = await JdAggregatePayUtil.ConfirmApplyMentState(applyMentInfo, account);

                if (cofirmOrderResult.Result == "success")
                {
                    applyMentInfo.ConFirmResult = cofirmOrderResult?.Data?.ConfirmResult == "true" ? "成功" : cofirmOrderResult?.Data?.Message;
                    applyMentInfo.IsConFirmed = cofirmOrderResult?.Data?.ConfirmResult == "true" ? true : false;
                    isModify = true;
                }
                else
                {
                    rejectReason += string.Format("{0}:{1}", cofirmOrderResult?.Error?.errorCode, cofirmOrderResult?.Error?.ErrorMsg) + "\r\n";
                }
            }
            applyOrder.RejectReason = rejectReason;
            applyOrder.JdAMerchantState = merchantState;
            applyOrder.HeLiQrVerifyState = verifyState;

            applyOrder.MallShopName = shopAccount.ShopName;
            //更新进件单
            await _jdaApplyMentOrderRep.InsertOrUpdateAsync(applyOrder);
            //是否更新了进件信息
            if (isModify)
            {
                //更新进件信息
                await _jdaApplyMentInfoRep.InsertOrUpdateAsync(applyMentInfo);

                //更新进件记录
                var applyRecord = new ShopApplyRecord
                {
                    ID = $"{accountId}_{(int)ApplyChannelType.JdaHeLiQrPay}",
                    ShopAccountId = accountId,
                    ApplyChannel = ApplyChannelType.JdaHeLiQrPay,
                    ApplyMentStatus = ApplyMentStatus.Applying,
                    UpdateTime = DateTime.Now,
                    MallId = applyOrder.MallId,
                    ShopShortName = applyMentInfo.ShortName,
                    Name = shopAccount.ShopName,
                    AccountType = shopAccount.AccountType,
                    ChannelMerchantNum = applyMentInfo.CustomerNum,
                    ChannelShopNum = applyMentInfo.ShopNum,
                    ChannelSettleNum = applyMentInfo.SettleNum,
                    ChannelMchId = "",
                    ShopId = applyOrder.ShopID,
                    OrganizationType = (int)applyMentInfo.CustomerType
                };
                await _shopPayAccountService.UpdateApplyRecord(applyRecord);

            }
            return response;
        }

        public override Task<ChannelRspResult> ApplyWhiteBillSign(long accountId, JdaApplyAccount account)
        {
            throw new NotImplementedException();
        }

        public override Task<ChannelRspResult> AttachUpload(ShopAccount shopAccount, JdaApplyAccount account, string body)
        {
            throw new NotImplementedException();
        }

        public override Task<ChannelRspResult> ModifySettlement(long accountId, JdaApplyAccount account, string body)
        {
            throw new NotImplementedException();
        }
        /// <summary>
        /// 查询进件状态
        /// </summary>
        /// <param name="mchId"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        public override async Task<QueryApplyMentStateResult> QueryApplyState(ShopAccount shopAccount, JdaApplyAccount account)
        {

            QueryApplyMentStateResult result = new QueryApplyMentStateResult()
            {

                IsSuccess = false,
                Message = "查询进件状态异常"
            };
            long mchId = shopAccount.ID;

            //进件信息
            var jdaApplyMentInfo = await _jdaApplyMentInfoRep.GetInfoByShopAccountId(mchId);
            if (jdaApplyMentInfo == null || jdaApplyMentInfo.ID <= 0)
            {
                _log.Info("商户支付账号:{0}异常，{1}", mchId, ResponseCode.ApplyMentInfoNotFound.Description());

                result.Message = string.Format("商户支付账号:{0}异常，{1}", mchId, ResponseCode.ApplyMentInfoNotFound.Description());
                return result;
            }
            //进件工单
            JdaShopApplyMentOrder applyOrder = await _jdaApplyMentOrderRep.GetOrderByShopAccountId(mchId);
            if (applyOrder == null || applyOrder.ID <= 0)
            {
                _log.Info("商户支付账号:{0},进件工单异常", mchId);
                result.Message = string.Format("商户支付账号:{0}异常，{1}", mchId, ResponseCode.ApplyMentInfoNotFound.Description());
                return result;
            }
            //进件原始状态
            var oldState = applyOrder.JdAMerchantState;
            //码付原始状态
            var oldHeLiQrState = applyOrder.HeLiQrVerifyState;
            //查询进件状态表
            JdaShopApplyMentOrderState jdaMentOrderStateInfo = await _jdaOrderStateInfoRep.GetAsync(applyOrder.ApplyMentOrderId);

            if (jdaMentOrderStateInfo == null)
            {
                jdaMentOrderStateInfo = new JdaShopApplyMentOrderState
                {
                    ID = applyOrder.ApplyMentOrderId,
                    ChannelOrderId = applyOrder.ChannelOrderId,
                    Channel = applyOrder.Channel,
                    CreateTime = DateTime.Now,
                    IsNeedEditVerify = true
                };
            }

            //查询进件状态
            var response = await JdAggregatePayUtil.QueryApplyMentState(applyOrder.ChannelOrderId, account);
            if (response.IsSuccess())
            {
                if (response.Data != null && response.Data.DeclareList != null && response.Data.DeclareList.Count > 0)
                {
                    var orderResult = response.Data.DeclareList.FirstOrDefault();
                    //获取商户号状态
                    MerchantState status = MerchantState.None;

                    if (!string.IsNullOrEmpty(orderResult.DeclareStatus))
                    {
                        try
                        {
                            status = (MerchantState)System.Enum.Parse(typeof(MerchantState), orderResult.DeclareStatus);
                        }
                        catch
                        {
                            status = MerchantState.JdAuditing;
                        }
                        applyOrder.JdAMerchantStateDesc = orderResult.DeclareStatus;
                    }

                    //已通过
                    if (status == MerchantState.PASS)
                    {
                        //是否增开
                        bool isAddtionalOpen = false;
                        //京东微信
                        if (string.IsNullOrEmpty(applyOrder.HeLiQrMchId)|| applyOrder.HeLiQrVerifyState== JdAVerifyState.WaitAuthorized)
                        {
                            string productType = "WX";
                            //查询二级商户信息接口
                            var subMchIdResponse = await JdAggregatePayUtil.QuerySubMchId(jdaApplyMentInfo, productType, account);
                            if (subMchIdResponse.IsSuccess())
                            {
                                //根据白条商户号查询白条商户合同状态
                                if (subMchIdResponse.Data != null && !string.IsNullOrEmpty(subMchIdResponse.Data?.ProductCustomerNo))
                                {
                                    //查询微信授权
                                    var shopAuthStatusResponse = await JdAggregatePayUtil.QueryShopAuthStatus(jdaApplyMentInfo, subMchIdResponse.Data?.ProductCustomerNo, account);

                                    if (shopAuthStatusResponse.IsSuccess()&&shopAuthStatusResponse.Data != null && shopAuthStatusResponse.Data.WxAuthStatus != null && shopAuthStatusResponse.Data.WxAuthStatus.Count > 0)
                                    {
                                        string wxAuthStatus = shopAuthStatusResponse.Data?.WxAuthStatus.FirstOrDefault().AuthStatus;
                                        if (wxAuthStatus != "AUTHORIZE_STATE_AUTHORIZED")
                                        {
                                            //验证是否授权
                                            if (wxAuthStatus == "AUTHORIZE_STATE_UNAUTHORIZED")
                                            {
                                                //首次码付报单，没有签约状态，直接完成
                                                applyOrder.JdAMerchantState = MerchantState.WaitAuthorized;
                                                applyOrder.HeLiQrVerifyState = JdAVerifyState.WaitAuthorized;
                                                applyOrder.UpdateTime = DateTime.Now;

                                                applyOrder.HeLiQrMchId = subMchIdResponse.Data.ProductCustomerNo;

                                                //状态表
                                                jdaMentOrderStateInfo.HeLiQrVerifyState = JdAVerifyState.WaitAuthorized;
                                                jdaMentOrderStateInfo.UpdateTime = DateTime.Now;

                                                jdaMentOrderStateInfo.HeLiQrMchId = applyOrder.HeLiQrMchId;
                                                jdaMentOrderStateInfo.MerchantState = MerchantState.WaitAuthorized;
                                            }
                                        }
                                        else
                                        {
                                            //已授权
                                            //首次码付报单，没有签约状态，直接完成
                                            applyOrder.JdAMerchantState = MerchantState.PASS;
                                            applyOrder.HeLiQrVerifyState = JdAVerifyState.Pass;
                                            applyOrder.HeLiQrMchId = subMchIdResponse.Data.ProductCustomerNo;
                                            applyOrder.ApplyBusinessStatus = ApplyBusinessStatus.Normal;
                                            //进件成功时间
                                            applyOrder.ApplySuccessTime = DateTime.Now;

                                            //状态表
                                            jdaMentOrderStateInfo.HeLiQrVerifyState = JdAVerifyState.Pass;
                                            //ToString("yyyy-MM-dd HH:mm:ss") + "&");
                                            jdaMentOrderStateInfo.HeLiQrMchId = applyOrder.HeLiQrMchId;
                                            jdaMentOrderStateInfo.MerchantState = status;

                                            //只有待激活得商户，需要更新支付业务状态
                                            if (shopAccount.PayBusinessStatus == PayBusinessStatus.WaitActive)
                                            {
                                                //更改商户表支付业务状态
                                                await _shopPayAccountService.SuccessDoSetShopAccount(jdaApplyMentInfo.AccountId);
                                            }

                                            //新增商户渠道支付账号配置
                                            ShopChannelPayAccountConfig channelPayAccount = new ShopChannelPayAccountConfig
                                            {
                                                ID = $"{applyOrder.ShopAccountId}_{(int)PayChannel.JdaWxPay}",
                                                MallId = applyOrder.MallId,
                                                MchNum = subMchIdResponse.Data.ProductCustomerNo,
                                                ShopAccountId = jdaApplyMentInfo.AccountId,
                                                ShopID = jdaApplyMentInfo.ShopId,
                                                Channel = (int)PayChannel.JdaWxPay,
                                                ShopNum = jdaApplyMentInfo.ShopNum,
                                                CustomerNum = jdaApplyMentInfo.CustomerNum,
                                                SettleNum = jdaApplyMentInfo.SettleNum,
                                                UpdateTime = DateTime.Now
                                            };
                                            await _shopPayAccountService.UpdateShopChannelPayAccountConfig(channelPayAccount);


                                            //商户渠道进件记录Id
                                            string recordId = $"{applyOrder.ShopAccountId}_{(int)ApplyChannelType.JdaHeLiQrPay}";
                                            var applyRecord = await _shopPayAccountService.SuccessDoSetApplyRecord(recordId, "");

                                            //获取聚合配置关联关系
                                            string relationId = $"{applyOrder.ShopAccountId}_{(int)ApplyCategories.JdAggregate}";
                                            var applyConfigRelation = await _shopPayAccountService.QueryApplyConfigRelationById(relationId);
                                            if (applyConfigRelation == null)
                                            {
                                                //判断进件账号是否存在
                                                var originalApplyAccountConfig = await _shopPayAccountService.GetApplyAccountConfig(jdaApplyMentInfo.CustomerNum, ApplyCategories.JdAggregate);

                                                if (originalApplyAccountConfig == null)
                                                {
                                                    //渠道扩展信息
                                                    JdaApplyAccountExtend jdAggregateExt = new JdaApplyAccountExtend
                                                    {
                                                        BankName = jdaApplyMentInfo.BankName,
                                                        MerchantName = jdaApplyMentInfo.MerchantName,
                                                        CustomerType = jdaApplyMentInfo.CustomerType,
                                                        ContactName = jdaApplyMentInfo.LinkMan,
                                                        ContactType = Enum.ShopPayAccount.ContactType.Manager,
                                                        MerchantFee = false
                                                    };
                                                    string accountNumber = jdaApplyMentInfo.BankAccountNum;
                                                    string showNumber = string.Empty;
                                                    if (!string.IsNullOrEmpty(accountNumber) && accountNumber.Length > 4)
                                                    {
                                                        showNumber = "****" + accountNumber.Substring(accountNumber.Length - 4, 4);
                                                    }
                                                    jdAggregateExt.BankAccountNum = showNumber;

                                                    //添加进件账号配置表
                                                    ApplyAccountConfig applyAccountConfig = new ApplyAccountConfig
                                                    {
                                                        ChannelMerchantNum = jdaApplyMentInfo.CustomerNum,
                                                        ShopDepositType = ShopDepositType.Mall,
                                                        ApplyCategories = ApplyCategories.JdAggregate,
                                                        MallId = jdaApplyMentInfo.MallId,
                                                        UpdateTime = DateTime.Now,
                                                        ApplyAccountExtend = jdAggregateExt.ToBsonDocument()
                                                    };
                                                    //插入数据
                                                    await _shopPayAccountService.InsertOrUpdateApplyAccountConfig(applyAccountConfig);

                                                    //添加关联关系
                                                    if (applyAccountConfig.ID > 0)
                                                    {
                                                        ShopApplyConfigRelation relation = new ShopApplyConfigRelation()
                                                        {
                                                            ID = $"{applyOrder.ShopAccountId}_{(int)ApplyCategories.JdAggregate}",
                                                            ShopAccountId = jdaApplyMentInfo.AccountId,
                                                            ApplyConfigId = applyAccountConfig.ID,
                                                            MallId = jdaApplyMentInfo.MallId,
                                                            ApplyCategories = ApplyCategories.JdAggregate,
                                                            UpdateTime = DateTime.Now,
                                                            Updator = jdaApplyMentInfo.Updator,
                                                            UpdatorId = jdaApplyMentInfo.UpdatorId
                                                        };
                                                        //插入数据
                                                        await _shopPayAccountService.InsertOrUpdateShopApplyConfigRelation(relation);
                                                    }
                                                }
                                            }

                                        }
                                    }   
                                }
                            }
                        }

                        //京东支付宝
                        if (string.IsNullOrEmpty(applyOrder.HeLiQrALiMchId))
                        {
                            string productType = "ALIPAY";
                            //查询二级商户信息接口
                            var subMchIdResponse = await JdAggregatePayUtil.QuerySubMchId(jdaApplyMentInfo, productType, account);
                            if (subMchIdResponse.IsSuccess())
                            {
                                //根据白条商户号查询白条商户合同状态
                                if (subMchIdResponse.Data != null && !string.IsNullOrEmpty(subMchIdResponse.Data?.ProductCustomerNo))
                                {
                                    applyOrder.HeLiQrALiMchId = subMchIdResponse.Data.ProductCustomerNo;
                                    //状态表
                                    jdaMentOrderStateInfo.HeLiQrALiMchId = applyOrder.HeLiQrALiMchId;
                                    //新增商户渠道支付账号配置
                                    ShopChannelPayAccountConfig channelPayAccount = new ShopChannelPayAccountConfig
                                    {
                                        ID = $"{applyOrder.ShopAccountId}_{(int)PayChannel.JdaAliPay}",
                                        MallId = applyOrder.MallId,
                                        ShopID = jdaApplyMentInfo.ShopId,
                                        MchNum = subMchIdResponse.Data.ProductCustomerNo,
                                        Channel = (int)PayChannel.JdaAliPay,
                                        ShopNum = jdaApplyMentInfo.ShopNum,
                                        CustomerNum = jdaApplyMentInfo.CustomerNum,
                                        SettleNum = jdaApplyMentInfo.SettleNum,
                                        UpdateTime = DateTime.Now
                                    };
                                    await _shopPayAccountService.UpdateShopChannelPayAccountConfig(channelPayAccount);
                                }
                            }
                        }

                        //京东微信小程序
                        if (string.IsNullOrEmpty(applyOrder.GetMchId(PayChannel.JdaWxMinPay)))
                        {
                            string productType = "WX_XCX";
                            //查询二级商户信息接口
                            var subMchIdResponse = await JdAggregatePayUtil.QuerySubMchId(jdaApplyMentInfo, productType, account);
                            if (subMchIdResponse != null && subMchIdResponse.IsSuccess() && !string.IsNullOrEmpty(subMchIdResponse?.Data?.ProductCustomerNo))
                            {
                                //产品讨论，无需查询签约结果
                                applyOrder.HeLiQrWxMinMchId = subMchIdResponse.Data.ProductCustomerNo;
                                jdaMentOrderStateInfo.HeLiQrWxMinMchId = applyOrder.HeLiQrWxMinMchId;
                                //新增商户渠道支付账号配置
                                ShopChannelPayAccountConfig channelPayAccount = new ShopChannelPayAccountConfig
                                {
                                    ID = $"{applyOrder.ShopAccountId}_{(int)PayChannel.JdaWxMinPay}",
                                    MallId = applyOrder.MallId,
                                    MchNum = subMchIdResponse.Data.ProductCustomerNo,
                                    ShopID = jdaApplyMentInfo.ShopId,
                                    ShopAccountId = jdaApplyMentInfo.AccountId,
                                    Channel = (int)PayChannel.JdaWxMinPay,
                                    ShopNum = jdaApplyMentInfo.ShopNum,
                                    CustomerNum = jdaApplyMentInfo.CustomerNum,
                                    SettleNum = jdaApplyMentInfo.SettleNum,
                                    UpdateTime = DateTime.Now,
                                };
                                await _shopPayAccountService.UpdateShopChannelPayAccountConfig(channelPayAccount);
                            }
                        }

                        //京东银联
                        if (string.IsNullOrEmpty(applyOrder.GetMchId(PayChannel.JdaUmsPay)))
                        {
                            string productType = "UNIONPAY";
                            //查询二级商户信息接口
                            var subMchIdResponse = await JdAggregatePayUtil.QuerySubMchId(jdaApplyMentInfo, productType, account);
                            if (subMchIdResponse != null && subMchIdResponse.IsSuccess() && !string.IsNullOrEmpty(subMchIdResponse?.Data?.ProductCustomerNo))
                            {
                                //产品讨论，无需查询签约结果
                                applyOrder.HeLiQrUmsMchId = subMchIdResponse.Data.ProductCustomerNo;
                                jdaMentOrderStateInfo.HeLiQrUmsMchId = applyOrder.HeLiQrUmsMchId;
                                //新增商户渠道支付账号配置
                                ShopChannelPayAccountConfig channelPayAccount = new ShopChannelPayAccountConfig
                                {
                                    ID = $"{applyOrder.ShopAccountId}_{(int)PayChannel.JdaUmsPay}",
                                    MallId = applyOrder.MallId,
                                    MchNum = subMchIdResponse.Data.ProductCustomerNo,
                                    ShopID = jdaApplyMentInfo.ShopId,
                                    ShopAccountId = jdaApplyMentInfo.AccountId,
                                    Channel = (int)PayChannel.JdaUmsPay,
                                    ShopNum = jdaApplyMentInfo.ShopNum,
                                    CustomerNum = jdaApplyMentInfo.CustomerNum,
                                    SettleNum = jdaApplyMentInfo.SettleNum,
                                    UpdateTime = DateTime.Now,
                                };
                                await _shopPayAccountService.UpdateShopChannelPayAccountConfig(channelPayAccount);
                            }
                        }

                        //判断是否增开
                        if (applyOrder.JdAMerchantState == MerchantState.PASS)
                        {
                            //验证是否需要插入增开得Task
                            var notAllowApplyStateList = new JdAVerifyState[] { JdAVerifyState.None, JdAVerifyState.WaitApply, JdAVerifyState.JdCommit };
                            if (applyOrder.AddtionalApplyChannels != null && applyOrder.AddtionalApplyChannels.Count > 0 && applyOrder.AddtionalApplyChannels.Contains(ApplyChannelType.JdaHeLiPosPay)
                                  && (!applyOrder.HeLiPosVerifyState.HasValue || notAllowApplyStateList.Contains(applyOrder.HeLiPosVerifyState.Value)))
                            {
                                isAddtionalOpen = true;
                                applyOrder.HeLiPosVerifyState = JdAVerifyState.JdCommit;
                                jdaMentOrderStateInfo.HeLiPosVerifyState = JdAVerifyState.JdCommit;
                            }
                            //增开
                            if (isAddtionalOpen)
                            {
                                //创建进件记录
                                ShopApplyRecord record = new ShopApplyRecord
                                {
                                    MallId = applyOrder.MallId,
                                    ShopAccountId = applyOrder.ShopAccountId,
                                    ShopId = applyOrder.ShopID,
                                    ApplyMentStatus = ApplyMentStatus.Applying,
                                    ShopShortName = applyOrder.ShopShortName,
                                    OrganizationType = (int)jdaApplyMentInfo.CustomerType,
                                    ApplyChannel = ApplyChannelType.JdaHeLiPosPay,
                                    Name = shopAccount.ShopName,
                                    AccountType = shopAccount.AccountType,
                                    ChannelMerchantNum = jdaApplyMentInfo.CustomerNum,
                                    ChannelShopNum = jdaApplyMentInfo.ShopNum,
                                    ChannelSettleNum = jdaApplyMentInfo.SettleNum,
                                    ChannelMchId = "",
                                    UpdateTime = DateTime.Now,
                                    UpdatorId = jdaApplyMentInfo.UpdatorId,
                                    Updator = jdaApplyMentInfo.Updator,
                                    ID = $"{applyOrder.ShopAccountId}_{(int)ApplyChannelType.JdaHeLiPosPay}"
                                };

                                await _shopPayAccountService.UpdateApplyRecord(record);

                                //生成增开任务
                                AddtionalOpenApplyMentTask applyTask = new AddtionalOpenApplyMentTask
                                {
                                    Interval = 10,
                                    NextExeTime = DateTime.Now.AddSeconds(5),
                                    ApplyUserId = jdaApplyMentInfo.UpdatorId,
                                    ApplyUserName = jdaApplyMentInfo.Updator,
                                    ShopId = jdaApplyMentInfo.ShopId,
                                    Channel = (int)PayChannel.JdaHeLiPosPay,
                                    ApplyChannel = ApplyChannelType.JdaHeLiPosPay,
                                    ShopAccountId = jdaApplyMentInfo.AccountId,
                                    DataSource = ApplySourceType.MallMiniWeixin,

                                };
                                await _addtionOpenApplyTaskRep.InsertAsync(applyTask);
                            }
                        }

                        applyOrder.UpdateTime = DateTime.Now;
                        jdaMentOrderStateInfo.UpdateTime = DateTime.Now;
                        await _jdaApplyMentOrderRep.InsertOrUpdateAsync(applyOrder, false);
                        await _jdaOrderStateInfoRep.InsertOrUpdateAsync(jdaMentOrderStateInfo, true);
                    }
                    else
                    {
                        applyOrder.JdAMerchantState = status;
                        //状态表
                        jdaMentOrderStateInfo.MerchantState = status;

                        //待签约
                        if (status == MerchantState.CONTRACT_TO_BE_CONFIRMED)
                        {
                            applyOrder.HeLiQrVerifyState = JdAVerifyState.ContractConfirmed;

                            if (oldHeLiQrState != JdAVerifyState.ContractConfirmed)
                            {
                                //签约请求接口
                                var applySignResponse = await JdAggregatePayUtil.HeLiProductSign(jdaApplyMentInfo, account);
                                if (applySignResponse.IsSuccess() && applySignResponse.Data != null && !string.IsNullOrEmpty(applySignResponse?.Data?.ActionUrl))
                                {
                                    //签约信息
                                    jdaMentOrderStateInfo.HeLiSignUrl = applySignResponse?.Data.ActionUrl;
                                    jdaMentOrderStateInfo.InterfaceName = applySignResponse?.Data.InterfaceName;
                                    jdaMentOrderStateInfo.MerchantNo = applySignResponse?.Data.MerchantNo;
                                    jdaMentOrderStateInfo.Email = applySignResponse?.Data.Email;
                                    jdaMentOrderStateInfo.Phone = applySignResponse?.Data.Phone;
                                    jdaMentOrderStateInfo.OrderNo = applySignResponse?.Data.OrderNo;
                                    jdaMentOrderStateInfo.LegalPersonID = applySignResponse?.Data.LegalPersonID;
                                    jdaMentOrderStateInfo.CallBackUrl = applySignResponse?.Data.CallBackUrl;
                                    jdaMentOrderStateInfo.Body = applySignResponse?.Data.Body;
                                    jdaMentOrderStateInfo.Sign = applySignResponse?.Data.Sign;
                                    jdaMentOrderStateInfo.Address = applySignResponse?.Data.Address;
                                    jdaMentOrderStateInfo.LegalPerson = applySignResponse?.Data.LegalPerson;
                                    jdaMentOrderStateInfo.SignName = applySignResponse?.Data.SignName;

                                    jdaMentOrderStateInfo.UpdateTime = DateTime.Now;
                                    jdaMentOrderStateInfo.HeLiQrVerifyState = JdAVerifyState.ContractConfirmed;
                                    jdaMentOrderStateInfo.MerchantState = MerchantState.CONTRACT_TO_BE_CONFIRMED;

                                }
                            }
                        }
                        //审核未通过
                        else if (status == MerchantState.NOTPASS)
                        {
                            applyOrder.HeLiQrVerifyState = JdAVerifyState.NotPass;
                            applyOrder.RejectReason = string.IsNullOrEmpty(orderResult?.AuditOpinion) ? applyOrder.RejectReason : orderResult?.AuditOpinion;
                            //状态表
                            jdaMentOrderStateInfo.HeLiQrVerifyState = JdAVerifyState.NotPass;
                            jdaMentOrderStateInfo.UpdateTime = DateTime.Now;
                        }
                        //通道审核中
                        else if (status == MerchantState.WAITCHANNELAUDIT)
                        {
                            applyOrder.HeLiQrVerifyState = JdAVerifyState.ChannelAuditing;
                            //状态表
                            jdaMentOrderStateInfo.HeLiQrVerifyState = JdAVerifyState.ChannelAuditing;
                            jdaMentOrderStateInfo.UpdateTime = DateTime.Now;
                        }
                        //未审核
                        else if (status == MerchantState.NOTAUDIT)
                        {
                            applyOrder.HeLiQrVerifyState = JdAVerifyState.NotAudit;
                            //状态表
                            jdaMentOrderStateInfo.HeLiQrVerifyState = JdAVerifyState.NotAudit;
                            jdaMentOrderStateInfo.UpdateTime = DateTime.Now;
                        }
                        else
                        {

                            applyOrder.JdAMerchantState = status;

                            applyOrder.UpdateTime = DateTime.Now;
                            applyOrder.RejectReason = string.IsNullOrEmpty(orderResult.AuditOpinion) ? applyOrder.RejectReason : orderResult.AuditOpinion;
                            var verifyState = TurnJdaVerifyState(status);
                            applyOrder.HeLiQrVerifyState = verifyState;
                            //状态表
                            jdaMentOrderStateInfo.HeLiQrVerifyState = verifyState;
                            jdaMentOrderStateInfo.UpdateTime = DateTime.Now;
                            jdaMentOrderStateInfo.MerchantState = status;

                        }

                        await _jdaApplyMentOrderRep.InsertOrUpdateAsync(applyOrder, false);
                        await _jdaOrderStateInfoRep.InsertOrUpdateAsync(jdaMentOrderStateInfo, true);
                    }
                }
            }
            else
            {
                _log.Info("京东进件状态更新异常：商户号为{0},错误原因:{1}", applyOrder.ChannelOrderId, response?.Error?.ErrorMsg);
            }
            return result;
        }

        public override Task<ChannelRspResult> QuerySettlementInfo(long accountId, JdaApplyAccount account)
        {
            throw new NotImplementedException();
        }

        public override Task<ChannelRspResult> QuerySignInfo(long accountId, JdaApplyAccount account)
        {
            throw new NotImplementedException();
        }

        public override Task<ChannelRspResult> QuerySubMchId(long accountId, JdaApplyAccount account)
        {
            throw new NotImplementedException();
        }

        public override Task<ChannelRspResult> SubmitVerifyAmount(long accountId, JdaApplyAccount account, string body)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// 增开进件
        /// </summary>
        /// <param name="accountId"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        public override async Task<ChannelRspResult> SubmitAddtionalProduct(ShopAccount shopAccount, JdaApplyAccount account)
        {
            long accountId = shopAccount.ID;

            //渠道更新结果
            ChannelRspResult response = new ChannelRspResult()
            {
                IsSuccess = false,
                Message = "增开失败"
            };

            //进件工单
            JdaShopApplyMentOrder applyOrder = await _jdaApplyMentOrderRep.GetOrderByShopAccountId(accountId);

            if (applyOrder == null || applyOrder.ID <= 0)
            {
                response.Message = "进件工单不存在";
                return response;
            }
            //验证是否可以增开进件
            if (applyOrder.HeLiQrVerifyState.HasValue && applyOrder.HeLiQrVerifyState != JdAVerifyState.JdCommit)
            {
                response.Message = ResponseCode.ApplyMentOrderStateIsApplying.Description();
                return response;
            }
            //判断其他进件渠道是否有已进件成功的,没有进件成功的则不允许增开Pos
            if (applyOrder.JdAMerchantState != MerchantState.PASS || applyOrder.WhiteBillVerifyState != JdAVerifyState.Pass)
            {
                response.Message = ResponseCode.ApplyMentOrderStateIsError.Description();
                return response;
            }
            //驳回原因
            string rejectReason = "";
            //进件信息
            var applyMentInfo = await _jdaApplyMentInfoRep.GetInfoByShopAccountId(accountId);
            if (applyMentInfo == null || applyMentInfo.ID <= 0)
            {
                response.Message = ResponseCode.ApplyMentInfoNotFound.Description();
                return response;
            }
            //主账号才可以增开进件
            if (applyMentInfo.ApplyType.HasValue && applyMentInfo.ApplyType == ShopApplyType.Relate)
            {
                response.Message = ResponseCode.ApplyMentInfoNotFound.Description();
                return response;
            }

            //获取商户渠道进件记录
            string recordId = $"{accountId}_{(int)ApplyChannelType.JdaHeLiQrPay}";
            var applyRecord = await _shopPayAccountService.GetShopApplyRecordById(recordId);
            //判断进件状态
            if (applyRecord == null || applyRecord.ApplyMentStatus == ApplyMentStatus.WaitApply)
            {
                applyRecord = new ShopApplyRecord
                {
                    ID = recordId,
                    ShopAccountId = accountId,
                    ApplyChannel = ApplyChannelType.JdaHeLiQrPay,
                    ApplyMentStatus = ApplyMentStatus.Applying,
                    UpdateTime = DateTime.Now,
                    MallId = applyOrder.MallId,
                    ShopShortName = applyMentInfo.ShortName,
                    Name = shopAccount.ShopName,
                    AccountType = shopAccount.AccountType,
                    ChannelMerchantNum = applyMentInfo.CustomerNum,
                    ChannelShopNum = applyMentInfo.ShopNum,
                    ChannelSettleNum = applyMentInfo.SettleNum,

                    ShopId = applyOrder.ShopID,
                    OrganizationType = (int)applyMentInfo.CustomerType
                };
                await _shopPayAccountService.UpdateApplyRecord(applyRecord);
            }
            else if (applyRecord.ApplyMentStatus == ApplyMentStatus.ApplyFinished)
            {
                response.Message = "京东码付商户支付账号进件状态为完成，无法增开";
                return response;
            }

            //var settleAccount = await _shopPayAccountService.GetShopPayAccountById<SettleAccount>(accountId, PayChannel.JdaHeLiQrPay);
            //if (settleAccount == null || settleAccount.GetApplyMentStatus() == ApplyMentStatus.WaitApply)
            //{
            //    JdaHeLiQrSettleAccount jdQrAccount = new JdaHeLiQrSettleAccount
            //    {
            //        ApplyMentStatus = ApplyMentStatus.Applying,
            //        Channel = PayChannel.JdaHeLiQrPay
            //    };
            //    //更改商户支付账号
            //    await _shopPayAccountService.UpdateJdaQrShopPayAccountInfo(accountId, jdQrAccount);
            //}
            //else if (settleAccount.GetApplyMentStatus() == ApplyMentStatus.ApplyFinished)
            //{
            //    response.Message = "京东码付商户支付账号进件状态为完成，无法增开";
            //    return response;
            //}
            //增开报单接口
            var submitOrderResult = await JdAggregatePayUtil.ApplyAddtionalProduct(applyMentInfo, account);

            MerchantState merchantState = MerchantState.INIT;

            if (submitOrderResult.IsSuccess() && !string.IsNullOrEmpty(submitOrderResult.Data.BatchId))
            {
                response.IsSuccess = true;
                applyOrder.HeLiQrBatchId = submitOrderResult.Data.BatchId;
                try
                {
                    merchantState = (MerchantState)System.Enum.Parse(typeof(MerchantState), submitOrderResult.Data.ApplyCode);
                }
                catch
                {
                    merchantState = MerchantState.JdAuditing;
                }
                //获取进件商户验证状态
                applyOrder.HeLiQrVerifyState = GetAddtionalApplyJdaVerifyState(merchantState);

                applyOrder.JdAMerchantState = merchantState;
            }
            else
            {
                rejectReason = string.Format("{0}:{1}", submitOrderResult?.Error?.errorCode, submitOrderResult?.Error?.ErrorMsg) + "\r\n";
                applyOrder.JdAMerchantState = MerchantState.NOTPASS;
                applyOrder.HeLiQrVerifyState = JdAVerifyState.NotPass;
                response.Message = rejectReason;
            }
            applyOrder.RejectReason = rejectReason;
            applyOrder.MallShopName = shopAccount.ShopName;
            //更新进件单
            await _jdaApplyMentOrderRep.InsertOrUpdateAsync(applyOrder);
            return response;
        }



        /// <summary>
        /// 查询增开产品申请状态
        /// </summary>
        /// <param name="accountId"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        public override async Task QueryAddtionalProductApplyState(ShopAccount shopAccount, JdaApplyAccount account)
        {
            long accountId = shopAccount.ID;
            //进件信息
            var jdaApplyMentInfo = await _jdaApplyMentInfoRep.GetInfoByShopAccountId(accountId);
            if (jdaApplyMentInfo == null || jdaApplyMentInfo.ID <= 0)
            {
                _log.Info("商户支付账号:{0}异常，{1}", accountId, ResponseCode.ApplyMentInfoNotFound.Description());
                return;
            }

            //进件工单
            JdaShopApplyMentOrder applyOrder = await _jdaApplyMentOrderRep.GetOrderByShopAccountId(accountId);

            if (applyOrder == null || applyOrder.ID <= 0 || string.IsNullOrEmpty(applyOrder.HeLiQrBatchId))
            {
                _log.Info("商户支付账号:{0},进件工单异常", accountId);
                return;
            }

            //进件原始状态
            var oldState = applyOrder.JdAMerchantState;
            //码付原始状态
            var oldHeLiQrState = applyOrder.HeLiQrVerifyState;
            //增开报单查询接口
            var queryResult = await JdAggregatePayUtil.QueryApplyAddtionalProductState(jdaApplyMentInfo, applyOrder.HeLiQrBatchId, account);

            if (queryResult.IsSuccess() && queryResult.Data != null && !string.IsNullOrEmpty(queryResult.Data?.ApplyCode))
            {
                //查询进件状态表
                JdaShopApplyMentOrderState jdaMentOrderStateInfo = await _jdaOrderStateInfoRep.GetAsync(applyOrder.ApplyMentOrderId);
                //审核状态描述
                var applyStatusStr = queryResult.Data?.ApplyCode;
                MerchantState status = MerchantState.JdAuditing;
                //获取审核状态
                if (!string.IsNullOrEmpty(applyStatusStr))
                {
                    try
                    {
                        status = (MerchantState)System.Enum.Parse(typeof(MerchantState), applyStatusStr);
                    }
                    catch
                    {
                        status = MerchantState.JdAuditing;
                    }
                    applyOrder.JdAMerchantStateDesc = applyStatusStr;
                }
                //进件通过
                if (status == MerchantState.PASS)
                {
                    //是否增开
                    bool isAddtionalOpen = false;
                    //京东微信
                    if (string.IsNullOrEmpty(applyOrder.GetMchId(PayChannel.JdaWxPay)) || applyOrder.HeLiQrVerifyState == JdAVerifyState.WaitAuthorized)
                    {
                        string productType = "WX";
                        //查询二级商户信息接口
                        var subMchIdResponse = await JdAggregatePayUtil.QuerySubMchId(jdaApplyMentInfo, productType, account);
                        if (subMchIdResponse != null && subMchIdResponse.IsSuccess() && !string.IsNullOrEmpty(subMchIdResponse?.Data?.ProductCustomerNo))
                        {
                            //查询微信授权
                            var shopAuthStatusResponse = await JdAggregatePayUtil.QueryShopAuthStatus(jdaApplyMentInfo, subMchIdResponse.Data?.ProductCustomerNo, account);

                            if (shopAuthStatusResponse.IsSuccess() &&shopAuthStatusResponse.Data != null && shopAuthStatusResponse.Data.WxAuthStatus != null && shopAuthStatusResponse.Data.WxAuthStatus.Count> 0)
                            {

                                string wxAuthStatus = shopAuthStatusResponse.Data?.WxAuthStatus.FirstOrDefault().AuthStatus;
                                //验证是否授权
                                if (wxAuthStatus == "AUTHORIZE_STATE_UNAUTHORIZED")
                                {
                                    //首次码付报单，没有签约状态，直接完成
                                    applyOrder.JdAMerchantState = MerchantState.WaitAuthorized;
                                    applyOrder.HeLiQrVerifyState = JdAVerifyState.WaitAuthorized;
                                    applyOrder.UpdateTime = DateTime.Now;

                                    applyOrder.HeLiQrMchId = subMchIdResponse.Data.ProductCustomerNo;

                                    //状态表
                                    jdaMentOrderStateInfo.HeLiQrVerifyState = JdAVerifyState.WaitAuthorized;
                                    jdaMentOrderStateInfo.UpdateTime = DateTime.Now;

                                    jdaMentOrderStateInfo.HeLiQrMchId = applyOrder.HeLiQrMchId;
                                    jdaMentOrderStateInfo.MerchantState = MerchantState.WaitAuthorized;
                                }
                                else if (wxAuthStatus == "AUTHORIZE_STATE_AUTHORIZED")
                                {
                                    //产品讨论，无需查询签约结果
                                    applyOrder.JdAMerchantState = MerchantState.PASS;
                                    applyOrder.HeLiQrVerifyState = JdAVerifyState.Pass;
                                    applyOrder.HeLiQrMchId = subMchIdResponse.Data.ProductCustomerNo;
                                    //进件成功时间
                                    applyOrder.ApplySuccessTime = DateTime.Now;
                                    applyOrder.ApplyBusinessStatus = ApplyBusinessStatus.Normal;

                                    jdaMentOrderStateInfo.HeLiQrMchId = applyOrder.HeLiQrMchId;
                                    jdaMentOrderStateInfo.MerchantState = status;
                                    jdaMentOrderStateInfo.UpdateTime = DateTime.Now;

                                    //新增商户渠道支付账号配置
                                    ShopChannelPayAccountConfig channelPayAccount = new ShopChannelPayAccountConfig
                                    {
                                        ID = $"{applyOrder.ShopAccountId}_{(int)PayChannel.JdaWxPay}",
                                        MallId = applyOrder.MallId,
                                        MchNum = subMchIdResponse.Data.ProductCustomerNo,
                                        ShopAccountId = jdaApplyMentInfo.AccountId,
                                        ShopID = jdaApplyMentInfo.ShopId,
                                        Channel = (int)PayChannel.JdaWxPay,
                                        ShopNum = jdaApplyMentInfo.ShopNum,
                                        CustomerNum = jdaApplyMentInfo.CustomerNum,
                                        SettleNum = jdaApplyMentInfo.SettleNum,
                                        UpdateTime = DateTime.Now
                                    };
                                    await _shopPayAccountService.UpdateShopChannelPayAccountConfig(channelPayAccount);

                                    //更新进件记录
                                    var applyRecord = new ShopApplyRecord
                                    {
                                        ID = $"{accountId}_{(int)ApplyChannelType.JdaHeLiQrPay}",
                                        ShopAccountId = accountId,
                                        ApplyChannel = ApplyChannelType.JdaHeLiQrPay,
                                        ApplyMentStatus = ApplyMentStatus.ApplyFinished,
                                        UpdateTime = DateTime.Now,
                                        MallId = applyOrder.MallId,
                                        ShopShortName = jdaApplyMentInfo.ShortName,
                                        Name = shopAccount.ShopName,
                                        AccountType = shopAccount.AccountType,
                                        ChannelMerchantNum = jdaApplyMentInfo.CustomerNum,
                                        ChannelShopNum = jdaApplyMentInfo.ShopNum,
                                        ChannelSettleNum = jdaApplyMentInfo.SettleNum,
                                        ChannelMchId = "",
                                        ShopId = applyOrder.ShopID,
                                        OrganizationType = (int)jdaApplyMentInfo.CustomerType
                                    };

                                    await _shopPayAccountService.UpdateApplyRecord(applyRecord);
                                }
                            }
                        }
                    }
                    //京东支付宝
                    if (string.IsNullOrEmpty(applyOrder.GetMchId(PayChannel.JdaAliPay)))
                    {
                        string productType = "ALIPAY";
                        //查询二级商户信息接口
                        var subMchIdResponse = await JdAggregatePayUtil.QuerySubMchId(jdaApplyMentInfo, productType, account);
                        if (subMchIdResponse != null && subMchIdResponse.IsSuccess() && !string.IsNullOrEmpty(subMchIdResponse?.Data?.ProductCustomerNo))
                        {
                            //产品讨论，无需查询签约结果
                            applyOrder.HeLiQrALiMchId = subMchIdResponse.Data.ProductCustomerNo;
                            jdaMentOrderStateInfo.HeLiQrALiMchId = applyOrder.HeLiQrALiMchId;
                            //新增商户渠道支付账号配置
                            ShopChannelPayAccountConfig channelPayAccount = new ShopChannelPayAccountConfig
                            {
                                ID = $"{applyOrder.ShopAccountId}_{(int)PayChannel.JdaAliPay}",
                                MallId = applyOrder.MallId,
                                MchNum = subMchIdResponse.Data.ProductCustomerNo,
                                ShopAccountId = jdaApplyMentInfo.AccountId,
                                ShopID = jdaApplyMentInfo.ShopId,
                                Channel = (int)PayChannel.JdaAliPay,
                                ShopNum = jdaApplyMentInfo.ShopNum,
                                CustomerNum = jdaApplyMentInfo.CustomerNum,
                                SettleNum = jdaApplyMentInfo.SettleNum,
                                UpdateTime = DateTime.Now,
                            };
                            await _shopPayAccountService.UpdateShopChannelPayAccountConfig(channelPayAccount);
                        }
                    }


                    //京东微信小程序
                    if (string.IsNullOrEmpty(applyOrder.GetMchId(PayChannel.JdaWxMinPay)))
                    {
                        string productType = "WX_XCX";
                        //查询二级商户信息接口
                        var subMchIdResponse = await JdAggregatePayUtil.QuerySubMchId(jdaApplyMentInfo, productType, account);
                        if (subMchIdResponse != null && subMchIdResponse.IsSuccess() && !string.IsNullOrEmpty(subMchIdResponse?.Data?.ProductCustomerNo))
                        {
                            //产品讨论，无需查询签约结果
                            applyOrder.HeLiQrWxMinMchId = subMchIdResponse.Data.ProductCustomerNo;
                            jdaMentOrderStateInfo.HeLiQrWxMinMchId = applyOrder.HeLiQrWxMinMchId;
                            //新增商户渠道支付账号配置
                            ShopChannelPayAccountConfig channelPayAccount = new ShopChannelPayAccountConfig
                            {
                                ID = $"{applyOrder.ShopAccountId}_{(int)PayChannel.JdaWxMinPay}",
                                MallId = applyOrder.MallId,
                                MchNum = subMchIdResponse.Data.ProductCustomerNo,
                                ShopAccountId = jdaApplyMentInfo.AccountId,
                                ShopID = jdaApplyMentInfo.ShopId,
                                Channel = (int)PayChannel.JdaWxMinPay,
                                ShopNum = jdaApplyMentInfo.ShopNum,
                                CustomerNum = jdaApplyMentInfo.CustomerNum,
                                SettleNum = jdaApplyMentInfo.SettleNum,
                                UpdateTime = DateTime.Now,
                            };
                            await _shopPayAccountService.UpdateShopChannelPayAccountConfig(channelPayAccount);

                        }
                    }

                    //京东银联
                    if (string.IsNullOrEmpty(applyOrder.GetMchId(PayChannel.JdaUmsPay)))
                    {
                        string productType = "UNIONPAY";
                        //查询二级商户信息接口
                        var subMchIdResponse = await JdAggregatePayUtil.QuerySubMchId(jdaApplyMentInfo, productType, account);
                        if (subMchIdResponse != null && subMchIdResponse.IsSuccess() && !string.IsNullOrEmpty(subMchIdResponse?.Data?.ProductCustomerNo))
                        {
                            //产品讨论，无需查询签约结果
                            applyOrder.HeLiQrUmsMchId = subMchIdResponse.Data.ProductCustomerNo;
                            jdaMentOrderStateInfo.HeLiQrUmsMchId = applyOrder.HeLiQrUmsMchId;
                            //新增商户渠道支付账号配置
                            ShopChannelPayAccountConfig channelPayAccount = new ShopChannelPayAccountConfig
                            {
                                ID = $"{applyOrder.ShopAccountId}_{(int)PayChannel.JdaUmsPay}",
                                MallId = applyOrder.MallId,
                                MchNum = subMchIdResponse.Data.ProductCustomerNo,
                                ShopAccountId = jdaApplyMentInfo.AccountId,
                                ShopID = jdaApplyMentInfo.ShopId,
                                Channel = (int)PayChannel.JdaUmsPay,
                                ShopNum = jdaApplyMentInfo.ShopNum,
                                CustomerNum = jdaApplyMentInfo.CustomerNum,
                                SettleNum = jdaApplyMentInfo.SettleNum,
                                UpdateTime = DateTime.Now,
                            };
                            await _shopPayAccountService.UpdateShopChannelPayAccountConfig(channelPayAccount);
                        }
                    }

                    //判断是否增开
                    if (applyOrder.JdAMerchantState == MerchantState.PASS)
                    {
                        //验证是否需要插入增开得Task
                        var notAllowApplyStateList = new JdAVerifyState[] { JdAVerifyState.None, JdAVerifyState.WaitApply, JdAVerifyState.JdCommit };
                        if (applyOrder.AddtionalApplyChannels != null && applyOrder.AddtionalApplyChannels.Count > 0 && applyOrder.AddtionalApplyChannels.Contains(ApplyChannelType.JdaHeLiPosPay)
                        && (!applyOrder.HeLiPosVerifyState.HasValue || notAllowApplyStateList.Contains(applyOrder.HeLiPosVerifyState.Value)))
                        {
                            isAddtionalOpen = true;
                            applyOrder.HeLiPosVerifyState = JdAVerifyState.JdCommit;
                        }
                        //更改进件工单
                        await _jdaApplyMentOrderRep.InsertOrUpdateAsync(applyOrder, false);
                        await _jdaOrderStateInfoRep.InsertOrUpdateAsync(jdaMentOrderStateInfo, true);
                        //是否增开
                        if (isAddtionalOpen)
                        {
                            //创建进件记录
                            ShopApplyRecord record = new ShopApplyRecord
                            {
                                MallId = applyOrder.MallId,
                                ShopAccountId = applyOrder.ShopAccountId,
                                ShopId = applyOrder.ShopID,
                                ApplyMentStatus = ApplyMentStatus.Applying,
                                ShopShortName = applyOrder.ShopShortName,
                                OrganizationType = (int)jdaApplyMentInfo.CustomerType,
                                ApplyChannel = ApplyChannelType.JdaHeLiPosPay,
                                Name = shopAccount.ShopName,
                                AccountType = shopAccount.AccountType,
                                ChannelMerchantNum = jdaApplyMentInfo.CustomerNum,
                                ChannelShopNum = jdaApplyMentInfo.ShopNum,
                                ChannelSettleNum = jdaApplyMentInfo.SettleNum,
                                ChannelMchId = "",
                                UpdateTime = DateTime.Now,
                                UpdatorId = jdaApplyMentInfo.UpdatorId,
                                Updator = jdaApplyMentInfo.Updator,
                                ID = $"{applyOrder.ShopAccountId}_{(int)ApplyChannelType.JdaHeLiPosPay}"
                            };

                            await _shopPayAccountService.UpdateApplyRecord(record);

                            //生成增开任务
                            AddtionalOpenApplyMentTask applyTask = new AddtionalOpenApplyMentTask
                            {
                                Interval = 10,
                                NextExeTime = DateTime.Now.AddSeconds(5),
                                ApplyUserId = jdaApplyMentInfo.UpdatorId,
                                ApplyUserName = jdaApplyMentInfo.Updator,
                                ShopId = jdaApplyMentInfo.ShopId,
                                Channel = (int)PayChannel.JdaHeLiPosPay,
                                ApplyChannel = ApplyChannelType.JdaHeLiPosPay,
                                ShopAccountId = jdaApplyMentInfo.AccountId,
                                DataSource = ApplySourceType.MallMiniWeixin
                            };
                            await _addtionOpenApplyTaskRep.InsertAsync(applyTask);
                        }
                        //判断是否同步增开工单
                        if (!jdaApplyMentInfo.ApplyType.HasValue || jdaApplyMentInfo.ApplyType == ShopApplyType.Add)
                        {
                            //生成同步增开工单任务
                            SyncAddtionalOpenOrderTask syncTask = new SyncAddtionalOpenOrderTask
                            {
                                Interval = 10,
                                NextExeTime = DateTime.Now.AddSeconds(5),
                                ApplyUserId = jdaApplyMentInfo.UpdatorId,
                                ApplyUserName = jdaApplyMentInfo.Updator,
                                ShopId = jdaApplyMentInfo.ShopId,
                                SyncApplyChannel = ApplyChannelType.JdaHeLiQrPay,
                                ShopAccountId = jdaApplyMentInfo.AccountId
                            };
                            await _syncAddtionalOpenOrderTaskRep.InsertAsync(syncTask);
                        }
                    }   
                }
                else
                {
                    //待签约
                    if (status == MerchantState.CONTRACT_TO_BE_CONFIRMED)
                    {
                        //校验状态是否改变
                        if (oldHeLiQrState != JdAVerifyState.ContractConfirmed)
                        {
                            //签约请求接口
                            var applySignResponse = await JdAggregatePayUtil.HeLiProductSign(jdaApplyMentInfo, account);
                            if (applySignResponse.IsSuccess() && applySignResponse.Data != null && !string.IsNullOrEmpty(applySignResponse?.Data?.ActionUrl))
                            {
                                applyOrder.JdAMerchantState = status;
                                applyOrder.HeLiQrVerifyState = JdAVerifyState.ContractConfirmed;

                                jdaMentOrderStateInfo.HeLiSignUrl = applySignResponse?.Data.ActionUrl;
                                jdaMentOrderStateInfo.InterfaceName = applySignResponse?.Data.InterfaceName;
                                jdaMentOrderStateInfo.MerchantNo = applySignResponse?.Data.MerchantNo;
                                jdaMentOrderStateInfo.Email = applySignResponse?.Data.Email;
                                jdaMentOrderStateInfo.Phone = applySignResponse?.Data.Phone;
                                jdaMentOrderStateInfo.OrderNo = applySignResponse?.Data.OrderNo;
                                jdaMentOrderStateInfo.LegalPersonID = applySignResponse?.Data.LegalPersonID;
                                jdaMentOrderStateInfo.CallBackUrl = applySignResponse?.Data.CallBackUrl;
                                jdaMentOrderStateInfo.Body = applySignResponse?.Data.Body;
                                jdaMentOrderStateInfo.Sign = applySignResponse?.Data.Sign;

                                jdaMentOrderStateInfo.Address = applySignResponse?.Data.Address;
                                jdaMentOrderStateInfo.LegalPerson = applySignResponse?.Data.LegalPerson;
                                jdaMentOrderStateInfo.SignName = applySignResponse?.Data.SignName;

                                jdaMentOrderStateInfo.UpdateTime = DateTime.Now;
                                jdaMentOrderStateInfo.HeLiQrVerifyState = JdAVerifyState.ContractConfirmed;
                                jdaMentOrderStateInfo.MerchantState = MerchantState.CONTRACT_TO_BE_CONFIRMED;
                            }
                        }
                    }
                    //通道审核中
                    else if (status == MerchantState.WAITCHANNELAUDIT)
                    {
                        applyOrder.JdAMerchantState = status;
                        applyOrder.HeLiQrVerifyState = JdAVerifyState.ChannelAuditing;
                        //状态表
                        jdaMentOrderStateInfo.HeLiQrVerifyState = JdAVerifyState.ChannelAuditing;
                        jdaMentOrderStateInfo.UpdateTime = DateTime.Now;
                    }
                    //审核未通过
                    else if (status == MerchantState.NOTPASS)
                    {
                        applyOrder.JdAMerchantState = status;
                        applyOrder.HeLiQrVerifyState = JdAVerifyState.NotPass;
                        applyOrder.RejectReason = string.IsNullOrEmpty(queryResult?.Data?.ApplyMsg) ? applyOrder.RejectReason : queryResult?.Data?.ApplyMsg;
                        //状态表
                        jdaMentOrderStateInfo.HeLiQrVerifyState = JdAVerifyState.NotPass;
                        jdaMentOrderStateInfo.UpdateTime = DateTime.Now;
                    }
                    else
                    {
                        applyOrder.JdAMerchantState = status;
                        applyOrder.UpdateTime = DateTime.Now;

                        var verifyState = TurnJdaVerifyState(status);
                        applyOrder.HeLiQrVerifyState = verifyState;
                        //状态表
                        jdaMentOrderStateInfo.HeLiQrVerifyState = verifyState;
                        jdaMentOrderStateInfo.UpdateTime = DateTime.Now;
                        jdaMentOrderStateInfo.MerchantState = status;
                    }
                    //更改进件信息
                    await _jdaApplyMentOrderRep.InsertOrUpdateAsync(applyOrder, false);
                    await _jdaOrderStateInfoRep.InsertOrUpdateAsync(jdaMentOrderStateInfo, true);
                }
            }
        }

        /// <summary>
        /// 根据产品类型查询二级商户
        /// </summary>
        /// <param name="accountId"></param>
        /// <param name="product"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        public override async Task<ChannelRspResult> QuerySubMchIdByProductType(long accountId, string productType, JdaApplyAccount account)
        {
            //渠道更新结果
            ChannelRspResult response = new ChannelRspResult()
            {
                IsSuccess = false,
                Message = "查询失败"
            };
            //进件信息
            var jdaApplyMentInfo = await _jdaApplyMentInfoRep.GetInfoByShopAccountId(accountId);
            try
            {
                //查询二级商户信息接口
                var subMchIdResponse = await JdAggregatePayUtil.QuerySubMchId(jdaApplyMentInfo, productType, account);
                if (subMchIdResponse.IsSuccess())
                {
                    //根据白条商户号查询白条商户合同状态
                    if (subMchIdResponse.Data != null && !string.IsNullOrEmpty(subMchIdResponse.Data?.ProductCustomerNo))
                    {
                        response.ChannelRspData = subMchIdResponse.Data?.ProductCustomerNo;
                        response.IsSuccess = true;
                        response.Message = "查询成功";

                    }
                }
            }
            catch (Exception ex)
            {
                response.Message = ex.Message;
            }
            return response;
        }


        /// <summary>
        /// 同步增开进件工单
        /// </summary>
        /// <param name="accountId"></param>
        /// <param name="mallId"></param>
        /// <param name="channel">同步渠道</param>
        /// <returns></returns>
        public override async Task<ChannelRspResult> SyncAddtionalOpenOrder(long accountId)
        {
            //渠道更新结果
            ChannelRspResult response = new ChannelRspResult()
            {
                IsSuccess = false,
                Message = "同步进件工单失败"
            };

            //获取聚合配置关联关系
            string relationId = $"{accountId}_{(int)ApplyCategories.JdAggregate}";
            var applyConfigRelation = await _shopPayAccountService.QueryApplyConfigRelationById(relationId);


            if (applyConfigRelation == null && applyConfigRelation.ApplyConfigId <= 0)
            {
                response.IsSuccess = false;
                response.Message = "关联关系不存在";
                return response;
            }
            var relationList = await _shopPayAccountService.GetListByConfigIdAndCategories(applyConfigRelation.ApplyConfigId, applyConfigRelation.ApplyCategories);

            if (relationList == null || relationList.Count <= 1)
            {
                response.IsSuccess = true;
                response.Message = "无需同步进件工单";
                return response;
            }
            //进件工单
            JdaShopApplyMentOrder applyOrder = await _jdaApplyMentOrderRep.GetOrderByShopAccountId(accountId);

            if (applyOrder == null || applyOrder.ID <= 0 || !applyOrder.HeLiQrVerifyState.HasValue || applyOrder.HeLiQrVerifyState != JdAVerifyState.Pass)
            {
                string message = string.Format("商户支付账号:{0},进件工单异常", accountId);
                _log.Info(message);
                response.Message = message;
                return response;
            }

            //商户进件信息
            var jdApplyMentInfo = await _jdaApplyMentInfoRep.GetInfoByShopAccountId(accountId);
            if (jdApplyMentInfo == null || jdApplyMentInfo.ID <= 0)
            {
                response.Message = "关联信息异常";
                return response;
            }

            if (jdApplyMentInfo.ApplyType.HasValue && jdApplyMentInfo.ApplyType == ShopApplyType.Relate)
            {
                response.IsSuccess = true;
                response.Message = "无需同步进件工单";
                return response;
            }

            foreach (var relation in relationList)
            {
                if (relationId == relation.ID || relation.ApplyConfigId <= 0)
                {
                    continue;
                }

                try
                {
                    //同步申请进件渠道
                    JdaShopApplyMentsInfo relationApplyMentsInfo = new JdaShopApplyMentsInfo();
                    relationApplyMentsInfo.Updator = relation.Updator;
                    relationApplyMentsInfo.UpdatorId = relation.UpdatorId;
                    relationApplyMentsInfo.UpdateTime = DateTime.Now;
                    relationApplyMentsInfo.AccountId = relation.ShopAccountId;
                    relationApplyMentsInfo.ApplyChannelList = jdApplyMentInfo.ApplyChannelList;

                    await _jdaApplyMentInfoRep.UpdateJdaApplyChannels(relationApplyMentsInfo);

                    //同步进件记录
                    var applyRecord = new ShopApplyRecord
                    {
                        ID = $"{relation.ShopAccountId}_{(int)ApplyChannelType.JdaHeLiQrPay}",
                        ShopAccountId = relation.ShopAccountId,
                        ApplyChannel = ApplyChannelType.JdaHeLiQrPay,
                        ApplyMentStatus = ApplyMentStatus.ApplyFinished,
                        UpdateTime = DateTime.Now,
                        MallId = relation.MallId,
                        ShopShortName = jdApplyMentInfo.ShortName,
                        ShopId = applyOrder.ShopID,
                        OrganizationType = (int)jdApplyMentInfo.CustomerType
                    };
                    await _shopPayAccountService.UpdateApplyRecord(applyRecord);


                    //进件工单
                    JdaShopApplyMentOrder relationApplyOrder = new JdaShopApplyMentOrder()
                    {
                        ShopAccountId = relation.ShopAccountId,
                        HeLiQrBatchId = applyOrder.HeLiQrBatchId,
                        HeLiQrVerifyState = JdAVerifyState.JdAuditing,
                        JdAMerchantState = MerchantState.JdAuditing,
                        AddtionalApplyChannels = applyOrder.AddtionalApplyChannels
                    };
                    //更改进件工单
                    await _jdaApplyMentOrderRep.SyncHeLiQrApplyOrder(relationApplyOrder);

                }
                catch (Exception ex)
                {
                    _log.Info(ex.Message);
                }

            }

            response.IsSuccess = true;
            return response;
        }

        #region 私有方法

        /// <summary>
        /// 获取京东聚合验证状态
        /// </summary>
        /// <param name="declareStatus"></param>
        /// <returns></returns>
        /// <summary>
        /// 转换京东数据类型
        /// </summary>
        /// <param name="dataSource"></param>
        /// <returns></returns>
        private JdAVerifyState TurnJdaVerifyState(MerchantState status)
        {
            var result = JdAVerifyState.Applying;
            switch (status)
            {
                case MerchantState.PASS: result = JdAVerifyState.Pass; break;
                case MerchantState.JdCommit: result = JdAVerifyState.JdCommit; break;
                case MerchantState.CERTIFICATION_TO_BE_PAID: result = JdAVerifyState.VerifyAmount; break;
                case MerchantState.CONTRACT_TO_BE_CONFIRMED: result = JdAVerifyState.ContractConfirmed; break;
                case MerchantState.WAITCHANNELAUDIT: result = JdAVerifyState.ChannelAuditing; break;
                case MerchantState.NOTPASS: result = JdAVerifyState.NotPass; break;
                case MerchantState.AUTH_AUDIT: result = JdAVerifyState.AuthAudit; break;
                case MerchantState.NOTAUDIT: result = JdAVerifyState.NotAudit; break;
                case MerchantState.JdAuditing: result = JdAVerifyState.JdAuditing; break;
                case MerchantState.INIT: result = JdAVerifyState.Init; break;
                case MerchantState.None: result = JdAVerifyState.WaitApply; break;
                default: result = JdAVerifyState.Applying; break;
            }
            return result;
        }

        /// <summary>
        /// 获取增开后的验证状态
        /// </summary>
        /// <param name="status"></param>
        /// <returns></returns>
        private JdAVerifyState GetAddtionalApplyJdaVerifyState(MerchantState status)
        {
            var result = JdAVerifyState.Applying;
            switch (status)
            {
                case MerchantState.JdCommit: result = JdAVerifyState.JdCommit; break;
                case MerchantState.CERTIFICATION_TO_BE_PAID: result = JdAVerifyState.VerifyAmount; break;
                case MerchantState.CONTRACT_TO_BE_CONFIRMED: result = JdAVerifyState.ContractConfirmed; break;
                case MerchantState.WAITCHANNELAUDIT: result = JdAVerifyState.ChannelAuditing; break;
                case MerchantState.AUTH_AUDIT: result = JdAVerifyState.AuthAudit; break;
                case MerchantState.NOTAUDIT: result = JdAVerifyState.NotAudit; break;
                case MerchantState.JdAuditing: result = JdAVerifyState.JdAuditing; break;
                default: result = JdAVerifyState.Applying; break;
            }
            return result;
        }

        /// <summary>
        /// 获取京东聚合进件商户状态
        /// </summary>
        /// <param name="declareStatus"></param>
        /// <returns></returns>
        private MerchantState GetJdaMerchantState(string declareStatus)
        {
            try
            {
                MerchantState status = (MerchantState)System.Enum.Parse(typeof(MerchantState), declareStatus);

                return status;
            }
            catch
            {
                return MerchantState.JdAuditing;
            }
        }

        #endregion

        /// <summary>
        /// 添加分账接收方
        /// </summary>
        /// <param name="shopAccount"></param>
        /// <param name="account"></param>
        /// <param name="body"></param>
        /// <returns></returns>
        public override async Task<ChannelRspResult> AddShareProfitReceiver(ShopAccount shopAccount, string body, JdaApplyAccount account)
        {
            throw new NotImplementedException();
        }

    }
}
