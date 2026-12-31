using Google.Protobuf.WellKnownTypes;
using Mc.ClientUser.Entity.CRM;
using Mc.ClientUser.Service.ContractModel;
using Mc.Consume.Service.ContractModel;
using Mc.Coupon.API.ContractModel;
using Mc.CouponCenter.Enum;
using Mc.Custom.API.Service;
using Mc.Custom.ClientApp.Service.ContractModel;
using Mc.Custom.ClientApp.Service.ContractModel.Code;
using Mc.Custom.ClientApp.Service.ContractModel.Coupon.Entity;
using Mc.Custom.ClientApp.Service.ContractModel.Coupon.Model;
using Mc.Custom.ClientApp.Service.ContractModel.Coupon.Param;
using Microsoft.AspNetCore.Mvc;

namespace Mc.Custom.ClientApp.Service.Controllers
{
    /// <summary>
    /// 券组合接口
    /// </summary>
    [Route("Coupon/Comboine/v1")]
    [ApiController]
    public class CouponComboineController : ControllerBase
    {
        #region 查询在当前商户可用的券(代金券)
        /// <summary>
        /// 查询可用券
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [HttpPost("GetCanUse/ByUser")]
        public async Task<CouponBaseResponse<CouponComboineGetCanUseModel>> GetCanUseByUser(CouponComboineGetCanUseByUserParam param)
        {
            var response = new CouponBaseResponse<CouponComboineGetCanUseModel>();

            #region 基础参数校验
            if (param == null)
            {
                response.Code = (int)ClientCode.ParamsError;
                response.Message = ClientCode.ParamsError.Description();
                response.Data = null;
                return response;
            }
            if (string.IsNullOrWhiteSpace(param.TradeSerialNo) || param.Amount <= 0 || (!param.TradeTime.HasValue) || (param.McShopID == 0 && string.IsNullOrWhiteSpace(param.CrmShopID) && string.IsNullOrWhiteSpace(param.DevShopID)))
            {
                response.Code = (int)ClientCode.ParamsError;
                response.Message = ClientCode.ParamsError.Description();
                response.Data = null;
                return response;
            }
            if (string.IsNullOrWhiteSpace(param.Mobile) && string.IsNullOrWhiteSpace(param.CardNo))
            {
                response.Code = (int)ClientCode.ParamsError;
                response.Message = ClientCode.ParamsError.Description();
                response.Data = null;
                return response;
            }
            #endregion

            #region 获取用户信息
            var mallcard = await GetMallcard(param.MallID, cardNo: param.CardNo, mobile: param.Mobile);
            //获取用户信息  
            if (mallcard == null)
            {
                response.Code = (int)ClientCode.UserIsNull;
                response.Message = ClientCode.UserIsNull.Description();
                response.Data = null;
                return response;
            }
            #endregion

            #region 获取商户数据
            var sid = await GetShopIDAnyStatus(param.MallID, param.McShopID, param.CrmShopID, param.DevShopID, param.AppID);
            if (sid == 0 && string.IsNullOrWhiteSpace(param.CrmShopID))
            {
                response.Code = (int)ClientCode.ParamsError;
                response.Message = "参数异常：未找到相关商家";
                return response;
            }
            #endregion

            #region 获取券包(循环获取用户在当前商户所有可核销的券)
            var coupons = new List<CouponComboineGetCanUse_CouponInfo>();
            int pageSize = 50;
            long minId = 0;
            bool flag = true;
            do
            {
                var userCoupons = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.GetCouponByUserAndShop_OP(new Mc.Coupon.API.ContractModel.DTO.V1.OpenAPI.GetCouponByUserAndShopParam()
                {
                    MallID = param.MallID,
                    ShopID = sid,
                    UserID = mallcard.UID,
                    PageSize = pageSize,
                    Type = CouponCenter.Enum.CardVoucherType.Vouchers,
                    MinID = minId,
                });
                if (userCoupons.Code == Mc.Coupon.API.ClientCode.ClientCode_OpenAPI.Success && userCoupons.Data.CouponInfoList != null && userCoupons.Data.CouponInfoList.Count > 0)
                {
                    foreach (var item in userCoupons.Data.CouponInfoList)
                    {
                        //判断是否符合抵扣条件(金额)
                        if (item.Deductible <= param.Amount)
                        {
                            var coupon = new CouponComboineGetCanUse_CouponInfo()
                            {
                                CouponID = item.CouponID,
                                CouponDesc = item.CouponDesc,
                                CouponName = item.CouponName,
                                CouponRuleNo = item.CouponRuleNo,
                                CouponSubtitle = item.CouponSubtitle,
                                CouponType = item.CouponType,
                                Deductible = item.Deductible,
                                DPTList = new List<DailyPartTime>(),
                                EnableTime = item.EnableTime,
                                OverdueTime = item.OverdueTime,
                                PartTimeList = item.PartTimeList,
                                ReduceMoney = item.ReduceMoney,
                                VCode = item.VCode,
                            };
                            if (item.DPTList != null && item.DPTList.Count > 0)
                            {
                                coupon.DPTList = item.DPTList.Select(o => new DailyPartTime() { TimeBegin = o.TimeBegin, TimeEnd = o.TimeEnd, Week = o.Week }).ToList();
                            }
                            coupons.Add(coupon);
                        }
                    }
                    minId = userCoupons.Data.CouponInfoList.Min(o => o.CouponID);
                }
                else
                {
                    flag = false;
                }
            } while (flag);

            #endregion
            response.Data = new CouponComboineGetCanUseModel();
            response.Data.Count = coupons.Count;
            response.Data.CouponInfoList = coupons;
            response.Code = 1;
            return ResponseBuilder.Create<CouponComboineGetCanUseModel>(ClientCode.Success, response.Data);
        }
        #endregion

        #region 退单退券接口

        /// <summary>
        /// 退单退券检查接口 - 所有使用的券
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [HttpPost("Return/Check")]
        public async Task<CouponBaseResponse<CouponComboineReturnCheckModel>> ReturnCheck(CouponComboineReturnCheckParam param)
        {
            var response = new CouponBaseResponse<CouponComboineReturnCheckModel>();

            #region 基础参数校验
            if (param == null)
            {
                response.Code = (int)ClientCode.ParamsError;
                response.Message = ClientCode.ParamsError.Description();
                response.Data = null;
                return response;
            }
            if (string.IsNullOrWhiteSpace(param.TradeSerialNo) || param.Amount <= 0 || (!param.TradeTime.HasValue) || (param.McShopID == 0 && string.IsNullOrWhiteSpace(param.CrmShopID) && string.IsNullOrWhiteSpace(param.DevShopID)))
            {
                response.Code = (int)ClientCode.ParamsError;
                response.Message = ClientCode.ParamsError.Description();
                response.Data = null;
                return response;
            }
            if ((string.IsNullOrWhiteSpace(param.Mobile) && string.IsNullOrWhiteSpace(param.CardNo)) || string.IsNullOrWhiteSpace(param.TradeSerialNo) || param.Amount <= 0)
            {
                response.Code = (int)ClientCode.ParamsError;
                response.Message = ClientCode.ParamsError.Description();
                response.Data = null;
                return response;
            }
            #endregion

            #region 获取用户信息
            var mallcard = await GetMallcard(param.MallID, cardNo: param.CardNo, mobile: param.Mobile);
            //获取用户信息  
            if (mallcard == null)
            {
                response.Code = (int)ClientCode.UserIsNull;
                response.Message = ClientCode.UserIsNull.Description();
                response.Data = null;
                return response;
            }
            #endregion

            #region 获取商户数据
            var sid = await GetShopIDAnyStatus(param.MallID, param.McShopID, param.CrmShopID, param.DevShopID, param.AppID);
            if (sid == 0 && string.IsNullOrWhiteSpace(param.CrmShopID))
            {
                response.Code = (int)ClientCode.ShopIdNotExistInOpenPlatform;
                response.Message = ClientCode.ShopIdNotExistInOpenPlatform.Description();
                return response;
            }
            #endregion

            #region 获取消费信息
            var consumeInfo = await GetConsumeAsync(param.MallID, sid, param.TradeSerialNo, param.Amount, param.TradeTime.Value, null);
            if (consumeInfo.Code != 1 || consumeInfo.Data == null)
            {
                response.Code = (int)ClientCode.ConsumeRecordsNotExistInOpenPlatform;
                response.Message = ClientCode.ConsumeRecordsNotExistInOpenPlatform.Description();
                response.Data = null;
                return response;
            }
            if (consumeInfo.Data.ConsumePromotionList == null || consumeInfo.Data.ConsumePromotionList.Count == 0 || consumeInfo.Data.ConsumePromotionList.Exists(o => o.PromotionType == ClientUser.Enum.PromotionType.Coupon) == false)
            {
                response.Code = (int)ClientCode.Fail;
                response.Message = "该笔消费没有使用券";
                response.Data = null;
                return response;
            }
            var vCodes = consumeInfo.Data.ConsumePromotionList.Where(o => o.PromotionType == ClientUser.Enum.PromotionType.Coupon).Select(o => o.No).ToList();

            #endregion

            #region 撤销核销检查

            var cancelRes = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.CancelVerifiCheck(new Mc.Coupon.API.ContractModel.DTO.V1.OperatingCoupon.CancelVerifiParam()
            {
                ChangeChannel = CouponCenter.Enum.CouponChangeChannelV2.OpenPlatform,
                ChangePeople = param.DevName,
                ChangePeopleID = param.DevID,
                ChangePlatform = CouponCenter.Enum.CouponChangePlatformV2.Other,
                CouponInfoList = vCodes.Select(o => new Mc.Coupon.API.ContractModel.DTO.V1.OperatingCoupon.CouponInfo_CancelVerifiParam
                {
                    MallID = param.MallID,
                    //ShopID = sid,
                    VCode = o,
                }).ToList()
            });
            if (cancelRes.Code != Mc.Coupon.API.ClientCode.APIClientCode.Success)
            {
                response.Code = (int)cancelRes.Code;
                response.Message = cancelRes.Message ?? "券撤销核销检查失败";
                response.Data = null;
                return response;
            }

            response.Code = 1;
            response.Data = new CouponComboineReturnCheckModel() { IsReturn = true, ReduceMoney = 0, CouponInfoList = new List<CouponComboineReturnCheck_CouponInfo>() };
            foreach (var item in cancelRes.Data.CouponInfoList)
            {
                var couponRes = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.CouponByIDOrVCodeAsync(new Mc.Coupon.API.ContractModel.DTO.V1.QueryCoupon.CouponByIDOrVCodeParam()
                {
                    MallID = param.MallID,
                    VCode = item.VCode,
                });
                if (couponRes.Code != Mc.Coupon.API.ClientCode.APIClientCode.Success)
                {
                    response.Code = (int)couponRes.Code;
                    response.Message = couponRes.Message ?? "券信息查询失败";
                    response.Data = null;
                    return response;
                }

                response.Data.CouponInfoList.Add(new CouponComboineReturnCheck_CouponInfo()
                {
                    CouponID = item.CVIID,
                    CouponName = item.Name,
                    CouponSubtitle = item.Subtitle,
                    CouponRuleNo = couponRes.Data.CouponRuleNo,
                    CouponType = (int)item.Type,
                    OperatorTime = item.OperatorTime,
                    VCode = item.VCode,
                    Deductible = couponRes.Data.Deductible ?? 0,
                    ReduceMoney = couponRes.Data.ReduceMoney ?? 0,
                });
                response.Data.ReduceMoney += couponRes.Data.ReduceMoney ?? 0;
                if (couponRes.Data.UseState == CouponCenter.Enum.UseCouponState.Used)
                {
                    response.Data.IsReturn = false;
                }
            }

            #endregion

            return response;
        }

        /// <summary>
        /// 退单退券接口 - 所有使用的券
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [HttpPost("Return/Execute")]
        public async Task<CouponBaseResponse<CouponComboineReturnExecuteModel>> ReturnExecute(CouponComboineReturnExecuteParam param)
        {
            var response = new CouponBaseResponse<CouponComboineReturnExecuteModel>();

            #region 基础参数校验
            if (param == null)
            {
                response.Code = (int)ClientCode.ParamsError;
                response.Message = ClientCode.ParamsError.Description();
                response.Data = null;
                return response;
            }
            if (string.IsNullOrWhiteSpace(param.TradeSerialNo) || param.Amount <= 0 || (!param.TradeTime.HasValue) || (param.McShopID == 0 && string.IsNullOrWhiteSpace(param.CrmShopID) && string.IsNullOrWhiteSpace(param.DevShopID)))
            {
                response.Code = (int)ClientCode.ParamsError;
                response.Message = ClientCode.ParamsError.Description();
                response.Data = null;
                return response;
            }
            if ((string.IsNullOrWhiteSpace(param.Mobile) && string.IsNullOrWhiteSpace(param.CardNo)) || string.IsNullOrWhiteSpace(param.TradeSerialNo) || param.Amount <= 0)
            {
                response.Code = (int)ClientCode.ParamsError;
                response.Message = ClientCode.ParamsError.Description();
                response.Data = null;
                return response;
            }
            if (param.CouponInfoList == null || param.CouponInfoList.Count == 0)
            {
                response.Code = (int)ClientCode.ParamsError;
                response.Message = ClientCode.ParamsError.Description();
                response.Data = null;
                return response;
            }
            #endregion

            #region 获取用户信息
            var mallcard = await GetMallcard(param.MallID, cardNo: param.CardNo, mobile: param.Mobile);
            //获取用户信息  
            if (mallcard == null)
            {
                response.Code = (int)ClientCode.UserIsNull;
                response.Message = ClientCode.UserIsNull.Description();
                response.Data = null;
                return response;
            }
            #endregion

            #region 获取商户数据
            //Shop shop = null;
            var sid = await GetShopIDAnyStatus(param.MallID, param.McShopID, param.CrmShopID, param.DevShopID, param.AppID);
            if (sid == 0 && string.IsNullOrWhiteSpace(param.CrmShopID))
            {
                response.Code = (int)ClientCode.ShopIdNotExistInOpenPlatform;
                response.Message = ClientCode.ShopIdNotExistInOpenPlatform.Description();
                
                return response;
            }
            #endregion

            #region 获取消费信息
            var consumeInfo = await GetConsumeAsync(param.MallID, sid, param.TradeSerialNo, param.Amount, param.TradeTime.Value, null);
            if (consumeInfo.Code != 1 || consumeInfo.Data == null)
            {
                response.Code = (int)ClientCode.ConsumeRecordsNotExistInOpenPlatform;
                response.Message = ClientCode.ConsumeRecordsNotExistInOpenPlatform.Description();
                response.Data = null;
                return response;
            }
            if (consumeInfo.Data.ConsumePromotionList == null || consumeInfo.Data.ConsumePromotionList.Count == 0 || consumeInfo.Data.ConsumePromotionList.Exists(o => o.PromotionType == ClientUser.Enum.PromotionType.Coupon) == false)
            {
                response.Code = (int)ClientCode.Fail;
                response.Message = "该笔消费没有使用券";
                response.Data = null;
                return response;
            }
            var inVCodes = param.CouponInfoList.Select(o => o.VCode);
            //var vCodes = consumeInfo.Data.ConsumePromotionList.Where(o => o.PromotionType == ClientUser.Enum.PromotionType.Coupon).Select(o => o.No).ToList();
            foreach (var item in param.CouponInfoList)
            {
                if (consumeInfo.Data.ConsumePromotionList.Exists(o => o.PromotionType == ClientUser.Enum.PromotionType.Coupon && o.RuleNo == item.CouponRuleNo && o.No == item.VCode) == false)
                {
                    response.Code = (int)ClientCode.Fail;
                    response.Message = "消费使用的券不包含传入的部分券";
                    response.Data = null;
                    return response;
                }
            }
            #endregion

            #region 撤销核销

            var cancelRes = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.CancelVerifi(new Mc.Coupon.API.ContractModel.DTO.V1.OperatingCoupon.CancelVerifiParam()
            {
                ChangeChannel = CouponCenter.Enum.CouponChangeChannelV2.OpenPlatform,
                ChangePeople = param.DevName,
                ChangePeopleID = param.DevID,
                ChangePlatform = CouponCenter.Enum.CouponChangePlatformV2.Other,
                CouponInfoList = inVCodes.Select(o => new Mc.Coupon.API.ContractModel.DTO.V1.OperatingCoupon.CouponInfo_CancelVerifiParam
                {
                    MallID = param.MallID,
                    //ShopID = sid,
                    VCode = o,
                    CancelTypeList = new List<CouponCenter.Enum.CancelType>() { CouponCenter.Enum.CancelType.Orther },
                    CancelDesc = "退单退券",
                    UserID = mallcard.UID,
                }).ToList()
            });
            if (cancelRes.Code != Mc.Coupon.API.ClientCode.APIClientCode.Success)
            {
                response.Code = (int)ClientCode.Fail;
                response.Message = cancelRes.Message ?? "券撤销核销失败";
                response.Data = null;
                return response;
            }

            //调用定制站点接口变更券组合核销订单信息
            await CouponComboineService.ReturnExecute(new Mc.Custom.ClientApp.Service.ContractModel.Coupons.CouponComboine.CouponComboineUseRequest()
            {
                MallID = param.MallID,
                ShopId = sid,
                AppName = param.AppName,
                AppID = param.DevID,
                UID = mallcard.UID,
                Mobile = param.Mobile,
                CardNo = param.CardNo,
                Amount = Convert.ToDecimal(param.Amount),
                TradeTime = param.TradeTime.Value,
                TradeSerialNo = param.TradeSerialNo,
            });

            response.Code = 1;
            response.Data = new CouponComboineReturnExecuteModel() { Coupons = new List<CouponCancelUnit>() };
            foreach (var item in cancelRes.Data.CouponInfoList)
            {
                response.Data.Coupons.Add(new CouponCancelUnit()
                {
                    VCode = item.VCode,
                    IsSuccess = item.IsSuccess,
                    Msg = item.Msg,
                });
            }

            #endregion

            return response;
        }


        #endregion

        #region 检查及核销接口
        /// <summary>
        /// 可用券组合测算接口
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [Route("Check/ByCoupons")]
        [HttpPost]
        public async Task<CouponBaseResponse<CouponComboineUseCheckModel>> UseCheckByCoupons(CouponComboineUseCheckParam param)
        {
            var response = new CouponBaseResponse<CouponComboineUseCheckModel>();

            #region 基础参数校验
            if (param == null)
            {
                response.Code = (int)ClientCode.ParamsError;
                response.Message = ClientCode.ParamsError.Description();
                response.Data = null;
                return response;
            }
            //消费信息及商户信息验证
            if (string.IsNullOrWhiteSpace(param.TradeSerialNo) || param.Amount <= 0 || (!param.TradeTime.HasValue) || (param.McShopID == 0 && string.IsNullOrWhiteSpace(param.CrmShopID) && string.IsNullOrWhiteSpace(param.DevShopID)))
            {
                response.Code = (int)ClientCode.ParamsError;
                response.Message = ClientCode.ParamsError.Description();
                response.Data = null;
                return response;
            }
            //用户信息验证
            if (string.IsNullOrWhiteSpace(param.Mobile) && string.IsNullOrWhiteSpace(param.CardNo))
            {
                response.Code = (int)ClientCode.ParamsError;
                response.Message = ClientCode.ParamsError.Description();
                response.Data = null;
                return response;
            }
            //券信息验证
            if (param.CouponInfoList == null || param.CouponInfoList.Count == 0)
            {
                response.Code = (int)ClientCode.ParamsError;
                response.Message = ClientCode.ParamsError.Description();
                response.Data = null;
                return response;
            }

            #endregion

            #region 获取商户数据
            //Shop shop = null;
            var sid = await GetShopIDAnyStatus(param.MallID, param.McShopID, param.CrmShopID, param.DevShopID, param.AppID);
            if (sid == 0 && string.IsNullOrWhiteSpace(param.CrmShopID))
            {
                response.Code = (int)ClientCode.ParamsError;
                response.Message = "参数异常：未找到相关商家";
                
                return response;
            }
            //else
            //{
            //    shop = await Service.Shared.ShopService.GetInstance.Get(param.MallID, sid);
            //}
            #endregion

            #region 调用定制站点接口

            var res = await CouponComboineService.UseCheck(new Mc.Custom.ClientApp.Service.ContractModel.Coupons.CouponComboine.CouponComboineUseCheckRequest()
            {
                MallID = param.MallID,
                ShopId = sid,
                Mobile = param.Mobile,
                CardNo = param.CardNo,

                Amount = param.Amount,
                TradeTime = param.TradeTime.Value,
                TradeSerialNo = param.TradeSerialNo,
                CouponInfoList = param.CouponInfoList.Select(o => new Mc.Custom.ClientApp.Service.ContractModel.Coupons.CouponComboine.CouponComboineCVRItemModel()
                {
                    CouponId = o.CouponId,
                    CouponRuleNo = o.CouponRuleNo,
                    Deductible = o.Deductible,
                    ReduceMoney = o.ReduceMoney,
                    VCode = o.VCode,
                }).ToList(),
            });

            if (res.Code == 311)
            {
                return ResponseBuilder.Create<CouponComboineUseCheckModel>(ClientCode.UserIsNull);
            }
            if (res.Code == 403)
            {
                return ResponseBuilder.Create<CouponComboineUseCheckModel>(ClientCode.NotMember);
            }
            if (res.Code == 3)
            {
                return ResponseBuilder.Create<CouponComboineUseCheckModel>(ClientCode.Fail, new CouponComboineUseCheckModel { RuleId = res.Data.RuleId, ReduceMoney = res.Data.ReduceMoney }, res.Message);
            }
            if (res.Code == 8)
            {
                return ResponseBuilder.Create<CouponComboineUseCheckModel>(ClientCode.RepeatSubmitToSuccess, new CouponComboineUseCheckModel { RuleId = res.Data.RuleId, ReduceMoney = res.Data.ReduceMoney });
            }
            if (res.Code == 1)
            {
                return ResponseBuilder.Create<CouponComboineUseCheckModel>(ClientCode.Success, new CouponComboineUseCheckModel()
                {
                    RuleId = res.Data.RuleId,
                    ReduceMoney = res.Data.ReduceMoney,
                });
            }
            else
            {
                return ResponseBuilder.Create<CouponComboineUseCheckModel>(ClientCode.Fail, msg: "该券组合不适用于当前订单");
            }

            #endregion
        }

        /// <summary>
        /// 券组合核销
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [Route("Use/ByCoupons")]
        [HttpPost]
        public async Task<CouponBaseResponse<CouponComboineUseModel>> UseByCoupons(CouponComboineUseParam param)
        {
            var response = new CouponBaseResponse<CouponComboineUseModel>();

            #region 基础参数校验
            if (param == null)
            {
                response.Code = (int)ClientCode.ParamsError;
                response.Message = ClientCode.ParamsError.Description();
                response.Data = null;
                return response;
            }
            //消费信息及商户信息验证
            if (string.IsNullOrWhiteSpace(param.TradeSerialNo) || param.Amount <= 0 || (!param.TradeTime.HasValue) || (param.McShopID == 0 && string.IsNullOrWhiteSpace(param.CrmShopID) && string.IsNullOrWhiteSpace(param.DevShopID)))
            {
                response.Code = (int)ClientCode.ParamsError;
                response.Message = ClientCode.ParamsError.Description();
                response.Data = null;
                return response;
            }
            //用户信息验证
            if (string.IsNullOrWhiteSpace(param.Mobile) && string.IsNullOrWhiteSpace(param.CardNo))
            {
                response.Code = (int)ClientCode.ParamsError;
                response.Message = ClientCode.ParamsError.Description();
                response.Data = null;
                return response;
            }
            //券信息验证
            if (param.CouponInfoList == null || param.CouponInfoList.Count == 0)
            {
                response.Code = (int)ClientCode.ParamsError;
                response.Message = ClientCode.ParamsError.Description();
                response.Data = null;
                return response;
            }

            #endregion

            #region 获取商户数据
            //Shop shop = null;
            var sid = await GetShopIDAnyStatus(param.MallID, param.McShopID, param.CrmShopID, param.DevShopID, param.AppID);
            if (sid == 0 && string.IsNullOrWhiteSpace(param.CrmShopID))
            {
                response.Code = (int)ClientCode.ParamsError;
                response.Message = "参数异常：未找到相关商家";
                
                return response;
            }
            //else
            //{
            //    shop = await Service.Shared.ShopService.GetInstance.Get(param.MallID, sid);
            //}
            #endregion

            #region 调用定制站点接口

            var res = await CouponComboineService.Use(new Mc.Custom.ClientApp.Service.ContractModel.Coupons.CouponComboine.CouponComboineUseRequest()
            {
                MallID = param.MallID,
                ShopId = sid,

                RuleId = param.RuleId,
                AppID = param.DevID,
                AppName = param.AppName,

                Mobile = param.Mobile,
                CardNo = param.CardNo,

                Amount = param.Amount,
                TradeTime = param.TradeTime.Value,
                TradeSerialNo = param.TradeSerialNo,
                CouponInfoList = param.CouponInfoList.Select(o => new Mc.Custom.ClientApp.Service.ContractModel.Coupons.CouponComboine.CouponComboineCVRItemModel()
                {
                    CouponId = o.CouponId,
                    CouponRuleNo = o.CouponRuleNo,
                    Deductible = o.Deductible,
                    ReduceMoney = o.ReduceMoney,
                    VCode = o.VCode,
                }).ToList(),
            });

            if (res.Code == 311)
            {
                return ResponseBuilder.Create<CouponComboineUseModel>(ClientCode.UserIsNull);
            }
            if (res.Code == 403)
            {
                return ResponseBuilder.Create<CouponComboineUseModel>(ClientCode.NotMember);
            }
            if (res.Code == 3)
            {
                return ResponseBuilder.Create<CouponComboineUseModel>(ClientCode.Fail, new CouponComboineUseModel { ReduceMoney = res.Data.ReduceMoney }, res.Message);
            }
            if (res.Code == 8)
            {
                return ResponseBuilder.Create<CouponComboineUseModel>(ClientCode.RepeatSubmitToSuccess, new CouponComboineUseModel { ReduceMoney = res.Data.ReduceMoney });
            }
            if (res.Code == 1)
            {
                return ResponseBuilder.Create<CouponComboineUseModel>(ClientCode.Success, new CouponComboineUseModel()
                {
                    ReduceMoney = res.Data.ReduceMoney,
                });
            }
            else
            {
                return ResponseBuilder.Create<CouponComboineUseModel>(ClientCode.Fail, msg: res.Message);
            }

            #endregion
        }

        #endregion

        #region 订单用券查询接口 (代金券)
        /// <summary>
        /// 订单用券查询接口 (代金券)
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [Route("GetUseCoupons/ByConsume")]
        [HttpPost]
        public async Task<CouponBaseResponse<GetUseCouponsByConsumeModel>> GetUseCouponsByConsume(GetUseCouponsByConsumeParam param)
        {
            var response = new CouponBaseResponse<GetUseCouponsByConsumeModel>();

            #region 基础参数校验
            if (param == null)
            {
                response.Code = (int)ClientCode.ParamsError;
                response.Message = ClientCode.ParamsError.Description();
                response.Data = null;
                return response;
            }
            if (param.Verify() == false)
            {
                response.Code = (int)ClientCode.ParamsError;
                response.Message = ClientCode.ParamsError.Description();
                response.Data = null;
                return response;
            }
            #endregion

            #region 获取用户信息
            var mallcard = await GetMallcard(param.MallID, cardNo: param.CardNo, mobile: param.Mobile);
            //获取用户信息  
            if (mallcard == null)
            {
                response.Code = (int)ClientCode.UserIsNull;
                response.Message = ClientCode.UserIsNull.Description();
                response.Data = null;
                return response;
            }
            #endregion

            #region 获取商户数据
            var sid = await GetShopIDAnyStatus(param.MallID, param.McShopID, param.CrmShopID, param.DevShopID, param.AppID);
            if (sid == 0 && string.IsNullOrWhiteSpace(param.CrmShopID))
            {
                response.Code = (int)ClientCode.ParamsError;
                response.Message = "参数异常：未找到相关商家";
                
                return response;
            }
            #endregion

            #region 获取消费信息
            var consumeInfo = await GetConsumeAsync(param.MallID, sid, param.TradeSerialNo, param.Amount, param.TradeTime.Value, null);
            if (consumeInfo.Code != 1 || consumeInfo.Data == null)
            {
                response.Code = (int)ClientCode.Fail;
                response.Message = consumeInfo.Message;
                response.Data = null;
                return response;
            }
            if (consumeInfo.Data.ConsumePromotionList == null || consumeInfo.Data.ConsumePromotionList.Count == 0 || consumeInfo.Data.ConsumePromotionList.Exists(o => o.PromotionType == ClientUser.Enum.PromotionType.Coupon) == false)
            {
                response.Code = (int)ClientCode.Fail;
                response.Message = "该笔消费没有使用券";
                response.Data = null;
                return response;
            }
            var useCoupons = consumeInfo.Data.ConsumePromotionList.Where(o => o.PromotionType == ClientUser.Enum.PromotionType.Coupon);
            double promotionMoney = useCoupons.Sum(o => o.Amount);
            var vCodes = useCoupons.Select(o => o.No).ToList();
            #endregion

            var couponList = new List<GetUseCouponsByConsume_CouponInfo>();

            #region 获取券信息
            int threads = 2;
            for (int i = 0; i < vCodes.Count(); i += threads)
            {
                var tasks = new List<Task<APIResponse<Mc.Coupon.API.ContractModel.DTO.V1.QueryCoupon.CouponByIDOrVCodeModel>>>();
                for (int j = 0; j < threads; j++)
                {
                    var vcode = vCodes[i + j];
                    var couponRes = Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.CouponByIDOrVCodeAsync(new Mc.Coupon.API.ContractModel.DTO.V1.QueryCoupon.CouponByIDOrVCodeParam()
                    {
                        MallID = param.MallID,
                        VCode = vcode,
                    });
                    tasks.Add(couponRes);
                }
                await Task.WhenAll(tasks);
                for (int j = 0; j < tasks.Count; j++)
                {
                    var result = tasks[j].Result;
                    if (result.Code == Mc.Coupon.API.ClientCode.APIClientCode.Success && result.Data != null)
                    {
                        couponList.Add(new GetUseCouponsByConsume_CouponInfo()
                        {
                            CouponID = result.Data.CouponID,
                            CouponName = result.Data.Name,
                            CouponRuleNo = result.Data.CouponRuleNo,
                            CouponSubtitle = result.Data.Subtitle,
                            CouponType = (int)result.Data.Type,
                            VCode = result.Data.VCode,
                            CouponDesc = result.Data.Desc,
                            ReduceMoney = result.Data.ReduceMoney,
                            Deductible = result.Data.Deductible,
                            DiscountAmount = result.Data.DiscountAmount,
                        });
                    }
                    else
                    {
                        response.Code = (int)ClientCode.Fail;
                        response.Message = result.Message;
                        return response;
                    }
                }
            }
            #endregion
            return ResponseBuilder.Create(ClientCode.Success, new GetUseCouponsByConsumeModel()
            {
                IsUseCoupon = true,
                ReduceMoney = promotionMoney,
                CouponInfoList = couponList,
            });
        }
        #endregion


        public async Task<MallCardCModel> GetMallcard(long mallId, long uid = 0, string cardNo = "", string mobile = "", bool isRealBonus = true)
        {
            var mallcardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new MallCardGetRequest()
            {
                MallID = mallId,
                UserID = uid,
                CardNO = cardNo,
                Mobile = mobile,
                ISRealBonus = isRealBonus,
            });
            if (mallcardRes.Code != 1)
            {
                return null;
            }
            return mallcardRes.Data;
        }

        /// <summary>
        /// 获取商户-不论状态
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="shopID">该商户在猫酷系统中的唯一编号</param>
        /// <param name="crmShopID">该商户在商场CRM系统中的唯一编号</param>
        /// <param name="devShopID">该商户在本开发者中的唯一编号，若使用此编号，则需提前将商户对应编号导入猫酷系统</param>
        /// <param name="devID">开发者ID</param>
        /// <returns></returns>
        public async Task<long> GetShopIDAnyStatus(long mallID, long? shopID, string crmShopID, string devShopID, string? appId)
        {
            if (shopID.HasValue)
            {
                var shopRes = await Mc.Mall.Client.APIClient.GetInstance.GetShopInfoAsync(new Mc.Mall.Service.ContractModel.GetShopInfoRequest { MallID = mallID, ShopID = shopID.Value });
                if (shopRes.Code == (int)ClientCode.Success && shopRes.Data != null)
                    return shopRes.Data.ShopID;
                return 0;
            }
            if (!string.IsNullOrEmpty(crmShopID))
            {
                var shopRes = await Mc.Mall.Client.APIClient.GetInstance.GetShopInfoAsync(new Mc.Mall.Service.ContractModel.GetShopInfoRequest { MallID = mallID, ShopID = 0, ShopCode = crmShopID });
                if (shopRes.Code == (int)ClientCode.Success && shopRes.Data != null)
                    return shopRes.Data.ShopID;
                return 0;
            }
            if (!string.IsNullOrEmpty(devShopID) && !string.IsNullOrEmpty(appId))
            {
               var tpsc = await Mc.OpenPlatform.Service.Client.APIClient.GetInstance.GetShopIDByThirdCodeV1Async(new OpenPlatform.Service.ContractModel.DTO.Service.V1.ThirdParty.GetShopIDByThirdCodeParam
               {
                   AppID = "",
                   TPSCCode = devShopID
               });
                if (tpsc.Code == 1)
                    return tpsc.Data;
                return 0;
            }
            return 0;
        }


        /// <summary>
        /// 获取消费信息 - 弱流水号模式
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="shopId"></param>
        /// <param name="tradeSerialNo"></param>
        /// <param name="amount"></param>
        /// <param name="tradeTime"></param>
        /// <param name="deviceId"></param>
        /// <returns></returns>
        public async  Task<GetConsumeResponse> GetConsumeAsync(long mallId, long shopId, string tradeSerialNo, double amount, DateTime tradeTime, string deviceId)
        {
            var res = await Mc.Consume.Service.Client.APIClient.GetInstance.GetConsumeAsync(new GetConsumeRequest()
            {
                SerialNumberWeak = new Mc.Consume.Service.ContractModel.SerialNumberWeak()
                {
                    MallID = mallId,
                    ShopID = shopId,
                    DeviceID = deviceId,
                    Amount = amount,
                    TradeTime = tradeTime,
                    TradeSerialNo = tradeSerialNo,
                }
            });
            return res;
        }
    }
}
