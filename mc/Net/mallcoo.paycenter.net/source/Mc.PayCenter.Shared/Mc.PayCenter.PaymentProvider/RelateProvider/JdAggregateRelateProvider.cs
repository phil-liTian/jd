using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity;
using Mc.PayCenter.Enum;
using Mc.PayCenter.IProvider;
using Mc.PayCenter.SDK;
using Mc.PayCenter.SDK.JdAggregate;
using Mc.PayCenter.Util;

namespace Mc.PayCenter.PaymentProvider.RelateProvider
{
    /// <summary>
    /// 微信关联商户相关实现
    /// </summary>
    [DependencyIoc(typeof(IRelateProvider), ApplyCategories.JdAggregate)]
    public class JdAggregateRelateProvider : BaseRelateProvider<JdaRelateAccount>
    {
        private Log _log = null;
        protected IJdaShopApplyMentOrderRepository _jdaApplyMentOrderRep;
        protected readonly IJdaShopApplyMentsInfoRepository _jdaApplyMentInfoRep;
        protected readonly IJdaShopAttachRecordRepository _jdaShopAttachRecordRep;
        readonly IJdaShopApplyMentOrderStateRepository _jdaOrderStateInfoRep;
        public JdAggregateRelateProvider(Microsoft.Extensions.DependencyInjection.IServiceCollection _services) : base(_services)
        {
            _log = new Log(nameof(JdAggregateRelateProvider));
            _jdaApplyMentOrderRep = ObjectFactory.GetInstance<IJdaShopApplyMentOrderRepository>(_services);
            _jdaApplyMentInfoRep = ObjectFactory.GetInstance<IJdaShopApplyMentsInfoRepository>(_services);
            _jdaShopAttachRecordRep = ObjectFactory.GetInstance<IJdaShopAttachRecordRepository>(_services);
            _jdaOrderStateInfoRep = ObjectFactory.GetInstance<IJdaShopApplyMentOrderStateRepository>(_services);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="accountId"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        public override async Task<ChannelRspResult> RelateApplySubmit(ShopAccount shopAccount, JdaRelateAccount account)
        {
            ChannelRspResult response = new ChannelRspResult()
            {
                IsSuccess = false,
                Message = "关联失败"
            };
            //增开店铺是否成功
            bool isOpenShopSuccess = false;

            //驳回原因
            string rejectReason = "";


            long accountId = shopAccount.ID;
            //进件工单
            JdaShopApplyMentOrder applyOrder = await _jdaApplyMentOrderRep.GetOrderByShopAccountId(accountId);

            if (applyOrder == null || applyOrder.ID <= 0)
            {
                response.Message = "进件工单不存在";
                return response;
            }
            //验证是否可以关联商户进件
            if (applyOrder.JdAMerchantState != MerchantState.JdCommit)
            {
                response.Message = ResponseCode.ApplyMentOrderStateIsApplying.Description();
                return response;
            }
            //进件信息
            var applyMentInfo = await _jdaApplyMentInfoRep.GetInfoByShopAccountId(accountId);
            if (applyMentInfo == null || applyMentInfo.ID <= 0)
            {
                response.Message = ResponseCode.ApplyMentInfoNotFound.Description();
                return response;
            }

            if (applyMentInfo.RelateMchId <= 0 || applyMentInfo.ApplyType != ShopApplyType.Relate)
            {
                response.Message = "关联信息异常";
                return response;
            }

            //关联商户进件信息
            var relateMentInfo = await _jdaApplyMentInfoRep.GetInfoByShopAccountId(applyMentInfo.RelateMchId);
            if (relateMentInfo.ID <= 0)
            {
                response.Message = "关联信息异常";
                return response;
            }

            //关联商户进件工单
            var relateApplyOrder = await _jdaApplyMentOrderRep.GetOrderByShopAccountId(applyMentInfo.RelateMchId);

            if (relateApplyOrder == null || (relateApplyOrder.WhiteBillVerifyState != JdAVerifyState.Pass && relateApplyOrder.HeLiQrVerifyState != JdAVerifyState.Pass))
            {
                response.Message = "关联账户工单异常";
                return response;
            }
            //店铺信息接口
            if (string.IsNullOrEmpty(applyMentInfo.ShopNum))
            {
                var shopResult = await JdAggregatePayUtil.RelateCreateShopInfo(applyMentInfo, relateMentInfo, account);
                if (shopResult.Result == "success")
                {
                    applyMentInfo.ShopNum = shopResult?.Data?.ShopNum;
                    isOpenShopSuccess = true;
                    applyOrder.ShopNum = shopResult?.Data?.ShopNum;
                }
                else
                {
                    response.Message = shopResult?.Error?.ErrorMsg;
                    response.ChannelRspData = "";
                    isOpenShopSuccess = false;
                    rejectReason = string.Format("{0}:{1}", shopResult?.Error?.errorCode, shopResult?.Error?.ErrorMsg);
                }
            }
            else
            {
                var shopResult = await JdAggregatePayUtil.RelateModifyShopInfo(applyMentInfo, relateMentInfo, account);

                if (shopResult.Result != "success")
                {
                    response.Message = shopResult?.Error?.ErrorMsg;
                    response.ChannelRspData = "";
                    isOpenShopSuccess = false;
                    rejectReason = string.Format("{0}:{1}", shopResult?.Error?.errorCode, shopResult?.Error?.ErrorMsg);
                }
            }

            if (!isOpenShopSuccess)
            {
                applyOrder.RejectReason = rejectReason;
                //更新进件单
                await _jdaApplyMentOrderRep.InsertOrUpdateAsync(applyOrder);
                return response;
            }

            //获取商户进件记录
            var applyRecordList = await _shopPayAccountService.GetShopApplyRecordByMchId(applyMentInfo.RelateMchId);

            ShopApplyRecord applyRecord;

            foreach (var item in applyRecordList)
            {
                if (item.ApplyChannel == ApplyChannelType.WxPayNew)
                {
                    continue;
                }
                applyRecord = new ShopApplyRecord
                {
                    ID = $"{accountId}_{(int)item.ApplyChannel}",
                    ShopAccountId = accountId,
                    ApplyChannel = item.ApplyChannel,
                    ApplyMentStatus = item.ApplyMentStatus,
                    UpdateTime = DateTime.Now,
                    MallId = applyOrder.MallId,
                    ShopShortName = item.ShopShortName,
                    ShopId = applyOrder.ShopID,
                    OrganizationType = item.OrganizationType,
                    Name = shopAccount.ShopName,
                    AccountType = shopAccount.AccountType,
                    ChannelMerchantNum = item.ChannelMerchantNum,
                    ChannelShopNum = applyMentInfo.ShopNum,
                    ChannelSettleNum = item.ChannelSettleNum,
                    ChannelMchId= item.ChannelMchId??""
                };
                await _shopPayAccountService.UpdateApplyRecord(applyRecord);
            }

            //获取关联商户渠道支付账号配置
            var channelConfigs = await _shopPayAccountService.GetChannelPayAccountConfigsByMchId(applyMentInfo.RelateMchId);
            ShopChannelPayAccountConfig shopPayAccountConfig;
            foreach (var item in channelConfigs)
            {
                if (item.Channel == (int)PayChannel.WxPayNew)
                {
                    continue;
                }
                shopPayAccountConfig = new ShopChannelPayAccountConfig
                {
                    ID = $"{applyOrder.ShopAccountId}_{(int)item.Channel}",
                    MallId = applyOrder.MallId,
                    ShopAccountId = applyOrder.ShopAccountId,
                    ShopID = applyOrder.ShopID,
                    MchNum = item.MchNum,
                    Channel = item.Channel,
                    ShopNum = applyMentInfo.ShopNum,
                    CustomerNum = item.CustomerNum,
                    SettleNum = item.SettleNum,
                    UpdateTime = DateTime.Now,
                    ChannelAccountExt = item.ChannelAccountExt
                };
                await _shopPayAccountService.UpdateShopChannelPayAccountConfig(shopPayAccountConfig);
            }
            //获取关联商户配置关联关系
            var applyConfigRelations = await _shopPayAccountService.GetApplyConfigRelationListByMchId(applyMentInfo.RelateMchId);

            //获取聚合配置关联关系
            string relationId = $"{applyMentInfo.RelateMchId}_{(int)ApplyCategories.JdAggregate}";
            var applyConfigRelation = await _shopPayAccountService.QueryApplyConfigRelationById(relationId);

            if (applyConfigRelation != null)
            {
                ShopApplyConfigRelation relation = new ShopApplyConfigRelation
                {
                    ID = $"{applyMentInfo.AccountId}_{(int)applyConfigRelation.ApplyCategories}",
                    ShopAccountId = applyMentInfo.AccountId,
                    ApplyConfigId = applyConfigRelation.ApplyConfigId,
                    MallId = applyMentInfo.MallId,
                    ApplyCategories = applyConfigRelation.ApplyCategories,
                    UpdateTime = DateTime.Now,
                    Updator = applyMentInfo.Updator,
                    UpdatorId = applyMentInfo.UpdatorId
                };
                await _shopPayAccountService.InsertOrUpdateShopApplyConfigRelation(relation);
            }

            //只有待激活得商户，需要更新支付业务状态
            if (shopAccount.PayBusinessStatus == PayBusinessStatus.WaitActive)
            {
                //更改商户表支付业务状态
                await _shopPayAccountService.SuccessDoSetShopAccount(applyMentInfo.AccountId);
            }
            //同步图片
            var relateAttachList = await _jdaShopAttachRecordRep.GetAttachRecordsByAccountId(applyMentInfo.RelateMchId);

            JdaShopAttachRecord shopAttachRecord;

            foreach (var item in relateAttachList)
            {
                shopAttachRecord = new JdaShopAttachRecord()
                {
                    AttachNum = item.AttachNum,
                    JdUrl = item.JdUrl,
                    FileName = item.FileName,
                    Status = item.Status,
                    AttachType = item.AttachType,
                    MallId = applyOrder.MallId,
                    ShopId = applyOrder.ShopID,
                    AccountId = applyOrder.ShopAccountId,
                    MallUrl = item.MallUrl,
                    UpdateTime = DateTime.Now,
                    UpdatorId = applyMentInfo.UpdatorId,
                    Updator = applyMentInfo.Updator
                };
                await _jdaShopAttachRecordRep.InsertOrUpdateAttachRecord(shopAttachRecord);
            }


            //同步进件工单
            #region 进件工单
            applyOrder.JdAMerchantState = relateApplyOrder.JdAMerchantState;
            applyOrder.ChannelOrderId = relateApplyOrder.ChannelOrderId;
            applyOrder.AccountType = relateApplyOrder.AccountType;
            applyOrder.SettleNum = relateApplyOrder.SettleNum;
            applyOrder.WhiteBillMchId = relateApplyOrder.WhiteBillMchId;
            applyOrder.OrganizationType = relateApplyOrder.OrganizationType;
            applyOrder.WhiteBillVerifyState = relateApplyOrder.WhiteBillVerifyState;
            applyOrder.RejectReason = relateApplyOrder.RejectReason;
            applyOrder.ContactName = relateApplyOrder.ContactName;
            applyOrder.LegalPerson = relateApplyOrder.LegalPerson;
            applyOrder.ContractCode = relateApplyOrder.ContractCode;

            applyOrder.ApplySuccessTime = DateTime.Now;
            applyOrder.HeLiQrBatchId = relateApplyOrder.HeLiQrBatchId;
            applyOrder.HeLiQrVerifyState = relateApplyOrder.HeLiQrVerifyState;
            applyOrder.HeLiQrMchId = relateApplyOrder.HeLiQrMchId;
            applyOrder.HeLiPosVerifyState = relateApplyOrder.HeLiPosVerifyState;
            applyOrder.HeLiPosMchId = relateApplyOrder.HeLiPosMchId;
            applyOrder.WhiteBillBatchId = relateApplyOrder.WhiteBillBatchId;

            applyOrder.HeLiQrWxMinMchId = relateApplyOrder.HeLiQrWxMinMchId;
            applyOrder.HeLiQrALiMchId = relateApplyOrder.HeLiQrALiMchId;
            applyOrder.HeLiQrUmsMchId = relateApplyOrder.HeLiQrUmsMchId;

            applyOrder.MerchantName = relateApplyOrder.MerchantName;

            applyOrder.ApplyType = ShopApplyType.Relate;
            applyOrder.ApplyBusinessStatus = relateApplyOrder.ApplyBusinessStatus;
            applyOrder.ShopShortName = relateApplyOrder.ShopShortName;
            applyOrder.MallShopName = shopAccount.ShopName;
            applyOrder.MerchantName = relateApplyOrder.MerchantName;

            //更改进件工单
            await _jdaApplyMentOrderRep.InsertOrUpdateAsync(applyOrder, false);




            #endregion
            //同步进件信息
            #region   进件信息
            applyMentInfo.AccountOpenLicense = relateMentInfo.AccountOpenLicense;
            applyMentInfo.CustomerNum = relateMentInfo.CustomerNum;
            applyMentInfo.SettleNum = relateMentInfo.SettleNum;
            applyMentInfo.Industry = relateMentInfo.Industry;
            applyMentInfo.Province = relateMentInfo.Province;
            applyMentInfo.ProvinceCode = relateMentInfo.ProvinceCode;
            applyMentInfo.City = relateMentInfo.City;
            applyMentInfo.CityCode = relateMentInfo.CityCode;
            applyMentInfo.District = relateMentInfo.District;
            applyMentInfo.DistrictCode = relateMentInfo.DistrictCode;
            applyMentInfo.LinkPhone = relateMentInfo.LinkPhone;
            applyMentInfo.LinkMan = relateMentInfo.LinkMan;
            applyMentInfo.Email = relateMentInfo.Email;
            applyMentInfo.BusinessScope = relateMentInfo.BusinessScope;
            applyMentInfo.MicroBizType = relateMentInfo.MicroBizType;
            applyMentInfo.ShortName = relateMentInfo.ShortName;
            applyMentInfo.FullName = relateMentInfo.FullName;

            applyMentInfo.AccountType = relateMentInfo.AccountType;
            applyMentInfo.PrivateType = relateMentInfo.PrivateType;
            applyMentInfo.BankName = relateMentInfo.BankName;
            applyMentInfo.BankCode = relateMentInfo.BankCode;
            applyMentInfo.BankBranchName = relateMentInfo.BankBranchName;
            applyMentInfo.BankAccountName = relateMentInfo.BankAccountName;
            applyMentInfo.SettlerProvince = relateMentInfo.SettlerProvince;
            applyMentInfo.SettlerProvinceCode = relateMentInfo.SettlerProvinceCode;
            applyMentInfo.SettlerCity = relateMentInfo.SettlerCity;
            applyMentInfo.SettlerCityCode = relateMentInfo.SettlerCityCode;
            applyMentInfo.SettlerDistrict = relateMentInfo.SettlerDistrict;
            applyMentInfo.SettlerDistrictCode = relateMentInfo.SettlerDistrictCode;
            applyMentInfo.BankAccountNum = relateMentInfo.BankAccountNum;
            applyMentInfo.Phone = relateMentInfo.Phone;
            applyMentInfo.SettlerCertCode = relateMentInfo.SettlerCertCode;
            applyMentInfo.SettlerCertTimeType = relateMentInfo.SettlerCertTimeType;
            applyMentInfo.SettlerCertStartDate = relateMentInfo.SettlerCertStartDate;
            applyMentInfo.SettlerCertEndDate = relateMentInfo.SettlerCertEndDate;
            applyMentInfo.SettleAmount = relateMentInfo.SettleAmount;
            applyMentInfo.PayBankList = relateMentInfo.PayBankList;
            applyMentInfo.CustomerType = relateMentInfo.CustomerType;
            applyMentInfo.BusinessLicenseNumber = relateMentInfo.BusinessLicenseNumber;
            applyMentInfo.MerchantName = relateMentInfo.MerchantName;
            applyMentInfo.LegalPerson = relateMentInfo.LegalPerson;
            applyMentInfo.PostalAddress = relateMentInfo.PostalAddress;
            applyMentInfo.BusinessTimeType = relateMentInfo.BusinessTimeType;
            applyMentInfo.BusinessBeginTime = relateMentInfo.BusinessBeginTime;
            applyMentInfo.BusinessEndTime = relateMentInfo.BusinessEndTime;
            applyMentInfo.CertificateType = relateMentInfo.CertificateType;
            applyMentInfo.CertificateCode = relateMentInfo.CertificateCode;
            applyMentInfo.CertificateName = relateMentInfo.CertificateName;
            applyMentInfo.IDCardTimeType = relateMentInfo.IDCardTimeType;
            applyMentInfo.CertificateStartDate = relateMentInfo.CertificateStartDate;
            applyMentInfo.CertificateEndDate = relateMentInfo.CertificateEndDate;
            //认证人员即超级管理员信息
            applyMentInfo.ContactPhoneNum = relateMentInfo.ContactPhoneNum;
            applyMentInfo.LinkManId = relateMentInfo.LinkManId;
            //组织机构代码证信息
            applyMentInfo.OrganizationCode = relateMentInfo.OrganizationCode;
            applyMentInfo.OrganizationTimeType = relateMentInfo.OrganizationTimeType;
            applyMentInfo.OrganizationBeginTime = relateMentInfo.OrganizationBeginTime;
            applyMentInfo.OrganizationEndTime = relateMentInfo.OrganizationEndTime;
            applyMentInfo.BankAccountCertType = relateMentInfo.BankAccountCertType;
            applyMentInfo.BasicDepositAccountNum = relateMentInfo.BasicDepositAccountNum;

            applyMentInfo.CertType = relateMentInfo.CertType;
            applyMentInfo.CertNum = relateMentInfo.CertNum;
            applyMentInfo.MerchantAccountType = relateMentInfo.MerchantAccountType;
            applyMentInfo.BusinessAdditionDesc = relateMentInfo.BusinessAdditionDesc;
            applyMentInfo.Qualifications = relateMentInfo.Qualifications;
            applyMentInfo.BusinessAdditionPics = relateMentInfo.BusinessAdditionPics;
            applyMentInfo.IsConFirmed = relateMentInfo.IsConFirmed;
            applyMentInfo.ConFirmResult = relateMentInfo.ConFirmResult;
            applyMentInfo.UpdateTime = relateMentInfo.UpdateTime;
            applyMentInfo.ApplyChannelList = relateMentInfo.ApplyChannelList;
            applyMentInfo.IsRelated = true;
            await _jdaApplyMentInfoRep.InsertOrUpdateAsync(applyMentInfo, false);

            #endregion

            //await _jdaOrderStateInfoRep.InsertOrUpdateAsync(jdaMentOrderStateInfo, true);

            //同步进件状态表
            #region 进件状态表
            var relateJdaApplyOrderState = await _jdaOrderStateInfoRep.GetAsync(relateApplyOrder.ApplyMentOrderId);
            if (relateJdaApplyOrderState != null)
            {
                var jdaMentOrderStateInfo = new JdaShopApplyMentOrderState
                {
                    ID = applyOrder.ApplyMentOrderId,
                    ChannelOrderId = applyOrder.ChannelOrderId,
                    UpdateTime = DateTime.Now,
                    MerchantState = relateJdaApplyOrderState.MerchantState,
                    WhiteBillVerifyState = relateJdaApplyOrderState.WhiteBillVerifyState,


                    HeLiQrUmsMchId = relateJdaApplyOrderState.HeLiQrUmsMchId,
                    HeLiQrALiMchId = relateJdaApplyOrderState.HeLiQrALiMchId,
                    HeLiQrWxMinMchId = relateJdaApplyOrderState.HeLiQrWxMinMchId,
                    OrderNo = relateJdaApplyOrderState.OrderNo,
                    Body = relateJdaApplyOrderState.Body,
                    Sign = relateJdaApplyOrderState.Sign,
                    CallBackUrl = relateJdaApplyOrderState.CallBackUrl,
                    Address = relateJdaApplyOrderState.Address,
                    SignName = relateJdaApplyOrderState.SignName,
                    LegalPerson = relateJdaApplyOrderState.LegalPerson,

                    LegalPersonID = relateJdaApplyOrderState.LegalPersonID,
                    Phone = relateJdaApplyOrderState.Phone,
                    InterfaceName = relateJdaApplyOrderState.InterfaceName,
                    MerchantNo = relateJdaApplyOrderState.MerchantNo,
                    HeLiSignUrl = relateJdaApplyOrderState.HeLiSignUrl,
                    HeLiPosVerifyState = relateJdaApplyOrderState.HeLiPosVerifyState,
                    HeLiPosMchId = relateJdaApplyOrderState.HeLiPosMchId,
                    HeLiPosBatchId = relateJdaApplyOrderState.HeLiPosBatchId,
                    HeLiQrVerifyState = relateJdaApplyOrderState.HeLiQrVerifyState,

                    HeLiQrMchId = relateJdaApplyOrderState.HeLiQrMchId,
                    HeLiQrBatchId = relateJdaApplyOrderState.HeLiQrBatchId,
                    VerifyExpireTime = relateJdaApplyOrderState.VerifyExpireTime,
                    IsNeedEditVerify = relateJdaApplyOrderState.IsNeedEditVerify,
                    ApplyTime = DateTime.Now
                };
                await _jdaOrderStateInfoRep.InsertOrUpdateAsync(jdaMentOrderStateInfo, true);
            }
            #endregion
            return response;
        }
    }
}
