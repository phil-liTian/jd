using Mc.PayCenter.Enum;
using Mc.PayCenter.MP.Filters;
using Mc.PayCenter.MP.Models;
using Mc.PayCenter.Protocol;
using Mc.PayCenter.Service;
using Mc.PayCenter.Service.Fund;
using Mc.PayCenter.Service.PayAccountConfig;
using Mc.PayCenter.Util;
using Microsoft.AspNetCore.Mvc;

namespace Mc.PayCenter.MP.Controllers.Api
{
    /// <summary>
    /// 资金管理相关
    /// </summary>
    [AllowCrossSiteJsonApi]
    [CheckPermissionWebApi(PayCenterPermissionList.FundWithdraw)]
    public class FundApiController : BasicApiController
    {

        static FundService _service = GlobalAppContext.ServiceProvider.GetRequiredService<FundService>();
        /// <summary>
        /// 商户支付账号
        /// </summary>
        private ShopPayAccountService _shopPayAccountService = GlobalAppContext.ServiceProvider.GetRequiredService<ShopPayAccountService>();
        /// <summary>
        /// 电商平台账号Service
        /// </summary>
        static PlatformAccountService _platformService = GlobalAppContext.ServiceProvider.GetRequiredService<PlatformAccountService>();

        /// <summary>
        /// 渠道账号信息查询
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<PayResponse<ChannelAccountInfoResult>> ChannelAccountInfoQuery(ChannelAccountInfoRequest request)
        {

            PayResponse<ChannelAccountInfoResult> result = new PayResponse<ChannelAccountInfoResult>();

            //验证参数
            if (request == null)
            {
                result.Code = (int)ResponseCode.ParameterError;
                result.Message = ResponseCode.OnlyAllowShopUse.Description();
                return result;
            }

            //验证
            var verifyResult = await IsVerify();

            if (verifyResult == ResponseCode.Success)
            {
                request.MallId = Identity.MallID;
                request.ShopId = Identity.ShopID;
                return await Mc.PayCenter.Client.PayService.Instance.ChannelAccountInfoQueryAsync(request);
            }
            else
            {
                result.Code = (int)verifyResult;
                result.Message = verifyResult.Description();
            }
            return result;
        }

        /// <summary>
        /// 创建电商账单导出任务
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<PayResponse<bool>> CreateBillExportTask(BillExportRequest request)
        {

            PayResponse<bool> result = new PayResponse<bool>()
            {
                Data = false
            };
            //验证参数
            if (request == null)
            {
                result.Code = (int)ResponseCode.ParameterError;
                result.Message = ResponseCode.OnlyAllowShopUse.Description();
                return result;
            }

            //验证
            var verifyResult = await IsVerify();

            if (verifyResult == ResponseCode.Success)
            {
                request.MallId = Identity.MallID;
                request.ShopId = Identity.ShopID;
                request.ApplyUserId = Identity.CMSUser.ID;
                request.ApplyUserName = Identity.CMSUser.RealName;
                request.ApplyAccount = Identity.CMSUser.Name;
                request.MallName = Identity.MallName;
                request.ShopName = Identity.ShopName;
                request.Channel = request.Channel == (int)PayChannel.None ? (int)PayChannel.WxPayNew : request.Channel;
                return await Mc.PayCenter.Client.PayService.Instance.CreateBillExportTaskAsync(request);
            }
            else
            {
                result.Code = (int)verifyResult;
                result.Message = verifyResult.Description();
            }
            return result;
        }

        /// <summary>
        /// 电商账单获取记录
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<PayResponse<BillAcquireRecordResult>> GetBillAcquireRecord(BillRecordRequest request)
        {
            PayResponse<BillAcquireRecordResult> result = new PayResponse<BillAcquireRecordResult>()
            {
                Data = new BillAcquireRecordResult()
            };

            //验证参数
            if (request == null)
            {
                result.Code = (int)ResponseCode.ParameterError;
                result.Message = ResponseCode.OnlyAllowShopUse.Description();
                return result;
            }

            //验证
            var verifyResult = await IsVerify();

            if (verifyResult == ResponseCode.Success)
            {
                request.MallId = Identity.MallID;
                request.ShopId = Identity.ShopID;
                request.Channel = request.Channel == (int)PayChannel.None ? (int)PayChannel.WxPayNew : request.Channel;
                //准备需要添加资金提现相关人员
                return await Mc.PayCenter.Client.PayService.Instance.GetBillAcquireRecordAsync(request);
            }
            else
            {
                result.Code = (int)verifyResult;
                result.Message = verifyResult.Description();
            }
            return result;
        }

        /// <summary>
        /// 查询商户收支详情
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<PayResponse<FundReceiptExpenseQueryResult>> GetShopFundReceiptExpense(FundReceiptExpenseQueryRequest request)
        {
            PayResponse<FundReceiptExpenseQueryResult> result = new PayResponse<FundReceiptExpenseQueryResult>()
            {
                Data = new FundReceiptExpenseQueryResult()
            };

            //验证参数
            if (request == null)
            {
                result.Code = (int)ResponseCode.ParameterError;
                result.Message = ResponseCode.OnlyAllowShopUse.Description();
                return result;
            }
            //验证
            var verifyResult = await IsVerify();

            if (verifyResult == ResponseCode.Success)
            {
                request.MallId = Identity.MallID;
                request.ShopId = Identity.ShopID;
                //查询商户收支详情
                return await Mc.PayCenter.Client.PayService.Instance.FundReceiptExpenseQueryAsync(request);
            }
            else
            {
                result.Code = (int)verifyResult;
                result.Message = verifyResult.Description();
            }
            return result;
        }


        /// <summary>
        /// 查询商户收款详情--分账业务
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<PayResponse<ShopPaymentDetailResult>> QueryShopPaymentDetail(ShopPaymentDetailRequest request)
        {
            PayResponse<ShopPaymentDetailResult> result = new PayResponse<ShopPaymentDetailResult>()
            {
                Data = new ShopPaymentDetailResult()
            };

            //验证参数
            if (request == null || request.Channel== (int)PayChannel.None)
            {
                result.Code = (int)ResponseCode.ParameterError;
                result.Message = ResponseCode.OnlyAllowShopUse.Description();
                return result;
            }
            //验证
            var verifyResult = await IsVerify();

            if (verifyResult == ResponseCode.Success)
            {
                request.MallId = Identity.MallID;
                request.ShopId = Identity.ShopID;
                //查询商户收支详情
                return await Mc.PayCenter.Client.PayService.Instance.GetShopPaymentDetailAsync(request);
            }
            else
            {
                result.Code = (int)verifyResult;
                result.Message = verifyResult.Description();
            }
            return result;
        }




        /// <summary>
        /// 获取商户进件账户
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<PayResponse<FundApplyAccountModel>> QueryShopApplyAccounts()
        {

            PayResponse<FundApplyAccountModel> result = new PayResponse<FundApplyAccountModel>()
            {
                Code = (int)ResponseCode.Success,
                Message = ResponseCode.Success.Description(),
                Data = new FundApplyAccountModel()
            };

            //验证
            var verifyResult = await IsVerify();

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

            var dataModel = new FundApplyAccountModel
            {
                AccountId = shopAccount.ID,
                MallId = shopAccount.MallId,
                ShopId = shopAccount.ShopID,
                ShopStatus = shopAccount.ShopStatus,
                ApplyAccounts = new List<FundApplyAccountDetail>()
            };

            //获取商户进件记录
            var applyRecords = await _shopPayAccountService.GetApplyRecordByAccountId(shopAccount.ID);

            //获取电商平台账号组
            var platformAccounts = await _platformService.GetPlatformAccountsByMallId(shopAccount.MallId);

            //电商收付通账号
            FundApplyAccountDetail wxChannelAccount = new FundApplyAccountDetail
            {
                IsExistApplySuccess = false,
                ApplyMentStatus = ApplyMentStatus.WaitApply,
                Channel = (int)PayChannel.WxPayNew
            };

            var wxbPlatformAccount = platformAccounts.Where(p => p.BusinessType == ApplyCategories.WxBusiness || !p.BusinessType.HasValue).FirstOrDefault();
            if (wxbPlatformAccount != null && wxbPlatformAccount.ID > 0)
            {
                var wxApplyRecord = applyRecords.Where(p => p.ApplyChannel == ApplyChannelType.WxPayNew).FirstOrDefault();
                if (wxApplyRecord != null)
                {
                    wxChannelAccount.ApplyMentStatus = wxApplyRecord.ApplyMentStatus;
                    if (wxApplyRecord.ApplyMentStatus == ApplyMentStatus.ApplyFinished)
                    {
                        wxChannelAccount.IsExistApplySuccess = true;
                    }
                }
            }
            dataModel.ApplyAccounts.Add(wxChannelAccount);

            //商圈收付通
            FundApplyAccountDetail wxCircleChannelAccount = new FundApplyAccountDetail
            {
                IsExistApplySuccess = false,
                ApplyMentStatus = ApplyMentStatus.WaitApply,
                Channel = (int)PayChannel.WxBusinessCirclePay
            };

            var wxbCirclelatformAccount = platformAccounts.Where(p => p.BusinessType.HasValue &&p.BusinessType == ApplyCategories.WxBusinessCircle).FirstOrDefault();
            if (wxbCirclelatformAccount != null && wxbCirclelatformAccount.ID > 0)
            {
                var wxCircleApplyRecord = applyRecords.Where(p => p.ApplyChannel == ApplyChannelType.WxBusinessCirclePay).FirstOrDefault();
                if (wxCircleApplyRecord != null)
                {
                    wxCircleChannelAccount.ApplyMentStatus = wxCircleApplyRecord.ApplyMentStatus;
                    if (wxCircleApplyRecord.ApplyMentStatus == ApplyMentStatus.ApplyFinished)
                    {
                        wxCircleChannelAccount.IsExistApplySuccess = true;
                    }
                }
            }
            dataModel.ApplyAccounts.Add(wxCircleChannelAccount);

            //聚合账号
            FundApplyAccountDetail jdChannelAccount = new FundApplyAccountDetail
            {
                IsExistApplySuccess = false,
                Channel = (int)PayChannel.JdAggregate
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
            if (jdChannelAccount.ApplyMentStatus == ApplyMentStatus.ApplyFinished)
            {
                jdChannelAccount.IsExistApplySuccess = true;
            }
            dataModel.ApplyAccounts.Add(jdChannelAccount);


            //通联支付账号
            FundApplyAccountDetail allInAccount = new FundApplyAccountDetail
            {
                IsExistApplySuccess = false,
                ApplyMentStatus = ApplyMentStatus.WaitApply,
                Channel = (int)PayChannel.AllInSharing
            };

            var allInlatformAccount = platformAccounts.Where(p => p.BusinessType == ApplyCategories.AllInSharing || !p.BusinessType.HasValue).FirstOrDefault();
            if (allInlatformAccount != null && allInlatformAccount.ID > 0)
            {
                var allInRecord = applyRecords.Where(p => p.ApplyChannel == ApplyChannelType.AllInSharing).FirstOrDefault();
                if (allInRecord != null)
                {
                    allInAccount.ApplyMentStatus = allInRecord.ApplyMentStatus;
                    if (allInAccount.ApplyMentStatus == ApplyMentStatus.ApplyFinished)
                    {
                        allInAccount.IsExistApplySuccess = true;
                        dataModel.ApplyAccounts.Add(allInAccount);
                    }
                }
            }

            result.Data = dataModel;
            return result;
        }


        /// <summary>
        /// 验证
        /// </summary>
        /// <returns></returns>
        public async Task<ResponseCode> IsVerify()
        {
            ResponseCode code = ResponseCode.Success;

            //验证是否登录
            if (Identity == null || Identity.CMSUser == null)
            {
                return ResponseCode.MallStewardIsNotLogin;
            }
            if (Identity.CMSUser.IdentityType != Mc.MPUserIdentity.Enum.CMSUserType.ShopUser || Identity.ShopID <= 0)
            {
                return ResponseCode.OnlyAllowShopUse;
            }
            //根据商户ID获取商场支付账号
            var shopAccount = await _service.QueryMallShopAccountByShopId(Identity.ShopID);

            if (shopAccount == null || shopAccount.ID <= 0)
            {
                return ResponseCode.ShopPayAccountIsNotExist;
            }
            if (shopAccount.MallId <= 0 || shopAccount.MallId != Identity.MallID)
            {
                return ResponseCode.MallIdError;
            }
            return code;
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
    }
}