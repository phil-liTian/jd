using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.PayAccountConfig;
using Mc.PayCenter.Enum;
using Mc.PayCenter.Enum.ShopPayAccount;
using Mc.PayCenter.MP.Filters;
using Mc.PayCenter.MP.Models;
using Mc.PayCenter.Service.WxBusiness;
using Mc.PayCenter.Util;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Bson.Serialization;
using Newtonsoft.Json;
using System.Web;

namespace Mc.PayCenter.MP.Controllers.Api
{
    [CheckPermissionWebApi(PayCenterPermissionList.AccountApplyment)]
    public class MallWxBusinessApiController : BasicApiController
    {

        static MallWxBusinessService _service = GlobalAppContext.ServiceProvider.GetRequiredService<MallWxBusinessService>();


        /// <summary>
        /// 获取商户进件信息
        /// </summary>
        /// <returns></returns>
        public async Task<MallShopApplyMnetInfoResponse> MallShopApplyMentInfo()
        {
            try
            {
                //验证身份
                if (!ValidateIdentity(out ResponseCode code))
                {
                    return new MallShopApplyMnetInfoResponse { Code = (int)code, Message = code.Description() };
                }

                //根据商户ID获取商场账号
                var shopAccount = await _service.MallGetNormalShopAccountByShopId(Identity.ShopID);

                if (shopAccount == null || shopAccount.ID <= 0)
                {
                    return new MallShopApplyMnetInfoResponse { Code = (int)ResponseCode.ShopAccountIsNotExist, Message = ResponseCode.ShopAccountIsNotExist.Description() };
                }

                MallShopApplyMnetInfoResponse result = new MallShopApplyMnetInfoResponse()
                {
                    Code = (int)ResponseCode.Success,
                    Message = ResponseCode.Success.Description(),
                    Data = new MallShopApplyMnetInfoModel()
                };

                var model = new MallShopApplyMnetInfoModel();

                string linkUrl = Util.WebConfig.Site_CClient + "shopping/" + Identity.MallID + "/product/list?shopID=" + Identity.ShopID;

                List<int> allowOrgTypeIds = new List<int>();
                //获取商场支付渠道配置
                var wxPayNewMallConfig = await _service.GetEnabledConfigByMallIdAndCategories(Identity.MallID, ApplyCategories.WxBusiness);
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
                //进件信息
                var applyMentInfo = await _service.GetApplyMentInfoById(shopAccount.ID);
                if (applyMentInfo == null || applyMentInfo.ID <= 0)
                {
                    model.ApplyOrgInfoList = orgInfoList;
                    model.StoreUrl = linkUrl;
                    model.StoreName = Identity.ShopName;
                    model.AccountId = shopAccount.ID;
                    model.ShopId = shopAccount.ShopID;
                    model.ApplyMentChannel = ApplyMentChannel.WeiXin;
                    model.ApplyMentStatus = ApplyMentStatus.WaitApply;
                    model.WxMerchantState = MerchantState.None;
                    model.ShopName = Identity.ShopName;
                    result.Data = model;

                    return result;
                }
                //实体转换
                var applyMentDto = applyMentInfo.ConvertDto();
                applyMentDto.ApplyOrgInfoList = orgInfoList;

                string recordId = $"{shopAccount.ID}_{(int)ApplyChannelType.WxPayNew}";
                //微信进件记录
                var wxApplyRecord = await _service.GetApplyRecordById(recordId);
                applyMentDto.ApplyMentChannel = ApplyMentChannel.WeiXin;
                applyMentDto.ApplyMentStatus = wxApplyRecord!=null? wxApplyRecord.ApplyMentStatus: ApplyMentStatus.WaitApply;
                applyMentDto.WxMerchantState = MerchantState.None;
                applyMentDto.ShopName = Identity.ShopName;
                applyMentDto.StoreUrl = string.IsNullOrEmpty(applyMentInfo.StoreUrl) ? "" : applyMentInfo.StoreUrl;
                applyMentDto.StoreName = string.IsNullOrEmpty(applyMentInfo.StoreName) ? "" : applyMentInfo.StoreName;

                //获取进件工单
                var applyOrder = await _service.GetApplyMentOrderById(shopAccount.ID);
                if (applyOrder != null)
                {
                    applyMentDto.WxMerchantState = applyOrder.WxMerchantState;
                    applyMentDto.ResonDesc = applyOrder.RejectReason;
                    List<ApplyMentOrderAuditDetail> auditResult = new List<ApplyMentOrderAuditDetail>();
                    ApplyMentOrderAuditDetail auditDetail;
                    if (applyOrder.WxMerchantState == MerchantState.Rejected)
                    {
                        //进件状态
                        var orderStateInfo = await _service.GetApplyMentOrderState(applyOrder.ApplyMentOrderId);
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
                        var orderStateInfo = await _service.GetApplyMentOrderState(applyOrder.ApplyMentOrderId);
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
                result.Data = applyMentDto;
                return result;
            }
            catch (Exception ex)
            {
                return new MallShopApplyMnetInfoResponse { Code = (int)ResponseCode.Error, Message = ex.Message };
            }
        }
        /// <summary>
        /// 保存进件信息
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<SaveMallApplyMentInfoResponse> DoSaveMallShopApplyMentInfo(SaveMallApplyMentInfoRequest request)
        {
            try
            {
                ShopApplyMentsInfo applyMentsInfo;
                string formData = string.Empty;
                //验证参数
                if (request == null || string.IsNullOrEmpty(request.FormData))
                {
                    return new SaveMallApplyMentInfoResponse { Code = (int)ResponseCode.InvalidParam, Message = string.Format(ResponseCode.InvalidParam.Description(), "保存进件信息") };
                }

                if (!string.IsNullOrEmpty(request.FormData))
                {
                    formData = HttpUtility.UrlDecode(request.FormData);
                    //进件信息转换
                    applyMentsInfo = JsonConvert.DeserializeObject<ShopApplyMentsInfo>(formData);
                    if (applyMentsInfo == null)
                    {
                        return new SaveMallApplyMentInfoResponse { Code = (int)ResponseCode.InvalidParam, Message = string.Format(ResponseCode.InvalidParam.Description(), "保存进件信息") };
                    }
                }
                else
                {
                    return new SaveMallApplyMentInfoResponse { Code = (int)ResponseCode.InvalidParam, Message = string.Format(ResponseCode.InvalidParam.Description(), "保存进件信息") };
                }

                //验证身份
                if (!ValidateIdentity(out ResponseCode code))
                {
                    return new SaveMallApplyMentInfoResponse { Code = (int)code, Message = code.Description() };
                }

                //根据商户ID获取商场账号
                var shopAccount = await _service.MallGetNormalShopAccountByShopId(Identity.ShopID);

                if (shopAccount == null || shopAccount.ID <= 0)
                {
                    return new SaveMallApplyMentInfoResponse { Code = (int)ResponseCode.ShopAccountIsNotExist, Message = ResponseCode.ShopAccountIsNotExist.Description() };
                }

                //获取进件工单
                var applyOrder = await _service.GetApplyMentOrderById(shopAccount.ID);
                if (applyOrder != null && applyOrder.WxMerchantState != MerchantState.Rejected && applyOrder.WxMerchantState != MerchantState.Frozen && applyOrder.WxMerchantState != MerchantState.Finish
                    && applyOrder.WxMerchantState!= MerchantState.Canceled)
                {
                    return new SaveMallApplyMentInfoResponse { Code = (int)ResponseCode.ApplyMentOrderStateIsApplying, Message = ResponseCode.ApplyMentOrderStateIsApplying.Description() };
                }
                SaveMallApplyMentInfoResponse result = new SaveMallApplyMentInfoResponse()
                {
                    Code = (int)ResponseCode.Success,
                    Message = ResponseCode.Success.Description()
                };

                //原有进件信息
                var originalApplyMentInfo = await _service.GetApplyMentInfoById(shopAccount.ID);

                Dictionary<string, Object> applyMentInfoList = JsonConvert.DeserializeObject<Dictionary<string, Object>>(formData);

                List<string> changeKeys = applyMentInfoList.Keys.ToList();

                applyMentsInfo.IdHolderType = ContactType.LegalPerson;

                if (originalApplyMentInfo != null && originalApplyMentInfo.ID > 0)
                {
                    applyMentsInfo.ID = originalApplyMentInfo.ID;
                    applyMentsInfo.UpdatorId = Identity.CMSUser.UpdatorID;
                    applyMentsInfo.Updator = Identity.CMSUser.Name;//创建人
                    applyMentsInfo.UpdateTime = DateTime.Now;
                    applyMentsInfo.ShopId = Identity.ShopID;

                    var updateResult = await _service.SaveApplyMentInfo(applyMentsInfo, changeKeys);

                    if (updateResult)
                    {
                        result.Data = new SaveMallApplyMentInfoModel
                        {
                            ID = originalApplyMentInfo.ID
                        };
                    }
                    return result;
                }
                else
                {
                    applyMentsInfo.Creator = Identity.CMSUser.Creator;
                    applyMentsInfo.CreateUserId = Identity.CMSUser.CreatorID;//创建人
                    applyMentsInfo.CreateTime = DateTime.Now;
                    applyMentsInfo.ShopId = Identity.ShopID;
                    applyMentsInfo.AccountId = shopAccount.ID;
                    applyMentsInfo.MallId = Identity.MallID;
                    applyMentsInfo.NeedAccountInfo = true;
                    applyMentsInfo.ApplyMentChannel = ApplyMentChannel.WeiXin;
                    applyMentsInfo.AccountType = MerchantAccountType.Shop;

                    await _service.InsertApplyMentInfo(applyMentsInfo);
                    result.Data = new SaveMallApplyMentInfoModel
                    {
                        ID = applyMentsInfo.ID
                    };
                    return result;
                }
            }
            catch (Exception ex)
            {
                return new SaveMallApplyMentInfoResponse { Code = (int)ResponseCode.Error, Message = ex.Message };
            }
        }

        /// <summary>
        /// 获取商户账户验证信息
        /// </summary>
        /// <returns></returns>
        public async Task<MallShopVerifyInfoResponse> MallShopVerifyInfo()
        {
            try
            {
                //验证身份
                if (!ValidateIdentity(out ResponseCode code))
                {
                    return new MallShopVerifyInfoResponse { Code = (int)code, Message = code.Description() };
                }
                //根据商户ID获取商场账号
                var shopAccount = await _service.MallGetNormalShopAccountByShopId(Identity.ShopID);

                if (shopAccount == null || shopAccount.ID <= 0)
                {
                    return new MallShopVerifyInfoResponse { Code = (int)ResponseCode.ShopAccountIsNotExist, Message = ResponseCode.ShopAccountIsNotExist.Description() };
                }

                //获取进件工单
                var applyOrder = await _service.GetApplyMentOrderById(shopAccount.ID);
                if (applyOrder == null)
                {
                    return new MallShopVerifyInfoResponse { Code = (int)ResponseCode.ApplyMentOrderNotFound, Message = ResponseCode.ApplyMentOrderNotFound.Description() };
                }
                //验证状态
                if (applyOrder.WxMerchantState != MerchantState.AccountNeedVerify)
                {
                    return new MallShopVerifyInfoResponse { Code = (int)ResponseCode.ApplyMentOrderStateIsError, Message = ResponseCode.ApplyMentOrderStateIsError.Description() };
                }

                //进件信息
                var applyMentInfo = await _service.GetApplyMentInfoById(shopAccount.ID);
                if (applyMentInfo == null || applyMentInfo.ID <= 0)
                {
                    return new MallShopVerifyInfoResponse { Code = (int)ResponseCode.ApplyMentInfoNotFound, Message = ResponseCode.ApplyMentInfoNotFound.Description() };
                }
                MallShopVerifyInfoResponse result = new MallShopVerifyInfoResponse()
                {
                    Code = (int)ResponseCode.Success,
                    Message = ResponseCode.Success.Description(),
                    Data = new MallShopVerifyInfoModel()
                };

                //进件状态
                var orderStateInfo = await _service.GetApplyMentOrderState(applyOrder.ApplyMentOrderId);

                if (orderStateInfo.ApplymentState == MerchantState.AccountNeedVerify && orderStateInfo.VerifyResult != null)
                {
                    var model = new MallShopVerifyInfoModel();

                    model.LegalPerson = string.IsNullOrEmpty(applyMentInfo.LegalPerson) ? "" : applyMentInfo.LegalPerson;
                    model.MerchantName = string.IsNullOrEmpty(applyMentInfo.MerchantName) ? "" : applyMentInfo.MerchantName;

                    var verifyResult = orderStateInfo.VerifyResult;
                    if (applyMentInfo.AccountBank == BankType.OtherBank)
                    {
                        if (applyMentInfo.BankInfoType == BankInfoType.BankBranchId)
                        {
                            model.BankName = applyMentInfo.BankBranchId;
                        }
                        else
                        {
                            model.BankName = applyMentInfo.BankName;
                        }
                    }
                    else
                    {
                        model.BankName = applyMentInfo.AccountBank.Description();
                    }
                    string accountNumber = applyMentInfo.AccountNumber;
                    string showNumber = string.Empty;
                    if (!string.IsNullOrEmpty(accountNumber) && accountNumber.Length > 4)
                    {
                        showNumber = "****" + accountNumber.Substring(accountNumber.Length - 4, 4);
                    }
                    model.AccountNo = showNumber;
                    model.AccountName = applyMentInfo.AccountName;

                    model.QrUrl = string.IsNullOrEmpty(verifyResult.LegalValidationUrl) ? "" : verifyResult.LegalValidationUrl;
                    if (orderStateInfo.IsNeedEditVerify.HasValue && orderStateInfo.IsNeedEditVerify == false)
                    {
                        model.VerifyExpireTime = orderStateInfo.VerifyExpireTime == DateTime.MinValue ? "" : orderStateInfo.VerifyExpireTime.ToString("yyyy-MM-dd HH:mm:ss");
                    }
                    else
                    {
                        model.VerifyExpireTime = "";
                    }

                    long money = 0;
                    if (long.TryParse(verifyResult.PayAmount, out money) && money > 0)
                    {
                        model.PayAmount = Convert.ToDecimal(money * 0.01);
                    }
                    model.Remark = verifyResult.Remark;

                    model.City = verifyResult.City;
                    model.Deadline = verifyResult.Deadline;
                    model.DestinationAccountBank = verifyResult.DestinationAccountBank;
                    model.DestinationAccountName = verifyResult.DestinationAccountName;
                    model.DestinationAccountNumber = verifyResult.DestinationAccountNumber;
                    result.Data = model;
                }

                return result;
            }
            catch (Exception ex)
            {

                return new MallShopVerifyInfoResponse { Code = (int)ResponseCode.Error, Message = ex.Message };
            }



        }


        /// <summary>
        /// 获取商户进价签约信息
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<MallShopSignInfoResponse> MallShopSignInfo()
        {
            try
            {
                //验证身份
                if (!ValidateIdentity(out ResponseCode code))
                {
                    return new MallShopSignInfoResponse { Code = (int)code, Message = code.Description() };
                }
                //根据商户ID获取商场账号
                var shopAccount = await _service.MallGetNormalShopAccountByShopId(Identity.ShopID);

                if (shopAccount == null || shopAccount.ID <= 0)
                {
                    return new MallShopSignInfoResponse { Code = (int)ResponseCode.ShopAccountIsNotExist, Message = ResponseCode.ShopAccountIsNotExist.Description() };
                }


                MallShopSignInfoResponse result = new MallShopSignInfoResponse()
                {
                    Code = (int)ResponseCode.Success,
                    Message = ResponseCode.Success.Description(),
                    Data = new MallShopSignInfoModel()
                };
                //获取进件工单
                var applyOrder = await _service.GetApplyMentOrderById(shopAccount.ID);
                if (applyOrder == null)
                {
                    return new MallShopSignInfoResponse { Code = (int)ResponseCode.ApplyMentOrderNotFound, Message = ResponseCode.ApplyMentOrderNotFound.Description() };
                }

                if (applyOrder.WxMerchantState == MerchantState.Finish)
                {
                    return new MallShopSignInfoResponse { Code = (int)ResponseCode.ShopIsSigned, Message = ResponseCode.ShopIsSigned.Description() };
                }
                else
                {
                    if (applyOrder.WxMerchantState != MerchantState.NeedSign)
                    {
                        return new MallShopSignInfoResponse { Code = (int)ResponseCode.ApplyMentOrderStateIsError, Message = ResponseCode.ApplyMentOrderStateIsError.Description() };
                    }
                }
                //进件信息
                var applyMentInfo = await _service.GetApplyMentInfoById(shopAccount.ID);
                if (applyMentInfo == null || applyMentInfo.ID <= 0)
                {
                    return new MallShopSignInfoResponse { Code = (int)ResponseCode.ApplyMentInfoNotFound, Message = ResponseCode.ApplyMentInfoNotFound.Description() };
                }
                //进件状态
                var orderStateInfo = await _service.GetApplyMentOrderState(applyOrder.ApplyMentOrderId);
                string signUrl = orderStateInfo.SignResult != null ? orderStateInfo.SignResult.SignUrl : "";


                var dataModel = new MallShopSignInfoModel
                {
                    AccountId = shopAccount.ID,
                    ContactName = applyMentInfo.ContactName,
                    MerchantName = applyMentInfo.MerchantName,
                    OrganizationType = applyMentInfo.OrganizationType,
                    WxMerchantState = applyOrder.WxMerchantState,
                    SignUrl = signUrl
                };
                result.Data = dataModel;
                return result;
            }
            catch (Exception ex)
            {
                return new MallShopSignInfoResponse { Code = (int)ResponseCode.Error, Message = ex.Message };
            }
        }

        /// <summary>
        /// 上传图片获取WxMediaId
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<UploadImgGetWxMediaIdResponse> UploadImgGetWxMediaId(MallMediaIdUploadRequest request)
        {
            try
            {
                //验证参数
                if (request == null || string.IsNullOrEmpty(request.ImgUrl))
                {
                    return new UploadImgGetWxMediaIdResponse { Code = (int)ResponseCode.InvalidParam, Message = string.Format(ResponseCode.InvalidParam.Description(), "上传图片") };
                }
                //验证身份
                if (!ValidateIdentity(out ResponseCode code))
                {
                    return new UploadImgGetWxMediaIdResponse { Code = (int)code, Message = code.Description() };
                }

                //根据商户ID获取商场账号
                var shopAccount = await _service.MallGetNormalShopAccountByShopId(Identity.ShopID);

                if (shopAccount == null || shopAccount.ID <= 0)
                {
                    return new UploadImgGetWxMediaIdResponse { Code = (int)ResponseCode.ShopAccountIsNotExist, Message = ResponseCode.ShopAccountIsNotExist.Description() };
                }
                UploadImgGetWxMediaIdResponse result = new UploadImgGetWxMediaIdResponse()
                {
                    Code = (int)ResponseCode.Success,
                    Message = ResponseCode.Success.Description(),
                    Data = new UploadImgGetWxMediaIdModel()
                };
                //获取微信WediaId
                var res = await Mc.PayCenter.Client.PayService.Instance.WxMediaUploadAsync(new Protocol.MediaUploadRequest
                {

                    ImgUrl = request.ImgUrl,
                    MallId = Identity.MallID,
                    ShopAccountId = shopAccount.ID
                });

                if (res != null && res.Data != null && !string.IsNullOrEmpty(res.Data.MediaId))
                {
                    var model = new UploadImgGetWxMediaIdModel();
                    model.MediaId = res.Data.MediaId;
                    result.Data = model;
                }
                else
                {
                    return new UploadImgGetWxMediaIdResponse { Code = (int)ResponseCode.ShopPayAccountIsNotExist, Message = ResponseCode.ShopPayAccountIsNotExist.Description() };

                }
                return result;
            }
            catch (Exception ex)
            {
                return new UploadImgGetWxMediaIdResponse { Code = (int)ResponseCode.Error, Message = ex.Message };
            }
        }

        /// <summary>
        /// 申请进件工单
        /// </summary>
        /// <returns></returns>
        public async Task<CreateMallApplyMentOrderResponse> SubmitMallApplyMentOrder()
        {
            try
            {
                //验证身份
                if (!ValidateIdentity(out ResponseCode code))
                {
                    return new CreateMallApplyMentOrderResponse { Code = (int)code, Message = code.Description() };
                }

                //根据商户ID获取商场账号
                var shopAccount = await _service.MallGetNormalShopAccountByShopId(Identity.ShopID);

                if (shopAccount == null || shopAccount.ID <= 0)
                {
                    return new CreateMallApplyMentOrderResponse { Code = (int)ResponseCode.ShopAccountIsNotExist, Message = ResponseCode.ShopAccountIsNotExist.Description() };
                }

                //进件信息
                var applyMentInfo = await _service.GetApplyMentInfoById(shopAccount.ID);
                if (applyMentInfo == null || applyMentInfo.ID <= 0)
                {
                    return new CreateMallApplyMentOrderResponse { Code = (int)ResponseCode.ApplyMentInfoNotFound, Message = ResponseCode.ApplyMentInfoNotFound.Description() };
                }

                CreateMallApplyMentOrderResponse result = new CreateMallApplyMentOrderResponse()
                {
                    Code = (int)ResponseCode.Success,
                    Message = ResponseCode.Success.Description(),
                    Data = new CreateMallApplyMentOrderModel
                    {
                        IsApplySuccess = false
                    }
                };
                //申请进件
                var res = await Mc.PayCenter.Client.PayService.Instance.SumitWxApplyMentAsync(new Protocol.ApplyMentOrderRequest
                {
                    MchId = shopAccount.ID,
                    ApplyUserId = Identity.CMSUser.CreatorID,
                    ApplyUserName = Identity.CMSUser.Name,
                });

                if (res != null && res.Code == 1 && res.Data != null && !string.IsNullOrEmpty(res.Data.ChannelOrderId))
                {
                    CreateMallApplyMentOrderModel model = new CreateMallApplyMentOrderModel();
                    model.ApplyMentOrderId = res.Data.ApplyMentOrderId;
                    model.ChannelOrderId = res.Data.ChannelOrderId;
                    model.IsApplySuccess = true;
                    result.Data = model;

                    return result;
                }
                else
                {
                    return new CreateMallApplyMentOrderResponse { Code = (int)ResponseCode.Fail, Message = string.IsNullOrEmpty(res.Message) ? "进件失败" : res.Message };
                }
            }
            catch (Exception ex)
            {

                return new CreateMallApplyMentOrderResponse { Code = (int)ResponseCode.Error, Message = ex.Message };
            }


        }

        /// <summary>
        /// 修改结算信息
        /// </summary>
        /// <returns></returns>
        public async Task<ModifySettlementInfoResponse> ModifySettlementInfo()
        {
            try
            {
                //验证身份
                if (!ValidateIdentity(out ResponseCode code))
                {
                    return new ModifySettlementInfoResponse { Code = (int)code, Message = code.Description() };
                }
                //根据商户ID获取商场账号
                var shopAccount = await _service.MallGetNormalShopAccountByShopId(Identity.ShopID);

                if (shopAccount == null || shopAccount.ID <= 0)
                {
                    return new ModifySettlementInfoResponse { Code = (int)ResponseCode.ShopAccountIsNotExist, Message = ResponseCode.ShopAccountIsNotExist.Description() };
                }

                //进件工单
                var applyMentOrder = await _service.GetApplyMentOrderById(shopAccount.ID);
                if (applyMentOrder == null || applyMentOrder.WxMerchantState != MerchantState.Finish)
                {
                    return new ModifySettlementInfoResponse { Code = (int)ResponseCode.ApplyMentOrderStateIsError, Message = ResponseCode.ApplyMentOrderStateIsError.Description() };
                }
                //进件信息
                var applyMentInfo = await _service.GetApplyMentInfoById(shopAccount.ID);
                if (applyMentInfo == null || applyMentInfo.ID <= 0)
                {
                    return new ModifySettlementInfoResponse { Code = (int)ResponseCode.ApplyMentInfoNotFound, Message = ResponseCode.ApplyMentInfoNotFound.Description() };
                }

                ModifySettlementInfoResponse result = new ModifySettlementInfoResponse()
                {
                    Code = (int)ResponseCode.Success,
                    Message = ResponseCode.Success.Description(),
                    Data = new ModifySettlementInfoModel
                    {
                        IsApplySuccess = false
                    }
                };
                //申请进件
                var res = await Mc.PayCenter.Client.PayService.Instance.ModifySettlementInfoAsync(new Protocol.ModifySettleMentRequest
                {
                    ShopAccountId = shopAccount.ID,
                    MallId = shopAccount.MallId,
                    AccountType = shopAccount.AccountType,
                    account_bank = applyMentInfo.AccountBank,
                    account_number = applyMentInfo.AccountNumber,
                    account_type = applyMentInfo.BankAccountType,
                    bank_address_code = applyMentInfo.BankAddressCode,
                    BankInfoType = applyMentInfo.BankInfoType,
                    sub_mchid = applyMentOrder.MchId,
                    bank_branch_id = applyMentInfo.BankBranchId,
                    bank_name = applyMentInfo.BankName
                });

                if (res != null && res.Code == 1 && res.Data != null && res.Data.IsModifySuccess == true)
                {
                    ModifySettlementInfoModel model = new ModifySettlementInfoModel();
                    model.IsApplySuccess = true;
                    model.AuditDetai = "申请成功";
                    result.Data = model;
                    return result;
                }
                else
                {
                    return new ModifySettlementInfoResponse { Code = (int)ResponseCode.Fail, Message = string.IsNullOrEmpty(res.Message) ? "修改结算信息失败" : res.Message };
                }
            }
            catch (Exception ex)
            {

                return new ModifySettlementInfoResponse { Code = (int)ResponseCode.Error, Message = ex.Message };
            }


        }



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