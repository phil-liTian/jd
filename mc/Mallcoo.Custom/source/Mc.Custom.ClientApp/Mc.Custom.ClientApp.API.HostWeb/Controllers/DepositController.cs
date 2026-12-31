using MallCoo.CustomApi.M.ContractModel.DTO.Base;
using Mc.ClientUser.Service.ContractModel;
using Mc.Content.Service.Code;
using Mc.Coupon.API.ContractModel.DTO.V1.QueryCoupon;
using Mc.CouponCenter.Enum;
using Mc.Custom.ClientApp.API.HostCore.Controllers;
using Mc.Custom.ClientApp.API.HostCore.Filter;
using Mc.Custom.ClientApp.API.HostCore.Util;
using Mc.Custom.ClientApp.Service;
using Mc.Custom.ClientApp.Service.ContractModel;
using Mc.Custom.ClientApp.Service.ContractModel.Deposit;
using Mc.Custom.Entity.Deposit;

using Mc.MallCardHelper;
using Mc.OpenPlatform.ClientApp.Code;
using Mc.PayCenter.Protocol;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.Custom.ClientApp.API.HostWeb.Controllers
{
    public class DepositController : BaseApiController
    {
        private DepositService depositService => new DepositService();

        #region 储值卡 配置
        [HttpPost]
        public async Task<DepositConfigResponse> GetDepositConfig(DepositRequest request)
        {
            var res = await depositService.GetDepositConfig(request);
            return res;
        }
        #endregion

        #region 储值卡 充值列表
        [HttpPost]
        [CheckUserToken]
        public async Task<DepositPayListResponse> GetPayList(DepositPayRequest request)
        {
            request.UID = UID;
            var res = await depositService.GetPayList(request);
            return res;
        }

        [HttpPost]
        [CheckUserToken]
        public async Task<DepositStoredListResponse> GetStoredList(DepositStoredListRequest request)
        {
            request.UID = UID;
            request.starttime = "20170401";
            request.endtime = DateTime.Now.ToString("yyyyMMdd");
            var res = await depositService.GetStoredList(request);
            return res;
        }

        [HttpPost]
        [CheckUserToken]
        public async Task<Service.ContractModel.ResponseModel<bool>> GetDepsitPayOrderResult(DepositPayRequest request)
        {
            request.UID = UID;
            var res = await depositService.GetDepsitPayOrderResult(request);
            return res;
        }


        [HttpPost]
        [CheckUserToken]
        public async Task<Service.ContractModel.ResponseModel<int>> GetDepositPayOrderDetail(DepositPayRequest request)
        {
            request.UID = UID;
            var res = await depositService.GetDepositPayOrderDetail(request);
            return res;
        }

        #endregion
        #region 储值卡 消费列表
        [HttpPost]
        [CheckUserToken]
        public async Task<DepositExpenseListResponse> GetExpenseList(DepositRequest request)
        {
            request.UID = UID;
            var res = await depositService.GetExpenseList(request);
            return res;
        }
        #endregion

        #region 储值卡 开卡/修改 信息
        [HttpPost]
        [CheckUserToken]
        public async Task<DepositMemberInfoResponse> GetMemberInfo(DepositRequest request)
        {
            request.UID = UID;
            var res = await depositService.GetMemberInfo(request);
            return res;
        }
        [HttpPost]
        [CheckUserToken]
        public async Task<DepositMemberInfoResponse> SubmitCardInfo(DepositRequest request)
        {
            request.UID = UID;
            var res = await depositService.SubmitCardInfo(request);
            return res;
        }
        #endregion

        #region 储值卡 会员信息
        [HttpPost]
        [CheckUserToken]
        public async Task<DepositUserInfoResponse> GetDepositInfo(DepositRequest request)
        {
            request.UID = UID;
            var res = await depositService.GetDepositInfo(request);
            return res;
        }

        [HttpPost]
        public async Task<Service.ContractModel.ResponseModel<string>> GetVipSaleQRcode(DepositRequest request)
        {
            var res = await depositService.GetVipSaleQRcode(request);
            return res;
        }
        [HttpPost]
        public async Task<Service.ContractModel.ResponseModel<decimal>> GetDepositAomunt(DepositRequest request)
        {
            var res = await depositService.GetDepositAomunt(request);
            return res;
        }
        [HttpPost]
        public async Task<Mc.Custom.ClientApp.Service.ContractModel.ResponseModel<string>> ShortMessageAcquisition(DepositRequest request)
        {
            var res = await depositService.ShortMessageAcquisition(request);
            return res;
        }
        [HttpPost]
        [CheckUserToken]
        public async Task<Service.ContractModel.ResponseModel<string>> PaymentPasswordChange(DepositRequest request)
        {
            request.UID = UID;
            var res = await depositService.PaymentPasswordChange(request);
            return res;
        }
        #endregion

        #region 储值卡 充值
        [HttpPost]
        [CheckUserToken]
        public async Task<Mc.Custom.ClientApp.Service.ContractModel.ResponseModel<DepositPayModel>> DepositRecharge(DepositRequest request)
        {
            request.UID = UID;
            var res = await depositService.DepositRecharge(request);
            return res;
        }
        [HttpPost]
        [CheckUserToken]
        public async Task<Mc.Custom.ClientApp.Service.ContractModel.ResponseModel<DepositPayModel>> DepositRechargeV2(DepositRequest request)
        {
            request.UID = UID;
            var res = await depositService.DepositRechargeV2(request);
            return res;
        }

        /// <summary>
        /// 支付中心支付成功回调
        /// </summary>
        /// <param name="notify"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<Raven.Rpc.IContractModel.ResponseModel<int>> PayDepositOrderNotifyByPayCenter(AppPayNotify notify)
        {
            Raven.Rpc.IContractModel.ResponseModel<int> result = new Raven.Rpc.IContractModel.ResponseModel<int>() { Code = 1 };
            if (notify == null)
            {
                result.Code = 0;
                result.Message = "参数异常";
                return result;
            }
            return await depositService.PayDepositOrderNotify(notify);
        }
        /// <summary>
        /// 支付中心退款成功回调
        /// </summary>
        /// <param name="notify"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<Raven.Rpc.IContractModel.ResponseModel<int>> RefundCallBackNotifyByPayCenter(AppRefundNotify notify)
        {
            Raven.Rpc.IContractModel.ResponseModel<int> result = new Raven.Rpc.IContractModel.ResponseModel<int>() { Code = 1 };
            if (notify == null)
            {
                result.Code = 0;
                result.Message = "参数异常";
                return result;
            }
            return await depositService.RefundCallBackNotifyByPayCenter(notify);
        }
        /// <summary>
        /// 礼品卡校验 
        /// </summary>
        /// <param name="notify"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<Service.ContractModel.ResponseModel<decimal>> GiftCardVerification(DepositRequest request)
        {
            request.UID = UID;
            var res = await depositService.GiftCardVerification(request);
            return res;
        }


        #endregion

        #region 注册流程 开通 储值卡(供小程序)
        [HttpPost]
        [CheckUserToken]
        public async Task<DepositMemberInfoResponse> CreateDepositMember(DepositRequest request)
        {
            request.UID = UID;
            var res = await depositService.CreateDepositMemberForMini(request);
            return res;

        }

        #endregion

        #region 电子券相关接口
        [HttpPost]
        [CheckUserToken]
        //根据会员号查询账户名下所有电子券
        public async Task<DepositCouponResponse> GetElectronicCouponses(DepositCouponRequest request)
        {
            request.UID = UID;
            var res = await depositService.GetElectronicCouponses(request);
            return res;

        }
        [HttpPost]
        [CheckUserToken]
        //提供线上电子券核销码生成
        public async Task<DepositCouponSaleIDResponse> GetElectronicCouponseQRCode(DepositCouponRequest request)
        {
            request.UID = UID;
            var res = await depositService.GetElectronicCouponseQRCode(request);
            return res;

        }

        [HttpPost]
        [CheckUserToken]
        //电子券赠送
        public async Task<DepositCouponResponse> ElectronicCouponseGive(DepositCouponRequest request)
        {
            request.UID = UID;
            var res = await depositService.ElectronicCouponseGive(request);
            return res;

        }

        [HttpPost]
        [CheckUserToken]
        //扫码领券
        public async Task<DepositCouponResponse> ScanCodeCollectLectronicCouponse(DepositCouponRequest request)
        {
            request.UID = UID;
            var res = await depositService.ScanCodeCollectLectronicCouponse(request);
            return res;

        }

        #endregion

        #region 红包相关接口
        [HttpPost]
        [CheckUserToken]
        //（发红包）
        public async Task<Mc.Custom.ClientApp.Service.ContractModel.ResponseModel<string>> HandOutRedEnvelope(DepositRedEnvelopeRequest request)
        {
            request.UID = UID;
            var res = await depositService.HandOutRedEnvelope(request);
            return res;

        }

        [HttpPost]
        [CheckUserToken]
        // 红包充值
        public async Task<Mc.Custom.ClientApp.Service.ContractModel.ResponseModel<DepositPayModel>> RedEnvelopeRecharge(DepositRedEnvelopeRequest request)
        {
            request.UID = UID;
            var res = await depositService.RedEnvelopeRecharge(request);
            return res;

        }

        [HttpPost]
        [CheckUserToken]
        //(领红包）
        public async Task<DepositRedEnvelopeResponse> ReceiveRedEnvelope(DepositRedEnvelopeRequest request)
        {
            request.UID = UID;
            var res = await depositService.ReceiveRedEnvelope(request);
            return res;

        }

        [HttpPost]
        [CheckUserToken]
        //(领商场红包）
        public async Task<DepositRedEnvelopeResponse> ReceiveRedEnvelopeByMall(DepositRedEnvelopeByMallRequest request)
        {
            request.UID = UID;
            var res = await depositService.ReceiveRedEnvelopeByMall(request);
            return res;

        }

        [HttpPost]
        // （红包退款） 外部通知mallcoo 对当前红包所在支付单，进行退款
        public async Task<Service.ContractModel.ResponseModel<string>> RedEnvelopeRechargeRefundForOpen(DepositRedEnvelopeRequest request)
        {
            var res = await depositService.DepositRedEnvelopeRechargeRefundForOpen(request);
            return res;

        }

        //[HttpPost]
        //[CheckUserToken]
        ////（查询红包状态）
        //public async Task<DepositRedEnvelopeResponse> GetRedEnvelopeStatus(DepositRedEnvelopeRequest request)
        //{
        //    request.UID = UID;
        //    var res = await depositService.GetRedEnvelopeStatus(request);
        //    return res;

        //}

        /// <summary>
        /// 支付中心支付成功回调
        /// </summary>
        /// <param name="notify"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<Raven.Rpc.IContractModel.ResponseModel<int>> PayDepositRedEnvelopeOrderNotifyByPayCenter(AppPayNotify notify)
        {
            Raven.Rpc.IContractModel.ResponseModel<int> result = new Raven.Rpc.IContractModel.ResponseModel<int>() { Code = 1 };
            if (notify == null)
            {
                result.Code = 0;
                result.Message = "参数异常";
                return result;
            }
            return await depositService.PayDepositRedEnvelopeOrderNotifyByPayCenter(notify);
        }
        /// <summary>
        /// 支付中心退款成功回调
        /// </summary>
        /// <param name="notify"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<Raven.Rpc.IContractModel.ResponseModel<int>> RedEnvelopeRefundCallBackNotifyByPayCenter(AppRefundNotify notify)
        {
            Raven.Rpc.IContractModel.ResponseModel<int> result = new Raven.Rpc.IContractModel.ResponseModel<int>() { Code = 1 };
            if (notify == null)
            {
                result.Code = 0;
                result.Message = "参数异常";
                return result;
            }
            return await depositService.RedEnvelopeRefundCallBackNotifyByPayCenter(notify);
        }







        #endregion

        #region 定时周期任务
        /// <summary>
        /// 订单管理定时任务
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<Mc.Custom.ClientApp.Service.ContractModel.ResponseModel> RedEnvelopePayOrderManagerJob()
        {
            await depositService.RedEnvelopePayOrderManagerJob();
            return new Mc.Custom.ClientApp.Service.ContractModel.ResponseModel();
        }
        #endregion

        #region 储值卡核销
        /// <summary>
        /// 获取会员在商户下的券
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<BaseResponse<List<GetMyCouponListModel>>> GetMyCoupons(GetMyCouponsRequest request)
        {
            var result = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.GetMyCouponListAsync(new Coupon.API.ContractModel.DTO.V1.QueryCoupon.GetMyCouponListParam
            {
                MallID = request.Mallid,
                UserID = UID,
                SearchType = 2,
                Verification = VerificationType.ShopVerification,
                PageSize = 200,
                JoinShopIDList = new System.Collections.Generic.List<long> { request.ShopID },
                PlatformTypeList = new System.Collections.Generic.List<CouponCenter.Enum.PlatformType> { CouponCenter.Enum.PlatformType.Mallcoo }
            });
            if (result.Code == Coupon.API.ClientCode.APIClientCode.Success)
            {
                var models = result.Data.Where(d => d.UseState == UseCouponState.Normal && (d.Type == CardVoucherType.DiscountCoupon || d.Type == CardVoucherType.Vouchers)).ToList();
                return new BaseResponse<List<GetMyCouponListModel>> { Data = models };

            }
            else
                return new BaseResponse<List<GetMyCouponListModel>> { Code = (int)result.Code, Message = result.Message };

        }
        [HttpPost]
        [CheckUserToken]
        public async Task<BaseResponse<Mc.Mall.Service.ContractModel.ShopInfoModel>> GetShop(CouponOrderRequest request)
        {
            var shopResult = await Mc.Mall.Client.APIClient.GetInstance.GetShopInfoAsync(new Mall.Service.ContractModel.GetShopInfoRequest
            {
                MallID = request.Mallid,
                ShopID = request.ShopID
            });
            if (shopResult.Code == 1)
                return new BaseResponse<Mc.Mall.Service.ContractModel.ShopInfoModel> { Code = ClientCode.Success.GetValue(), Data = shopResult.Data };
            return new BaseResponse<Mc.Mall.Service.ContractModel.ShopInfoModel>();
        }
        [HttpPost]
        [CheckUserToken]
        public async Task<BaseResponse<CouponOrderModel>> GetOrder(CouponOrderRequest request)
        {
            var result = await depositService.GetOrder(request.ID);
            var model = Mc.Util.ModelConverter.ConvertObject<DepositCouponOrder, CouponOrderModel>(result);
            return new BaseResponse<CouponOrderModel> { Data = model };
        }
        [HttpPost]
        [CheckUserToken]
        public async Task<BasePageResponse<CouponOrderModel>> GetOrderPageList(CouponOrderRequest request)
        {
            var tuple = await depositService.GetOrderPageList(request);
            var models = Mc.Util.ModelConverter.ConvertObject<List<DepositCouponOrder>, List<CouponOrderModel>>(tuple.Item1);
            var isLastPage = false;
            var count = (int)tuple.Item2;
            var pages = count % request.PageSize == 0 ? count / request.PageSize : count / request.PageSize + 1;
            if (request.PageIndex == pages)
                isLastPage = true;
            return new BasePageResponse<CouponOrderModel> { Data = models, Count = count, IsLastPage = isLastPage };
        }
        /// <summary>
        /// 储值卡核销接口
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<BaseResponse<long>> Order(CouponOrderRequest request)
        {
            //TODO:1、扣款接口
            var logs = new List<OrderRecordLog>();
            var userRes = await ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(new UserGetRequest { MallID = request.Mallid, UID = UID });
            var cardRes = await ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new MallCardGetRequest
            {
                MallID = request.Mallid,
                UserID = UID
            });
            if (cardRes.Code != 1)
                return new BaseResponse<long> { Code = cardRes.Code, Message = cardRes.Message };
            logs.Add(new OrderRecordLog { Updator = userRes.Data.UserName, Operation = $"外部编号：{cardRes.Data.RefID},会员卡号：{cardRes.Data.CardNo}", UpdateTime = DateTime.Now });
            string orderNo = $"1903{DateTime.Now.ToString("yyyyMMddHHmmssfff")}{new Random().Next(100000, 1000000).ToString()}";
            var vipCode = await depositService.GetVipSaleQRcode(new DepositRequest { MallID = request.Mallid, CardNo = cardRes.Data.CardNo });
            if (vipCode.Code != 1)
                return new BaseResponse<long> { Code = vipCode.Code, Message = vipCode.Message };
            Dictionary<string, string> dic = new Dictionary<string, string>();
            dic.Add("serialno", orderNo);
            dic.Add("vipcode", vipCode.Data);
            dic.Add("password", request.Pwd);
            dic.Add("storecode", request.ShopID.ToString());
            dic.Add("verificationamount", (request.Amount - request.DiscountAmount).ToString());
            dic.Add("verificationdate", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
            dic.Add("verificationsource", "01");
            dic.Add("remark", "储值卡核销");

            var couponOrder = new DepositCouponOrder
            {
                UID = UID,
                MallID = request.Mallid,
                Amount = request.Amount,
                PayAmount = request.PayAmount,
                DiscountAmount = request.DiscountAmount,
                CouponID = request.CouponID,
                CouponName = request.CouponName,
                CouponRuleNo = request.CouponRuleNo,
                CreateTime = DateTime.Now,
            };
            couponOrder.Mobile = userRes.Data.Mobile;
            couponOrder.CardNo = cardRes.Data.CardNo;
            couponOrder.OrderNo = orderNo;
            couponOrder.ShopName = request.ShopName;
            couponOrder.ShopID = request.ShopID;

            var res = await MallCardOutSideHelper.AnyMallCardAsync(new MVip.Contract.Param.AnyParam { Method = "CardVerification", MallID = request.Mallid, Args = new List<string> { dic.ToJson() } });

            // 核销接口超时
            if (res.Code == -1)
            {
                logs.Add(new OrderRecordLog { Updator = userRes.Data.UserName, Operation = $"调用3rd的CardVerification调用超时", UpdateTime = DateTime.Now });
                // 查询是否核销成功
                var record = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
                {
                    MallID = request.Mallid,
                    Method = "GetRechargeRecord",
                    Args = new List<string> { orderNo }
                })).ConfigureAwait(false);
                if (record.Code != 1)
                {
                    logs.Add(new OrderRecordLog { Updator = userRes.Data.UserName, Operation = $"储值卡核销接口调用超时且查询交易记录失败：{record.Code}-{record.Message}", UpdateTime = DateTime.Now });
                    couponOrder.OrderStatus = DepositCouponOrderStatus.VerificationFail; //核销失败
                    couponOrder.Logs = logs;
                    await depositService.Order(couponOrder);
                    return new BaseResponse<long> { Code = res.Code, Message = res.Message };
                }
                logs.Add(new OrderRecordLog { Updator = userRes.Data.UserName, Operation = $"储值卡核销接口调用超时、查询交易记录成功", UpdateTime = DateTime.Now });
                couponOrder.OrderStatus = DepositCouponOrderStatus.VerificationSuccess; //核销成功

            }
            else if (res.Code != -1 && res.Code != 1)
            {
                logs.Add(new OrderRecordLog { Updator = userRes.Data.UserName, Operation = $"储值卡核销接口调用失败：{res.Code}-{res.Message}", UpdateTime = DateTime.Now });
                couponOrder.OrderStatus = DepositCouponOrderStatus.VerificationFail; //核销失败
                couponOrder.Logs = logs;
                await depositService.Order(couponOrder);
                return new BaseResponse<long> { Code = res.Code, Message = res.Message };
            }
            if (res.Code == 1)
            {
                logs.Add(new OrderRecordLog { Updator = userRes.Data.UserName, Operation = $"储值卡核销接口CardVerification调用成功", UpdateTime = DateTime.Now });
                couponOrder.OrderStatus = DepositCouponOrderStatus.VerificationSuccess; //核销成功
            }

            //if (res.Code != 1)
            //{
            //    logs.Add(new OrderRecordLog { Updator = userRes.Data.UserName, Operation = $"调用3rd的CardVerification失败", UpdateTime = DateTime.Now });
            //    couponOrder.Logs = logs;
            //    await depositService.Order(couponOrder);
            //    return new BaseResponse<long> { Code = res.Code, Message = res.Message };
            //}
            //logs.Add(new OrderRecordLog { Updator = userRes.Data.UserName, Operation = $"调用3rd的CardVerification成功",UpdateTime=DateTime.Now });


            var shopResult = await Mc.Mall.Client.APIClient.GetInstance.GetShopInfoAsync(new Mall.Service.ContractModel.GetShopInfoRequest
            {
                MallID = request.Mallid,
                ShopID = request.ShopID
            });
            if (shopResult.Code == 1)
                couponOrder.ShopLogo = shopResult.Data.Logo;
            if (!string.IsNullOrEmpty(request.VCode))
            {
                //TODO:2、券核销接口
                couponOrder.CreateTime = DateTime.Now;
                var mall = await ClientUser.Service.Client.APIClient.GetInstance.GetMallAsync(new MallGetRequest { ID = request.Mallid });
                var useCouponParam = new Coupon.API.ContractModel.DTO.V1.OperatingCoupon.UseCouponParam();
                useCouponParam.MallID = request.Mallid;
                useCouponParam.MallName = mall.Data.Name;
                useCouponParam.UseShopID = request.ShopID;
                useCouponParam.UseShopName = request.ShopName;
                useCouponParam.ChangeChannel = CouponChangeChannelV2.ParkDepositUse;
                useCouponParam.ChangePlatform = CouponChangePlatformV2.Web;
                useCouponParam.UseInfoList = new List<Coupon.API.ContractModel.DTO.V1.OperatingCoupon.UseCoupon_Input>();
                useCouponParam.UseInfoList.Add(new Coupon.API.ContractModel.DTO.V1.OperatingCoupon.UseCoupon_Input { VCode = request.VCode });
                useCouponParam.OrderNo = orderNo;
                useCouponParam.OperatorID = UID;
                useCouponParam.OperatorName = userRes.Data.NickName;
                var resUse = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.Use(useCouponParam);
                if (resUse.Code == Coupon.API.ClientCode.APIClientCode.Success)
                {
                    var firstE = resUse.Data.UseInfoList.FirstOrDefault();
                    if (firstE.Code != Coupon.API.ClientCode.APIClientCode.Success)
                    {
                        couponOrder.OrderStatus = DepositCouponOrderStatus.Fail;
                        couponOrder.CouponUse = new CouponUse { APICode = firstE.Code.GetValue(), Msg = firstE.CodeMsg };
                        logs.Add(new OrderRecordLog { Updator = userRes.Data.UserName, Operation = $"VCode:{request.VCode},券核销失败：{firstE.CodeMsg}", UpdateTime = DateTime.Now });

                        couponOrder.Logs = logs;
                        await depositService.Order(couponOrder);
                        return new BaseResponse<long> { Code = 0, Message = $"券核销失败：{firstE.CodeMsg}" };

                    }
                    else
                    {
                        couponOrder.OrderStatus = DepositCouponOrderStatus.Success;
                        logs.Add(new OrderRecordLog { Updator = userRes.Data.UserName, Operation = $"VCode:{request.VCode},券核销成功", UpdateTime = DateTime.Now });
                    }
                }
                else
                {
                    couponOrder.CouponUse = new CouponUse { APICode = resUse.Code.GetValue(), Msg = resUse.Message };
                    couponOrder.OrderStatus = DepositCouponOrderStatus.Fail;
                    logs.Add(new OrderRecordLog { Updator = userRes.Data.UserName, Operation = $"VCode:{request.VCode},券核销失败：{resUse.Message}", UpdateTime = DateTime.Now });

                    couponOrder.Logs = logs;
                    await depositService.Order(couponOrder);
                    return new BaseResponse<long> { Code = 0, Message = $"券核销失败：{resUse.Message}" };

                }
                //TODO：3、保存下单
                couponOrder.Logs = logs;
                await depositService.Order(couponOrder);
            }
            else
            {
                logs.Add(new OrderRecordLog { Updator = userRes.Data.UserName, Operation = $"该笔交易，未使用券", UpdateTime = DateTime.Now });
                couponOrder.Logs = logs;
                couponOrder.OrderStatus = DepositCouponOrderStatus.Success;
                await depositService.Order(couponOrder);
            }
            return new BaseResponse<long> { Data = couponOrder.ID };
        }
        #endregion

        #region 储值卡 兑换积分
        /// <summary>
        /// 查询储值卡兑换积分配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<DepositExchangeConfigResponse> GetDepositExchangeConfig(DepositRequest request)
        {
            var res = await depositService.GetDepositExchangeConfig(request);
            return res;
        }
        /// <summary>
        /// 储值卡金额 兑换积分
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<Service.ContractModel.ResponseModel<double>> ExchangeBonus(DepositExchangeBonusRequest request)
        {
            request.UID = UID;
            var res = await depositService.ExchangeBonus(request);
            return res;
        }


        #endregion 储值卡 兑换积分

    }
}