using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.Apply;
using Mc.PayCenter.Entity.Pay;
using Mc.PayCenter.Entity.PayAccountConfig;
using Mc.PayCenter.Enum;
using Mc.PayCenter.IProvider;
using Mc.PayCenter.ProviderEntity;
using Mc.PayCenter.SDK;
using Mc.PayCenter.SDK.JdAggregate;
using Mc.PayCenter.Util;
using MongoDB.Bson;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.PaymentProvider.ApplyProvider
{
    /// <summary>
    /// 京东白条进件相关实现
    /// </summary>
    [DependencyIoc(typeof(IApplyProvider), ApplyChannelType.JdaWhiteBill)]
    public class JdaWhiteBillApplyProvider : BaseApplyProvider<JdaApplyAccount>
    {

        private Log _log = null;
        protected readonly IJdaShopApplyMentsInfoRepository _jdaApplyMentInfoRep;

        protected readonly IJdaShopAttachRecordRepository _jdaShopAttachRecordRep;

        protected IJdaShopApplyMentOrderRepository _jdaApplyMentOrderRep;

        readonly IJdaShopApplyMentOrderStateRepository _jdaOrderStateInfoRep;
        //增开进件Task
        protected readonly IAddtionalOpenApplyMentTaskRepository _addtionOpenApplyTaskRep;

        protected readonly ISyncAddtionalOpenOrderTaskRepository _syncAddtionalOpenOrderTaskRep;

        public JdaWhiteBillApplyProvider(Microsoft.Extensions.DependencyInjection.IServiceCollection _services) : base(_services)
        {
            _log = new Log(nameof(JdaWhiteBillApplyProvider));

            _jdaApplyMentInfoRep = ObjectFactory.GetInstance<IJdaShopApplyMentsInfoRepository>(_services);

            _jdaShopAttachRecordRep = ObjectFactory.GetInstance<IJdaShopAttachRecordRepository>(_services);

            _jdaApplyMentOrderRep = ObjectFactory.GetInstance<IJdaShopApplyMentOrderRepository>(_services);

            _jdaOrderStateInfoRep = ObjectFactory.GetInstance<IJdaShopApplyMentOrderStateRepository>(_services);
            //增开进件Task
            _addtionOpenApplyTaskRep = ObjectFactory.GetInstance<IAddtionalOpenApplyMentTaskRepository>(_services);

            _syncAddtionalOpenOrderTaskRep = ObjectFactory.GetInstance<ISyncAddtionalOpenOrderTaskRepository>(_services);
        }

        //UNDO申请进件工单

        /// <summary>
        /// 附件上传
        /// </summary>
        /// <param name="customerNum"></param>
        /// <param name="account"></param>
        /// <param name="body"></param>
        /// <returns></returns>
        public override async Task<ChannelRspResult> AttachUpload(ShopAccount shopAccount, JdaApplyAccount account, string body)
        {
            ChannelRspResult result = new ChannelRspResult()
            {
                IsSuccess = false
            };
            var request = JsonConvert.DeserializeObject<JdaAttachInfoRequest>(body);
            if (request == null)
            {
                return result;
            }
            var applyMentInfo = await _jdaApplyMentInfoRep.GetInfoByShopAccountId(shopAccount.ID);
            request.CustomerNum = applyMentInfo.CustomerNum;

            if (string.IsNullOrEmpty(request.AttachNum))
            {
                //调用
                var response = await JdAggregatePayUtil.CreateAttachUpload(request, account);
                if (response.Result == "success")
                {
                    result.ChannelRspData = JsonConvert.SerializeObject(response.Data);
                    result.IsSuccess = true;
                }
            }
            else
            {
                //调用
                var response = await JdAggregatePayUtil.ModifyAttachInfo(request, account);
                if (response.Result == "success")
                {
                    result.ChannelRspData = JsonConvert.SerializeObject(response.Data);
                    result.IsSuccess = true;
                }
            }
            return result;
        }


        /// <summary>
        /// 修改结算信息
        /// </summary>
        /// <param name="shopAccount"></param>
        /// <param name="account"></param>
        /// <param name="body"></param>
        /// <returns></returns>
        public override async Task<ChannelRspResult> ModifySettlement(long accountId, JdaApplyAccount account, string body)
        {
            ChannelRspResult result = new ChannelRspResult()
            {
                IsSuccess = false
            };
            //调用
            //var response = await JdAggregatePayUtil.ModifySettleinfo(shopAccount as JdaWhiteBillSettleAccount, account, body);
            //if (response.Result == "success")
            //{
            //    result.ChannelRspData = JsonConvert.SerializeObject(response.Data);
            //    result.IsSuccess = true;
            //}
            return result;
        }

        /// <summary>
        /// 查询结算信息
        /// </summary>
        /// <param name="customerNum"></param>
        /// <param name="account"></param>
        /// <returns></returns>

        public override async Task<ChannelRspResult> QuerySettlementInfo(long accountId, JdaApplyAccount account)
        {
            ChannelRspResult result = new ChannelRspResult()
            {
                IsSuccess = false
            };
            var applyMentInfo = await _jdaApplyMentInfoRep.GetInfoByShopAccountId(accountId);
            //调用
            var response = await JdAggregatePayUtil.QuerySettleinfo(applyMentInfo.CustomerNum, account);
            if (response.Result == "success")
            {
                result.ChannelRspData = JsonConvert.SerializeObject(response.Data);
                result.IsSuccess = true;
            }
            return result;
        }

        /// <summary>
        /// 查询二级商户号
        /// </summary>
        /// <param name="accountId"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        public override async Task<ChannelRspResult> QuerySubMchId(long accountId, JdaApplyAccount account)
        {
            ChannelRspResult result = new ChannelRspResult()
            {
                IsSuccess = false
            };
            string productType = "JIOU";
            var applyMentInfo = await _jdaApplyMentInfoRep.GetInfoByShopAccountId(accountId);
            //调用
            var response = await JdAggregatePayUtil.QuerySubMchId(applyMentInfo, productType, account);
            if (response.Result == "success")
            {
                result.ChannelRspData = JsonConvert.SerializeObject(response.Data);
                result.IsSuccess = true;
            }
            return result;
        }

        /// <summary>
        /// 白条签约请求
        /// </summary>
        /// <param name="accountId"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        public override async Task<ChannelRspResult> ApplyWhiteBillSign(long accountId, JdaApplyAccount account)
        {
            ChannelRspResult result = new ChannelRspResult()
            {
                IsSuccess = false
            };
            var applyMentInfo = await _jdaApplyMentInfoRep.GetInfoByShopAccountId(accountId);
            //调用
            var response = await JdAggregatePayUtil.ApplyWhiteBillSign(applyMentInfo.CustomerNum, account);
            if (response.Result == "success")
            {
                result.ChannelRspData = JsonConvert.SerializeObject(response.Data);
                result.IsSuccess = true;
            }
            return result;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="accountId"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        public override async Task<ChannelRspResult> QuerySignInfo(long accountId, JdaApplyAccount account)
        {
            ChannelRspResult result = new ChannelRspResult()
            {
                IsSuccess = false
            };
            var applyMentInfo = await _jdaApplyMentInfoRep.GetInfoByShopAccountId(accountId);



            //查询进件工单
            JdaShopApplyMentOrder applyOrder = await _jdaApplyMentOrderRep.GetOrderByShopAccountId(accountId);

            if (applyOrder == null || applyOrder.ID <= 0)
            {
                result.Message = "进件工单不存在";
                return result;
            }

            var allowStateList = new MerchantState[] { MerchantState.CONTRACT_TO_BE_CONFIRMED, MerchantState.PASS };
            if (applyOrder != null && !allowStateList.Contains(applyOrder.JdAMerchantState))
            {
                result.Message = "进件工单状态异常,此时状态为:" + applyOrder.JdAMerchantState.Description();
                return result;
            }
            //调用
            var response = await JdAggregatePayUtil.QueryWhiteBillSign(applyMentInfo, applyOrder.ContractCode, account);
            if (response.Result == "success")
            {
                result.ChannelRspData = JsonConvert.SerializeObject(response.Data);
                result.IsSuccess = true;
            }
            return result;
        }

        /// <summary>
        /// 查询进件工单状态
        /// </summary>
        /// <param name="mchId"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        public override async Task<QueryApplyMentStateResult> QueryApplyState(ShopAccount shopAccount, JdaApplyAccount account)
        {
            //JdaWhiteBillSettleAccount shopAccount
            QueryApplyMentStateResult result = new QueryApplyMentStateResult()
            {
                IsSuccess = false
            };

            long mchId = shopAccount.ID;
            //进件信息
            var jdaApplyMentInfo = await _jdaApplyMentInfoRep.GetInfoByShopAccountId(mchId);
            if (jdaApplyMentInfo == null || jdaApplyMentInfo.ID <= 0 && !string.IsNullOrEmpty(jdaApplyMentInfo.CustomerNum))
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

            var response = await JdAggregatePayUtil.QueryApplyMentState(applyOrder.ChannelOrderId, account);
            //进件原始状态
            var oldState = applyOrder.JdAMerchantState;
            //白条原始状态
            var oldWhiteBillState = applyOrder.WhiteBillVerifyState;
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
                        applyOrder.JdAMerchantStateDesc = "白条之前的状态：" + applyOrder.WhiteBillVerifyState.Description() + "," + orderResult.DeclareStatus;
                    }


                    //已通过
                    if (status == MerchantState.PASS)
                    {
                        //是否增开
                        bool isAddtionalOpen = false;
                        //增开渠道
                        ApplyChannelType addtionalChannel = ApplyChannelType.None;

                        if (string.IsNullOrEmpty(applyOrder.WhiteBillMchId))
                        {
                            string productType = "JIOU";
                            //查询二级商户信息接口
                            var subMchIdResponse = await JdAggregatePayUtil.QuerySubMchId(jdaApplyMentInfo, productType, account);
                            if (subMchIdResponse.IsSuccess())
                            {
                                //根据白条商户号查询白条商户合同状态
                                if (subMchIdResponse?.Data != null && !string.IsNullOrEmpty(subMchIdResponse.Data.ProductCustomerNo))
                                {
                                    //签约查询接口
                                    var querySignResponse = await JdAggregatePayUtil.QueryWhiteBillSign(jdaApplyMentInfo, applyOrder.ContractCode, account);
                                    if (querySignResponse.IsSuccess() && querySignResponse.Data != null && querySignResponse.Data.ApplyCode == "0000")
                                    {
                                        //白条签约结果集
                                        var whiteBillquerySignResult = querySignResponse.Data;
                                        jdaMentOrderStateInfo.ContractName = whiteBillquerySignResult?.ContractName;
                                        jdaMentOrderStateInfo.ContractCode = whiteBillquerySignResult?.ContractCode;

                                        //ToString("yyyy-MM-dd HH:mm:ss") + "&");
                                        jdaMentOrderStateInfo.ContractSignTime = Convert.ToDateTime(whiteBillquerySignResult?.ContractSignTime);
                                        jdaMentOrderStateInfo.ContractExpireTime = Convert.ToDateTime(whiteBillquerySignResult?.ContractExpireTime);

                                        jdaMentOrderStateInfo.ContractStatus = int.Parse(whiteBillquerySignResult?.ContractStatus.ToString());
                                        jdaMentOrderStateInfo.ContractDownloadUrl = whiteBillquerySignResult?.ContractDownloadUrl;

                                        if (jdaMentOrderStateInfo.ContractStatus.ToString() == "20")
                                        {

                                            //更新白条商户号
                                            applyOrder.WhiteBillMchId = subMchIdResponse.Data.ProductCustomerNo;
                                            applyOrder.ApplySuccessTime = Convert.ToDateTime(whiteBillquerySignResult?.ContractSignTime);
                                            applyOrder.UpdateTime = DateTime.Now;

                                            applyOrder.WhiteBillVerifyState = JdAVerifyState.Pass;
                                            applyOrder.JdAMerchantState = MerchantState.PASS;
                                            applyOrder.ApplyBusinessStatus = ApplyBusinessStatus.Normal;
                                            //状态表
                                            jdaMentOrderStateInfo.WhiteBillVerifyState = JdAVerifyState.Pass;
                                            jdaMentOrderStateInfo.UpdateTime = DateTime.Now;
                                            jdaMentOrderStateInfo.MerchantState = status;
                                            //白条商户号
                                            jdaMentOrderStateInfo.SubMchid = subMchIdResponse.Data.ProductCustomerNo;

                                            //只有待激活得商户，需要更新支付业务状态
                                            if (shopAccount.PayBusinessStatus == PayBusinessStatus.WaitActive)
                                            {
                                                //更改商户表支付业务状态
                                                await _shopPayAccountService.SuccessDoSetShopAccount(jdaApplyMentInfo.AccountId);
                                            }

                                            //添加商户渠道支付账号配置表

                                            JdaWhiteBillExtend whiteBillextend = new JdaWhiteBillExtend(jdaApplyMentInfo);
                                            //新增商户渠道支付账号配置
                                            ShopChannelPayAccountConfig channelPayAccount = new ShopChannelPayAccountConfig
                                            {

                                                ID = $"{applyOrder.ShopAccountId}_{(int)PayChannel.JdaWhiteBill}",
                                                MallId = applyOrder.MallId,
                                                MchNum = subMchIdResponse.Data.ProductCustomerNo,
                                                ShopAccountId = jdaApplyMentInfo.AccountId,
                                                ShopID = jdaApplyMentInfo.ShopId,
                                                Channel = (int)PayChannel.JdaWhiteBill,
                                                ShopNum = jdaApplyMentInfo.ShopNum,
                                                CustomerNum = jdaApplyMentInfo.CustomerNum,
                                                SettleNum = jdaApplyMentInfo.SettleNum,
                                                UpdateTime = DateTime.Now,
                                                ChannelAccountExt = whiteBillextend.ToBsonDocument()
                                            };
                                            await _shopPayAccountService.UpdateShopChannelPayAccountConfig(channelPayAccount);

                                            //商户渠道进件记录Id
                                            string recordId = $"{applyOrder.ShopAccountId}_{(int)ApplyChannelType.JdaWhiteBill}";
                                            var applyRecord = await _shopPayAccountService.SuccessDoSetApplyRecord(recordId, applyOrder.WhiteBillMchId);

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

                                            //判断是否增开
                                            if (applyOrder.AddtionalApplyChannels != null && applyOrder.AddtionalApplyChannels.Count > 0)
                                            {
                                                //验证是否需要插入增开得Task
                                                var notAllowApplyStateList = new JdAVerifyState[] { JdAVerifyState.None, JdAVerifyState.WaitApply, JdAVerifyState.JdCommit };

                                                if (applyOrder.AddtionalApplyChannels.Contains(ApplyChannelType.JdaHeLiQrPay)
                                                && (!applyOrder.HeLiQrVerifyState.HasValue || notAllowApplyStateList.Contains(applyOrder.HeLiQrVerifyState.Value)))
                                                {
                                                    addtionalChannel = ApplyChannelType.JdaHeLiQrPay;
                                                    isAddtionalOpen = true;
                                                    applyOrder.HeLiQrVerifyState = JdAVerifyState.JdCommit;

                                                }
                                                else if (applyOrder.AddtionalApplyChannels.Contains(ApplyChannelType.JdaHeLiPosPay)
                                                && (!applyOrder.HeLiPosVerifyState.HasValue || notAllowApplyStateList.Contains(applyOrder.HeLiPosVerifyState.Value)))
                                                {
                                                    addtionalChannel = ApplyChannelType.JdaHeLiPosPay;
                                                    isAddtionalOpen = true;
                                                    applyOrder.HeLiPosVerifyState = JdAVerifyState.JdCommit;
                                                }
                                            }
                                            //更改进件工单
                                            await _jdaApplyMentOrderRep.InsertOrUpdateAsync(applyOrder, false);
                                            await _jdaOrderStateInfoRep.InsertOrUpdateAsync(jdaMentOrderStateInfo, true);
                                            //判断是否增开
                                            if (isAddtionalOpen && addtionalChannel != ApplyChannelType.None)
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
                                                    Name = shopAccount.ShopName,
                                                    AccountType = shopAccount.AccountType,
                                                    ChannelMerchantNum = jdaApplyMentInfo.CustomerNum,
                                                    ChannelShopNum = jdaApplyMentInfo.ShopNum,
                                                    ChannelSettleNum = jdaApplyMentInfo.SettleNum,
                                                    ChannelMchId = "",
                                                    ApplyChannel = addtionalChannel,
                                                    UpdateTime = DateTime.Now,
                                                    UpdatorId = jdaApplyMentInfo.UpdatorId,
                                                    Updator = jdaApplyMentInfo.Updator,
                                                    ID = $"{applyOrder.ShopAccountId}_{(int)addtionalChannel}"
                                                };

                                                await _shopPayAccountService.UpdateApplyRecord(record);


                                                //生成增开任务
                                                AddtionalOpenApplyMentTask applyTask = new AddtionalOpenApplyMentTask
                                                {
                                                    Interval = 10,
                                                    NextExeTime = DateTime.Now.AddSeconds(3),
                                                    ApplyUserId = jdaApplyMentInfo.UpdatorId,
                                                    ApplyUserName = jdaApplyMentInfo.Updator,
                                                    ShopId = jdaApplyMentInfo.ShopId,
                                                    ShopAccountId = jdaApplyMentInfo.ID,
                                                    DataSource = ApplySourceType.MallMiniWeixin,
                                                    ApplyChannel = addtionalChannel
                                                };
                                                await _addtionOpenApplyTaskRep.InsertAsync(applyTask);

                                            }

                                        }
                                    }
                                }
                            }
                        }
                    }
                    else
                    {
                        applyOrder.JdAMerchantState = status;
                        //状态表
                        jdaMentOrderStateInfo.MerchantState = status;

                        //待商户打款验证
                        if (status == MerchantState.CERTIFICATION_TO_BE_PAID)
                        {
                            applyOrder.WhiteBillVerifyState = JdAVerifyState.VerifyAmount;
                            if (jdaMentOrderStateInfo.IsNeedEditVerify.HasValue && jdaMentOrderStateInfo.IsNeedEditVerify == true)
                            {
                                jdaMentOrderStateInfo.VerifyExpireTime = DateTime.Now.AddDays(7);
                                jdaMentOrderStateInfo.IsNeedEditVerify = false;
                            }
                        }
                        //白条合同待确认
                        else if (status == MerchantState.CONTRACT_TO_BE_CONFIRMED)
                        {
                            applyOrder.WhiteBillVerifyState = JdAVerifyState.ContractConfirmed;
                            //状态表
                            if (oldWhiteBillState != JdAVerifyState.ContractConfirmed)
                            {
                                //签约请求接口
                                var applySignResponse = await JdAggregatePayUtil.ApplyWhiteBillSign(applyOrder.ChannelOrderId, account);
                                if (applySignResponse.IsSuccess() && applySignResponse.Data != null && applySignResponse.Data.ApplyCode == "0000")
                                {
                                    jdaMentOrderStateInfo.SignUrl = applySignResponse.Data?.Url;
                                    jdaMentOrderStateInfo.ContractCode = applySignResponse.Data?.ContractCode;
                                    applyOrder.ContractCode = applySignResponse.Data?.ContractCode;
                                }
                            }
                        }
                        else if (status == MerchantState.WAITCHANNELAUDIT)
                        {
                            applyOrder.WhiteBillVerifyState = JdAVerifyState.ChannelAuditing;
                        }
                        //审核未通过
                        else if (status == MerchantState.NOTPASS)
                        {
                            applyOrder.WhiteBillVerifyState = JdAVerifyState.NotPass;
                            applyOrder.RejectReason = string.IsNullOrEmpty(orderResult.AuditOpinion) ? applyOrder.RejectReason : orderResult.AuditOpinion;
                            //状态表
                            jdaMentOrderStateInfo.WhiteBillVerifyState = JdAVerifyState.NotPass;
                        }
                        //实名审核中
                        else if (status == MerchantState.AUTH_AUDIT)
                        {
                            applyOrder.WhiteBillVerifyState = JdAVerifyState.AuthAudit;
                        }
                        //未完成
                        else if (status == MerchantState.INIT)
                        {
                            applyOrder.WhiteBillVerifyState = JdAVerifyState.Init;
                        }
                        //未审核
                        else if (status == MerchantState.NOTAUDIT)
                        {
                            applyOrder.WhiteBillVerifyState = JdAVerifyState.NotAudit;
                        }
                        else
                        {
                            applyOrder.WhiteBillVerifyState = JdAVerifyState.JdAuditing;
                            applyOrder.RejectReason = string.IsNullOrEmpty(orderResult.AuditOpinion) ? applyOrder.RejectReason : orderResult.AuditOpinion;
                        }
                        jdaMentOrderStateInfo.UpdateTime = DateTime.Now;
                        jdaMentOrderStateInfo.WhiteBillVerifyState = applyOrder.WhiteBillVerifyState;
                        await _jdaApplyMentOrderRep.InsertOrUpdateAsync(applyOrder, false);
                        await _jdaOrderStateInfoRep.InsertOrUpdateAsync(jdaMentOrderStateInfo, true);
                    }
                }
            }
            else
            {
                _log.Info("京东白条进件状态更新异常：商户号为{0},错误原因:{1}", applyOrder.ChannelOrderId, response?.Error?.ErrorMsg);
            }
            return result;
        }

        /// <summary>
        /// 提交进件工单
        /// </summary>
        /// <param name="shopAccount"></param>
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
            #region 输数据使用

            //applyMentInfo.CustomerNum = "10001114504252653551690";

            //////进件结果查询接口
            //var queryOrderResult = await JdAggregatePayUtil.QueryApplyMentState(applyMentInfo.CustomerNum, account);

            //if (queryOrderResult.Result == "success")
            //{

            //}


            ////查询结算信息接口
            //var settleMnet1Result = await JdAggregatePayUtil.QuerySettleinfo(applyMentInfo.CustomerNum, account);

            ////查询商铺信息接口
            //var shop1Result = await JdAggregatePayUtil.QueryShopInfo(applyMentInfo.CustomerNum, account);

            ////查询二级商户信息接口
            //var subResult=   await JdAggregatePayUtil.QuerySubMchId(applyMentInfo, account);

            #endregion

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
                applyOrder.WhiteBillVerifyState = verifyState;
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
                applyOrder.WhiteBillVerifyState = verifyState;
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
                applyOrder.WhiteBillVerifyState = verifyState;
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

            //附件信息

            //var attachRecordList = await _jdaShopAttachRecordRep.GetWaitUploadAttachsByAccountId(accountId);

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
            applyOrder.WhiteBillVerifyState = verifyState;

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

                    ShopId = applyOrder.ShopID,
                    OrganizationType = (int)applyMentInfo.CustomerType
                };
                await _shopPayAccountService.UpdateApplyRecord(applyRecord);
            }
            return response;
        }
        /// <summary>
        /// 验证打款金额
        /// </summary>
        /// <param name="accountId"></param>
        /// <param name="account"></param>
        /// <param name="body"></param>
        /// <returns></returns>
        public override async Task<ChannelRspResult> SubmitVerifyAmount(long accountId, JdaApplyAccount account, string body)
        {
            ChannelRspResult result = new ChannelRspResult()
            {
                IsSuccess = false
            };
            var request = JsonConvert.DeserializeObject<JdaVerifyAmountRequest>(body);
            if (request == null || request.Amount <= 0)
            {
                result.Message = string.Format(ResponseCode.InvalidParam.Description(), "验证打款金额");
                return result;
            }

            var applyMentInfo = await _jdaApplyMentInfoRep.GetInfoByShopAccountId(accountId);

            if (applyMentInfo == null || applyMentInfo.ID <= 0)
            {
                result.Message = ResponseCode.ApplyMentInfoNotFound.Description();
                return result;
            }
            //调用
            var response = await JdAggregatePayUtil.VerifyWhiteBillAmount(applyMentInfo.CustomerNum, request.Amount, account);
            if (response.Result == "success")
            {
                if (response.Data.ApplyCode == "0000")
                {
                    result.IsSuccess = true;
                }
                else
                {
                    result.Message = response.Data.ApplyMsg;
                }
            }
            else
            {
                result.Message = response?.Error?.ErrorMsg;
            }
            return result;
        }

        /// <summary>
        /// 增开进件
        /// </summary>
        /// <param name="accountId"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        public override async Task<ChannelRspResult> SubmitAddtionalProduct(ShopAccount shopAccount, JdaApplyAccount account)
        {
            //渠道更新结果
            ChannelRspResult response = new ChannelRspResult()
            {
                IsSuccess = false,
                Message = "增开失败"
            };
            long accountId = shopAccount.ID;
            //进件工单
            JdaShopApplyMentOrder applyOrder = await _jdaApplyMentOrderRep.GetOrderByShopAccountId(accountId);

            if (applyOrder == null || applyOrder.ID <= 0)
            {
                response.Message = "进件工单不存在";
                return response;
            }

            //验证是否可以增开进件
            if (applyOrder.JdAMerchantState != MerchantState.PASS || applyOrder.WhiteBillVerifyState != JdAVerifyState.JdCommit)
            {
                response.Message = ResponseCode.ApplyMentOrderStateIsApplying.Description();
                return response;
            }

            //判断其他进件渠道是否有已进件成功的,没有进件成功的则不允许增开白条
            if (!applyOrder.HeLiQrVerifyState.HasValue || applyOrder.HeLiQrVerifyState != JdAVerifyState.Pass)
            {
                response.Message = ResponseCode.ApplyMentOrderStateIsError.Description();
                return response;
            }
            //验证Pos状态
            if (!applyOrder.HeLiPosVerifyState.HasValue || applyOrder.HeLiPosVerifyState != JdAVerifyState.Pass)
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
            string recordId = $"{accountId}_{(int)ApplyChannelType.JdaWhiteBill}";
            var applyRecord = await _shopPayAccountService.GetShopApplyRecordById(recordId);
            //判断进件状态
            if (applyRecord == null || applyRecord.ApplyMentStatus == ApplyMentStatus.WaitApply)
            {
                applyRecord = new ShopApplyRecord
                {
                    ID = recordId,
                    ShopAccountId = accountId,
                    ApplyChannel = ApplyChannelType.JdaWhiteBill,
                    ApplyMentStatus = ApplyMentStatus.Applying,

                    Name = shopAccount.ShopName,
                    AccountType = shopAccount.AccountType,
                    ChannelMerchantNum = applyMentInfo.CustomerNum,
                    ChannelShopNum = applyMentInfo.ShopNum,
                    ChannelSettleNum = applyMentInfo.SettleNum,

                    UpdateTime = DateTime.Now,
                    MallId = applyOrder.MallId,
                    ShopShortName = applyMentInfo.ShortName,
                    ShopId = applyOrder.ShopID,
                    OrganizationType = (int)applyMentInfo.CustomerType
                };
                await _shopPayAccountService.UpdateApplyRecord(applyRecord);
            }
            else if (applyRecord.ApplyMentStatus == ApplyMentStatus.ApplyFinished)
            {
                response.Message = "京东白条商户支付账号进件状态为完成，无法增开";
                return response;
            }
            //增开报单接口
            var submitOrderResult = await JdAggregatePayUtil.ApplyAddtionalProduct(applyMentInfo, account);

            if (submitOrderResult.Result == "success" && !string.IsNullOrEmpty(submitOrderResult.Data.BatchId))
            {
                response.IsSuccess = true;
                applyOrder.WhiteBillBatchId = submitOrderResult.Data.BatchId;
                MerchantState merchantState = MerchantState.INIT;
                try
                {
                    merchantState = (MerchantState)System.Enum.Parse(typeof(MerchantState), submitOrderResult.Data.ApplyCode);
                }
                catch
                {
                    merchantState = MerchantState.JdAuditing;
                }

                //获取进件商户验证状态
                applyOrder.WhiteBillVerifyState = GetAddtionalApplyJdaVerifyState(merchantState);
                applyOrder.JdAMerchantState = merchantState;
            }
            else
            {
                rejectReason = string.Format("{0}:{1}", submitOrderResult?.Error?.errorCode, submitOrderResult?.Error?.ErrorMsg) + "\r\n";
                response.Message = rejectReason;
                applyOrder.JdAMerchantState = MerchantState.NOTPASS;
                applyOrder.WhiteBillVerifyState = JdAVerifyState.NotPass;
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

            if (applyOrder == null || applyOrder.ID <= 0 || string.IsNullOrEmpty(applyOrder.WhiteBillBatchId))
            {
                _log.Info("商户支付账号:{0},进件工单异常", accountId);
                return;
            }

            //进件原始状态
            var oldState = applyOrder.JdAMerchantState;
            //白条原始状态
            var oldWhiteBillState = applyOrder.WhiteBillVerifyState;
            //增开报单查询接口
            var queryResult = await JdAggregatePayUtil.QueryApplyAddtionalProductState(jdaApplyMentInfo, applyOrder.WhiteBillBatchId, account);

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
                //已通过
                if (status == MerchantState.PASS)
                {
                    if (string.IsNullOrEmpty(applyOrder.GetMchId(PayChannel.JdaWhiteBill)))
                    {
                        string productType = "JIOU";
                        //查询二级商户信息接口
                        var subMchIdResponse = await JdAggregatePayUtil.QuerySubMchId(jdaApplyMentInfo, productType, account);

                        if (subMchIdResponse.IsSuccess())
                        {
                            //查询签约结果
                            var WhiteBillQuerySignResponse = await JdAggregatePayUtil.QueryWhiteBillSign(jdaApplyMentInfo, applyOrder.ContractCode, account);

                            var whiteBillquerySignResult = WhiteBillQuerySignResponse?.Data;

                            if (WhiteBillQuerySignResponse.IsSuccess() && whiteBillquerySignResult != null && WhiteBillQuerySignResponse.Data.ApplyCode == "0000")
                            {

                                applyOrder.JdAMerchantState = MerchantState.PASS;
                                applyOrder.WhiteBillVerifyState = JdAVerifyState.Pass;
                                applyOrder.WhiteBillMchId = subMchIdResponse.Data.ProductCustomerNo;

                                jdaMentOrderStateInfo.WhiteBillVerifyState= JdAVerifyState.Pass;
                                jdaMentOrderStateInfo.ContractName = whiteBillquerySignResult?.ContractName;
                                jdaMentOrderStateInfo.ContractCode = whiteBillquerySignResult?.ContractCode;

                                jdaMentOrderStateInfo.ContractSignTime = Convert.ToDateTime(whiteBillquerySignResult?.ContractSignTime);
                                jdaMentOrderStateInfo.ContractExpireTime =
                                Convert.ToDateTime(whiteBillquerySignResult?.ContractExpireTime);


                                jdaMentOrderStateInfo.ContractStatus = int.Parse(whiteBillquerySignResult?.ContractStatus.ToString());
                                jdaMentOrderStateInfo.ContractDownloadUrl = whiteBillquerySignResult?.ContractDownloadUrl;

                                if (jdaMentOrderStateInfo.ContractStatus.ToString() == "20")
                                {
                                    string subMchId = subMchIdResponse?.Data?.ProductCustomerNo;
                                    //白条商户号
                                    jdaMentOrderStateInfo.SubMchid = subMchId;
                                    //更新白条商户号
                                    applyOrder.WhiteBillMchId = subMchId;
                                    applyOrder.ApplySuccessTime = Convert.ToDateTime(whiteBillquerySignResult?.ContractSignTime);

                                    //添加商户渠道支付账号配置表
                                    JdaWhiteBillExtend whiteBillextend = new JdaWhiteBillExtend(jdaApplyMentInfo);
                                    //新增商户渠道支付账号配置
                                    ShopChannelPayAccountConfig channelPayAccount = new ShopChannelPayAccountConfig
                                    {

                                        ID = $"{applyOrder.ShopAccountId}_{(int)PayChannel.JdaWhiteBill}",
                                        MallId = applyOrder.MallId,
                                        MchNum = subMchIdResponse.Data.ProductCustomerNo,
                                        ShopAccountId = jdaApplyMentInfo.AccountId,
                                        ShopID = jdaApplyMentInfo.ShopId,
                                        Channel = (int)PayChannel.JdaWhiteBill,
                                        ShopNum = jdaApplyMentInfo.ShopNum,
                                        CustomerNum = jdaApplyMentInfo.CustomerNum,
                                        SettleNum = jdaApplyMentInfo.SettleNum,
                                        UpdateTime = DateTime.Now,
                                        ChannelAccountExt = whiteBillextend.ToBsonDocument()
                                    };
                                    await _shopPayAccountService.UpdateShopChannelPayAccountConfig(channelPayAccount);

                                    //商户渠道进件记录Id
                                    string recordId = $"{applyOrder.ShopAccountId}_{(int)ApplyChannelType.JdaWhiteBill}";
                                    var applyRecord = await _shopPayAccountService.SuccessDoSetApplyRecord(recordId, applyOrder.WhiteBillMchId);


                                    //创建进件记录
                                    ShopApplyRecord record = new ShopApplyRecord
                                    {
                                        MallId = applyOrder.MallId,
                                        ShopAccountId = applyOrder.ShopAccountId,
                                        ShopId = applyOrder.ShopID,
                                        ApplyMentStatus = ApplyMentStatus.ApplyFinished,
                                        ShopShortName = applyOrder.ShopShortName,
                                        OrganizationType = (int)jdaApplyMentInfo.CustomerType,
                                        Name = shopAccount.ShopName,
                                        AccountType = shopAccount.AccountType,
                                        ChannelMerchantNum = jdaApplyMentInfo.CustomerNum,
                                        ChannelShopNum = jdaApplyMentInfo.ShopNum,
                                        ChannelSettleNum = jdaApplyMentInfo.SettleNum,
                                        ChannelMchId = applyOrder.WhiteBillMchId,
                                        ApplyChannel = ApplyChannelType.JdaWhiteBill,
                                        UpdateTime = DateTime.Now,
                                        UpdatorId = jdaApplyMentInfo.UpdatorId,
                                        Updator = jdaApplyMentInfo.Updator,
                                        ID = $"{applyOrder.ShopAccountId}_{(int)ApplyChannelType.JdaWhiteBill}"
                                    };

                                    applyOrder.ApplyBusinessStatus = ApplyBusinessStatus.Normal;
                                    //更改进件工单
                                    await _jdaApplyMentOrderRep.InsertOrUpdateAsync(applyOrder, false);
                                    await _jdaOrderStateInfoRep.InsertOrUpdateAsync(jdaMentOrderStateInfo, true);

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
                        }
                    }
                }
                else
                {
                    applyOrder.JdAMerchantState = status;
                    //待商户打款验证
                    if (status == MerchantState.CERTIFICATION_TO_BE_PAID)
                    {
                        applyOrder.WhiteBillVerifyState = JdAVerifyState.VerifyAmount;
                        if (jdaMentOrderStateInfo.IsNeedEditVerify.HasValue && jdaMentOrderStateInfo.IsNeedEditVerify == true)
                        {
                            jdaMentOrderStateInfo.VerifyExpireTime = DateTime.Now.AddDays(7);
                            jdaMentOrderStateInfo.IsNeedEditVerify = false;
                        }
                    }
                    //白条合同待确认
                    else if (status == MerchantState.CONTRACT_TO_BE_CONFIRMED)
                    {
                        applyOrder.WhiteBillVerifyState = JdAVerifyState.ContractConfirmed;
                        if (oldWhiteBillState != JdAVerifyState.ContractConfirmed)
                        {
                            //签约请求接口
                            var applySignResponse = await JdAggregatePayUtil.ApplyWhiteBillSign(applyOrder.ChannelOrderId, account);
                            if (applySignResponse.IsSuccess() && applySignResponse.Data != null && applySignResponse.Data.ApplyCode == "0000")
                            {
                                jdaMentOrderStateInfo.SignUrl = applySignResponse?.Data?.Url;
                                jdaMentOrderStateInfo.ContractCode = applySignResponse?.Data.ContractCode;
                                applyOrder.ContractCode = applySignResponse?.Data.ContractCode;
                            }
                        }
                    }
                    //通道审核中
                    else if (status == MerchantState.WAITCHANNELAUDIT)
                    {
                        applyOrder.WhiteBillVerifyState = JdAVerifyState.ChannelAuditing;
                    }
                    //审核未通过
                    else if (status == MerchantState.NOTPASS)
                    {
                        applyOrder.WhiteBillVerifyState = JdAVerifyState.NotPass;
                        applyOrder.RejectReason = string.IsNullOrEmpty(queryResult?.Data?.ApplyMsg) ? applyOrder.RejectReason : queryResult?.Data?.ApplyMsg;
                    }
                    //实名审核中
                    else if (status == MerchantState.AUTH_AUDIT)
                    {
                        applyOrder.WhiteBillVerifyState = JdAVerifyState.AuthAudit;
                    }
                    //未审核
                    else if (status == MerchantState.NOTAUDIT)
                    {
                        applyOrder.WhiteBillVerifyState = JdAVerifyState.NotAudit;
                    }
                    //未完成
                    else if (status == MerchantState.INIT)
                    {
                        applyOrder.WhiteBillVerifyState = JdAVerifyState.Init;
                    }
                    else
                    {
                        applyOrder.WhiteBillVerifyState = JdAVerifyState.JdAuditing;
                        applyOrder.RejectReason = string.IsNullOrEmpty(queryResult?.Data?.ApplyMsg) ? applyOrder.RejectReason : queryResult?.Data?.ApplyMsg;
                    }
                    //状态表
                    jdaMentOrderStateInfo.UpdateTime = DateTime.Now;
                    jdaMentOrderStateInfo.WhiteBillVerifyState = applyOrder.WhiteBillVerifyState;

                    await _jdaApplyMentOrderRep.InsertOrUpdateAsync(applyOrder, false);
                    await _jdaOrderStateInfoRep.InsertOrUpdateAsync(jdaMentOrderStateInfo, true);
                }

            }

        }
        /// <summary>
        /// 根据产品类型获取二级商编
        /// </summary>
        /// <param name="accountId"></param>
        /// <param name="productType"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        public override  Task<ChannelRspResult> QuerySubMchIdByProductType(long accountId, string productType, JdaApplyAccount account)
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

            if (applyOrder == null || applyOrder.ID <= 0  || applyOrder.WhiteBillVerifyState != JdAVerifyState.Pass)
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
                    //同步进件记录
                    var applyRecord = new ShopApplyRecord
                    {
                        ID = $"{relation.ShopAccountId}_{(int)ApplyChannelType.JdaWhiteBill}",
                        ShopAccountId = relation.ShopAccountId,
                        ApplyChannel = ApplyChannelType.JdaWhiteBill,
                        ApplyMentStatus = ApplyMentStatus.ApplyFinished,
                        UpdateTime = DateTime.Now,
                        MallId = relation.MallId,
                        ShopShortName = jdApplyMentInfo.ShortName,
                        ShopId = applyOrder.ShopID,
                        OrganizationType = (int)jdApplyMentInfo.CustomerType
                    };
                    await _shopPayAccountService.UpdateApplyRecord(applyRecord);

                    //同步申请进件渠道
                    JdaShopApplyMentsInfo relationApplyMentsInfo = new JdaShopApplyMentsInfo();
                    relationApplyMentsInfo.Updator = relation.Updator;
                    relationApplyMentsInfo.UpdatorId = relation.UpdatorId;
                    relationApplyMentsInfo.UpdateTime = DateTime.Now;
                    relationApplyMentsInfo.AccountId = relation.ShopAccountId;
                    relationApplyMentsInfo.ApplyChannelList = jdApplyMentInfo.ApplyChannelList;

                    await _jdaApplyMentInfoRep.UpdateJdaApplyChannels(relationApplyMentsInfo);

                    //进件工单
                    JdaShopApplyMentOrder relationApplyOrder = new JdaShopApplyMentOrder()
                    {
                        ShopAccountId = relation.ShopAccountId,
                        WhiteBillBatchId = applyOrder.WhiteBillBatchId,
                        WhiteBillVerifyState = JdAVerifyState.JdAuditing,
                        JdAMerchantState = MerchantState.JdAuditing,
                        AddtionalApplyChannels = applyOrder.AddtionalApplyChannels
                    };
                    //更改进件工单
                    await _jdaApplyMentOrderRep.SyncWhiteBillApplyOrder(relationApplyOrder);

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
