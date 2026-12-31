using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.Apply;
using Mc.PayCenter.Entity.Pay;
using Mc.PayCenter.Entity.PayAccountConfig;
using Mc.PayCenter.Enum;
using Mc.PayCenter.IProvider;
using Mc.PayCenter.SDK;
using Mc.PayCenter.SDK.JdAggregate;
using Mc.PayCenter.Util;
using MongoDB.Bson;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.PaymentProvider.ApplyProvider
{
    /// <summary>
    /// 合利宝码付进件相关实现
    /// </summary>
    [DependencyIoc(typeof(IApplyProvider), ApplyChannelType.JdaHeLiPosPay)]
    public class JdaHeLiPosApplyProvider : BaseApplyProvider<JdaApplyAccount>
    {
        private Log _log = null;
        protected readonly IJdaShopApplyMentsInfoRepository _jdaApplyMentInfoRep;


        readonly IJdaShopApplyMentOrderStateRepository _jdaOrderStateInfoRep;

        protected IJdaShopApplyMentOrderRepository _jdaApplyMentOrderRep;

        protected readonly ISyncAddtionalOpenOrderTaskRepository _syncAddtionalOpenOrderTaskRep;

        public JdaHeLiPosApplyProvider(Microsoft.Extensions.DependencyInjection.IServiceCollection _services):base(_services)
        {
            _log = new Log(nameof(JdaWhiteBillApplyProvider));

            _jdaApplyMentInfoRep = ObjectFactory.GetInstance<IJdaShopApplyMentsInfoRepository>(_services);

            _jdaOrderStateInfoRep = ObjectFactory.GetInstance<IJdaShopApplyMentOrderStateRepository>(_services);

            _jdaApplyMentOrderRep = ObjectFactory.GetInstance<IJdaShopApplyMentOrderRepository>(_services);

            _syncAddtionalOpenOrderTaskRep = ObjectFactory.GetInstance<ISyncAddtionalOpenOrderTaskRepository>(_services);
        }



        public override Task<ChannelRspResult> ApplyMentOrderSubmit(ShopAccount shopAccount, JdaApplyAccount account)
        {
            throw new NotImplementedException();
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

        public override Task<QueryApplyMentStateResult> QueryApplyState(ShopAccount shopAccount, JdaApplyAccount account)
        {
            throw new NotImplementedException();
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
            if (applyOrder.HeLiPosVerifyState.HasValue && applyOrder.HeLiPosVerifyState != JdAVerifyState.JdCommit)
            {
                response.Message = ResponseCode.ApplyMentOrderStateIsApplying.Description();
                return response;
            }

            //判断其他进件渠道是否有已进件成功的,没有进件成功的则不允许增开Pos
            if (applyOrder.JdAMerchantState != MerchantState.PASS || (applyOrder.HeLiQrVerifyState != JdAVerifyState.Pass && applyOrder.WhiteBillVerifyState != JdAVerifyState.Pass))
            {
                response.Message = ResponseCode.ApplyMentOrderStateIsError.Description();
                return response;
            }
            //驳回原因
            string rejectReason = "";

            //进件信息
            var jdaApplyMentInfo = await _jdaApplyMentInfoRep.GetInfoByShopAccountId(accountId);
            if (jdaApplyMentInfo == null || jdaApplyMentInfo.ID <= 0)
            {
                response.Message = ResponseCode.ApplyMentInfoNotFound.Description();
                return response;
            }
            //主账号才可以增开进件
            if (jdaApplyMentInfo.ApplyType.HasValue && jdaApplyMentInfo.ApplyType == ShopApplyType.Relate)
            {
                response.Message = ResponseCode.ApplyMentInfoNotFound.Description();
                return response;
            }
            //获取商户渠道进件记录
            string recordId = $"{accountId}_{(int)ApplyChannelType.JdaHeLiPosPay}";
            var applyRecord = await _shopPayAccountService.GetShopApplyRecordById(recordId);
            //判断进件状态
            if (applyRecord == null || applyRecord.ApplyMentStatus == ApplyMentStatus.WaitApply)
            {
                applyRecord = new ShopApplyRecord
                {
                    ID = recordId,
                    ShopAccountId = accountId,
                    ApplyChannel = ApplyChannelType.JdaHeLiPosPay,
                    ApplyMentStatus = ApplyMentStatus.Applying,
                    Name = shopAccount.ShopName,
                    AccountType = shopAccount.AccountType,
                    ChannelMerchantNum = jdaApplyMentInfo.CustomerNum,
                    ChannelShopNum = jdaApplyMentInfo.ShopNum,
                    ChannelSettleNum = jdaApplyMentInfo.SettleNum,

                    UpdateTime = DateTime.Now,
                    MallId = applyOrder.MallId,
                    ShopShortName = jdaApplyMentInfo.ShortName,
                    ShopId = applyOrder.ShopID,
                    OrganizationType = (int)jdaApplyMentInfo.CustomerType
                };
                await _shopPayAccountService.UpdateApplyRecord(applyRecord);
            }
            else if (applyRecord.ApplyMentStatus == ApplyMentStatus.ApplyFinished)
            {
                response.Message = "京东码付商户支付账号进件状态为完成，无法增开";
                return response;
            }

            //增开报单接口
            var submitOrderResult = await JdAggregatePayUtil.ApplyAddtionalProduct(jdaApplyMentInfo, account);

            if (submitOrderResult.IsSuccess() && !string.IsNullOrEmpty(submitOrderResult.Data.BatchId))
            {
                response.IsSuccess = true;
                applyOrder.HeLiPosBatchId = submitOrderResult.Data.BatchId;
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
                applyOrder.HeLiPosVerifyState = GetAddtionalApplyJdaVerifyState(merchantState);
                applyOrder.JdAMerchantState = merchantState;
            }
            else
            {
                rejectReason = string.Format("{0}:{1}", submitOrderResult?.Error?.errorCode, submitOrderResult?.Error?.ErrorMsg) + "\r\n";
                applyOrder.JdAMerchantState = MerchantState.NOTPASS;
                applyOrder.HeLiPosVerifyState = JdAVerifyState.NotPass;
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

            if (applyOrder == null || applyOrder.ID <= 0 || string.IsNullOrEmpty(applyOrder.HeLiPosBatchId))
            {
                _log.Info("商户支付账号:{0},进件工单异常", accountId);
                return;
            }
            //进件原始状态
            var oldState = applyOrder.JdAMerchantState;
            //Pos原始状态
            var oldHeLiPosState = applyOrder.HeLiPosVerifyState;
            //增开报单查询接口
            var queryResult = await JdAggregatePayUtil.QueryApplyAddtionalProductState(jdaApplyMentInfo, applyOrder.HeLiPosBatchId, account);

            if (queryResult.IsSuccess() && queryResult.Data != null && !string.IsNullOrEmpty(queryResult.Data?.ApplyCode))
            {
                //审核状态
                var applyStatusStr = queryResult.Data?.ApplyCode;
                MerchantState status = MerchantState.JdAuditing;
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
                //查询进件状态表
                JdaShopApplyMentOrderState jdaMentOrderStateInfo = await _jdaOrderStateInfoRep.GetAsync(applyOrder.ApplyMentOrderId);

                if (status == MerchantState.PASS)
                {
                    if (string.IsNullOrEmpty(applyOrder.HeLiPosMchId))
                    {
                        string productType = "POS";
                        //查询二级商户信息接口
                        var subMchIdResponse = await JdAggregatePayUtil.QuerySubMchId(jdaApplyMentInfo, productType, account);

                        if (subMchIdResponse.IsSuccess() && subMchIdResponse.Data != null && !string.IsNullOrEmpty(subMchIdResponse.Data?.ProductCustomerNo))
                        {
                            //查询签约结果
                            //var heliQuerySignResponse = await JdAggregatePayUtil.QueryHeLiProductSignResult(jdaApplyMentInfo, account);

                            applyOrder.JdAMerchantState = MerchantState.PASS;
                            applyOrder.HeLiPosVerifyState = JdAVerifyState.Pass;
                            applyOrder.HeLiPosMchId = subMchIdResponse.Data.ProductCustomerNo;
                            //状态表
                            jdaMentOrderStateInfo.HeLiPosMchId = applyOrder.HeLiPosMchId;
                            jdaMentOrderStateInfo.UpdateTime = DateTime.Now;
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
                                ID = $"{applyOrder.ShopAccountId}_{(int)PayChannel.JdaHeLiPosPay}",
                                MallId = applyOrder.MallId,
                                MchNum = subMchIdResponse.Data.ProductCustomerNo,
                                ShopAccountId = jdaApplyMentInfo.AccountId,
                                ShopID = jdaApplyMentInfo.ShopId,
                                Channel = (int)PayChannel.JdaHeLiPosPay,
                                ShopNum = jdaApplyMentInfo.ShopNum,
                                CustomerNum = jdaApplyMentInfo.CustomerNum,
                                SettleNum = jdaApplyMentInfo.SettleNum,
                                UpdateTime = DateTime.Now
                            };
                            await _shopPayAccountService.UpdateShopChannelPayAccountConfig(channelPayAccount);

                            //商户渠道进件记录Id
                            string recordId = $"{applyOrder.ShopAccountId}_{(int)ApplyChannelType.JdaHeLiPosPay}";

                            var applyRecord = new ShopApplyRecord
                            {
                                ID = recordId,
                                ShopAccountId = accountId,
                                ApplyChannel = ApplyChannelType.JdaHeLiPosPay,
                                ApplyMentStatus = ApplyMentStatus.ApplyFinished,
                                Name = shopAccount.ShopName,
                                AccountType = shopAccount.AccountType,
                                ChannelMerchantNum = jdaApplyMentInfo.CustomerNum,
                                ChannelShopNum = jdaApplyMentInfo.ShopNum,
                                ChannelSettleNum = jdaApplyMentInfo.SettleNum,
                                ChannelMchId = applyOrder.HeLiPosMchId,

                                UpdateTime = DateTime.Now,
                                MallId = applyOrder.MallId,
                                ShopShortName = jdaApplyMentInfo.ShortName,
                                ShopId = applyOrder.ShopID,
                                OrganizationType = (int)jdaApplyMentInfo.CustomerType
                            };
                            await _shopPayAccountService.UpdateApplyRecord(applyRecord);



                            //更改进件工单
                            await _jdaApplyMentOrderRep.InsertOrUpdateAsync(applyOrder, false);
                            await _jdaOrderStateInfoRep.InsertOrUpdateAsync(jdaMentOrderStateInfo, true);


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
                else
                {
                    if (status == MerchantState.CONTRACT_TO_BE_CONFIRMED)
                    {
                        //判断是否第一次查询待签约状态
                        if (oldHeLiPosState != JdAVerifyState.ContractConfirmed)
                        {
                            //签约请求接口
                            var applySignResponse = await JdAggregatePayUtil.HeLiProductSign(jdaApplyMentInfo, account);
                            if (applySignResponse.IsSuccess() && applySignResponse.Data != null && !string.IsNullOrEmpty(applySignResponse?.Data?.ActionUrl))
                            {
                                //进件工单
                                applyOrder.JdAMerchantState = status;
                                applyOrder.HeLiPosVerifyState = JdAVerifyState.ContractConfirmed;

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
                                jdaMentOrderStateInfo.HeLiPosVerifyState = JdAVerifyState.ContractConfirmed;

                            }
                        }
                    }
                    //通道审核中
                    else if (status == MerchantState.WAITCHANNELAUDIT)
                    {
                        applyOrder.HeLiPosVerifyState = JdAVerifyState.ChannelAuditing;
                        applyOrder.JdAMerchantState = status;
                        //状态表
                        jdaMentOrderStateInfo.HeLiPosVerifyState = JdAVerifyState.ChannelAuditing;
                        jdaMentOrderStateInfo.UpdateTime = DateTime.Now;
                    }
                    //审核未通过
                    else if (status == MerchantState.NOTPASS)
                    {
                        applyOrder.JdAMerchantState = status;
                        applyOrder.HeLiPosVerifyState = JdAVerifyState.NotPass;
                        applyOrder.RejectReason = string.IsNullOrEmpty(queryResult?.Data?.ApplyMsg) ? applyOrder.RejectReason : queryResult?.Data?.ApplyMsg;
                        //状态表
                        jdaMentOrderStateInfo.HeLiPosVerifyState = JdAVerifyState.NotPass;
                        jdaMentOrderStateInfo.UpdateTime = DateTime.Now;

                    }
                    else
                    {
                        applyOrder.JdAMerchantState = status;
                        applyOrder.UpdateTime = DateTime.Now;
                        applyOrder.HeLiPosVerifyState = JdAVerifyState.JdAuditing;
                        jdaMentOrderStateInfo.UpdateTime = DateTime.Now;
                    }
                    //更新进件工单信息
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
        public override Task<ChannelRspResult> QuerySubMchIdByProductType(long accountId, string productType, JdaApplyAccount account)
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

            //List<ShopApplyConfigRelation> relationList;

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

            if (applyOrder == null || applyOrder.ID <= 0 || !applyOrder.HeLiPosVerifyState.HasValue || applyOrder.HeLiPosVerifyState != JdAVerifyState.Pass)
            {
                string message = string.Format("商户支付账号:{0},进件工单异常", accountId);
                _log.Info(message);
                response.Message = message;
                return response;
            }

            //商户进件信息
            var relateJdApplyMentInfo = await _jdaApplyMentInfoRep.GetInfoByShopAccountId(accountId);
            if (relateJdApplyMentInfo == null || relateJdApplyMentInfo.ID <= 0)
            {
                response.Message = "关联信息异常";
                return response;
            }

            if (relateJdApplyMentInfo.ApplyType.HasValue && relateJdApplyMentInfo.ApplyType == ShopApplyType.Relate)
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
                        ID = $"{relation.ShopAccountId}_{(int)ApplyChannelType.JdaHeLiPosPay}",
                        ShopAccountId = relation.ShopAccountId,
                        ApplyChannel = ApplyChannelType.JdaHeLiPosPay,
                        ApplyMentStatus = ApplyMentStatus.ApplyFinished,
                        UpdateTime = DateTime.Now,
                        MallId = relation.MallId,
                        ShopShortName = relateJdApplyMentInfo.ShortName,
                        ShopId = applyOrder.ShopID,
                        OrganizationType = (int)relateJdApplyMentInfo.CustomerType
                    };
                    await _shopPayAccountService.UpdateApplyRecord(applyRecord);

                    //同步申请进件渠道
                    JdaShopApplyMentsInfo relationApplyMentsInfo = new JdaShopApplyMentsInfo();
                    relationApplyMentsInfo.Updator = relation.Updator;
                    relationApplyMentsInfo.UpdatorId = relation.UpdatorId;
                    relationApplyMentsInfo.UpdateTime = DateTime.Now;
                    relationApplyMentsInfo.AccountId = relation.ShopAccountId;
                    relationApplyMentsInfo.ApplyChannelList = relateJdApplyMentInfo.ApplyChannelList;

                    await _jdaApplyMentInfoRep.UpdateJdaApplyChannels(relationApplyMentsInfo);

                    //进件工单
                    JdaShopApplyMentOrder relationApplyOrder = new JdaShopApplyMentOrder()
                    {
                        ShopAccountId = relation.ShopAccountId,
                        HeLiPosBatchId = applyOrder.HeLiPosBatchId,
                        HeLiPosVerifyState = JdAVerifyState.JdAuditing,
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
    }
}
