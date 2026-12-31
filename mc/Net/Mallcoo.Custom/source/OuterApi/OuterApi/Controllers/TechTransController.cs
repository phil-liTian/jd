using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Http;
using OuterApi.Filters;
using Newtonsoft.Json;
using OuterApi.Controllers.Interface;
using OuterApi.Common;
using Newtonsoft.Json.Linq;

namespace OuterApi.Controllers
{
    /// <summary>
    /// 科传
    /// </summary>
    [RoutePrefix("techtrans")]
    public class TechTransController : BaseOuterAPIController, IMallExConfigController
    {
        const string MallExconfig_TechTransApp = "TechTrans_ParkCoupon_App";
        internal async Task<Dictionary<string, string>> GetAppSecretDic(long mallId)
        {
            //获取配置
            var configRes = await Mc.Custom.Client.APIClient.GetInstance.GetMallExtentionConfigAsync(new Mc.Custom.ClientApp.Service.ContractModel.MallExtentionConfig.MallExtentionConfigRequest()
            {
                MallID = mallId,
                ConfigKey = MallExconfig_TechTransApp,
            });
            if (configRes.Code == 1 && configRes.Data != null)
            {
                try
                {
                    return JsonConvert.DeserializeObject<Dictionary<string, string>>(configRes.Data.ConfigValue);
                }
                catch
                {
                    throw new Exceptions.NotConfiguredException();
                }
            }
            throw new Exceptions.NotConfiguredException();
        }
        public override object ParamError()
        {
            return new Models.TechTrans.BaseResponse()
            {
                Code = 2,
                Message = "参数异常",
                Header = new Models.TechTrans.BaseResponseHeader()
                {
                    errcode = "3",
                    errmsg = "无效访问",
                }
            };
        }
        public override object SignAuthError()
        {
            return new Models.TechTrans.BaseResponse()
            {
                Code = -1,
                Message = "签名错误",
                Header = new Models.TechTrans.BaseResponseHeader()
                {
                    errcode = "2",
                    errmsg = "签名错误",
                }
            };
        }
        public object MallExConfigError()
        {
            return new Models.TechTrans.BaseResponse()
            {
                Code = (int)ResponseCode.ConfigError,
                Message = ResponseCode.ConfigError.Description(),
                Header = new Models.TechTrans.BaseResponseHeader()
                {
                    errcode = "1",
                    errmsg = "系统异常",
                }
            };
        }

        private Models.TechTrans.BaseResponse<T> GetResponse<T>(int code = 1, string errcode = "0", string errmsg = "") where T : new()
        {
            return new Models.TechTrans.BaseResponse<T>()
            {
                Code = code,
                Data = new T(),
                Header = new Models.TechTrans.BaseResponseHeader()
                {
                    errcode = errcode,
                    errmsg = errmsg,
                },
            };
        }

        [Route("api/{mallcooMallId}")]
        [ParamValider]
        public async Task<Models.TechTrans.BaseResponse> API(Models.TechTrans.BaseRequest request, long mallcooMallId)
        {
            //验证参数-已在过滤器实现
            //验证签名
            var appSecretDic = await GetAppSecretDic(mallcooMallId);
            if (!appSecretDic.ContainsKey(request.user))
            {
                throw new Exceptions.SignAuthException();
            }

            var sign = request.Signature(appSecretDic[request.user]);
            if (sign != request.Sign)
            {
#if !DEBUG
                throw new Exceptions.SignAuthException();
#endif
            }
            //处理业务
            JObject requestData;
            try
            {
                requestData = JsonConvert.DeserializeObject<JObject>(request.data);
            }
            catch
            {
                throw new Exceptions.ParamErrorException();
            }
            switch (request.method)
            {
                case "SelectTicketInfo_Vip":
                    return await SelectTicketInfo_Vip(requestData, mallcooMallId);
                case "TicketPay":
                    return await TicketPay(requestData, mallcooMallId);
                case "TicketReturn":
                    return await TicketReturn(requestData, mallcooMallId);
                case "GetOpenidOrCarNumber_WebService":
                    return await GetOpenidOrCarNumberWebService(requestData, mallcooMallId);
            }
            //返回结果
            return new Models.TechTrans.BaseResponse()
            {
                Code = (int)ResponseCode.NotSupport,
                Message = ResponseCode.NotSupport.Description(),
                Header = new Models.TechTrans.BaseResponseHeader()
                {
                    errcode = "4",
                    errmsg = "无效接口",
                }
            };
        }
        private async Task<Models.TechTrans.BaseResponse> SelectTicketInfo_Vip(JObject requestData, long mallId)
        {
            var request = requestData.ToObject<Models.TechTrans.SelectTicketInfoVipRequest>();
            //获取会员资料
            var mallcardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new Mc.ClientUser.Service.ContractModel.MallCardGetRequest()
            {
                MallID = mallId,
                CardNO = request.VipCode,
            });
            if (mallcardRes.Code != 1 || mallcardRes.Data == null)
            {
                return new Models.TechTrans.BaseResponse()
                {
                    Code = mallcardRes.Code,
                    Message = mallcardRes.Message,
                    Header = new Models.TechTrans.BaseResponseHeader()
                    {
                        errcode = "3",
                        errmsg = "无效访问",
                    }
                };
            }
            //获取券包
            var couponsRes = await Services.CouponCenterService.GetMyCouponListAsync(new Mc.Coupon.API.ContractModel.DTO.V1.QueryCoupon.GetMyCouponListParam()
            {
                MallID = mallId,
                UserID = mallcardRes.Data.UID,
                //只查询停车券
                CouponTypeList = new List<Mc.CouponCenter.Enum.CardVoucherType>() { Mc.CouponCenter.Enum.CardVoucherType.ParkingTicket },
                SearchType = 1,//可用券
            });
            if (couponsRes.Code != Mc.Coupon.API.ClientCode.APIClientCode.Success)
            {
                return new Models.TechTrans.BaseResponse()
                {
                    Code = mallcardRes.Code,
                    Message = mallcardRes.Message,
                    Header = new Models.TechTrans.BaseResponseHeader()
                    {
                        errcode = "1",
                        errmsg = "系统异常",
                    }
                };
            }

            var res = GetResponse<List<Models.TechTrans.SelectTicketInfoVipResponseItem>>();

            foreach (var item in couponsRes.Data)
            {
                var coupon = new Models.TechTrans.SelectTicketInfoVipResponseItem()
                {
                    TicketId = item.CouponID.ToString(),
                    SerialId = item.VCode,
                    TicketDesci = item.ValidityPeriodDescNew,
                    EffectDate = item.EnableTime.ToDateTimeString(),
                    ExpiryDate = item.OverdueTime.ToDateTimeString(),
                    MinAmt = (decimal)item.InsteadMoney,
                    MaxAmt = (decimal)item.InsteadMoney,
                    TicketType = "0"
                };
                res.Data.Add(coupon);
            }
            res.success = true;
            return res;
        }

        private async Task<Models.TechTrans.BaseResponse> TicketPay(JObject requestData, long mallId)
        {
            var request = requestData.ToObject<Models.TechTrans.TicketPayRequest>();
            //获取会员资料
            var mallcardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new Mc.ClientUser.Service.ContractModel.MallCardGetRequest()
            {
                MallID = mallId,
                CardNO = request.VipCode,
            });
            if (mallcardRes.Code != 1 || mallcardRes.Data == null)
            {
                return new Models.TechTrans.BaseResponse()
                {
                    Code = mallcardRes.Code,
                    Message = mallcardRes.Message,
                    Header = new Models.TechTrans.BaseResponseHeader()
                    {
                        errcode = "3",
                        errmsg = "无效访问",
                    }
                };
            }

            var res = GetResponse<Models.TechTrans.TicketPayResponse>();
            if (request.SalesData_Ticket == null)
            {
                //res.Code = (int)ResponseCode.ParamError;
                //res.Message = ResponseCode.ParamError.Description();
                //res.Header.errcode = "0";
                //return res;
                return ParamError() as Models.TechTrans.BaseResponse;
            }
            //未传入订单号时自动生成
            if (string.IsNullOrWhiteSpace(request.SalesData_Ticket.TransactionId))
            {
                request.SalesData_Ticket.TransactionId = Guid.NewGuid().ToString();
            }

            var couponDatas = new List<Mc.Custom.ClientApp.Service.ContractModel.TechTrans.TechTransParkCouponData.Coupon>();
            //券检查
            //int pageSize = 3;
            //for (int i = 0; i < request.SerialId.Count; i += pageSize)
            //{
            //    var vcodes = request.SerialId.Skip(i).Take(pageSize);
            //    var checkTasks = new List<Task<Mc.Coupon.API.ContractModel.APIResponse<Mc.Coupon.API.ContractModel.DTO.V1.OperatingCoupon.CheckVCodeModel>>>();
            foreach (var item in request.SerialId)
            {
                var checkRes = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.CheckVCode(new Mc.Coupon.API.ContractModel.DTO.V1.OperatingCoupon.CheckVCodeParam()
                {
                    MallID = mallId,
                    VCode = item,
                    ChangeChannel = (Mc.CouponCenter.Enum.CouponChangeChannelV2)65,
                });
                //checkTasks.Add(checkRes);
                if (checkRes.Code != Mc.Coupon.API.ClientCode.APIClientCode.Success)
                {
                    return new Models.TechTrans.BaseResponse()
                    {
                        Code = (int)checkRes.Code,
                        Message = checkRes.Message,
                        Header = new Models.TechTrans.BaseResponseHeader()
                        {
                            errcode = "1",
                            errmsg = "无法核销券",
                        }
                    };
                }

                var saveCouponOrder = new Mc.Custom.ClientApp.Service.ContractModel.TechTrans.TechTransParkCouponData.Coupon()
                {
                    VCode = item,
                };
                foreach (var couponInfo in checkRes.Data.CouponInfos)
                {
                    if (couponInfo.VCode == item)
                    {
                        var insteadMoney = (decimal)couponInfo.InsteadMoney;
                        //计算总抵扣金额
                        res.Data.canUseAmount += insteadMoney;
                        saveCouponOrder.InsteadMoney += insteadMoney;

                        if (request.IsWriteOff == false)
                        {
                            res.Data.TicketTxDateTime = couponInfo.EnableTime.ToDateTimeString();
                            res.Data.CRC = Guid.NewGuid().ToString();
                            res.Data.TransactionId = request.SalesData_Ticket.TransactionId;
                            res.Data.TicketStatus = couponInfo.UseState == Mc.CouponCenter.Enum.UseCouponState.Normal ? "0" : "1";
                        }
                    }
                }
                couponDatas.Add(saveCouponOrder);
            }
            //检查兑换金额
            if (request.RedemptionAmount != 0.01m)
            {
                if (request.RedemptionAmount > couponDatas.Sum(o => o.InsteadMoney))
                {
                    res.Code = (int)ResponseCode.Fail;
                    res.Message = ResponseCode.Fail.Description();
                    res.Header.errcode = "3";
                    res.Header.errmsg = "抵扣金额大于券面额";
                    return res;
                }

            }

            //仅检查
            if (request.IsWriteOff == false)
            {
                res.success = true;
                return res;
            }
            var mallInfo = Mc.Mall.Client.APIClient.GetInstance.GetMallInfo(new Mc.Mall.Service.ContractModel.GetMallInfoRequest()
            {
                MallID = mallId,
            });
            //券核销
            var useRes = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.Use(new Mc.Coupon.API.ContractModel.DTO.V1.OperatingCoupon.UseCouponParam()
            {
                MallID = mallId,
                ChangeChannel = (Mc.CouponCenter.Enum.CouponChangeChannelV2)65,
                ChangePlatform = Mc.CouponCenter.Enum.CouponChangePlatformV2.Other,
                IsAllSuccess = true,
                MallName = mallInfo.Data.MallName,
                OperatorID = 1,
                OperatorName = "长宁八八定制停车券核销",
                OrderNo = request.SalesData_Ticket.TransactionId,
                ThirdOperator = "科拓",
                UseInfoList = request.SerialId.Select(o => new Mc.Coupon.API.ContractModel.DTO.V1.OperatingCoupon.UseCoupon_Input()
                {
                    VCode = o,
                }).ToList(),
                TradeSerialNo = request.SalesData_Ticket.DocNo,
                UseShopName = request.SalesData_Ticket.StoreId,
                POSID = request.SalesData_Ticket.TillId,
            });

            if (useRes.Code == Mc.Coupon.API.ClientCode.APIClientCode.Success)
            {
                //保存订单信息
                await Mc.Custom.Client.APIClient.GetInstance.OuterAPITechTransParkCouponUseOrderSave(new Mc.Custom.ClientApp.Service.ContractModel.TechTrans.TechTransParkCouponOrderSaveRequest()
                {
                    MallId = mallId,
                    MallName = mallInfo.Data.MallName,
                    OrderInfo = new Mc.Custom.ClientApp.Service.ContractModel.TechTrans.TechTransParkCouponData()
                    {
                        UID = mallcardRes.Data.UID,
                        CardNo = mallcardRes.Data.CardNo,
                        OrderNo = request.SalesData_Ticket.TransactionId,
                        TradeSerialNo = request.SalesData_Ticket.DocNo,
                        InsteadMoney = couponDatas.Sum(o => o.InsteadMoney),
                        Coupons = couponDatas,
                    },
                });
                foreach (var item in useRes.Data.UseInfoList)
                {
                    res.Data.TicketTxDateTime = item.OperatorTime.ToDateTimeString();
                    res.Data.CRC = Guid.NewGuid().ToString();
                    res.Data.TransactionId = request.SalesData_Ticket.TransactionId;
                    res.Data.TicketStatus = "1";
                }
                res.success = true;
            }
            else
            {
                res.Code = (int)useRes.Code;
                res.Message = useRes.Message;
                res.Header.errcode = "1";
                res.Header.errmsg = "券核销失败";
            }
            return res;
        }

        private async Task<Models.TechTrans.BaseResponse> TicketReturn(JObject requestData, long mallId)
        {
            var res = GetResponse<Models.TechTrans.TicketReturnResponse>();
            var request = requestData.ToObject<Models.TechTrans.TicketReturnRequest>();
            //查询订单信息
            var orderRes = await Mc.Custom.Client.APIClient.GetInstance.OuterAPITechTransParkCouponUseOrderQuery(new Mc.Custom.ClientApp.Service.ContractModel.TechTrans.TechTransParkCouponOrderQueryRequest()
            {
                MallId = mallId,
                OrderNo = request.Parent_TransactionId
            });
            if (orderRes.Code != 1 || orderRes.Data == null)
            {
                res.Code = orderRes.Code;
                res.Message = orderRes.Message;
                res.Header.errcode = "1";
                res.Header.errmsg = res.Message;
                return res;
            }
            //券撤销核销检查
            var cancelCheckRes = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.CancelVerifiCheck(new Mc.Coupon.API.ContractModel.DTO.V1.OperatingCoupon.CancelVerifiParam()
            {
                ChangeChannel = (Mc.CouponCenter.Enum.CouponChangeChannelV2)65,
                ChangePlatform = Mc.CouponCenter.Enum.CouponChangePlatformV2.Other,
                ChangePeopleID = 1,
                ChangePeople = "长宁八八定制停车券核销",
                CouponInfoList = orderRes.Data.Coupons.Select(o => new Mc.Coupon.API.ContractModel.DTO.V1.OperatingCoupon.CouponInfo_CancelVerifiParam()
                {
                    MallID = mallId,
                    CancelTypeList = new List<Mc.CouponCenter.Enum.CancelType>() { Mc.CouponCenter.Enum.CancelType.Orther },
                    VCode = o.VCode,
                    CancelDesc = "第三方发起撤销核销",
                }).ToList(),
            });
            if (cancelCheckRes.Code != Mc.Coupon.API.ClientCode.APIClientCode.Success)
            {
                res.Code = (int)cancelCheckRes.Code;
                res.Message = cancelCheckRes.Message;
                res.Header.errcode = "1";
                res.Header.errmsg = "券无法撤销核销";
                return res;
            }
            //券撤销核销
            var cancelRes = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.CancelVerifi(new Mc.Coupon.API.ContractModel.DTO.V1.OperatingCoupon.CancelVerifiParam()
            {
                ChangeChannel = (Mc.CouponCenter.Enum.CouponChangeChannelV2)65,
                ChangePlatform = Mc.CouponCenter.Enum.CouponChangePlatformV2.Other,
                ChangePeopleID = 1,
                ChangePeople = "长宁八八定制停车券核销",
                CouponInfoList = orderRes.Data.Coupons.Select(o => new Mc.Coupon.API.ContractModel.DTO.V1.OperatingCoupon.CouponInfo_CancelVerifiParam()
                {
                    MallID = mallId,
                    CancelTypeList = new List<Mc.CouponCenter.Enum.CancelType>() { Mc.CouponCenter.Enum.CancelType.Orther },
                    VCode = o.VCode,
                    CancelDesc = "第三方发起撤销核销",
                }).ToList(),
            });
            if (cancelRes.Code != Mc.Coupon.API.ClientCode.APIClientCode.Success)
            {
                res.Code = (int)cancelCheckRes.Code;
                res.Message = cancelCheckRes.Message;
                res.Header.errcode = "1";
                res.Header.errmsg = "撤销核销失败";
                return res;
            }
            //删除留存订单
            await Mc.Custom.Client.APIClient.GetInstance.OuterAPITechTransParkCouponUseOrderRemove(new Mc.Custom.ClientApp.Service.ContractModel.TechTrans.TechTransParkCouponOrderQueryRequest()
            {
                MallId = mallId,
                OrderNo = request.Parent_TransactionId,
            });

            res.Data.TransactionId = request.Parent_TransactionId;
            res.Data.TicketInfo_List = new List<Models.TechTrans.TicketReturnResponse.TicketInfo>();

            foreach (var item in cancelRes.Data.CouponInfoList)
            {
                var couponRes = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.CouponByIDOrVCodeAsync(new Mc.Coupon.API.ContractModel.DTO.V1.QueryCoupon.CouponByIDOrVCodeParam()
                {
                    MallID = mallId,
                    VCode = item.VCode,
                });
                if (couponRes.Code == Mc.Coupon.API.ClientCode.APIClientCode.Success)
                {
                    res.Data.TicketInfo_List.Add(new Models.TechTrans.TicketReturnResponse.TicketInfo()
                    {
                        SerialId = couponRes.Data.VCode,
                        EffectDate = couponRes.Data.EnableTime.ToDateTimeString(),
                        ExpiryDate = couponRes.Data.OverdueTime.ToDateTimeString(),
                        MinAmt = couponRes.Data.InsteadMoney.ToString(),
                        MaxAmt = couponRes.Data.InsteadMoney.ToString(),
                        TicketDesci = couponRes.Data.Desc,
                        TicketId = couponRes.Data.CouponID.ToString(),
                        TicketType = "0",
                    });
                }
            }
            res.success = true;
            return res;
        }

        private async Task<Models.TechTrans.BaseResponse> GetOpenidOrCarNumberWebService(JObject requestData, long mallId)
        {
            var request = requestData.ToObject<Models.TechTrans.GetOpenidOrCarNumberWebServiceRequest>();
            var userRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(new Mc.ClientUser.Service.ContractModel.UserGetRequest()
            {
                MallID = mallId,
                Mobile = request.Mobile,
                SNSType = Mc.Mall.Enum.SNSType.WeiXin,
                OpenID = request.Openid,
                IsQueryOnlyUser = true,
            });
            if (userRes.Code != 1)
            {
                return new Models.TechTrans.BaseResponse()
                {
                    Code = userRes.Code,
                    Message = userRes.Message,
                    Header = new Models.TechTrans.BaseResponseHeader()
                    {
                        errcode = "3",
                        errmsg = userRes.Message,
                    }
                };
            }
            //获取会员资料
            var mallcardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new Mc.ClientUser.Service.ContractModel.MallCardGetRequest()
            {
                MallID = mallId,
                Mobile = request.Mobile,
            });
            if (mallcardRes.Code != 1 || mallcardRes.Data == null)
            {
                return new Models.TechTrans.BaseResponse()
                {
                    Code = mallcardRes.Code,
                    Message = mallcardRes.Message,
                    Header = new Models.TechTrans.BaseResponseHeader()
                    {
                        errcode = "3",
                        errmsg = mallcardRes.Message,
                    }
                };
            }

            var res = GetResponse<List<Models.TechTrans.GetOpenidOrCarNumberWebServiceResponse>>();
            res.Data.Add(new Models.TechTrans.GetOpenidOrCarNumberWebServiceResponse()
            {
                OpenId = userRes.Data.OpenID,
                Bonus = (decimal)mallcardRes.Data.Bonus,
                Mobile = userRes.Data.Mobile,
                VipCode = mallcardRes.Data.CardNo,
                VipCardNo = "BS" + mallcardRes.Data.CardNo,
                Grade = mallcardRes.Data.CardTitle,
                OpenCardMallId = request.MallId,
                Active = "0",
                CircleId = "BS",
                IdCardType = "0",
                IsFreeze = "0",
                IsThisCircle = "0",
                Sex = ConvertGender(userRes.Data.Gender_New),
                BirthdayYYYY = userRes.Data.Birthday?.Year.ToString(),
                BirthdayMM = userRes.Data.Birthday?.Month.ToString(),
                BirthdayDD = userRes.Data.Birthday?.Day.ToString(),
                JoinDate = mallcardRes.Data.CreateTime.ToString("yyyy/MM/dd HH:mm:ss"),
            });
            res.success = true;
            return res;
        }
        private string ConvertGender(Mc.Mall.Enum.GenderType? gender)
        {
            switch (gender)
            {
                case Mc.Mall.Enum.GenderType.Male: return "M";
                case Mc.Mall.Enum.GenderType.Female: return "F";
                case null:
                default: return "U";
            }
        }
    }
}
