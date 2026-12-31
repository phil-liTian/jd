using Mc.PayCenter.Config;
using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.PayAccountConfig;
using Mc.PayCenter.Entity.PlatformAccountConfig;
using Mc.PayCenter.Entity.TaskModel;
using Mc.PayCenter.Enum;
using Mc.PayCenter.MP.Filters;
using Mc.PayCenter.MP.Models;
using Mc.PayCenter.Service;
using Mc.PayCenter.Service.PayAccountConfig;
using Mc.PayCenter.Util;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Bson.Serialization;
using Newtonsoft.Json;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;

namespace Mc.PayCenter.MP.Controllers.Api
{
    [AllowCrossSiteJsonApi]
    [CheckPermissionWebApi(PayCenterPermissionList.AccountApplyment)]
    public class MallShopApplyApiController : BasicApiController
    {
        /// <summary>
        /// 商户支付账号
        /// </summary>
        private ShopPayAccountService _shopPayAccountService = GlobalAppContext.ServiceProvider.GetRequiredService<ShopPayAccountService>();
        /// <summary>
        /// 商户进件
        /// </summary>
        private ShopApplyService _shopApplyService = GlobalAppContext.ServiceProvider.GetRequiredService<ShopApplyService>();
        /// <summary>
        /// 电商平台账号Service
        /// </summary>
        static PlatformAccountService _platformService = GlobalAppContext.ServiceProvider.GetRequiredService<PlatformAccountService>();

        //发送邮箱相关配置
        static readonly string serverHost = ConfigContainer.Instance.Get("BillEmailServerHost");          //smtp.exmail.qq.com
        static readonly string mailAddressPwd = ConfigContainer.Instance.Get("BillMailAddressPwd");       //Mmsend123.
        static readonly string mailAddress = ConfigContainer.Instance.Get("BillMailAddress");             //Info@mallcoo.cn


        //邮件服务发送Id
        static readonly string emailSenderId = ConfigContainer.Instance.Get("EmailSenderId");


        #region 获取商户收款账号


        /// <summary>
        /// 获取猫管家渠道收款账户
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel<ReceiptAccountChannelModel>> GetMallReceiptAccounts()
        {
            ResponseModel<ReceiptAccountChannelModel> result = new ResponseModel<ReceiptAccountChannelModel>()
            {
                Code = (int)ResponseCode.Success,
                Message = ResponseCode.Success.Description(),
                Data = new ReceiptAccountChannelModel()
            };
            //验证身份
            if (!ValidateIdentity(out ResponseCode code))
            {
                result.Code = (int)code;
                result.Message = code.Description();
                return result;
            }
            //获取商户账号
            var shopAccount = await _shopPayAccountService.MallGetNormalShopAccountByShopId(Identity.ShopID);
            if (shopAccount == null || shopAccount.ID <= 0)
            {
                result.Code = (int)ResponseCode.ShopPayAccountIsError;
                result.Message = ResponseCode.ShopPayAccountIsError.Description();
                return result;
            }
            var dataModel = new ReceiptAccountChannelModel
            {
                AccountId = shopAccount.ID,
                MallId = shopAccount.MallId,
                ShopId = shopAccount.ShopID,
                Version = shopAccount.Version,
                ShopStatus = shopAccount.ShopStatus,
                ChannelAccounts = new List<ReceiptAccountChannelDetail>()
            };

            //获取商户商场支付渠道配置
            var shopMallPayChannelConfigs = await _shopPayAccountService.GetEnabledConfigByMallId(shopAccount.MallId);
            if (shopMallPayChannelConfigs == null || shopMallPayChannelConfigs.Count <= 0)
            {
                result.Code = (int)ResponseCode.MallIsNotOpenApplyMent;
                result.Message = ResponseCode.MallIsNotOpenApplyMent.Description();
                return result;
            }

            //获取商户进件记录
            var applyRecords = await _shopPayAccountService.GetApplyRecordByAccountId(shopAccount.ID);
            //进件配置关联表
            List<ShopApplyConfigRelation> applyConfigRelations = new List<ShopApplyConfigRelation>();
            //进件账号配置
            List<ApplyAccountConfig> ApplyAccountConfigList = new List<ApplyAccountConfig>();

            if (applyRecords != null && applyRecords.Count > 0)
            {
                applyConfigRelations = await _shopPayAccountService.GetApplyConfigRelationsByMchId(shopAccount.ID);

                List<long> configIds = applyConfigRelations.Select(p => p.ApplyConfigId).ToList();

                if (configIds.Count > 0)

                    ApplyAccountConfigList = await _shopPayAccountService.GetApplyAccountConfigList(configIds);
            }

            //获取电商平台账号
            var platformAccounts = await _platformService.GetPlatformAccountsByMallId(shopAccount.MallId);
            //校验进件必备条件
            var checkApplyRequiredConfigCode = CheckApplyCategoriesRequiredConfig(ApplyCategories.WxBusiness, shopMallPayChannelConfigs, platformAccounts);
            if (checkApplyRequiredConfigCode != ResponseCode.Success)
            {
                result.Code = (int)checkApplyRequiredConfigCode;
                result.Message = checkApplyRequiredConfigCode.Description();
                return result;
            }

            //校验是否开通电商收付通
            if (CheckShowApplyCategories(ApplyCategories.WxBusiness, shopMallPayChannelConfigs, platformAccounts))
            {
                var wxApplyRecord = applyRecords.Where(p => p.ApplyChannel == ApplyChannelType.WxPayNew).FirstOrDefault();

                ReceiptAccountChannelDetail wxChannelAccount = new ReceiptAccountChannelDetail
                {
                    IsAllowApplyMent = false,
                    ApplyMentStatus = ApplyMentStatus.WaitApply,
                    ApplyCategories = ApplyCategories.WxBusiness
                };

                if (wxApplyRecord != null)
                {
                    wxChannelAccount.ApplyMentStatus = wxApplyRecord.ApplyMentStatus;

                    if (wxApplyRecord.ApplyMentStatus == ApplyMentStatus.ApplyFinished)
                    {
                        var wxRelation = applyConfigRelations.Where(t => t.ApplyCategories == ApplyCategories.WxBusiness).FirstOrDefault();

                        var wxApplyAccountConfig = ApplyAccountConfigList.Where(p => p.ID == wxRelation.ApplyConfigId).FirstOrDefault();
                        if (wxApplyAccountConfig != null && wxApplyAccountConfig.ID > 0)
                        {
                            var acccountConfig = BsonSerializer.Deserialize<WxBusineseAccountExtend>(wxApplyAccountConfig.ApplyAccountExtend);
                            if (acccountConfig != null)
                            {
                                wxChannelAccount.ContactName = acccountConfig.ContactName;
                                wxChannelAccount.ContactTypeName = acccountConfig.ContactType.Description();
                                wxChannelAccount.AccountBankName = acccountConfig.AccountBank.Description();
                                wxChannelAccount.AccountNumber = acccountConfig.BankAccountNum;

                                wxChannelAccount.MerchantName = acccountConfig.MerchantName;
                                wxChannelAccount.MerchantTypeName = acccountConfig.OrganizationType.Description();

                                wxChannelAccount.IsAllowApplyMent = true;
                                wxChannelAccount.MerchantState = MerchantState.Finish;
                            }

                        }
                    }
                    else
                    {
                        //进件信息
                        var applyMentInfo = await _shopApplyService.GetWxInfoById(shopAccount.ID);
                        if (applyMentInfo != null && applyMentInfo.ID > 0)
                        {
                            wxChannelAccount.ContactName = applyMentInfo.ContactName;
                            wxChannelAccount.ContactTypeName = applyMentInfo.ContactType.Description();

                            wxChannelAccount.MerchantName = applyMentInfo.MerchantName;
                            wxChannelAccount.MerchantTypeName = applyMentInfo.OrganizationType.Description();

                            string showNumber = string.Empty;
                            string accountNumber = string.Empty;
                            //根据状态展示银行卡信息
                            accountNumber = applyMentInfo.AccountNumber;
                            wxChannelAccount.AccountBankName = applyMentInfo.AccountBank.Description();

                            if (!string.IsNullOrEmpty(accountNumber) && accountNumber.Length > 4)
                            {
                                showNumber = "****" + accountNumber.Substring(accountNumber.Length - 4, 4);
                            }
                            wxChannelAccount.AccountNumber = showNumber;

                            var applyOrder = await _shopApplyService.GetWxOrderById(shopAccount.ID);
                            if (applyOrder != null)
                            {
                                wxChannelAccount.MerchantState = applyOrder.WxMerchantState;
                            }
                            wxChannelAccount.IsAllowApplyMent = true;
                        }
                    }
                }
                dataModel.ChannelAccounts.Add(wxChannelAccount);
            }

            //校验是否开通商圈收付通
            if (CheckShowApplyCategories(ApplyCategories.WxBusinessCircle, shopMallPayChannelConfigs, platformAccounts))
            {
                var wxbCircleApplyRecord = applyRecords.Where(p => p.ApplyChannel == ApplyChannelType.WxBusinessCirclePay).FirstOrDefault();
                ReceiptAccountChannelDetail wxbCricleChannelAccount = new ReceiptAccountChannelDetail
                {
                    IsAllowApplyMent = false,
                    ApplyMentStatus = ApplyMentStatus.WaitApply,
                    ApplyCategories = ApplyCategories.WxBusinessCircle
                };

                if (wxbCircleApplyRecord != null)
                {
                    wxbCricleChannelAccount.ApplyMentStatus = wxbCircleApplyRecord.ApplyMentStatus;

                    if (wxbCircleApplyRecord.ApplyMentStatus == ApplyMentStatus.ApplyFinished)
                    {
                        wxbCricleChannelAccount.MerchantName = wxbCircleApplyRecord.ShopShortName;
                        wxbCricleChannelAccount.MerchantNo = wxbCircleApplyRecord.ChannelMchId;
                        wxbCricleChannelAccount.IsAllowApplyMent = true;
                        wxbCricleChannelAccount.MerchantState = MerchantState.Finish;

                        var paymentAccountType = (ReceiversType)wxbCircleApplyRecord.OrganizationType;
                        wxbCricleChannelAccount.MerchantTypeName = paymentAccountType == ReceiversType.MERCHANT_ID ? "企业" : "个人";
                    }
                }
                dataModel.ChannelAccounts.Add(wxbCricleChannelAccount);
            }

            //校验是否开通京东聚合支付
            if (CheckShowApplyCategories(ApplyCategories.JdAggregate, shopMallPayChannelConfigs, null))
            {
                var jdaApplyChannelList = new ApplyChannelType[] { ApplyChannelType.JdaWhiteBill, ApplyChannelType.JdaHeLiQrPay, ApplyChannelType.JdaHeLiPosPay };

                ReceiptAccountChannelDetail jdChannelAccount = new ReceiptAccountChannelDetail
                {
                    IsAllowApplyMent = true,
                    ApplyCategories = ApplyCategories.JdAggregate,
                    ApplyMentStatus = ApplyMentStatus.WaitApply
                };
                //获取京东聚合白条进件渠道
                var jdaWhiteBillApplyRecord = _shopPayAccountService.GetChannelApplyRecord(applyRecords, ApplyChannelType.JdaWhiteBill);

                if (jdaWhiteBillApplyRecord != null && jdaWhiteBillApplyRecord.ApplyMentStatus == ApplyMentStatus.ApplyFinished)
                {
                    jdChannelAccount.ApplyMentStatus = ApplyMentStatus.ApplyFinished;
                }
                else
                {
                    //获取京东聚合码付进件渠道
                    var jdaQrApplyRecord = _shopPayAccountService.GetChannelApplyRecord(applyRecords, ApplyChannelType.JdaHeLiQrPay);

                    if (jdaQrApplyRecord != null)
                    {
                        jdChannelAccount.ApplyMentStatus = jdaQrApplyRecord.ApplyMentStatus;
                    }
                    else
                    {
                        if (jdaWhiteBillApplyRecord != null)
                        {
                            jdChannelAccount.ApplyMentStatus = jdaWhiteBillApplyRecord.ApplyMentStatus;
                        }
                    }
                }
                if (jdChannelAccount.ApplyMentStatus == ApplyMentStatus.Applying)
                {
                    //进件信息
                    var jdApplyMentInfo = await _shopApplyService.GetJdaInfoByAccountId(shopAccount.ID);

                    if (jdApplyMentInfo != null && jdApplyMentInfo.ID > 0)
                    {
                        jdChannelAccount.ContactName = jdApplyMentInfo.LinkMan;
                        jdChannelAccount.ContactTypeName = "管理员";

                        jdChannelAccount.MerchantName = jdApplyMentInfo.MerchantName;
                        jdChannelAccount.MerchantTypeName = jdApplyMentInfo.CustomerType.Description();

                        string showNumber = string.Empty;
                        string accountNumber = string.Empty;

                        accountNumber = jdApplyMentInfo.BankAccountNum;
                        jdChannelAccount.AccountBankName = jdApplyMentInfo.BankName;

                        if (!string.IsNullOrEmpty(accountNumber) && accountNumber.Length > 4)
                        {
                            showNumber = "****" + accountNumber.Substring(accountNumber.Length - 4, 4);
                        }
                        jdChannelAccount.AccountNumber = showNumber;
                    }
                }
                else if (jdChannelAccount.ApplyMentStatus == ApplyMentStatus.ApplyFinished)
                {
                    var jdaRelation = applyConfigRelations.Where(t => t.ApplyCategories == ApplyCategories.JdAggregate).FirstOrDefault();
                    var jdaApplyAccountConfig = ApplyAccountConfigList.Where(p => p.ID == jdaRelation.ApplyConfigId).FirstOrDefault();
                    if (jdaApplyAccountConfig != null && jdaApplyAccountConfig.ID > 0)
                    {
                        var acccountConfig = BsonSerializer.Deserialize<JdaApplyAccountExtend>(jdaApplyAccountConfig.ApplyAccountExtend);
                        if (acccountConfig != null)
                        {
                            jdChannelAccount.ContactName = acccountConfig.ContactName;
                            jdChannelAccount.ContactTypeName = acccountConfig.ContactType.Description();

                            jdChannelAccount.MerchantName = acccountConfig.MerchantName;
                            jdChannelAccount.MerchantTypeName = acccountConfig.CustomerType.Description();

                            jdChannelAccount.IsAllowApplyMent = true;
                        }
                    }
                }

                //获取进件工单
                var jdApplyOrder = await _shopApplyService.GetJdaOrderByAccountId(shopAccount.ID);
                if (jdApplyOrder != null)
                {

                    jdChannelAccount.MerchantState = jdApplyOrder.JdAMerchantState;
                    jdChannelAccount.AddtionalApplyChannels = jdApplyOrder.AddtionalApplyChannels != null && jdApplyOrder.AddtionalApplyChannels.Count > 0 ? jdApplyOrder.AddtionalApplyChannels : new List<ApplyChannelType>();

                    JdaExtensionDetail jdaExtensionDetail = new JdaExtensionDetail()
                    {
                        WhiteBillVerifyState = jdApplyOrder.WhiteBillVerifyState != JdAVerifyState.None ? jdApplyOrder.WhiteBillVerifyState : JdAVerifyState.WaitApply,
                        HeLiQrVerifyState = jdApplyOrder.HeLiQrVerifyState.HasValue ? jdApplyOrder.HeLiQrVerifyState.Value : JdAVerifyState.WaitApply,
                        HeLiPosVerifyState = jdApplyOrder.HeLiPosVerifyState.HasValue ? jdApplyOrder.HeLiPosVerifyState.Value : JdAVerifyState.WaitApply,
                        ApplyType = jdApplyOrder.ApplyType
                    };
                    jdChannelAccount.ChannelExtension = JsonConvert.SerializeObject(jdaExtensionDetail);
                }
                else
                {
                    JdaExtensionDetail jdaExtensionDetail = new JdaExtensionDetail()
                    {
                        WhiteBillVerifyState = JdAVerifyState.WaitApply,
                        HeLiQrVerifyState = JdAVerifyState.WaitApply,
                        HeLiPosVerifyState = JdAVerifyState.WaitApply,
                        ApplyType = ShopApplyType.None
                    };
                    jdChannelAccount.ChannelExtension = JsonConvert.SerializeObject(jdaExtensionDetail);
                }
                //收款方式
                jdChannelAccount.SupportReceiptChannels = new List<int>() { (int)PayChannel.JdaWhiteBill, (int)PayChannel.JdaHeLiQrPay, (int)PayChannel.JdaHeLiPosPay };

                dataModel.ChannelAccounts.Add(jdChannelAccount);
            }

            //校验是否通联支付
            if (CheckShowApplyCategories(ApplyCategories.AllInSharing, shopMallPayChannelConfigs, platformAccounts))
            {
                var allInBusinessApplyRecord = applyRecords.Where(p => p.ApplyChannel == ApplyChannelType.AllInSharing).FirstOrDefault();
                ReceiptAccountChannelDetail allInChannelAccount = new ReceiptAccountChannelDetail
                {
                    IsAllowApplyMent = false,
                    ApplyMentStatus = ApplyMentStatus.WaitApply,
                    ApplyCategories = ApplyCategories.AllInSharing
                };

                if (allInBusinessApplyRecord != null)
                {
                    allInChannelAccount.ApplyMentStatus = allInBusinessApplyRecord.ApplyMentStatus;

                    if (allInBusinessApplyRecord.ApplyMentStatus == ApplyMentStatus.ApplyFinished)
                    {
                        allInChannelAccount.MerchantName = allInBusinessApplyRecord.ShopShortName;
                        allInChannelAccount.MerchantNo = allInBusinessApplyRecord.ChannelMchId;
                        allInChannelAccount.IsAllowApplyMent = true;
                        allInChannelAccount.MerchantState = MerchantState.Finish;

                        var paymentAccountType = (ReceiversType)allInBusinessApplyRecord.OrganizationType;
                        allInChannelAccount.MerchantTypeName = paymentAccountType == ReceiversType.MERCHANT_ID ? "企业" : "个人";
                    }
                }
                dataModel.ChannelAccounts.Add(allInChannelAccount);
            }
            result.Data = dataModel;
            return result;
        }

        #endregion

        #region 获取商户进件信息
        /// <summary>
        /// 获取商户进件信息
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<ChannelApplyMentInfoResponse> GetMallShopApplyMentInfo(GetChannelApplyMentInfoRequest request)
        {
            ChannelApplyMentInfoResponse result = new ChannelApplyMentInfoResponse
            {
                Code = (int)ResponseCode.Success,
                Message = ResponseCode.Success.Description(),
                Data = new ChannelApplyMentInfoModel()
            };
            //参数错误
            if (request == null)
            {
                result.Code = (int)ResponseCode.InvalidParam;
                result.Message = ResponseCode.InvalidParam.Description();
                return result;
            }
            //验证身份
            if (!ValidateIdentity(out ResponseCode code))
            {
                result.Code = (int)code;
                result.Message = code.Description();
                return result;
            }
            return await GetApplyMentInfoByChannel(request);
        }

        /// <summary>
        ///根据渠道获取进件信息
        /// </summary>
        /// <param name="shopAccount"></param>
        /// <param name="channel"></param>
        /// <returns></returns>
        private async Task<ChannelApplyMentInfoResponse> GetApplyMentInfoByChannel(GetChannelApplyMentInfoRequest request)
        {
            ChannelApplyMentInfoResponse response = new ChannelApplyMentInfoResponse
            {
                Code = (int)ResponseCode.Success,
                Message = ResponseCode.Success.Description(),
                Data = new ChannelApplyMentInfoModel()
            };

            //获取商户账号
            var shopAccount = await _shopPayAccountService.MallGetNormalShopAccountByShopId(Identity.ShopID);
            if (shopAccount == null || shopAccount.ID <= 0)
            {
                response.Code = (int)ResponseCode.ShopPayAccountIsError;
                response.Message = ResponseCode.ShopPayAccountIsError.Description();
                return response;
            }
            //获取商户进件记录
            var applyRecords = await _shopPayAccountService.GetApplyRecordByAccountId(shopAccount.ID);

            if (request.ApplyCategories == ApplyCategories.JdAggregate)
            {
                long relateMchId = 0;
                //是否允许关联
                bool IsAllowRelate = false;
                //是否读取关联账号
                bool isReadRelateAccount = false;


                //聚合进件信息
                var model = new JdaWhiteBillApplyMentInfoModel();
                //聚合附件信息
                List<JdaShopAttachRecord> attachInfoList;

                var jdApplyMentInfo = await _shopApplyService.GetJdaInfoByAccountId(shopAccount.ID);

                if ((jdApplyMentInfo == null || jdApplyMentInfo.ID <= 0) && request.RelateMchId <= 0)
                {
                    model.FullName = Identity.ShopName;
                    model.AccountId = shopAccount.ID;
                    model.ShopId = shopAccount.ShopID;
                    model.ApplyCategories = request.ApplyCategories;
                    model.ApplyMentStatus = ApplyMentStatus.WaitApply;
                    model.MerchantStatus = MerchantState.None;
                    model.ShopName = Identity.ShopName;
                    model.AddtionalApplyChannels = new List<ApplyChannelType>();
                    model.ApplyType = ShopApplyType.Add;
                    model.IsAllowRelate = true;
                    response.Data.ApplyMentInfo = JsonConvert.SerializeObject(model);
                    return response;
                }

                //获取进件工单
                var applyOrder = await _shopApplyService.GetJdaOrderByAccountId(shopAccount.ID);

                //允许关联商户状态
                JdAVerifyState[] allowRelateStateList = new JdAVerifyState[] {
                JdAVerifyState.None,
                JdAVerifyState.NotPass,
                JdAVerifyState.WaitApply,
                JdAVerifyState.Init
                };
                //是否允许关联商户
                if (applyOrder == null || allowRelateStateList.Contains(applyOrder.WhiteBillVerifyState) && (!applyOrder.HeLiQrVerifyState.HasValue || allowRelateStateList.Contains((JdAVerifyState)applyOrder.HeLiQrVerifyState)))
                {
                    IsAllowRelate = true;
                }
                //判断关联Id
                if (request.RelateMchId > 0)
                {
                    relateMchId = request.RelateMchId;
                    isReadRelateAccount = true;
                }
                else if (jdApplyMentInfo.ApplyType == ShopApplyType.Relate && jdApplyMentInfo.RelateMchId > 0)
                {
                    relateMchId = jdApplyMentInfo.RelateMchId;

                    if (!jdApplyMentInfo.IsRelated)
                    {
                        isReadRelateAccount = true;
                    }
                }
                //申请关联并且需读取关联账号
                if (relateMchId > 0 && isReadRelateAccount)
                {

                    var relateAccount = await _shopPayAccountService.MallGetNormalShopAccountById(relateMchId);
                    if (relateAccount == null || relateAccount.ID <= 0 || relateAccount.MallId != Identity.MallID)
                    {
                        response.Code = (int)ResponseCode.ShopPayAccountIsError;
                        response.Message = string.Format("关联商户的{0}", ResponseCode.ShopPayAccountIsError.Description());
                        return response;
                    }
                    var relateJdApplyMentInfo = await _shopApplyService.GetJdaInfoByAccountId(relateMchId);

                    if (relateJdApplyMentInfo == null || relateJdApplyMentInfo.ID <= 0)
                    {
                        response.Code = (int)ResponseCode.RelateShopInfoIsNotExist;
                        response.Message = ResponseCode.RelateShopInfoIsNotExist.Description();
                        return response;
                    }
                    //附件
                    attachInfoList = await _shopApplyService.GetJdaShopAttachRecords(shopAccount.MallId, relateAccount.ShopID);

                    //实体转换
                    model = relateJdApplyMentInfo.RelateConvertDto();
                    model.AccountId = shopAccount.ID;
                    model.ShopId = shopAccount.ShopID;
                    model.MallId = shopAccount.MallId;

                    model.RelateMchId = relateMchId;
                    model.ApplyType = jdApplyMentInfo != null && jdApplyMentInfo.ApplyType == Enum.ShopApplyType.Relate ? Enum.ShopApplyType.Relate : Enum.ShopApplyType.Add;

                    if (jdApplyMentInfo != null)
                    {
                        //处理店铺信息
                        model.ShopName = jdApplyMentInfo.ShopName;
                        model.Address = jdApplyMentInfo.Address;
                        model.OneIndustry = jdApplyMentInfo.OneIndustry;
                        model.OneIndustryNum = jdApplyMentInfo.OneIndustryNum ?? "";
                        model.TwoIndustry = jdApplyMentInfo.TwoIndustry;
                        model.TwoIndustryNum = jdApplyMentInfo.TwoIndustryNum ?? "";

                        model.MobilePhone = jdApplyMentInfo.MobilePhone;
                        model.MapLng = jdApplyMentInfo.MapLng;
                        model.MapLat = jdApplyMentInfo.MapLat;
                        model.MapAddress = jdApplyMentInfo.MapAddress;
                        model.MicroBizType = jdApplyMentInfo.MicroBizType;
                    }
                }
                else
                {
                    jdApplyMentInfo = await _shopApplyService.GetJdaInfoByAccountId(shopAccount.ID);
                    //附件
                    attachInfoList = await _shopApplyService.GetJdaShopAttachRecords(shopAccount.MallId, shopAccount.ShopID);
                    //实体转换
                    model = jdApplyMentInfo.ConvertDto();

                    if (string.IsNullOrEmpty(model.FullName))
                    {
                        model.FullName = Identity.ShopName;
                    }
                }

                //关联数据需脱敏
                if (model.ApplyType == ShopApplyType.Relate && model.RelateMchId > 0)
                {
                    model.LinkMan = PayCenter.Util.Common.ReplaceWithSpecialChars(model.LinkMan, 1, 0, isReplace: true);
                    model.LinkPhone = PayCenter.Util.Common.ReplaceWithSpecialChars(model.LinkPhone, 3, 4, isReplace: true);
                    model.Phone = PayCenter.Util.Common.ReplaceWithSpecialChars(model.Phone, 3, 4, isReplace: true);
                    model.ContactPhoneNum = PayCenter.Util.Common.ReplaceWithSpecialChars(model.ContactPhoneNum, 3, 4, isReplace: true);
                    model.MobilePhone = PayCenter.Util.Common.ReplaceWithSpecialChars(model.MobilePhone, 3, 4, isReplace: true);
                    model.Phone = PayCenter.Util.Common.ReplaceWithSpecialChars(model.LinkPhone, 3, 4, isReplace: true);
                    model.BankAccountNum = PayCenter.Util.Common.ReplaceWithSpecialChars(model.BankAccountNum, 0, 4, isReplace: true);

                    model.CertificateName = PayCenter.Util.Common.ReplaceWithSpecialChars(model.CertificateName, 1, 0, isReplace: true);
                    model.LegalPerson = PayCenter.Util.Common.ReplaceWithSpecialChars(model.CertificateName, 1, 0, isReplace: true);
                    model.LinkManId = PayCenter.Util.Common.ReplaceWithSpecialChars(model.LinkManId, 3, 4, isReplace: true);
                    model.SettlerCertCode = PayCenter.Util.Common.ReplaceWithSpecialChars(model.SettlerCertCode, 3, 4, isReplace: true);
                    model.CertificateCode = PayCenter.Util.Common.ReplaceWithSpecialChars(model.CertificateCode, 3, 4, isReplace: true);
                    model.BasicDepositAccountNum = PayCenter.Util.Common.ReplaceWithSpecialChars(model.BasicDepositAccountNum, 0, 4, isReplace: true);
                }

                model.IsAllowRelate = IsAllowRelate;

                if (string.IsNullOrEmpty(model.ShopName) || request.RelateMchId > 0)
                {
                    model.ShopName = Identity.ShopName;
                }
                model.ApplyCategories = request.ApplyCategories;
                model.MerchantStatus = MerchantState.None;
                //获取京东聚合白条进件渠道
                var jdaWhiteBillApplyRecord = _shopPayAccountService.GetChannelApplyRecord(applyRecords, ApplyChannelType.JdaWhiteBill);

                if (jdaWhiteBillApplyRecord != null && jdaWhiteBillApplyRecord.ApplyMentStatus == ApplyMentStatus.ApplyFinished)
                {
                    model.ApplyMentStatus = ApplyMentStatus.ApplyFinished;
                }
                else
                {
                    //获取京东聚合码付进件渠道
                    var jdaQrApplyRecord = _shopPayAccountService.GetChannelApplyRecord(applyRecords, ApplyChannelType.JdaHeLiQrPay);

                    if (jdaQrApplyRecord != null)
                    {
                        model.ApplyMentStatus = jdaQrApplyRecord.ApplyMentStatus;
                    }
                    else
                    {
                        if (jdaWhiteBillApplyRecord != null)
                        {
                            model.ApplyMentStatus = jdaWhiteBillApplyRecord.ApplyMentStatus;
                        }
                        else
                        {
                            model.ApplyMentStatus = ApplyMentStatus.WaitApply;
                        }
                    }
                }
                //附件信息
                model.AttachInfoList = new List<AttachInfoDetail>();
                attachInfoList.ForEach(a =>
                {
                    model.AttachInfoList.Add(new AttachInfoDetail()
                    {
                        Desc = a.AttachType.Description(),
                        Name = a.AttachType.Description(),
                        PictureUrl = a.MallUrl,
                        Type = a.AttachType
                    });
                });
                if (applyOrder != null)
                {
                    model.MerchantStatus = applyOrder.JdAMerchantState;
                    model.ResonDesc = applyOrder.RejectReason;
                    model.WhiteBillVerifyState = applyOrder.WhiteBillVerifyState != JdAVerifyState.None ? applyOrder.WhiteBillVerifyState : JdAVerifyState.WaitApply;
                    model.HeLiQrVerifyState = applyOrder.HeLiQrVerifyState.HasValue ? applyOrder.HeLiQrVerifyState.Value : JdAVerifyState.WaitApply;
                    model.HeLiPosVerifyState = applyOrder.HeLiPosVerifyState.HasValue ? applyOrder.HeLiPosVerifyState.Value : JdAVerifyState.WaitApply;
                    model.AddtionalApplyChannels = applyOrder.AddtionalApplyChannels != null && applyOrder.AddtionalApplyChannels.Count > 0 ? applyOrder.AddtionalApplyChannels : new List<ApplyChannelType>();
                    if (model.ApplyChannelList == null || model.ApplyChannelList.Count <= 0)
                    {
                        if (applyOrder.WhiteBillVerifyState != JdAVerifyState.None && applyOrder.WhiteBillVerifyState != JdAVerifyState.WaitApply)
                        {
                            model.ApplyChannelList = new List<ApplyChannelType>() {
                                  ApplyChannelType.JdaWhiteBill
                            };
                        }
                    }
                }
                else
                {
                    model.WhiteBillVerifyState = JdAVerifyState.WaitApply;
                    model.HeLiQrVerifyState = JdAVerifyState.WaitApply;
                    model.HeLiPosVerifyState = JdAVerifyState.WaitApply;
                    model.MerchantStatus = MerchantState.None;
                    model.AddtionalApplyChannels = new List<ApplyChannelType>();
                }
                response.Data.ApplyMentInfo = JsonConvert.SerializeObject(model);

                return response;
            }
            else if (request.ApplyCategories == ApplyCategories.WxBusiness)
            {
                var model = new MallShopApplyMnetInfoModel();

                List<int> allowOrgTypeIds = new List<int>();
                //获取商场支付渠道配置
                var wxPayNewMallConfig = await _shopPayAccountService.GetEnabledConfigByMallIdAndCategories(Identity.MallID, ApplyCategories.WxBusiness);
                if (wxPayNewMallConfig != null && wxPayNewMallConfig.Extend != null)
                {
                    WxPayNewBaseExt wxPayNewExt = BsonSerializer.Deserialize<WxPayNewBaseExt>(wxPayNewMallConfig.Extend);

                    //已选中的应用
                    if (wxPayNewExt != null && wxPayNewExt.OrgIds != null && wxPayNewExt.OrgIds.Count > 0)
                    {
                        allowOrgTypeIds = wxPayNewExt.OrgIds;
                    }
                }
                var orgInfoList = GetOrgInfoList(allowOrgTypeIds);
                model.ApplyOrgInfoList = orgInfoList;



                string linkUrl = Util.WebConfig.Site_CClient + "shopping/" + Identity.MallID + "/product/list?shopID=" + Identity.ShopID;
                //进件信息
                var applyMentInfo = await _shopApplyService.GetWxInfoById(shopAccount.ID);
                if (applyMentInfo == null || applyMentInfo.ID <= 0)
                {

                    model.StoreUrl = linkUrl;
                    model.StoreName = Identity.ShopName;
                    model.AccountId = shopAccount.ID;
                    model.ShopId = shopAccount.ShopID;
                    model.ApplyMentChannel = ApplyMentChannel.WeiXin;
                    model.ApplyMentStatus = ApplyMentStatus.WaitApply;
                    model.WxMerchantState = MerchantState.None;
                    model.ShopName = Identity.ShopName;
                    response.Data.ApplyMentInfo = JsonConvert.SerializeObject(model);
                    return response;
                }
                //实体转换
                var applyMentDto = applyMentInfo.ConvertDto();
                //获取微信电商收付通进件渠道
                var wxApplyRecord = _shopPayAccountService.GetChannelApplyRecord(applyRecords, ApplyChannelType.WxPayNew);
                applyMentDto.ApplyMentChannel = ApplyMentChannel.WeiXin;
                applyMentDto.ApplyMentStatus = wxApplyRecord != null ? wxApplyRecord.ApplyMentStatus : ApplyMentStatus.WaitApply;
                applyMentDto.WxMerchantState = MerchantState.None;
                applyMentDto.ShopName = Identity.ShopName;
                applyMentDto.StoreUrl = string.IsNullOrEmpty(applyMentInfo.StoreUrl) ? "" : applyMentInfo.StoreUrl;
                applyMentDto.StoreName = string.IsNullOrEmpty(applyMentInfo.StoreName) ? "" : applyMentInfo.StoreName;
                //获取进件工单
                var applyOrder = await _shopApplyService.GetWxOrderById(shopAccount.ID);
                if (applyOrder != null)
                {
                    applyMentDto.WxMerchantState = applyOrder.WxMerchantState;
                    applyMentDto.ResonDesc = applyOrder.RejectReason;
                    List<ApplyMentOrderAuditDetail> auditResult = new List<ApplyMentOrderAuditDetail>();
                    ApplyMentOrderAuditDetail auditDetail;
                    if (applyOrder.WxMerchantState == MerchantState.Rejected)
                    {
                        //进件状态
                        var orderStateInfo = await _shopApplyService.GetWxApplyMentOrderState(applyOrder.ApplyMentOrderId);
                        if (orderStateInfo != null && orderStateInfo.RejectedResult != null && orderStateInfo.RejectedResult.RejectedReason != null)
                        {

                            foreach (var item in orderStateInfo.RejectedResult.RejectedReason)
                            {
                                auditDetail = new ApplyMentOrderAuditDetail();
                                auditDetail.ParamName = item.ParamName;
                                auditDetail.RejectReason = item.RejectReason;
                                auditResult.Add(auditDetail);
                            }
                        }
                    }
                    else if (applyOrder.WxMerchantState == MerchantState.Frozen)
                    {
                        //进件状态
                        var orderStateInfo = await _shopApplyService.GetWxApplyMentOrderState(applyOrder.ApplyMentOrderId);
                        if (orderStateInfo != null && orderStateInfo.FrozenResult != null && orderStateInfo.FrozenResult.FrozenReason != null)
                        {

                            foreach (var item in orderStateInfo.FrozenResult.FrozenReason)
                            {
                                auditDetail = new ApplyMentOrderAuditDetail();
                                auditDetail.ParamName = item.ParamName;
                                auditDetail.RejectReason = item.RejectReason;
                                auditResult.Add(auditDetail);
                            }
                        }
                    }
                    else if (applyOrder.WxMerchantState == MerchantState.Finish)
                    {
                        if (applyMentInfo.SettleMentStatus.HasValue)
                        {
                            applyMentDto.SettleMentStatus = applyMentInfo.SettleMentStatus;
                            applyMentDto.SettleMentDesc = applyMentInfo.SettleMentAuditDetail;
                        }
                        else
                        {
                            applyMentDto.SettleMentStatus = ModifySettlementStatus.None;
                            applyMentDto.SettleMentDesc = "";
                        }
                    }
                    applyMentDto.AuditDetail = auditResult;
                }

                response.Data.ApplyMentInfo = JsonConvert.SerializeObject(applyMentDto);
                return response;
            }
            else if (request.ApplyCategories == ApplyCategories.WxBusinessCircle)
            {
                var model = new ApplyMentInfoWxbCircleModel()
                {
                    ApplyMentStatus = ApplyMentStatus.WaitApply,
                    ApplyCategories = ApplyCategories.WxBusinessCircle

                };
                //获取微信电商收付通进件渠道
                var wxbCircleApplyRecord = _shopPayAccountService.GetChannelApplyRecord(applyRecords, ApplyChannelType.WxBusinessCirclePay);
                if (wxbCircleApplyRecord != null)
                {
                    model.MchName = wxbCircleApplyRecord.ShopShortName;
                    model.MchNo = wxbCircleApplyRecord.ChannelMchId;
                    model.PaymentAccountType = (ReceiversType)wxbCircleApplyRecord.OrganizationType;
                    model.ApplyMentStatus = wxbCircleApplyRecord.ApplyMentStatus;
                }
                response.Data.ApplyMentInfo = JsonConvert.SerializeObject(model);
                return response;
            }
            else if (request.ApplyCategories == ApplyCategories.AllInSharing)
            {
                var model = new ApplyMentInfoWxbCircleModel()
                {
                    ApplyMentStatus = ApplyMentStatus.WaitApply,
                    ApplyCategories = ApplyCategories.AllInSharing

                };
                //获取微信电商收付通进件渠道
                var allInApplyRecord = _shopPayAccountService.GetChannelApplyRecord(applyRecords, ApplyChannelType.AllInSharing);
                if (allInApplyRecord != null)
                {
                    model.MchName = allInApplyRecord.ShopShortName;
                    model.MchNo = allInApplyRecord.ChannelMchId;
                    model.PaymentAccountType = (ReceiversType)allInApplyRecord.OrganizationType;
                    model.ApplyMentStatus = allInApplyRecord.ApplyMentStatus;
                }
                model.Enable = model.ApplyMentStatus == ApplyMentStatus.ApplyFinished;
                response.Data.ApplyMentInfo = JsonConvert.SerializeObject(model);
                return response;
            }
            return response;
        }
        #endregion

        #region 保存进件信息

        /// <summary>
        /// 保存商户进件信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel<bool>> SaveMallShopApplyMentInfo(ShopApplyMentInfoSaveRequest request)
        {
            ResponseModel<bool> result = new ResponseModel<bool>()
            {
                Code = (int)ResponseCode.InvalidParam,
                Message = string.Format(ResponseCode.InvalidParam.Description(), "保存进件信息"),
                Data = false
            };

            string formData = string.Empty;

            //允许进件的渠道
            ApplyChannelType[] allowApplyChannels = new ApplyChannelType[] { ApplyChannelType.JdaWhiteBill, ApplyChannelType.JdaHeLiQrPay, ApplyChannelType.WxPayNew };
            //验证参数
            if (request == null || string.IsNullOrEmpty(request.FormData) || !allowApplyChannels.Contains(request.ApplyChannel))
            {
                return result;
            }

            //验证身份
            if (!ValidateIdentity(out ResponseCode code))
            {
                result.Code = (int)code;
                result.Message = code.Description();
                return result;
            }

            formData = HttpUtility.UrlDecode(request.FormData);
            //获取支付账号
            var shopAccount = await _shopPayAccountService.MallGetNormalShopAccountByShopId(Identity.ShopID);

            if (shopAccount == null || shopAccount.ID <= 0)
            {
                result.Code = (int)ResponseCode.ShopPayAccountIsError;
                result.Message = ResponseCode.ShopPayAccountIsError.Description();
                return result;
            }
            return await DoSaveInfoByChannel(shopAccount.ID, request.ApplyChannel, formData);
        }

        /// <summary>
        /// 更新进件信息
        /// </summary>
        /// <param name="shopPayAccount"></param>
        /// <param name="channel"></param>
        /// <param name="formData"></param>
        /// <returns></returns>
        private async Task<ResponseModel<bool>> DoSaveInfoByChannel(long mchId, ApplyChannelType applyChannel, string formData)
        {
            ResponseModel<bool> result = new ResponseModel<bool>()
            {
                Code = (int)ResponseCode.Success,
                Message = ResponseCode.Success.Description(),
                Data = false
            };
            if (applyChannel == ApplyChannelType.WxPayNew)
            {
                ShopApplyMentsInfo applyMentsInfo;
                //进件信息转换
                applyMentsInfo = JsonConvert.DeserializeObject<ShopApplyMentsInfo>(formData);
                if (applyMentsInfo == null)
                {
                    return result;
                }
                //获取进件工单
                var applyOrder = await _shopApplyService.GetWxOrderById(mchId);
                if (applyOrder != null && applyOrder.WxMerchantState != MerchantState.Rejected && applyOrder.WxMerchantState != MerchantState.Frozen && applyOrder.WxMerchantState != MerchantState.Finish
                        && applyOrder.WxMerchantState != MerchantState.Canceled)
                {
                    result.Code = (int)ResponseCode.ApplyMentOrderStateIsApplying;
                    result.Message = ResponseCode.ApplyMentOrderStateIsApplying.Description();
                    return result;
                }

                //原有进件信息
                var originalApplyMentInfo = await _shopApplyService.GetWxInfoById(mchId);

                Dictionary<string, Object> applyMentInfoList = JsonConvert.DeserializeObject<Dictionary<string, Object>>(formData);

                List<string> changeKeys = applyMentInfoList.Keys.ToList();
                if (originalApplyMentInfo != null && originalApplyMentInfo.ID > 0)
                {
                    applyMentsInfo.ID = originalApplyMentInfo.ID;
                    applyMentsInfo.UpdatorId = Identity.CMSUser.UpdatorID;
                    applyMentsInfo.Updator = Identity.CMSUser.Name;//创建人
                    applyMentsInfo.UpdateTime = DateTime.Now;
                    applyMentsInfo.ShopId = Identity.ShopID;

                    var updateResult = await _shopApplyService.SaveWxApplyMentInfo(applyMentsInfo, changeKeys);

                    result.Data = updateResult;
                    return result;
                }
                else
                {
                    applyMentsInfo.Creator = Identity.CMSUser.Creator;
                    applyMentsInfo.CreateUserId = Identity.CMSUser.CreatorID;//创建人
                    applyMentsInfo.CreateTime = DateTime.Now;
                    applyMentsInfo.ShopId = Identity.ShopID;
                    applyMentsInfo.AccountId = mchId;
                    applyMentsInfo.MallId = Identity.MallID;
                    applyMentsInfo.NeedAccountInfo = true;
                    applyMentsInfo.ApplyMentChannel = ApplyMentChannel.WeiXin;
                    applyMentsInfo.AccountType = MerchantAccountType.Shop;
                    await _shopApplyService.InsertWxApplyMentInfo(applyMentsInfo);
                    result.Data = applyMentsInfo.ID > 0;
                    return result;
                }
            }
            else if (applyChannel == ApplyChannelType.JdaWhiteBill || applyChannel == ApplyChannelType.JdaHeLiQrPay)
            {
                JdaShopApplyMentsInfo applyMentsInfo;
                //进件信息转换
                applyMentsInfo = JsonConvert.DeserializeObject<JdaShopApplyMentsInfo>(formData);
                if (applyMentsInfo == null)
                {
                    return result;
                }
                //获取京东进件工单
                var applyOrder = await _shopApplyService.GetJdaOrderByAccountId(mchId);

                var allowStateList = new MerchantState[] { MerchantState.NOTPASS, MerchantState.INIT };
                if (applyOrder != null && !allowStateList.Contains(applyOrder.JdAMerchantState))
                {
                    result.Code = (int)ResponseCode.ApplyMentOrderStateIsApplying;
                    result.Message = ResponseCode.ApplyMentOrderStateIsApplying.Description();
                    return result;
                }
                //已存在已完结进件工单，无法编辑
                if (applyOrder != null && (applyOrder.WhiteBillVerifyState == JdAVerifyState.Pass || applyOrder.HeLiQrVerifyState == JdAVerifyState.Pass))
                {
                    result.Code = (int)ResponseCode.IsExistFinishedApplyMentOrder;
                    result.Message = ResponseCode.IsExistFinishedApplyMentOrder.Description();
                    return result;
                }
                //原有进件信息
                var originalApplyMentInfo = await _shopApplyService.GetJdaInfoByAccountId(mchId);

                //判断关联商户Id
                if (applyMentsInfo.RelateMchId > 0)
                {
                    //获取关联账号
                    var shopAccount = await _shopPayAccountService.MallGetNormalShopAccountById(applyMentsInfo.RelateMchId);
                    if (shopAccount == null || shopAccount.ID <= 0 || shopAccount.MallId != Identity.MallID)
                    {
                        result.Code = (int)ResponseCode.ShopPayAccountIsError;
                        result.Message = string.Format("关联商户的{0}", ResponseCode.ShopPayAccountIsError.Description());
                        return result;
                    }
                    //获取京东进件工单
                    var relateApplyOrder = await _shopApplyService.GetJdaOrderByAccountId(applyMentsInfo.RelateMchId);
                    if (relateApplyOrder == null || (relateApplyOrder.WhiteBillVerifyState != JdAVerifyState.Pass && relateApplyOrder.HeLiQrVerifyState != JdAVerifyState.Pass))
                    {
                        result.Code = (int)ResponseCode.RelateShopIsNotFinished;
                        result.Message = ResponseCode.RelateShopIsNotFinished.Description();
                        return result;
                    }
                    //关联商户
                    await _shopPayAccountService.DoRelateShopAccount(mchId, applyMentsInfo.RelateMchId);
                }
                Dictionary<string, Object> applyMentInfoList = JsonConvert.DeserializeObject<Dictionary<string, Object>>(formData);
                List<string> changeKeys = applyMentInfoList.Keys.ToList();
                if (originalApplyMentInfo != null && originalApplyMentInfo.ID > 0)
                {
                    applyMentsInfo.ID = originalApplyMentInfo.ID;
                    applyMentsInfo.UpdatorId = Identity.CMSUser.ID;
                    applyMentsInfo.Updator = Identity.CMSUser.Name;//创建人
                    applyMentsInfo.UpdateTime = DateTime.Now;
                    applyMentsInfo.ShopId = Identity.ShopID;
                    applyMentsInfo.MerchantAccountType = MerchantAccountType.Shop;

                    var updateResult = await _shopApplyService.SaveJdaApplyMentInfo(applyMentsInfo, changeKeys);

                    result.Data = updateResult;
                    return result;
                }
                else
                {
                    applyMentsInfo.Creator = Identity.CMSUser.Name;
                    applyMentsInfo.CreateUserId = Identity.CMSUser.ID;//创建人
                    applyMentsInfo.CreateTime = DateTime.Now;
                    applyMentsInfo.ShopId = Identity.ShopID;
                    applyMentsInfo.AccountId = mchId;
                    applyMentsInfo.MallId = Identity.MallID;
                    applyMentsInfo.MerchantAccountType = MerchantAccountType.Shop;
                    await _shopApplyService.InsertJdaApplyMentInfo(applyMentsInfo);
                    result.Data = applyMentsInfo.ID > 0;
                    return result;
                }
            }
            return result;
        }
        #endregion

        /// <summary>
        /// 提交进件工单
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel<bool>> SubmitMallApplyMentOrder(SubmitApplyMentOrderRequest request)
        {
            ResponseModel<bool> result = new ResponseModel<bool>()
            {
                Code = (int)ResponseCode.InvalidParam,
                Message = string.Format(ResponseCode.InvalidParam.Description(), "提交进件工单"),
                Data = false
            };

            //验证身份
            if (!ValidateIdentity(out ResponseCode code))
            {
                result.Code = (int)code;
                result.Message = code.Description();
                return result;
            }
            try
            {
                //验证商户账号
                var shopAccount = await _shopPayAccountService.MallGetNormalShopAccountByShopId(Identity.ShopID);

                if (shopAccount == null || shopAccount.ID <= 0)
                {
                    result.Code = (int)ResponseCode.ShopPayAccountIsError;
                    result.Message = ResponseCode.ShopPayAccountIsError.Description();
                    return result;
                }
                //判断进件渠道
                if (request.ApplyChannel == ApplyChannelType.JdaWhiteBill || request.ApplyChannel == ApplyChannelType.JdaHeLiQrPay)
                {
                    //获取进件信息
                    var jdApplyInfo = await _shopApplyService.GetJdaInfoByAccountId(shopAccount.ID);
                    if (jdApplyInfo == null || jdApplyInfo.ID <= 0)
                    {
                        result.Code = (int)ResponseCode.ApplyMentInfoNotFound;
                        result.Message = ResponseCode.ApplyMentInfoNotFound.Description();
                        return result;
                    }

                    //获取进件工单
                    var jdApplyOrder = await _shopApplyService.GetJdaOrderByAccountId(shopAccount.ID);

                    var out_request_no = "JDA_MallcooApply_" + shopAccount.ID + "_" + jdApplyInfo.ID;

                    MerchantState merchantState = MerchantState.JdCommit;

                    //验证进件工单
                    if (jdApplyOrder == null || jdApplyOrder.ID <= 0)
                    {
                        jdApplyOrder = new JdaShopApplyMentOrder
                        {
                            MallId = jdApplyInfo.MallId,
                            ShopAccountId = jdApplyInfo.AccountId,
                            ApplyMentOrderId = out_request_no,
                            AccountType = MerchantAccountType.Shop,
                            ApplyTime = DateTime.Now,
                            ApplyUserId = jdApplyInfo.UpdatorId,
                            ApplyUserName = jdApplyInfo.Updator,
                            ApplyChannel = request.ApplyChannel,
                            CreateTime = DateTime.Now,
                            ChannelOrderId = jdApplyInfo.CustomerNum,
                            OrganizationType = jdApplyInfo.CustomerType,
                            ShopID = jdApplyInfo.ShopId,
                            ShopShortName = jdApplyInfo.ShortName,
                            ShopName = jdApplyInfo.ShopName,
                            UpdateTime = DateTime.Now,
                            JdAMerchantState = merchantState,
                            WhiteBillVerifyState = JdAVerifyState.None,
                            HeLiPosVerifyState = JdAVerifyState.None,
                            HeLiQrVerifyState = JdAVerifyState.None,
                            LegalPerson = jdApplyInfo.LegalPerson,
                            ContactName = jdApplyInfo.LinkMan,
                            PlatformAccountID = 0,
                            ApplyType = jdApplyInfo.ApplyType == ShopApplyType.Relate ? ShopApplyType.Relate : ShopApplyType.Add,
                            MerchantName = jdApplyInfo.CustomerType == JdACustomerType.PERSON ? jdApplyInfo.CertificateName : jdApplyInfo.MerchantName,
                            AddtionalApplyChannels = request.AddtionalApplyChannels != null && request.AddtionalApplyChannels.Count > 0 ? request.AddtionalApplyChannels : new List<ApplyChannelType>()
                        };

                        if (request.ApplyChannel == ApplyChannelType.JdaWhiteBill)
                        {
                            //创建进件记录
                            ShopApplyRecord record = new ShopApplyRecord
                            {
                                MallId = shopAccount.MallId,
                                ShopAccountId = shopAccount.ID,
                                ShopId = shopAccount.ShopID,
                                ApplyMentStatus = ApplyMentStatus.Applying,
                                ShopShortName = jdApplyInfo.ShortName,
                                OrganizationType = (int)jdApplyInfo.CustomerType,

                                Name = shopAccount.ShopName,
                                AccountType = shopAccount.AccountType,
                                ChannelMerchantNum = jdApplyInfo.CustomerNum,
                                ChannelShopNum = jdApplyInfo.ShopNum,
                                ChannelSettleNum = jdApplyInfo.SettleNum,
                                ChannelMchId = "",

                                ApplyChannel = ApplyChannelType.JdaWhiteBill,
                                UpdateTime = DateTime.Now,
                                UpdatorId = Identity.CMSUser.ID,
                                Updator = Identity.CMSUser.Name,
                                ID = $"{shopAccount.ID}_{(int)ApplyChannelType.JdaWhiteBill}"
                            };
                            //更改渠道验证状态
                            jdApplyOrder.WhiteBillVerifyState = JdAVerifyState.JdCommit;
                        }
                        else
                        {
                            //创建进件记录
                            ShopApplyRecord record = new ShopApplyRecord
                            {
                                MallId = shopAccount.MallId,
                                ShopAccountId = shopAccount.ID,
                                ShopId = shopAccount.ShopID,
                                ApplyMentStatus = ApplyMentStatus.Applying,
                                ShopShortName = jdApplyInfo.ShortName,

                                Name = shopAccount.ShopName,
                                AccountType = shopAccount.AccountType,
                                ChannelMerchantNum = jdApplyInfo.CustomerNum,
                                ChannelShopNum = jdApplyInfo.ShopNum,
                                ChannelSettleNum = jdApplyInfo.SettleNum,
                                ChannelMchId = "",

                                OrganizationType = (int)jdApplyInfo.CustomerType,
                                ApplyChannel = ApplyChannelType.JdaHeLiQrPay,
                                UpdateTime = DateTime.Now,
                                UpdatorId = Identity.CMSUser.ID,
                                Updator = Identity.CMSUser.Name,
                                ID = $"{shopAccount.ID}_{(int)ApplyChannelType.JdaHeLiQrPay}"
                            };
                            await _shopPayAccountService.UpdateChannelApplyRecord(record);

                            //更改渠道验证状态
                            jdApplyOrder.HeLiQrVerifyState = JdAVerifyState.JdCommit;
                        }
                    }
                    else
                    {
                        var allowStateList = new MerchantState[] { MerchantState.NOTPASS, MerchantState.INIT };
                        if (!allowStateList.Contains(jdApplyOrder.JdAMerchantState))
                        {
                            result.Code = (int)ResponseCode.ApplyMentOrderStateIsApplying;
                            result.Message = ResponseCode.ApplyMentOrderStateIsApplying.Description();
                            return result;
                        }
                        //允许进件的验证状态
                        var allowVerifyStateList = new JdAVerifyState[] { JdAVerifyState.NotPass, JdAVerifyState.WaitApply, JdAVerifyState.Init, JdAVerifyState.None };
                        //进件工单
                        jdApplyOrder.JdAMerchantState = merchantState;
                        jdApplyOrder.UpdateTime = DateTime.Now;
                        jdApplyOrder.ApplyUserId = Identity.CMSUser.ID;
                        jdApplyOrder.ApplyUserName = Identity.CMSUser.Name;
                        jdApplyOrder.OrganizationType = jdApplyInfo.CustomerType;
                        jdApplyOrder.ShopShortName = jdApplyInfo.ShortName;
                        jdApplyOrder.ShopName = jdApplyInfo.ShopName;
                        jdApplyOrder.LegalPerson = jdApplyInfo.LegalPerson;
                        jdApplyOrder.ContactName = jdApplyInfo.LinkMan;
                        jdApplyOrder.PlatformAccountID = 0;
                        jdApplyOrder.ApplyType = jdApplyInfo.ApplyType == ShopApplyType.Relate ? ShopApplyType.Relate : ShopApplyType.Add;

                        if (request.ApplyChannel == ApplyChannelType.JdaWhiteBill)
                        {
                            if (!allowVerifyStateList.Contains(jdApplyOrder.WhiteBillVerifyState))
                            {
                                result.Code = (int)ResponseCode.ApplyMentOrderStateIsApplying;
                                result.Message = ResponseCode.ApplyMentOrderStateIsApplying.Description();
                                return result;
                            }
                            //创建进件记录
                            ShopApplyRecord record = new ShopApplyRecord
                            {
                                MallId = shopAccount.MallId,
                                ShopAccountId = shopAccount.ID,
                                ShopId = shopAccount.ShopID,
                                ApplyMentStatus = ApplyMentStatus.Applying,
                                ShopShortName = jdApplyInfo.ShortName,
                                OrganizationType = (int)jdApplyInfo.CustomerType,
                                ApplyChannel = ApplyChannelType.JdaWhiteBill,

                                Name = shopAccount.ShopName,
                                AccountType = shopAccount.AccountType,
                                ChannelMerchantNum = jdApplyInfo.CustomerNum,
                                ChannelShopNum = jdApplyInfo.ShopNum,
                                ChannelSettleNum = jdApplyInfo.SettleNum,
                                ChannelMchId = jdApplyOrder.WhiteBillMchId ?? "",

                                UpdateTime = DateTime.Now,
                                UpdatorId = Identity.CMSUser.ID,
                                Updator = Identity.CMSUser.Name,
                                ID = $"{shopAccount.ID}_{(int)ApplyChannelType.JdaWhiteBill}"
                            };
                            await _shopPayAccountService.UpdateChannelApplyRecord(record);
                            //更改渠道验证状态
                            jdApplyOrder.WhiteBillVerifyState = JdAVerifyState.JdCommit;
                        }
                        else
                        {
                            //申请合利宝码付，首先校验白条验证状态
                            if (jdApplyOrder.WhiteBillVerifyState != JdAVerifyState.None && jdApplyOrder.WhiteBillVerifyState != JdAVerifyState.WaitApply)
                            {
                                result.Code = (int)ResponseCode.ApplyMentOrderStateIsApplying;
                                result.Message = ResponseCode.ApplyMentOrderStateIsApplying.Description();
                                return result;
                            }
                            //验证码付进件状态
                            if (!allowVerifyStateList.Contains((JdAVerifyState)jdApplyOrder.HeLiQrVerifyState))
                            {
                                result.Code = (int)ResponseCode.ApplyMentOrderStateIsApplying;
                                result.Message = ResponseCode.ApplyMentOrderStateIsApplying.Description();
                                return result;
                            }
                            //创建进件记录
                            ShopApplyRecord record = new ShopApplyRecord
                            {
                                MallId = shopAccount.MallId,
                                ShopAccountId = shopAccount.ID,
                                ShopId = shopAccount.ShopID,
                                ApplyMentStatus = ApplyMentStatus.Applying,
                                ShopShortName = jdApplyInfo.ShortName,

                                Name = shopAccount.ShopName,
                                AccountType = shopAccount.AccountType,
                                ChannelMerchantNum = jdApplyInfo.CustomerNum,
                                ChannelShopNum = jdApplyInfo.ShopNum,
                                ChannelSettleNum = jdApplyInfo.SettleNum,
                                ChannelMchId = "",

                                OrganizationType = (int)jdApplyInfo.CustomerType,
                                ApplyChannel = ApplyChannelType.JdaHeLiQrPay,
                                UpdateTime = DateTime.Now,
                                UpdatorId = Identity.CMSUser.ID,
                                Updator = Identity.CMSUser.Name,
                                ID = $"{shopAccount.ID}_{(int)ApplyChannelType.JdaHeLiQrPay}"
                            };
                            await _shopPayAccountService.UpdateChannelApplyRecord(record);

                            //更改渠道验证状态
                            jdApplyOrder.HeLiQrVerifyState = JdAVerifyState.JdCommit;
                        }
                    }

                    // 更新京东进件工单
                    await _shopApplyService.EditJdaOrderAsync(jdApplyOrder);
                    //生成创建任务
                    SubmitApplyMentOrderTask applyTask = new SubmitApplyMentOrderTask
                    {
                        Interval = 10,
                        NextExeTime = DateTime.Now.AddSeconds(5),
                        ApplyUserId = Identity.CMSUser.ID,
                        ApplyUserName = Identity.CMSUser.Name,
                        ShopId = Identity.ShopID,
                        ApplyChannel = request.ApplyChannel,
                        ShopAccountId = shopAccount.ID,
                        DataSource = request.DataSource
                    };
                    await _shopApplyService.InsertSubmitApplyMentOrderTask(applyTask);
                }
                result.Code = (int)ResponseCode.Success;
                result.Message = "申请提交成功，请稍后查询进件进度";
                result.Data = true;
            }
            catch (Exception ex)
            {
                result.Code = (int)ResponseCode.Error;
                result.Message = ex.Message;
                result.Data = false;
            }
            return result;
        }
        /// <summary>
        /// 上传附件
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<MallShopUploadAttachResponse> UploadAttachByUrl(MallShopAttachUploadRequest request)
        {
            MallShopUploadAttachResponse response = new MallShopUploadAttachResponse
            {
                Code = (int)ResponseCode.InvalidParam,
                Message = string.Format(ResponseCode.InvalidParam.Description(), "上传附件")
            };

            //验证身份
            if (!ValidateIdentity(out ResponseCode code))
            {
                response.Code = (int)code;
                response.Message = code.Description();
                return response;
            }
            //验证
            if (!request.Validate())
            {
                return response;
            }
            try
            {
                //获取支付账号
                var shopAccount = await _shopPayAccountService.MallGetNormalShopAccountByShopId(Identity.ShopID);
                if (shopAccount == null || shopAccount.ID <= 0)
                {
                    response.Code = (int)ResponseCode.ShopPayAccountIsError;
                    response.Message = ResponseCode.ShopPayAccountIsError.Description();
                    return response;
                }

                var model = new MallShopUploadAttachModel();
                //判断聚合支付进件渠道
                ApplyChannelType[] JdaApplyChannelList = new ApplyChannelType[] { ApplyChannelType.JdaWhiteBill, ApplyChannelType.JdaHeLiQrPay };
                if (JdaApplyChannelList.Contains(request.ApplyChannel))
                {
                    JdaShopAttachRecord record = new JdaShopAttachRecord
                    {
                        MallId = shopAccount.MallId,
                        ShopId = shopAccount.ShopID,
                        AccountId = shopAccount.ID,
                        AttachType = request.AttachType,
                        MallUrl = request.ImgUrl,
                        Status = ApplyAttachUploadState.WaitUpload,
                        Updator = Identity.CMSUser.Name,
                        UpdatorId = Identity.CMSUser.ID
                    };
                    var updateReslt = await _shopApplyService.UpdateJdaShopAttachRecord(record);
                    model.Id = updateReslt ? Guid.NewGuid().ToString("N") : "";
                    response.Data = model;
                    response.Code = (int)ResponseCode.Success;
                    response.Message = ResponseCode.Success.Description();
                }
                else if (request.ApplyChannel == ApplyChannelType.WxPayNew)
                {
                    //获取微信WediaId
                    var res = await Mc.PayCenter.Client.PayService.Instance.WxMediaUploadAsync(new Protocol.MediaUploadRequest
                    {

                        ImgUrl = request.ImgUrl,
                        MallId = Identity.MallID,
                        ShopAccountId = shopAccount.ID
                    });
                    if (res != null && res.Data != null && !string.IsNullOrEmpty(res.Data.MediaId))
                    {
                        model.Id = res.Data.MediaId;
                        response.Data = model;
                        response.Code = (int)ResponseCode.Success;
                        response.Message = ResponseCode.Success.Description();
                    }
                    else
                    {
                        return new MallShopUploadAttachResponse { Code = (int)ResponseCode.Fail, Message = "上传附件失败" };

                    }
                }
                return response;
            }
            catch (Exception ex)
            {

                return new MallShopUploadAttachResponse { Code = (int)ResponseCode.Error, Message = ex.Message };
            }
        }

        #region 获取打款验证信息

        /// <summary>
        /// 获取商户打款验证信息
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<ChannelVerifyInfoResponse> QueryShopVerifyInfo(GetChannelVerifyInfoRequest request)
        {
            ChannelVerifyInfoResponse result = new ChannelVerifyInfoResponse()
            {
                Code = (int)ResponseCode.InvalidParam,
                Message = string.Format(ResponseCode.InvalidParam.Description(), "获取验证信息"),
                Data = new ChannelVerifyInfoModel()
            };

            //验证参数
            if (request == null || (request.ApplyChannel != ApplyChannelType.WxPayNew && request.ApplyChannel != ApplyChannelType.JdaWhiteBill))
            {
                return result;
            }
            //验证身份
            if (!ValidateIdentity(out ResponseCode code))
            {
                result.Code = (int)code;
                result.Message = code.Description();
                return result;
            }
            //根据商户ID获取商场账号
            var shopAccount = await _shopPayAccountService.MallGetNormalShopAccountByShopId(Identity.ShopID);
            if (shopAccount == null || shopAccount.ID <= 0)
            {
                result.Code = (int)ResponseCode.ShopPayAccountIsError;
                result.Message = ResponseCode.ShopPayAccountIsError.Description();
                return result;
            }
            return await QueryChannelVerifyInfo(shopAccount.ID, request.ApplyChannel);
        }
        /// <summary>
        /// 查询渠道打款验证信息
        /// </summary>
        /// <param name="accountId"></param>
        /// <param name="channel"></param>
        /// <returns></returns>
        private async Task<ChannelVerifyInfoResponse> QueryChannelVerifyInfo(long accountId, ApplyChannelType applyChannel)
        {
            ChannelVerifyInfoResponse result = new ChannelVerifyInfoResponse
            {
                Code = (int)ResponseCode.Success,
                Message = ResponseCode.Success.Description(),
                Data = new ChannelVerifyInfoModel()
            };
            if (applyChannel == ApplyChannelType.JdaWhiteBill)
            {
                //获取进件工单
                var applyOrder = await _shopApplyService.GetJdaOrderByAccountId(accountId);

                if (applyOrder.JdAMerchantState != MerchantState.CERTIFICATION_TO_BE_PAID)
                {
                    result.Code = (int)ResponseCode.ApplyMentOrderStateIsError;
                    result.Message = ResponseCode.ApplyMentOrderStateIsError.Description();
                    return result;
                }
                //进件信息
                var applyMentInfo = await _shopApplyService.GetJdaInfoByAccountId(accountId);
                if (applyMentInfo == null || applyMentInfo.ID <= 0)
                {
                    result.Code = (int)ResponseCode.ApplyMentInfoNotFound;
                    result.Message = ResponseCode.ApplyMentInfoNotFound.Description();
                    return result;
                }
                string accountNumber = applyMentInfo.BankAccountNum;
                string showNumber = string.Empty;
                if (!string.IsNullOrEmpty(accountNumber) && accountNumber.Length > 4)
                {
                    showNumber = "****" + accountNumber.Substring(accountNumber.Length - 4, 4);
                }
                JdAVerifyInfoModel model = new JdAVerifyInfoModel
                {
                    BankAccountName = applyMentInfo.BankAccountName,
                    BankName = applyMentInfo.BankName,
                    BankAccountNum = showNumber
                };
                //获取进件状态信息表
                var applyMentStateInfo = await _shopApplyService.GetJdaOrderStateByOrderId(applyOrder.ApplyMentOrderId);

                if (applyMentStateInfo != null && applyMentStateInfo.IsNeedEditVerify.HasValue && applyMentStateInfo.IsNeedEditVerify == false)
                {
                    model.VerifyExpireTime = applyMentStateInfo.VerifyExpireTime == DateTime.MinValue ? "" : applyMentStateInfo.VerifyExpireTime.ToString("yyyy-MM-dd HH:mm:ss");
                }
                else
                {
                    model.VerifyExpireTime = "";
                }
                result.Data.VerifyInfo = JsonConvert.SerializeObject(model);
                result.Data.ApplyChannel = applyChannel;
            }
            return result;
        }

        /// <summary>
        /// 验证打款信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<SubmitVerifyAmountResponse> SubmitVerifyAmount(SubmitVerifyAmountRequest request)
        {
            SubmitVerifyAmountResponse result = new SubmitVerifyAmountResponse
            {
                Code = (int)ResponseCode.InvalidParam,
                Message = string.Format(ResponseCode.InvalidParam.Description(), "验证打款信息"),
            };
            result.Data = new SubmitVerifyAmountModel
            {
                IsVerifySuccess = false
            };

            #region 校验参数
            //验证参数
            if (request == null || string.IsNullOrEmpty(request.Body))
            {
                return result;
            }
            //验证身份
            if (!ValidateIdentity(out ResponseCode code))
            {
                result.Code = (int)code;
                result.Message = code.Description();
                return result;
            }
            #endregion

            //根据商户ID获取商场支付账号
            var shopAccount = await _shopPayAccountService.MallGetNormalShopAccountByShopId(Identity.ShopID);
            if (shopAccount == null || shopAccount.ID <= 0)
            {
                result.Code = (int)ResponseCode.ShopPayAccountIsError;
                result.Message = ResponseCode.ShopPayAccountIsError.Description();
                return result;
            }
            //申请进件
            var res = await Mc.PayCenter.Client.PayService.Instance.SubmitVerifyAmountAsync(new Protocol.ApplyMentVerifyAmountRequest
            {
                Id = shopAccount.ID,
                Body = string.IsNullOrEmpty(request.Body) ? request.Body : HttpUtility.UrlDecode(request.Body),
                ApplyChannel = request.ApplyChannel,
                MallId = Identity.MallID
            });
            if (res != null && res.Code == 1 && res.Data)
            {
                result.Data.IsVerifySuccess = true;
                result.Code = (int)ResponseCode.Success;
                result.Message = ResponseCode.Success.Description();
            }
            else
            {
                result.Code = (int)ResponseCode.Fail;
                result.Message = string.IsNullOrEmpty(res.Message) ? "验证打款金额失败" : res.Message;
            }
            return result;
        }


        #endregion

        #region 获取签约信息

        /// <summary>
        /// 查询商户签约信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ChannelShopSignInfoResponse> QueryMallShopSignInfo(QueryMallShopSignInfoRequest request)
        {
            ChannelShopSignInfoResponse result = new ChannelShopSignInfoResponse
            {
                Code = (int)ResponseCode.InvalidParam,
                Message = string.Format(ResponseCode.InvalidParam.Description(), "查询签约信息"),
                Data = new ChannelSignInfoModel()
                {
                    SignInfo = ""
                }
            };
            //验证参数
            if (request == null || !request.ApplyChannel.HasValue)
            {
                return result;
            }
            //验证身份
            if (!ValidateIdentity(out ResponseCode code))
            {
                result.Code = (int)code;
                result.Message = code.Description();
                return result;
            }

            //获取商户账号
            var shopAccount = await _shopPayAccountService.MallGetNormalShopAccountByShopId(Identity.ShopID);
            if (shopAccount == null || shopAccount.ID <= 0)
            {
                result.Code = (int)ResponseCode.ShopPayAccountIsError;
                result.Message = ResponseCode.ShopPayAccountIsError.Description();
                return result;
            }
            if (request.ApplyChannel == ApplyChannelType.JdaWhiteBill || request.ApplyChannel == ApplyChannelType.JdaHeLiQrPay || request.ApplyChannel == ApplyChannelType.JdaHeLiPosPay)
            {
                //获取进件工单
                var applyOrder = await _shopApplyService.GetJdaOrderByAccountId(shopAccount.ID);
                if (applyOrder.JdAMerchantState == MerchantState.PASS)
                {
                    result.Code = (int)ResponseCode.ShopIsSigned;
                    result.Message = ResponseCode.ShopIsSigned.Description();
                    return result;
                }

                //判断商户状态
                MerchantState[] allowMerchantStateList = new MerchantState[] { MerchantState.CONTRACT_TO_BE_CONFIRMED, MerchantState.WaitAuthorized };

                //判断验证
                JdAVerifyState[] allowVerifyStateList = new JdAVerifyState[] { JdAVerifyState.ContractConfirmed, JdAVerifyState.WaitAuthorized };

                //校验签约状态
                if (!allowMerchantStateList.Contains(applyOrder.JdAMerchantState) || !allowVerifyStateList.Contains(applyOrder.GetJdAVerifyState((ApplyChannelType)request.ApplyChannel)))
                {
                    result.Code = (int)ResponseCode.ApplyMentOrderStateIsError;
                    result.Message = ResponseCode.ApplyMentOrderStateIsError.Description();
                    return result;
                }
                //进件信息
                var applyMentInfo = await _shopApplyService.GetJdaInfoByAccountId(shopAccount.ID);
                if (applyMentInfo == null || applyMentInfo.ID <= 0)
                {
                    result.Code = (int)ResponseCode.ApplyMentInfoNotFound;
                    result.Message = ResponseCode.ApplyMentInfoNotFound.Description();
                    return result;
                }
                //获取进件状态表
                var orderStateInfo = await _shopApplyService.GetJdaOrderStateByOrderId(applyOrder.ApplyMentOrderId);
                string signInfo = "";

                if (request.ApplyChannel == ApplyChannelType.JdaWhiteBill)
                {
                    JdAShopSignInfoModel model = new JdAShopSignInfoModel();
                    model.Account = "mk" + applyMentInfo.LinkPhone;
                    model.Pwd = applyMentInfo.LinkPhone + "mk";
                    model.SignUrl = orderStateInfo.SignUrl ?? "";
                    signInfo = JsonConvert.SerializeObject(model);
                }
                else
                {
                    JdAHeLiShopSignInfoModel model = new JdAHeLiShopSignInfoModel();
                    model.ActionUrl = orderStateInfo.HeLiSignUrl ?? "";
                    model.LegalPerson = applyMentInfo.LegalPerson;
                    model.MerchantName = applyMentInfo.MerchantName;
                    model.ContactName = applyMentInfo.LinkMan;
                    model.ActionUrl = orderStateInfo.HeLiSignUrl;
                    model.InterfaceName = orderStateInfo.InterfaceName;
                    model.MerchantNo = orderStateInfo.MerchantNo;
                    model.Email = orderStateInfo.Email;
                    model.Phone = orderStateInfo.Phone;
                    model.OrderNo = orderStateInfo.OrderNo;
                    model.IDCard = orderStateInfo.LegalPersonID;
                    model.CallBackUrl = orderStateInfo.CallBackUrl;
                    model.Body = orderStateInfo.Body;
                    model.Sign = orderStateInfo.Sign;
                    signInfo = JsonConvert.SerializeObject(model);
                }
                result.Data.SignInfo = signInfo;
            }
            result.Data.ApplyChannel = (ApplyChannelType)request.ApplyChannel;
            result.Code = (int)ResponseCode.Success;
            result.Message = ResponseCode.Success.Description();
            return result;
        }


        #endregion

        /// <summary>
        /// 获取基础信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel<string>> GetBasicMessage(QueryBasicMessageRequest request)
        {

            ResponseModel<string> result = new ResponseModel<string>
            {
                Code = (int)ResponseCode.InvalidParam,
                Message = string.Format(ResponseCode.InvalidParam.Description(), "获取基础信息"),
            };
            #region 校验参数
            //验证参数
            if (request == null || string.IsNullOrEmpty(request.MsgType))
            {
                return result;
            }
            //验证身份
            if (!ValidateIdentity(out ResponseCode code))
            {
                result.Code = (int)code;
                result.Message = code.Description();
                return result;
            }
            #endregion

            //获取基础信息
            var res = await Mc.PayCenter.Client.PayService.Instance.GetBasicMessageAsync(new Protocol.GetBasicMessageRequest
            {
                Body = string.IsNullOrEmpty(request.Body) ? request.Body : HttpUtility.UrlDecode(request.Body),
                ApplyCategories = request.ApplyCategories,
                MallId = Identity.MallID,
                MsgType = request.MsgType
            });
            if (res != null && res.Code == 1 && !string.IsNullOrEmpty(res.Data))
            {
                result.Data = res.Data;
                result.Code = (int)ResponseCode.Success;
                result.Message = ResponseCode.Success.Description();
            }
            else
            {
                result.Code = (int)ResponseCode.Fail;
                result.Message = string.IsNullOrEmpty(res.Message) ? "获取基础信息失败" : res.Message;
            }
            return result;
        }

        #region 发送邮件
        /// <summary>
        /// 发送邮件
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel<bool>> SendTemplateToEmail(SendEmailRequest request)
        {

            ResponseModel<bool> result = new ResponseModel<bool>
            {
                Code = (int)ResponseCode.InvalidParam,
                Message = string.Format(ResponseCode.InvalidParam.Description(), "发送邮件"),
            };
            #region 校验参数
            //验证参数
            if (request == null || string.IsNullOrEmpty(request.Email) || !Regex.IsMatch(request.Email, @"^\w+([-+.]\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*$") || request.TemplateType == SendTemplateType.None)
            {
                return result;
            }
            //验证身份
            if (!ValidateIdentity(out ResponseCode code))
            {
                result.Code = (int)code;
                result.Message = code.Description();
                return result;
            }
            #endregion

            //根据商户ID获取商户账号
            var shopAccount = await _shopPayAccountService.MallGetNormalShopAccountByShopId(Identity.ShopID);
            if (shopAccount == null || shopAccount.ID <= 0)
            {
                result.Code = (int)ResponseCode.ShopPayAccountIsError;
                result.Message = ResponseCode.ShopPayAccountIsError.Description();
                return result;
            }

            //邮件主题
            string subject = "";
            //邮件内容
            StringBuilder sbContent = new StringBuilder();
            //附件名称
            string fileName = "";
            string beginTrHtml = "<span style=\"color: rgb(51, 51, 51); font-family: 黑体; font-size: 14px; font-variant-numeric: normal; font-variant-east-asian: normal; line-height: normal; background-color: rgb(255, 255, 255);\">";
            string endTrHtml = "</span><br>";

            if (request.TemplateType == SendTemplateType.AuthLetter)
            {
                fileName = "https://oss.mallcoo.cn/public/73a12960-6952-433b-9810-787f2d7baed8.docx" + "?alias=" + System.Web.HttpUtility.UrlEncode("非法人结算入账授权委托书（新版）.docx");
                subject = "《非法人结算入账授权委托书》模板";
                sbContent.AppendFormat("{0}尊敬的商户：{1}", beginTrHtml, endTrHtml);
                sbContent.AppendFormat("&nbsp;&nbsp;{0}您正在进行聚合支付账号申请，因您的提现银行卡为非法人所有，现需进行非法人结算授权，授权函请点击下方链接下载。{1}", beginTrHtml, endTrHtml);
                sbContent.AppendFormat("{0}授权函签署说明：{1}", beginTrHtml, endTrHtml);
                sbContent.AppendFormat("{0}（1）请仔细《非法人结算入账授权委托书》，填写授权委托书相关信息。明确法人授权  结算人（公司或账号）银行卡账号，作为指定收款提现账号。{1}", beginTrHtml, endTrHtml);
                sbContent.AppendFormat("{0}（2）企业类型商户需加盖公章，个体商户需法人签名加盖手印并手写身份证。{1}", beginTrHtml, endTrHtml);
                sbContent.AppendFormat("{0}（3）签署完成后，请拍照上传，完成 账号申请信息填写，照片需清晰信息明确。{1}", beginTrHtml, endTrHtml);
                sbContent.AppendFormat("<span style=\"color: rgb(51, 51, 51); font-family: 黑体; font-size: 14px; font-variant-numeric: normal; font-variant-east-asian: normal; line-height: normal; background-color: rgb(255, 255, 255);\"><a href=\"" + fileName + "\" class=\"\" style=\"font-family: 黑体; font-size: 14px; font-variant-numeric: normal; font-variant-east-asian: normal; line-height: normal; white-space: normal; background-color: rgb(255, 255, 255); text-decoration-line: none !important;\">点击获取《非法人结算入账授权委托书》</a></span>");
            }
            else if (request.TemplateType == SendTemplateType.BasicDepositAccount)
            {
                subject = "《基本存款账户信息》模板";
                fileName = "https://oss.mallcoo.cn/public/7faa2401-77df-42c7-a4d5-ed0d8234a84c.docx" + "?alias=" +
                    System.Web.HttpUtility.UrlEncode("基本存款账户信息.docx");
                sbContent.AppendFormat("{0}尊敬的商户：{1}", beginTrHtml, endTrHtml);
                sbContent.AppendFormat("&nbsp;&nbsp;{0}您正在进行聚合支付商户进件，现需对您的对公账号信息进行提报，“基本存款账户信息模板”请点击下方链接下载。{1}", beginTrHtml, endTrHtml);
                sbContent.AppendFormat("{0}基本存款账户信息填写说明：{1}", beginTrHtml, endTrHtml);
                sbContent.AppendFormat("{0}（1）请仔细阅读《基本存款账户信息》相关内容，如实填写您的对公账户信息包括账户名称、账户号码等相关材料，并加盖公章。{1}", beginTrHtml, endTrHtml);
                sbContent.AppendFormat("{0}（2）如您不清楚“基本存款账户编号”，您可以咨询您开户的银行获取。{1}", beginTrHtml, endTrHtml);
                sbContent.AppendFormat("{0}（3）填写完成后，请拍照上传，照片内容需清晰可见。{1}", beginTrHtml, endTrHtml);
                sbContent.AppendFormat("<span style=\"color: rgb(51, 51, 51); font-family: 黑体; font-size: 14px; font-variant-numeric: normal; font-variant-east-asian: normal; line-height: normal; background-color: rgb(255, 255, 255);\"><a href=\"" + fileName + "\" class=\"\" style=\"font-family: 黑体; font-size: 14px; font-variant-numeric: normal; font-variant-east-asian: normal; line-height: normal; white-space: normal; background-color: rgb(255, 255, 255); text-decoration-line: none !important;\">点击获取《基本存款账户信息》</a></span>");
            }
            else if (request.TemplateType == SendTemplateType.WxBusinessAuthLetter)
            {
                subject = "《业务办理授权函》模板";
                fileName = "https://oss.mallcoo.cn/public/77bfn93c-c410-4c13-96ac-ffb9bec2e04d.docx" + "?alias=" +
                System.Web.HttpUtility.UrlEncode("《业务办理授权函》模板.docx");
                sbContent.AppendFormat("{0}尊敬的商户：{1}", beginTrHtml, endTrHtml);
                sbContent.AppendFormat("&nbsp;&nbsp;{0}您正在进行微信电商收付通商户号申请，管理员非法人情况需填写业务授权函，请点击下方链接下载{1}", beginTrHtml, endTrHtml);
                sbContent.AppendFormat("{0}《业务办理授权函》，将信息填写完整后打印（不支持手写商户信息），并加盖公章。{1}", beginTrHtml, endTrHtml);
                sbContent.AppendFormat("<span style=\"color: rgb(51, 51, 51); font-family: 黑体; font-size: 14px; font-variant-numeric: normal; font-variant-east-asian: normal; line-height: normal; background-color: rgb(255, 255, 255);\"><a href=\"" + fileName + "\" class=\"\" style=\"font-family: 黑体; font-size: 14px; font-variant-numeric: normal; font-variant-east-asian: normal; line-height: normal; white-space: normal; background-color: rgb(255, 255, 255); text-decoration-line: none !important;\">点击获取《业务办理授权函》</a></span>");
            }
            else
            {
                return result;
            }

            try
            {
                var sendResult = Mc.Mail.Client.Std.MailService.Instance.SendMessageSync(new Mail.Client.Std.contract.MailSendRequest()
                {
                    To = request.Email,
                    Title = subject,
                    IsHtml = true,
                    SenderId = long.Parse(emailSenderId),
                    Content = sbContent.ToString(),
                });
                if (sendResult.Code == 1)
                {
                    result.Code = (int)ResponseCode.Success;
                    result.Message = ResponseCode.Success.Description();
                    result.Data = true;
                    return result;
                }
                else
                {
                    result.Code = (int)ResponseCode.Error;
                    result.Message = sendResult.Message;
                }
            }
            catch (Exception ex)
            {
                result.Code = (int)ResponseCode.Error;
                result.Message = "发送失败，请确认后重试";
            }
            return result;
        }

        #endregion

        #region 聚合增开进件
        /// <summary>
        /// 提交增开进件工单申请
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<SubmitAddtionalApplyResponse> SubmitAddtionalApply(SubmitAddtionalApplyRequest request)
        {
            SubmitAddtionalApplyResponse result = new SubmitAddtionalApplyResponse()
            {
                Code = (int)ResponseCode.InvalidParam,
                Message = string.Format(ResponseCode.InvalidParam.Description(), "增开进件工单"),
                Data = new SubmitAddtionalApplyModel()
                {
                    IsSuccess = false
                }
            };

            //验证身份
            if (!ValidateIdentity(out ResponseCode code))
            {
                result.Code = (int)code;
                result.Message = code.Description();
                return result;
            }
            //允许增开的进件状态
            var allowApplyStateList = new JdAVerifyState[] { JdAVerifyState.None, JdAVerifyState.WaitApply };
            try
            {
                //获取商户账号
                var shopAccount = await _shopPayAccountService.MallGetNormalShopAccountByShopId(Identity.ShopID);

                if (shopAccount == null || shopAccount.ID <= 0)
                {
                    result.Code = (int)ResponseCode.ShopPayAccountIsError;
                    result.Message = ResponseCode.ShopPayAccountIsError.Description();
                    return result;
                }
                if (request.AddtionalApplyChannels == null || request.AddtionalApplyChannels.Count < 1 || request.AddtionalApplyChannels.Count > 2)
                {
                    return result;
                }
                //获取进件信息
                var jdApplyInfo = await _shopApplyService.GetJdaInfoByAccountId(shopAccount.ID);
                if (jdApplyInfo == null || jdApplyInfo.ID <= 0)
                {
                    result.Code = (int)ResponseCode.ApplyMentInfoNotFound;
                    result.Message = ResponseCode.ApplyMentInfoNotFound.Description();
                    return result;
                }
                //主账号才可以增开进件
                if (jdApplyInfo.ApplyType.HasValue && jdApplyInfo.ApplyType == ShopApplyType.Relate)
                {
                    result.Code = (int)ResponseCode.RelateAccountIsNotAllowAddtionalOpen;
                    result.Message = ResponseCode.RelateAccountIsNotAllowAddtionalOpen.Description();
                    return result;
                }

                //获取进件工单
                var jdApplyOrder = await _shopApplyService.GetJdaOrderByAccountId(shopAccount.ID);

                //验证进件工单
                if (jdApplyOrder == null || jdApplyOrder.ID <= 0)
                {
                    result.Code = (int)ResponseCode.ApplyMentOrderNotFound;
                    result.Message = ResponseCode.ApplyMentOrderNotFound.Description();
                    return result;
                }
                ApplyChannelType applyChannel = ApplyChannelType.None;

                //判断增开渠道
                if (request.AddtionalApplyChannels.Contains(ApplyChannelType.JdaWhiteBill))
                {
                    applyChannel = ApplyChannelType.JdaWhiteBill;

                    if (jdApplyOrder.JdAMerchantState != MerchantState.PASS || (jdApplyOrder.HeLiQrVerifyState.HasValue && jdApplyOrder.HeLiQrVerifyState != JdAVerifyState.Pass))
                    {
                        result.Code = (int)ResponseCode.ApplyMentOrderStateIsApplying;
                        result.Message = ResponseCode.ApplyMentOrderStateIsApplying.Description();
                        return result;
                    }

                    if (!allowApplyStateList.Contains(jdApplyOrder.WhiteBillVerifyState))
                    {
                        result.Code = (int)ResponseCode.ApplyMentOrderStateIsError;
                        result.Message = ResponseCode.ApplyMentOrderStateIsError.Description();
                        return result;
                    }

                    //创建进件记录
                    ShopApplyRecord record = new ShopApplyRecord
                    {
                        MallId = shopAccount.MallId,
                        ShopAccountId = shopAccount.ID,
                        ShopId = shopAccount.ShopID,
                        ApplyMentStatus = ApplyMentStatus.Applying,
                        ShopShortName = jdApplyInfo.ShortName,
                        OrganizationType = (int)jdApplyInfo.CustomerType,
                        Name = shopAccount.ShopName,
                        AccountType = shopAccount.AccountType,
                        ChannelMerchantNum = jdApplyInfo.CustomerNum,
                        ChannelShopNum = jdApplyInfo.ShopNum,
                        ChannelSettleNum = jdApplyInfo.SettleNum,
                        ApplyChannel = ApplyChannelType.JdaWhiteBill,
                        ChannelMchId = jdApplyOrder.WhiteBillMchId ?? "",
                        UpdateTime = DateTime.Now,
                        UpdatorId = Identity.CMSUser.ID,
                        Updator = Identity.CMSUser.Name,
                        ID = $"{shopAccount.ID}_{(int)ApplyChannelType.JdaWhiteBill}"
                    };
                    await _shopPayAccountService.UpdateChannelApplyRecord(record);
                    //更改渠道验证状态
                    jdApplyOrder.WhiteBillVerifyState = JdAVerifyState.JdCommit;

                }
                else if (request.AddtionalApplyChannels.Contains(ApplyChannelType.JdaHeLiQrPay))
                {
                    if (jdApplyOrder.JdAMerchantState != MerchantState.PASS || jdApplyOrder.WhiteBillVerifyState != JdAVerifyState.Pass)
                    {
                        result.Code = (int)ResponseCode.ApplyMentOrderStateIsApplying;
                        result.Message = ResponseCode.ApplyMentOrderStateIsApplying.Description();
                        return result;
                    }
                    //添加校验
                    if (jdApplyOrder.HeLiQrVerifyState.HasValue && !allowApplyStateList.Contains(jdApplyOrder.HeLiQrVerifyState.Value))
                    {
                        result.Code = (int)ResponseCode.ApplyMentOrderStateIsError;
                        result.Message = ResponseCode.ApplyMentOrderStateIsError.Description();
                        return result;
                    }
                    applyChannel = ApplyChannelType.JdaHeLiQrPay;

                    //创建进件记录
                    ShopApplyRecord record = new ShopApplyRecord
                    {
                        MallId = shopAccount.MallId,
                        ShopAccountId = shopAccount.ID,
                        ShopId = shopAccount.ShopID,
                        ApplyMentStatus = ApplyMentStatus.Applying,
                        Name = shopAccount.ShopName,
                        AccountType = shopAccount.AccountType,
                        ChannelMerchantNum = jdApplyInfo.CustomerNum,
                        ChannelShopNum = jdApplyInfo.ShopNum,
                        ChannelSettleNum = jdApplyInfo.SettleNum,
                        ChannelMchId = "",
                        ShopShortName = jdApplyInfo.ShortName,
                        OrganizationType = (int)jdApplyInfo.CustomerType,
                        ApplyChannel = ApplyChannelType.JdaHeLiQrPay,
                        UpdateTime = DateTime.Now,
                        UpdatorId = Identity.CMSUser.ID,
                        Updator = Identity.CMSUser.Name,
                        ID = $"{shopAccount.ID}_{(int)ApplyChannelType.JdaHeLiQrPay}"
                    };
                    await _shopPayAccountService.UpdateChannelApplyRecord(record);
                    //更改渠道验证状态
                    jdApplyOrder.HeLiQrVerifyState = JdAVerifyState.JdCommit;
                }
                else
                {
                    return result;
                }
                jdApplyOrder.UpdateTime = DateTime.Now;
                jdApplyOrder.UpdateUserId = Identity.CMSUser.ID;
                jdApplyOrder.Updater = Identity.CMSUser.Name;
                jdApplyOrder.AddtionalApplyChannels = request.AddtionalApplyChannels;
                // 更新京东进件工单
                await _shopApplyService.EditJdaOrderAsync(jdApplyOrder);

                //生成增开任务
                AddtionalOpenApplyMentTask applyTask = new AddtionalOpenApplyMentTask
                {
                    Interval = 10,
                    NextExeTime = DateTime.Now.AddSeconds(5),
                    ApplyUserId = Identity.CMSUser.ID,
                    ApplyUserName = Identity.CMSUser.Name,
                    ShopId = Identity.ShopID,
                    ApplyChannel = applyChannel,
                    ShopAccountId = shopAccount.ID,
                    DataSource = request.DataSource
                };
                await _shopApplyService.InsertSubmitAddtionalApplyTask(applyTask);

                result.Code = (int)ResponseCode.Success;
                result.Message = "申请提交成功，请稍后查询进件进度";
                result.Data = new SubmitAddtionalApplyModel
                {
                    IsSuccess = true
                };
            }
            catch (Exception ex)
            {
                result.Code = (int)ResponseCode.Error;
                result.Message = ex.Message;
            }
            return result;
        }

        /// <summary>
        /// 调整增开渠道
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel<ShopApplyChannnelsSaveResponse>> SaveApplyChannels(ShopApplyChannnelsSaveRequest request)
        {
            ResponseModel<ShopApplyChannnelsSaveResponse> result = new ResponseModel<ShopApplyChannnelsSaveResponse>()
            {
                Code = (int)ResponseCode.InvalidParam,
                Message = string.Format(ResponseCode.InvalidParam.Description(), "保存进件渠道信息"),
                Data = new ShopApplyChannnelsSaveResponse()
                {
                    IsSuccess = false
                }
            };
            ShopApplyChannnelsSaveResponse saveResponse = new ShopApplyChannnelsSaveResponse()
            {
                IsSuccess = false
            };
            //验证参数
            if (request == null || request.ApplyCategories != ApplyCategories.JdAggregate || request.ApplyChannelList.Count <= 0)
            {
                return result;
            }
            //验证身份
            if (!ValidateIdentity(out ResponseCode code))
            {
                result.Code = (int)code;
                result.Message = code.Description();
                return result;
            }
            //获取商户账号
            var shopAccount = await _shopPayAccountService.MallGetNormalShopAccountByShopId(Identity.ShopID);
            if (shopAccount == null || shopAccount.ID <= 0)
            {
                result.Code = (int)ResponseCode.ShopPayAccountIsError;
                result.Message = ResponseCode.ShopPayAccountIsError.Description();
                return result;
            }

            //原有进件信息
            var applyMentsInfo = await _shopApplyService.GetJdaInfoByAccountId(shopAccount.ID);

            if (applyMentsInfo != null && applyMentsInfo.ID > 0)
            {
                applyMentsInfo.UpdatorId = Identity.CMSUser.ID;
                applyMentsInfo.Updator = Identity.CMSUser.Name;//创建人
                applyMentsInfo.UpdateTime = DateTime.Now;
                applyMentsInfo.ApplyChannelList = request.ApplyChannelList;
                var updateResult = await _shopApplyService.UpdateJdaApplyChannels(applyMentsInfo);
                saveResponse.IsSuccess = updateResult;
                result.Data = saveResponse;
                if (updateResult)
                {
                    result.Code = (int)ResponseCode.Success;
                    result.Message = ResponseCode.Success.Description();
                }

                return result;
            }
            else
            {
                applyMentsInfo = new JdaShopApplyMentsInfo();
                applyMentsInfo.Creator = Identity.CMSUser.Name;
                applyMentsInfo.CreateUserId = Identity.CMSUser.ID;//创建人
                applyMentsInfo.CreateTime = DateTime.Now;
                applyMentsInfo.ShopId = Identity.ShopID;
                applyMentsInfo.AccountId = shopAccount.ID;
                applyMentsInfo.MallId = Identity.MallID;
                applyMentsInfo.MerchantAccountType = MerchantAccountType.Shop;
                applyMentsInfo.ApplyChannelList = request.ApplyChannelList;
                await _shopApplyService.InsertJdaApplyMentInfo(applyMentsInfo);
                saveResponse.IsSuccess = applyMentsInfo.ID > 0;
                result.Data = saveResponse;
                if (saveResponse.IsSuccess)
                {
                    result.Code = (int)ResponseCode.Success;
                    result.Message = ResponseCode.Success.Description();
                }
                return result;
            }
        }

        #endregion

        #region 关联商户
        /// <summary>
        /// 查询进件已完结商户
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel<QueryFinishedMerchantResponse>> QueryFinishedMerchant(QueryFinishedMerchantRequest request)
        {
            ResponseModel<QueryFinishedMerchantResponse> result = new ResponseModel<QueryFinishedMerchantResponse>()
            {
                Code = (int)ResponseCode.InvalidParam,
                Message = string.Format(ResponseCode.InvalidParam.Description(), "获取进件成功商户信息"),
                Data = new QueryFinishedMerchantResponse()
                {
                    FinishedMerchantList = new List<FinishedMerchantDetailModel>()
                }
            };
            //验证参数
            if (request == null || request.ApplyCategories == ApplyCategories.None)
            {
                return result;
            }
            //验证身份
            if (!ValidateIdentity(out ResponseCode code))
            {
                result.Code = (int)code;
                result.Message = code.Description();
                return result;
            }
            //获取商户账号
            var shopAccount = await _shopPayAccountService.MallGetNormalShopAccountByShopId(Identity.ShopID);
            if (shopAccount == null || shopAccount.ID <= 0)
            {
                result.Code = (int)ResponseCode.ShopPayAccountIsError;
                result.Message = ResponseCode.ShopPayAccountIsError.Description();
                return result;
            }
            if (shopAccount.MallId <= 0 || shopAccount.MallId != Identity.MallID)
            {
                result.Code = (int)ResponseCode.ShopIsNotMatchMall;
                result.Message = ResponseCode.ShopIsNotMatchMall.Description();
                return result;
            }
            //获取商场进件已完成的商户
            var jdaApplyRecords = await _shopApplyService.GetJdaFinishedOrderByMallId(shopAccount.MallId, request.KeyName, request.PageSize, request.PageIndex);
            //商户名称
            string merchantName = string.Empty;
            jdaApplyRecords.ForEach(p =>
            {
                result.Data.FinishedMerchantList.Add(new FinishedMerchantDetailModel()
                {
                    MerchantName = p.MerchantName,
                    SAccountId = p.ShopAccountId,
                    ShortName = p.ShopName,
                    CustomerType = p.OrganizationType
                });
            });
            result.Code = (int)ResponseCode.Success;
            result.Message = ResponseCode.Success.Description();
            return result;
        }

        /// <summary>
        /// 提交关联商户工单申请
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<SubmitRelateOrderResponse> SubmitRelateApply(SubmitRelateOrderRequest request)
        {
            SubmitRelateOrderResponse result = new SubmitRelateOrderResponse()
            {

                Code = (int)ResponseCode.InvalidParam,
                Message = string.Format(ResponseCode.InvalidParam.Description(), "提交关联工单"),
                Data = new SubmitRelateApplyModel
                {
                    IsSuccess = false
                }
            };

            //验证身份
            if (!ValidateIdentity(out ResponseCode code))
            {
                result.Code = (int)code;
                result.Message = code.Description();
                return result;
            }
            try
            {
                //验证商户账号
                var shopAccount = await _shopPayAccountService.MallGetNormalShopAccountByShopId(Identity.ShopID);

                if (shopAccount == null || shopAccount.ID <= 0)
                {
                    result.Code = (int)ResponseCode.ShopPayAccountIsError;
                    result.Message = ResponseCode.ShopPayAccountIsError.Description();
                    return result;
                }
                //判断进件渠道
                if (request.ApplyCategories == ApplyCategories.JdAggregate)
                {
                    //获取进件信息
                    var jdApplyInfo = await _shopApplyService.GetJdaInfoByAccountId(shopAccount.ID);
                    if (jdApplyInfo == null || jdApplyInfo.ID <= 0)
                    {
                        result.Code = (int)ResponseCode.ApplyMentInfoNotFound;
                        result.Message = ResponseCode.ApplyMentInfoNotFound.Description();
                        return result;
                    }
                    if (jdApplyInfo.RelateMchId < 0 || jdApplyInfo.ApplyType != ShopApplyType.Relate)
                    {
                        result.Code = (int)ResponseCode.ApplyMentInfoIsError;
                        result.Message = ResponseCode.ApplyMentInfoIsError.Description();
                        return result;
                    }
                    var relateJdaApplymentInfo = await _shopApplyService.GetJdaInfoByAccountId(jdApplyInfo.RelateMchId);
                    if (relateJdaApplymentInfo == null || relateJdaApplymentInfo.ID <= 0)
                    {
                        result.Code = (int)ResponseCode.RelateShopInfoIsNotExist;
                        result.Message = ResponseCode.RelateShopInfoIsNotExist.Description();
                        return result;
                    }

                    //获取进件工单
                    var jdApplyOrder = await _shopApplyService.GetJdaOrderByAccountId(shopAccount.ID);
                    var out_request_no = "JDA_MallcooApply_" + shopAccount.ID + "_" + jdApplyInfo.ID;
                    MerchantState merchantState = MerchantState.JdCommit;

                    //验证进件工单
                    if (jdApplyOrder == null || jdApplyOrder.ID <= 0)
                    {
                        jdApplyOrder = new JdaShopApplyMentOrder
                        {
                            MallId = jdApplyInfo.MallId,
                            ShopAccountId = jdApplyInfo.AccountId,
                            ApplyMentOrderId = out_request_no,
                            AccountType = MerchantAccountType.Shop,
                            ApplyTime = DateTime.Now,
                            ApplyUserId = jdApplyInfo.UpdatorId,
                            ApplyUserName = jdApplyInfo.Updator,
                            CreateTime = DateTime.Now,
                            ChannelOrderId = relateJdaApplymentInfo.CustomerNum,
                            OrganizationType = relateJdaApplymentInfo.CustomerType,
                            ShopID = jdApplyInfo.ShopId,
                            ShopShortName = jdApplyInfo.ShortName,
                            ShopName = jdApplyInfo.ShopName,
                            UpdateTime = DateTime.Now,
                            JdAMerchantState = merchantState,
                            PlatformAccountID = 0,
                            ApplyType = ShopApplyType.Relate
                        };
                    }
                    else
                    {
                        var allowStateList = new MerchantState[] { MerchantState.NOTPASS, MerchantState.INIT };
                        if (!allowStateList.Contains(jdApplyOrder.JdAMerchantState))
                        {
                            result.Code = (int)ResponseCode.ApplyMentOrderStateIsApplying;
                            result.Message = ResponseCode.ApplyMentOrderStateIsApplying.Description();
                            return result;
                        }
                        //允许进件的验证状态
                        var allowVerifyStateList = new JdAVerifyState[] { JdAVerifyState.NotPass, JdAVerifyState.WaitApply, JdAVerifyState.Init, JdAVerifyState.None };
                        //进件工单
                        jdApplyOrder.JdAMerchantState = merchantState;
                        jdApplyOrder.UpdateTime = DateTime.Now;
                        jdApplyOrder.ApplyUserId = Identity.CMSUser.ID;
                        jdApplyOrder.ApplyUserName = Identity.CMSUser.Name;
                        jdApplyOrder.OrganizationType = relateJdaApplymentInfo.CustomerType;
                        jdApplyOrder.ChannelOrderId = relateJdaApplymentInfo.CustomerNum;
                        jdApplyOrder.ShopShortName = jdApplyInfo.ShortName;
                        jdApplyOrder.ShopName = jdApplyInfo.ShopName;
                        jdApplyOrder.PlatformAccountID = 0;
                        jdApplyOrder.ApplyType = ShopApplyType.Relate;
                    }
                    // 更新京东进件工单
                    await _shopApplyService.EditJdaOrderAsync(jdApplyOrder);

                    //生成创建任务
                    SubmitRelateApplyTask applyTask = new SubmitRelateApplyTask
                    {
                        Interval = 10,
                        NextExeTime = DateTime.Now.AddSeconds(5),
                        ApplyUserId = Identity.CMSUser.ID,
                        ApplyUserName = Identity.CMSUser.Name,
                        ShopId = Identity.ShopID,
                        Type = request.ApplyCategories,
                        ShopAccountId = shopAccount.ID,
                        DataSource = request.DataSource
                    };
                    await _shopApplyService.InsertRelateApplyTask(applyTask);
                    result.Code = (int)ResponseCode.Success;
                    result.Message = "申请提交成功，请稍后查询进件进度";
                    result.Data = new SubmitRelateApplyModel
                    {
                        IsSuccess = true
                    };
                }
            }
            catch (Exception ex)
            {
                result.Code = (int)ResponseCode.Error;
                result.Message = ex.Message;
            }
            return result;
        }
        #endregion

        #region 分账相关


        /// <summary>
        /// 绑定分账接收方
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel<BindShareReceiverResult>> BindShareProfitReceiver(BindShareReceiverRequest request)
        {
            ResponseModel<BindShareReceiverResult> result = new ResponseModel<BindShareReceiverResult>()
            {
                Code = (int)ResponseCode.InvalidParam,
                Message = string.Format(ResponseCode.InvalidParam.Description(), "绑定分账接收方"),
                Data = new BindShareReceiverResult()
                {
                    IsSuccess = false
                }
            };
            BindShareReceiverResult saveResponse = new BindShareReceiverResult()
            {
                IsSuccess = false
            };
            //验证参数
            if (request == null || (request.ApplyChannel != ApplyChannelType.WxBusinessCirclePay && request.ApplyChannel != ApplyChannelType.AllInSharing))
            {
                return result;
            }
            //验证身份
            if (!ValidateIdentity(out ResponseCode code))
            {
                result.Code = (int)code;
                result.Message = code.Description();
                return result;
            }
            //获取商户账号
            var shopAccount = await _shopPayAccountService.MallGetNormalShopAccountByShopId(Identity.ShopID);
            if (shopAccount == null || shopAccount.ID <= 0)
            {
                result.Code = (int)ResponseCode.ShopPayAccountIsError;
                result.Message = ResponseCode.ShopPayAccountIsError.Description();
                return result;
            }

            //绑定分账接收方
            var res = await Mc.PayCenter.Client.PayService.Instance.SubmitAddShareProfitReceiverAsync(new Protocol.ProfitShareRelationMaintainRequest
            {
                Body = string.IsNullOrEmpty(request.Body) ? request.Body : HttpUtility.UrlDecode(request.Body),
                ApplyChannel = request.ApplyChannel,
                MallId = Identity.MallID,
                Id = shopAccount.ID,
                Updator = Identity.CMSUser.Name,
                UpdatorId = Identity.CMSUser.ID
            });
            if (res != null && res.Code == 1)
            {
                result.Data.IsSuccess = true;
                result.Code = (int)ResponseCode.Success;
                result.Message = ResponseCode.Success.Description();
            }
            else
            {
                result.Code = (int)ResponseCode.Fail;
                result.Message = string.IsNullOrEmpty(res.Message) ? "绑定分账接收方失败" : res.Message;
            }
            return result;
        }



        #endregion

        #region 通用

        /// <summary>
        /// 验证身份
        /// </summary>
        /// <param name="code"></param>
        /// <returns></returns>
        public bool ValidateIdentity(out ResponseCode code)
        {
            code = ResponseCode.Success;
            //验证是否登录
            if (Identity == null || Identity.CMSUser == null)
            {
                code = ResponseCode.MallStewardIsNotLogin;
                return false;
            }
            if (Identity.CMSUser.IdentityType != Mc.MPUserIdentity.Enum.CMSUserType.ShopUser || Identity.ShopID <= 0)
            {
                code = ResponseCode.OnlyAllowShopUse;
                return false;
            }
            return true;
        }

        #endregion


        #region 验证商场支付渠道配置是否启用

        /// <summary>
        /// 验证是否显示进件类别
        /// </summary>
        /// <param name="mallPayChannelConfigs"></param>
        /// <param name="channel"></param>
        /// <returns></returns>
        private bool CheckShowApplyCategories(ApplyCategories applyCategories, List<ShopMallPayChannelConfig> mallPayChannelConfigs, List<PlatformAccount> pAccounts)
        {
            switch (applyCategories)
            {
                case ApplyCategories.WxBusiness:

                    if (pAccounts != null && pAccounts.Count > 0)
                    {
                        //电商收付通
                        var wxbPlatformAccount = pAccounts.Where(p => p.BusinessType == ApplyCategories.WxBusiness || !p.BusinessType.HasValue).FirstOrDefault();
                        return wxbPlatformAccount != null && mallPayChannelConfigs.Any(x => x.ApplyCategories == applyCategories);
                    }
                    return false;

                case ApplyCategories.WxBusinessCircle:

                    if (pAccounts != null && pAccounts.Count > 0)
                    {
                        //微信电商收付通
                        var wxbCirclePlatformAccount = pAccounts.Where(p => p.BusinessType == ApplyCategories.WxBusinessCircle).FirstOrDefault();
                        return wxbCirclePlatformAccount != null && mallPayChannelConfigs.Any(x => x.ApplyCategories == applyCategories);
                    }
                    return false;
                case ApplyCategories.JdAggregate:
                    return mallPayChannelConfigs.Any(x => x.ApplyCategories == ApplyCategories.JdAggregate);
                case ApplyCategories.AllInSharing:
                    //if (pAccounts != null && pAccounts.Count > 0)
                    //{
                    //    //通联支付
                    //    var allInPlatformAccount = pAccounts.Where(p => p.BusinessType == ApplyCategories.AllInSharing).FirstOrDefault();
                    //    return allInPlatformAccount != null && mallPayChannelConfigs.Any(x => x.ApplyCategories == applyCategories);
                    //}
                    return mallPayChannelConfigs.Any(x => x.ApplyCategories == applyCategories);
                default:
                    return false;
            }
        }

        /// <summary>
        /// 校验进件必需配置
        /// </summary>
        /// <param name="applyCategories"></param>
        /// <param name="mallPayChannelConfigs"></param>
        /// <param name="pAccounts"></param>
        /// <returns></returns>
        private ResponseCode CheckApplyCategoriesRequiredConfig(ApplyCategories applyCategories, List<ShopMallPayChannelConfig> mallPayChannelConfigs, List<PlatformAccount> pAccounts)
        {
            bool isOpen = mallPayChannelConfigs.Any(x => x.ApplyCategories == applyCategories);
            switch (applyCategories)
            {
                case ApplyCategories.WxBusiness:
                    //商场尚未开通进件功能，请联系项目服务人员
                    if (isOpen && (pAccounts == null || pAccounts.Count <= 0 || !pAccounts.Any(p => p.BusinessType == ApplyCategories.WxBusiness || !p.BusinessType.HasValue)))
                    {
                        return ResponseCode.MallIsNotOpenApplyMent;
                    }

                    return ResponseCode.Success;
                default:
                    return ResponseCode.Success;
            }
        }
        #endregion



        /// <summary>
        /// 获取进件主体类型
        /// </summary>
        /// <returns></returns>
        private List<CommonDicInfo> GetOrgInfoList(List<int> allowOrgTypeIds)
        {
            List<CommonDicInfo> orgTypeLsit = new List<CommonDicInfo>();
            var applyOrgTypeDict = ApplyOrgTypeConst.applyOrgTypDict;
            if (applyOrgTypeDict != null)
            {
                foreach (var dict in applyOrgTypeDict)
                {
                    ApplyOrgTypEntityConst constInfo = dict.Value;
                    orgTypeLsit.Add(new CommonDicInfo()
                    {
                        Id = (int)dict.Key,
                        Name = constInfo.Name,
                        Desc = constInfo.Desc,
                        IsSupport = allowOrgTypeIds != null && allowOrgTypeIds.Count > 0 && allowOrgTypeIds.Contains(dict.Key)
                    });
                }
            }
            return orgTypeLsit;
        }
    }
}
