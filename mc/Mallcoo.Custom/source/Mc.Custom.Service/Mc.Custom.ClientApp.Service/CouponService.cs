using Mc.ClientUser.Service.ContractModel;
using Mc.Coupon.API.ContractModel.DTO.V1.OperatingCoupon;
using Mc.CouponThird.API.Client;
using Mc.CouponThird.API.ContractModel.DTO;
using Mc.CouponThird.Enum;
using Mc.Custom.ClientApp.Repository.Coupon;
using Mc.Custom.ClientApp.Service.ContractModel;
using Mc.Custom.ClientApp.Service.ContractModel.Coupons;
using Mc.Custom.ClientApp.Service.ContractModel.LH;
using Mc.Custom.ClientApp.Service.MQBusiness;
using Mc.Custom.ClientApp.Service.MQBusiness.WuYue.CMember;
using Mc.Custom.Entity.Coupons;
using Mc.Mall.Code;
using Mc.MallCardHelper;
using MongoDB.Repository;
using Newtonsoft.Json;
using StackExchange.Redis;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Xml.Linq;
using ResponseModel = Mc.Custom.ClientApp.Service.ContractModel.ResponseModel;

namespace Mc.Custom.ClientApp.Service
{
    public class CouponService
    {
        private static CouponNotifyTaskRepo<MQCouponSendNotifyRequest> couponSendNotifyTaskRepo => RepositoryContainer.Resolve<CouponNotifyTaskRepo<MQCouponSendNotifyRequest>>();

        #region 兴业太古汇
        public static XYTGHGiftCouponSettingRepo xytghGiftCouponSettingRepo => RepositoryContainer.Resolve<XYTGHGiftCouponSettingRepo>();
        public static XYTGHGiftCouponRecordRepo xytghGiftCouponRecordRepo => RepositoryContainer.Resolve<XYTGHGiftCouponRecordRepo>();
        #endregion

        #region 券列表
        /// <summary>
        /// 兑换明细列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetCouponListResponse> GetCouponList(GetCouponListRequest request)
        {
            var res = new GetCouponListResponse();

            if (request == null || string.IsNullOrEmpty(request.Mobile))
            {
                return new GetCouponListResponse { Code = (int)CodeEnum.ParamsError, Message = CodeEnum.ParamsError.GetDesc() };
            }

            ////查询猫酷会员
            //var mallCardReq = new MallCardGetRequest() { MallID = request.MallID, UserID = request.UID };
            //var mallCardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(mallCardReq);

            //if (mallCardRes.Code != (int)CodeEnum.Success)
            //{
            //    res.Code = mallCardRes.Code;
            //    res.Message = mallCardRes.Message;
            //    return res;
            //}

            //mallCardRes.Data.Mobile = "13186972613";

            //request.Mobile = "13186972613";
            //request.CouponStatus = 0;
            var couponListResult = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
            {
                MallID = request.MallID,
                Method = "GetCouponList",
                Args = new List<string> { request.Mobile, request.CouponStatus.ToString() }
            })).ConfigureAwait(false);
            //couponListResult.Code = -1;
            if (couponListResult.Code == -1)
            {
                return new GetCouponListResponse { Code = (int)CodeEnum.TimeOut, Message = "服务繁忙，请稍后重试" };
            }

            if (couponListResult.Code != (int)CodeEnum.Success)
            {
                return new GetCouponListResponse { Code = (int)CodeEnum.Error, Message = couponListResult.Message.Contains("接口被禁用") ? "服务繁忙，请稍后重试" : couponListResult.Message };
            }

            var model = JsonConvert.DeserializeObject<GetCouponListModel>(couponListResult.Data);
            res.Data = model;
            return res;

        }

        public async Task<LhCouponListResponse> GetLHCouponList(LhCouponListRequest request)
        {
            var mallCardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new MallCardGetRequest
            {
                MallID = request.MallID,
                UserID = request.UID
            });
            if (mallCardRes.Code != 1)
            {
                return new LhCouponListResponse { Code = 0, Message = mallCardRes.Message };
            }

            var param = new Dictionary<string, string>() {
                    {"CheckMemberType","1"},
                    {"CheckMemberKey",mallCardRes.Data.RefID},
                    {"ClientSystemTime",DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")}
            };
            var couponListResult = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
            {
                MallID = request.MallID,
                Method = "GetExchangeGiftHistory",
                Args = new List<string> { JsonConvert.SerializeObject(param) }
            })).ConfigureAwait(false);
            if (couponListResult.Code == -1)
            {
                return new LhCouponListResponse { Code = (int)CodeEnum.TimeOut, Message = "服务繁忙，请稍后重试" };
            }

            if (couponListResult.Code != (int)CodeEnum.Success)
            {
                return new LhCouponListResponse { Code = (int)CodeEnum.Error, Message = couponListResult.Message.Contains("接口被禁用") ? "服务繁忙，请稍后重试" : couponListResult.Message };
            }

            var resultObj = Newtonsoft.Json.JsonConvert.DeserializeObject<dynamic>(couponListResult.Data);
            var coupons = new List<GiftCouponModel>();
            if (resultObj.Status != -1)
            {
                coupons = Newtonsoft.Json.JsonConvert.DeserializeObject<List<GiftCouponModel>>(resultObj.Gifts.ToString());
            }
            if (coupons.Count > 0)
            {
                if (request.CouponStatus == -1)
                {
                    coupons = coupons.Where(e => e.GiftStatus != 1).ToList();
                }
                else
                {
                    coupons = coupons.Where(e => e.GiftStatus == 1).ToList();
                }
            }

            return new LhCouponListResponse
            {
                Code = 1,
                Data = coupons
            };
        }

        public async Task<ContractModel.DLYY.DLYYCouponListReponse> GetDLYYCouponList(Mc.Custom.ClientApp.Service.ContractModel.DLYY.DLYYCouponListRequest request)
        {
            var result = new ContractModel.DLYY.DLYYCouponListReponse();

            #region 测试数据
            //request.MallID = 10098;
            //if (request.pageIndex > 1)
            //{
            //    if (request.pageIndex == 2)
            //    {
            //        result.Data = JsonConvert.DeserializeObject<ContractModel.DLYY.DLYYCouponModel>(
            //        "{\"errCode\":0,\"errMsg\":\"OK\",\"count\":\"31\",\"data\":[{\"cardCode\":\"1805091354480B1\",\"amount\":\"100.0\",\"balance\":\"100.0\",\"startTime\":\"2018 - 05 - 09\",\"endTime\":\"2018-05-15\",\"type\":\"A\",\"userType\":\"重复使用\"}]}");
            //    }
            //    else
            //    {
            //        result.Data = JsonConvert.DeserializeObject<ContractModel.DLYY.DLYYCouponModel>("{\"errCode\":1,\"errMsg\":\"无消费\"}");
            //    }
            //}
            //else
            //{
            //    result.Data = JsonConvert.DeserializeObject<ContractModel.DLYY.DLYYCouponModel>("{\"errCode\":0,\"errMsg\":\"OK\",\"count\":\"31\",\"data\":[{\"cardCode\":\"1805091354480B1\",\"amount\":\"100.0\",\"balance\":\"100.0\",\"startTime\":\"2018-05-09\",\"endTime\":\"2018-05-15\",\"type\":\"A\",\"userType\":\"重复使用\"},{\"cardCode\":\"1805011900130B1\",\"amount\":\"100.0\",\"balance\":\"0.0\",\"startTime\":\"2018-04-27\",\"endTime\":\"2018-05-06\",\"type\":\"A\",\"userType\":\"重复使用\"},{\"cardCode\":\"1805011859160B1\",\"amount\":\"250.0\",\"balance\":\"0.0\",\"startTime\":\"2018-04-27\",\"endTime\":\"2018-05-06\",\"type\":\"A\",\"userType\":\"重复使用\"},{\"cardCode\":\"1804151112040B1\",\"amount\":\"100.0\",\"balance\":\"0.0\",\"startTime\":\"2018-04-12\",\"endTime\":\"2018-04-19\",\"type\":\"A\",\"userType\":\"重复使用\"},{\"cardCode\":\"1804151111160B1\",\"amount\":\"100.0\",\"balance\":\"0.0\",\"startTime\":\"2018-04-12\",\"endTime\":\"2018-04-19\",\"type\":\"A\",\"userType\":\"重复使用\"},{\"cardCode\":\"1804151110280B1\",\"amount\":\"250.0\",\"balance\":\"0.0\",\"startTime\":\"2018-04-12\",\"endTime\":\"2018-04-19\",\"type\":\"A\",\"userType\":\"重复使用\"},{\"cardCode\":\"1804151003480B1\",\"amount\":\"100.0\",\"balance\":\"0.0\",\"startTime\":\"2018-04-12\",\"endTime\":\"2018-04-19\",\"type\":\"A\",\"userType\":\"重复使用\"},{\"cardCode\":\"1804151002380B1\",\"amount\":\"350.0\",\"balance\":\"0.0\",\"startTime\":\"2018-04-12\",\"endTime\":\"2018-04-19\",\"type\":\"A\",\"userType\":\"重复使用\"},{\"cardCode\":\"1804151002010B1\",\"amount\":\"500.0\",\"balance\":\"0.0\",\"startTime\":\"2018-04-12\",\"endTime\":\"2018-04-19\",\"type\":\"A\",\"userType\":\"重复使用\"},{\"cardCode\":\"1804141205280B1\",\"amount\":\"500.0\",\"balance\":\"0.0\",\"startTime\":\"2018-04-12\",\"endTime\":\"2018-04-19\",\"type\":\"A\",\"userType\":\"重复使用\"}]}");
            //}
            //if (result.Data.data != null)
            //{
            //    result.Data.data = result.Data.data.Select(o => new ContractModel.DLYY.DLYYCouponModelData() { amount = o.amount, balance = o.balance, cardCode = o.cardCode, endTime = o.endTime.Replace("-", "."), startTime = o.startTime.Replace("-", "."), type = o.type, useType = o.useType }).ToList();
            //}
            //return result;
            #endregion

            var mallCardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new MallCardGetRequest
            {
                MallID = request.MallID,
                UserID = request.UID,
                Mobile = request.Mobile
            });
            if (mallCardRes.Code == 1)
            {
                var anyResult = await Task.Factory.StartNew(() => MallCardOutSideHelper.Any(request.MallID, "GetElectronic", new List<string>() { mallCardRes.Data.RefID, request.CouponStatus, request.pageIndex + "", request.pageSize + "" })).ConfigureAwait(false);
                if (anyResult.m == 1)
                {
                    var couponModel = JsonConvert.DeserializeObject<ContractModel.DLYY.DLYYCouponModel>(anyResult.d.Response.Trim());

                    result.Data = couponModel;
                    //券有效状态判断
                    result.Data.data = couponModel.data.Select(o => { o.status = (o.amount > 0 && DateTime.Parse(o.startTime) <= DateTime.Now && DateTime.Parse(o.endTime).AddDays(1) > DateTime.Now) ? 1 : 2; return o; }).ToList();

                }
                else
                {
                    result.Code = 0;
                }
            }
            return result;
        }

        public async Task<ContractModel.MBT.MBTCouponListResponse> GetMBTCouponList(ContractModel.MBT.MBTCouponListRequest request)
        {
            var result = new ContractModel.MBT.MBTCouponListResponse();
            var mallCardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new MallCardGetRequest
            {
                MallID = request.MallID,
                UserID = request.UID
            });
            if (mallCardRes.Code == 1)
            {
                var param = new Dictionary<string, string>()
                {
                    {"CardNo",mallCardRes.Data.RefID},
                };
                var couponListResult = await Task.Factory.StartNew(() => MallCardOutSideHelper.Any(request.MallID, "GetCoupon", new List<string>() { mallCardRes.Data.RefID })).ConfigureAwait(false);

                if (couponListResult.m == 1)
                {
                    result.Data = new List<ContractModel.MBT.MBTCouponListModel>();
                    XDocument xml = XDocument.Parse(couponListResult.d.Response);
                    string xns = "http://schemas.xmlsoap.org/soap/envelope/";
                    string xns2 = "http://tempuri.org/";
                    var xmlCoupons = xml.Element(XName.Get("Envelope", xns)).Element(XName.Get("Body", xns)).Element(XName.Get("GetVipCouponResponse", xns2)).Element(XName.Get("coupons", xns2)).Elements(XName.Get("Coupon", xns2));
                    foreach (var item in xmlCoupons)
                    {
                        var coupon = new ContractModel.MBT.MBTCouponListModel()
                        {
                            Name = item.Element(XName.Get("CouponTypeName", xns2)).Value,
                            balance = double.Parse(item.Element(XName.Get("Balance", xns2)).Value),
                            date_valid = item.Element(XName.Get("ValidDate", xns2)).Value
                        };
                        coupon.status = DateTime.Parse(coupon.date_valid).AddDays(1) > DateTime.Now ? 1 : 0;
                        result.Data.Add(coupon);
                    }
                }
                else
                {
                    result.Code = 0;
                    result.Message = couponListResult._e;
                }
            }
            else
            {
                result.Code = 0;
                result.Message = mallCardRes.Message;
            }
            return result;
        }


        public async Task<ContractModel.DLYY.DLYYCouponListReponse> GetZxtfCouponList(Mc.Custom.ClientApp.Service.ContractModel.DLYY.DLYYCouponListRequest request)
        {
            var result = new ContractModel.DLYY.DLYYCouponListReponse();

            var mallCardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new MallCardGetRequest
            {
                MallID = request.MallID,
                UserID = request.UID
            });
            if (mallCardRes.Code == 1)
            {
                var anyResult = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
                {
                    MallID = request.MallID,
                    Method = "GetCouponList",
                    Args = new List<string> {
                        "1",
                        mallCardRes.Data.RefID,
                        request.CouponStatus,
                        request.pageSize.ToString(),
                        request.pageIndex.ToString()
                    }
                })).ConfigureAwait(false);
                if (anyResult.Code == 1)
                {
                    var couponModel = JsonConvert.DeserializeObject<List<ContractModel.DLYY.DLYYCouponModelData>>(anyResult.Data);

                    result.Data = new ContractModel.DLYY.DLYYCouponModel
                    {
                        data = couponModel
                    };
                }
                else
                {
                    result.Code = 0;
                }
            }
            return result;
        }

        #endregion

        #region 第三方券操作
        /// <summary>
        /// 查询第三方券列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetThirdCouponListResponse> GetThirdCouponList(GetThirdCouponListRequest request)
        {
            var response = new GetThirdCouponListResponse();
            // 历史券
            if (request.CouponStatus == -1)
            {
                request.CouponStatus = 0;// 无对应接口，暂时查全量
            }
            var couponList = await CouponThirdAPIClient.GetInstance.CouponListAsync(new CouponThird.API.ContractModel.DTO.CouponListParam
            {
                CouponType = (CouponType)request.CouponType,
                MallID = request.MallID,
                State = (CouponStatus)request.CouponStatus,
                UserId = request.UID,
                PageIndex = request.PageIndex,
                PageSize = request.PageSize,
            });
            if (couponList.Code == CouponThird.ClientCode.APIClientCode.Success)
            {
                //response.Count = Convert.ToInt32(couponList.Data.TotalCount);
                response.Data = Mc.Util.ModelConverter.ConvertObject<List<CouponListModelEntity>, List<ThirdCoupon>>(couponList.Data.CouponList);
            }
            return response;
        }

        /// <summary>
        /// 查询第三方券详情
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetThirdCouponDetailResponse> GetThirdCouponDetail(GetThirdCouponDetailRequest request)
        {
            var response = new GetThirdCouponDetailResponse
            {
                Code = 1
            };
            var data = new ThirdCouponDetail();

            var couponDetail = await CouponThirdAPIClient.GetInstance.CouponDetailAsync(new CouponDetailParam
            {
                MallID = request.MallID,
                UserID = request.UID,
                Code = request.Code
            });
            if (couponDetail.Code == CouponThird.ClientCode.APIClientCode.Success && couponDetail.Data != null)
            {
                data.Coupon = Mc.Util.ModelConverter.ConvertObject<CouponDetailModel, ThirdCoupon>(couponDetail.Data);
                var couponProductDetail = await CouponThirdAPIClient.GetInstance.RuleDetailAsync(new RuleDetailParam
                {
                    MallID = request.MallID,
                    RuleCode = data.Coupon.ProductId
                });
                if (couponProductDetail.Code == CouponThird.ClientCode.APIClientCode.Success && couponProductDetail.Data != null)
                {
                    data.Product = Mc.Util.ModelConverter.ConvertObject<RuleDetailModel, ThirdCouponProduct>(couponProductDetail.Data);
                }
                else
                {
                    data.Product = new ThirdCouponProduct();
                }
            }
            else
            {
                response.Code = 0;
                response.Message = couponDetail.Message;
            }
            response.Data = data;
            return response;
        }

        /// <summary>
        /// 查询券商品详情
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetThirdCouponProductDetailResponse> GetThirdCouponProductDetail(GetThirdCouponProductDetailRequest request)
        {
            var response = new GetThirdCouponProductDetailResponse
            {
                Code = 1
            };
            var couponProductDetail = await CouponThirdAPIClient.GetInstance.RuleDetailAsync(new RuleDetailParam
            {
                MallID = request.MallID,
                RuleCode = request.ProductId
            });

            if (couponProductDetail.Code == CouponThird.ClientCode.APIClientCode.Success && couponProductDetail.Data != null)
            {
                response.Data = Mc.Util.ModelConverter.ConvertObject<RuleDetailModel, ThirdCouponProduct>(couponProductDetail.Data);
            }
            else
            {
                response.Code = 0;
                response.Message = couponProductDetail.Message;
            }
            return response;
        }
        #endregion

        #region 消息订阅处理
        /// <summary>
        /// 消息订阅 - 券发放
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<Service.ContractModel.MQ.MQNoResultResponse> MQCouponSendNotify(MQCouponSendNotifyRequest request)
        {
            var lockKey = $"MQCouponSend:{request.MallType}:{request.Data.VCode}";
            // 加分布式锁
            var isLock = await RedisServiceClient.CacheInstance.Database.LockTakeAsync(lockKey, 1, TimeSpan.FromMinutes(2));
            if (!isLock)
                return new Service.ContractModel.MQ.MQNoResultResponse() { Code = 1, Message = "重复调用" };

            switch (request.MallType)
            {
                case "XYTGH":
                    return await XYTGHMQCouponSendNotify(request.Data);
                case "WSSH":
                    return await WSSHCouponSendNotifyAsync(request.Data);
                case "ZYDataSync":
                    return await CouponSendNotifyService.CouponSendNotify_ZhuoYueGroup(request.Data);
                case "QTTGL":
                    return await QTTGLService.MQCouponSendNotify(request.Data);
            }

            return new Service.ContractModel.MQ.MQNoResultResponse() { Code = 1 };
        }
        /// <summary>
        /// 消息订阅 - 券核销
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<Service.ContractModel.MQ.MQNoResultResponse> MQCouponUseNotify(MQCouponUseNotifyRequest request)
        {
            if (!string.IsNullOrWhiteSpace(request.MallType))
            {
                switch (request.MallType)
                {
                    case "XYTGH":
                        return await XYTGHMQCouponUseNotify(request.Data);
                    case "LyhCoupon":
                        return await CouponUserNotifyService.Lyh_CouponUseNotify(request, xytghGiftCouponSettingRepo);
                    case "FuYuGroup":
                        return await CouponUserNotifyService.FuYuGroup_CouponUseNotify(request);
                    case "TGL":
                        return await TGLService.MQCouponUseNotify(request.Data);
                    case "BFC":
                        return await BFCService.MQCouponUseNotify(request);
                    case "WYMember":
                        return await WuYueCMemberService.wuyue_CouponUseNotify(request);
                    case "WYGroupCouponUse":
                        return await WuYueCMemberService.MarketingProductRelatedCouponUseNotify(request);
                    case "RHZD":// 仁恒置地券核销
                        return await ZDGCService.MQCouponUseNotify(request);
                    case "THGC":// 天环广场券核销
                        return await THGCService.MQCouponUseNotify(request);
                    case "ZYDataSync":
                        return await CouponUserNotifyService.CouponUseNotify_ZhuoYueGroup(request.Data);
                    case "XTD":
                        return await XTDService.MQCouponUseNotify(request);
                    case "MinFa":
                        return await MinFaService.MQCouponUseNotify(request.Data);
                    case "SLTTGL":
                        return await SLTTGLService.MQCouponUseNotify(request.Data);
                    case "XTD_INVITE_NEW":
                        return await XTDService.MQCouponUseNotify_InviteNew(request);
                    case "SyncToTrdYitianHolidayPlaza":
                        return await new Service.SyncToTrd.SyncToTrdYitianHolidayPlazaService().CouponUseAsync(request.Data);
                    case "QTTGL":
                        return await QTTGLService.MQCouponUseNotify(request.Data);
                    default:
                        return new Service.ContractModel.MQ.MQNoResultResponse() { Code = 0, Message = $"无此业务-{request.MallType}" };
                }
            }
            return new Service.ContractModel.MQ.MQNoResultResponse() { Code = -1, Message = "参数异常" };
        }

        /// <summary>
        /// 消息订阅 - 撤销券核销
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<Service.ContractModel.MQ.MQNoResultResponse> MQCouponCancelUseNotify(MQCouponCancelUseNotifyRequest request)
        {
            switch (request.MallType)
            {
                case "WYGroupCouponUse":
                    return await WuYueCMemberService.MarketingProductRelatedCouponCancelUseNotify(request.Data);
                case "TGL":
                    return await TGLService.MQCouponCancelUseNotify(request.Data);
                case "SLTTGL":
                    return await SLTTGLService.MQCouponCancelUseNotify(request.Data);
                case "QTTGL":
                    return await QTTGLService.MQCouponCancelUseNotify(request.Data);
            }

            return new Service.ContractModel.MQ.MQNoResultResponse() { Code = 1 };
        }

        /// <summary>
        /// 消息订阅 - 券过期
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<Service.ContractModel.MQ.MQNoResultResponse> MQCouponExpireNotify(ContractModel.MQ.MQBaseRequest<ContractModel.MQ.MQCouponExpireNotifyModel> request)
        {
            var lockKey = $"MQCouponExpire:{request.MallType}:{request.Data.CouponID}";
            // 加分布式锁
            var isLock = await RedisServiceClient.CacheInstance.Database.LockTakeAsync(lockKey, 1, TimeSpan.FromMinutes(2));
            if(!isLock)
                return new Service.ContractModel.MQ.MQNoResultResponse() { Code = 1,Message = "重复调用" };
            switch (request.MallType)
            {
                case "TGL":
                    return await TGLService.MQCouponExpireNotify(request.Data);
                case "BFC":
                    return await BFCService.MQCouponExpireNotify(request.Data);
                case "THGC":
                    return await THGCService.MQCouponExpireNotify(request.Data);
                case "QTTGL":
                    return await QTTGLService.MQCouponExpireNotify(request.Data);
                case "SLTTGL":
                    return await SLTTGLService.MQCouponExpireNotify(request.Data);
            }

            return new Service.ContractModel.MQ.MQNoResultResponse() { Code = 1 };
        }

        /// <summary>
        /// 消息订阅 - 券作废
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<Service.ContractModel.MQ.MQNoResultResponse> MQCouponInvalidNotify(ContractModel.MQ.MQBaseRequest<ContractModel.MQ.MQCouponInvalidNotifyModel> request)
        {
            switch (request.MallType)
            {
                case "TGL":
                    return await TGLService.MQCouponInvalidNotify(request.Data);
                case "SLTTGL":
                    return await SLTTGLService.MQCouponInvalidNotify(request.Data);
            }

            return new Service.ContractModel.MQ.MQNoResultResponse() { Code = 1 };
        }

        /// <summary>
        /// 消息订阅 - 券同步 - 定制自有
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<Service.ContractModel.MQ.MQNoResultResponse> MQCustomCouponSyncNotify(ContractModel.MQ.MQCouponSyncRequest request)
        {
            switch (request.MallType)
            {
                case "WSSH":
                    return await WSService.CouponSyncRetry(request, 1);
            }

            return Service.ContractModel.MQ.MQNoResultResponse.MQNoResultResponseSuccess();
        }

        //public static async Task<Service.ContractModel.MQ.MQNoResultResponse> MQCouponSendMultipleNotify(MQCouponSendNotifyMultipleRequest request)
        //{
        //    //存储到数据库
        //    var taskList = request.Data.Select(o => new CouponNotifyTask<MQCouponSendNotifyRequest>() { MallID = o.Data.MallID, NotifyType = 1, MallType = request.MallType, UID = o.Data.UserID, TraceID = o.Data.TraceID, NotifyData = o });
        //    await couponSendNotifyTaskRepo.SaveNewTaskList(taskList);

        //    return new Service.ContractModel.MQ.MQNoResultResponse() { Code = 1 };
        //}

        public static async Task<Service.ContractModel.ResponseModel<List<MQCouponSendNotifyRequest>>> GetNotifyList()
        {
            var list = await couponSendNotifyTaskRepo.GetTaskListAsync(10);
            if (list == null)
            {
                return new ContractModel.ResponseModel<List<MQCouponSendNotifyRequest>>() { Code = 0 };
            }
            else
            {
                return new ContractModel.ResponseModel<List<MQCouponSendNotifyRequest>>() { Data = list.Select(o => o.NotifyData).ToList() };
            }
        }

        public static async Task<Service.ContractModel.ResponseModel<List<long>>> GetNotifyIDList()
        {
            var list = await couponSendNotifyTaskRepo.GetTaskListAsync(10);
            if (list == null)
            {
                return new ContractModel.ResponseModel<List<long>>() { Code = 0 };
            }
            else
            {
                return new ContractModel.ResponseModel<List<long>>() { Data = list.Select(o => o.ID).ToList() };
            }
        }

        #region 兴业太古汇券同步

        public static async Task<Service.ContractModel.MQ.MQNoResultResponse> XYTGHMQCouponSendNotify(MQCouponSendNotifyModel request)
        {
            var entity = new XYTGHGiftCouponRecord()
            {
                MallID = request.MallID,
                UID = request.UserID,
                CouponName = request.Name,
                Cost = request.SingleCosts,
                SendTime = request.SendTime,
                CouponType = request.Type,
                TraceID = request.TraceID,
                OverdueTime = request.OverdueTime,
                UseCouponStatus = CouponCenter.Enum.UseCouponState.Normal,
            };
            var mallcardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new MallCardGetRequest()
            {
                MallID = request.MallID,
                UserID = request.UserID,
            });
            if (mallcardRes.Code == 1)
            {
                entity.CardNo = mallcardRes.Data.RefID;
                entity.Mobile = mallcardRes.Data.Mobile;
            }
            //查询券规则同步设置表
            var setting = await xytghGiftCouponSettingRepo.GetAsync(request.MallID, request.CardVoucherRuleID, request.SendTime);
            if (setting != null)
            {
                entity.XYTGHGiftCouponSettingID = setting.ID;
                entity.ActivityID = setting.ActivityID;
                entity.ActivityName = setting.ActivityName;
                entity.GiftID = setting.GiftID;
                entity.GiftName = setting.GiftName;
                entity.ActivityStartTime = setting.StartTime;
                entity.ActivityEndTime = setting.EndTime;
                entity.CardVoucherRuleID = setting.CardVoucherRuleID;
                entity.CardVoucherRuleNo = setting.CardVoucherRuleNo;
            }
            else
            {
                entity.CardVoucherRuleID = request.CardVoucherRuleID;
            }


            await xytghGiftCouponRecordRepo.SaveOne(entity);

            //如果有配置，就通知海鼎
            if (setting != null)
            {
                ////通知海鼎领券
                //var anyResult = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam()
                //{
                //    MallID = request.MallID,
                //    Method = "ExchangeGiftV2",
                //    Args = new List<string>()
                //    {
                //        "1",
                //        entity.GiftID,
                //        entity.CardNo,
                //        "",
                //        entity.ActivityID,
                //        entity.TraceID,
                //    }
                //})).ConfigureAwait(false);

                //if (anyResult.Code != 1)
                //{
                //    Task.Run(() =>
                //    {
                //        Task.Delay(1000).GetAwaiter().GetResult();

                //        //等待1秒
                //        //重试一次
                //        anyResult = MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam()
                //        {
                //            MallID = request.MallID,
                //            Method = "ExchangeGiftV2",
                //            Args = new List<string>()
                //        {
                //            "1",
                //            entity.GiftID,
                //            entity.CardNo,
                //            "",
                //            entity.ActivityID,
                //            entity.TraceID,
                //        }
                //        });
                //        if (anyResult.Code != 1)
                //        {
                //            entity.HDStatus = Enum.Coupon.XYTGHGiftCouponHDExchangeStatus.ExchangeFaild;
                //        }
                //        else
                //        {
                //            var _anyResData = JsonConvert.DeserializeAnonymousType(anyResult.Data, new { data = new { exchangeId = "" } });
                //            entity.HDExchangeId = _anyResData.data.exchangeId;
                //            entity.HDStatus = Enum.Coupon.XYTGHGiftCouponHDExchangeStatus.ExchangeSuccess;
                //        }
                //        xytghGiftCouponRecordRepo.SaveOne(entity).GetAwaiter().GetResult();
                //    }).GetAwaiter();
                //}
                //var anyResData = JsonConvert.DeserializeAnonymousType(anyResult.Data, new { data = new { exchangeId = "" } });
                //entity.HDExchangeId = anyResData.data.exchangeId;
                //entity.HDStatus = Enum.Coupon.XYTGHGiftCouponHDExchangeStatus.ExchangeSuccess;
                //await xytghGiftCouponRecordRepo.SaveOne(entity);
                TryManyTime(async () =>
                {
                    return await XYTGHGiftCouponSyncExchange(entity);
                }, 3, 3);
            }
            return new Service.ContractModel.MQ.MQNoResultResponse() { Code = 1 };
        }

        public static async Task<Service.ContractModel.MQ.MQNoResultResponse> XYTGHMQCouponUseNotify(MQCouponUseNotifyModel request)
        {
            if (request.OperatorShopID == 0)
            {
                //查询券规则
                var cardRes = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.CouponByIDOrVCodeAsync(new Mc.Coupon.API.ContractModel.DTO.V1.QueryCoupon.CouponByIDOrVCodeParam
                {
                    MallID = request.MallID,
                    VCode = request.VCode,
                });
                if (cardRes.Code != Mc.Coupon.API.ClientCode.APIClientCode.Success)
                {
                    return new Service.ContractModel.MQ.MQNoResultResponse() { Code = cardRes.Code.GetValue(), Message = cardRes.Message };
                }
                request.OperatorShopID = cardRes.Data.OperatorShopID;
            }

            //查询券同步记录
            var entity = await xytghGiftCouponRecordRepo.GetAsync(request.MallID, request.UserID, request.TraceID);
            if (entity != null)
            {
                entity.UseTime = request.OperatorTime;
                entity.UseSource = request.VerificationSource;
                entity.UseFrom = request.Verification;
                entity.UseShop = request.OperatorShopName;
                entity.UseShopID = request.OperatorShopID;
                entity.UseCouponStatus = CouponCenter.Enum.UseCouponState.Used;
            }
            else
            {
                return new Service.ContractModel.MQ.MQNoResultResponse() { Code = 0, Message = "未找到对应的发券同步记录" };
            }

            await xytghGiftCouponRecordRepo.SaveOne(entity);

            if (entity.HDStatus != Enum.Coupon.XYTGHGiftCouponHDExchangeStatus.ExchangeSuccess)
            {
                return new Service.ContractModel.MQ.MQNoResultResponse() { Code = 0, Message = "线下接口未兑换成功" };
            }
            ////通知海鼎核销券
            //var anyResult = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam()
            //{
            //    MallID = request.MallID,
            //    Method = "ExchangeGiftFinish",
            //    Args = new List<string>()
            //    {
            //        entity.CardNo,
            //        entity.HDExchangeId,
            //    }
            //})).ConfigureAwait(false);

            //if (anyResult.Code != 1)
            //{
            //    //等待1秒
            //    await Task.Delay(1000);
            //    //重试一次

            //    anyResult = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam()
            //    {
            //        MallID = request.MallID,
            //        Method = "ExchangeGiftFinish",
            //        Args = new List<string>()
            //    {
            //        entity.CardNo,
            //        entity.HDExchangeId,
            //    }
            //    })).ConfigureAwait(false);

            //    if (anyResult.Code != 1)
            //    {
            //        entity.HDStatus = Enum.Coupon.XYTGHGiftCouponHDExchangeStatus.FinishFaild;
            //        await xytghGiftCouponRecordRepo.SaveOne(entity);
            //        return new Service.ContractModel.MQ.MQNoResultResponse() { Code = 0, Message = anyResult.Message };
            //    }
            //}
            //entity.HDStatus = Enum.Coupon.XYTGHGiftCouponHDExchangeStatus.FinishSuccess;
            //await xytghGiftCouponRecordRepo.SaveOne(entity);
            TryManyTime(async () =>
            {
                return await XYTGHGiftCouponSyncFinish(entity);
            }, 3, 3);
            return new Service.ContractModel.MQ.MQNoResultResponse() { Code = 1 };
        }

        private static void TryManyTime(Func<Task<bool>> func, int times = 1, int second = 3)
        {
            Task.Run(async () =>
            {
                bool flag = false;
                for (int i = 0; i < times && flag == false; i++)
                {
                    await Task.Delay(i * second * 1000);
                    flag = await func();
                };
            }).GetAwaiter();
        }

        private static async Task<bool> XYTGHGiftCouponSyncExchange(XYTGHGiftCouponRecord entity)
        {
            bool flag;
            var anyResult = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam()
            {
                MallID = entity.MallID,
                Method = "ExchangeGiftV2",
                Args = new List<string>()
                    {
                        "1",
                        entity.GiftID,
                        entity.CardNo,
                        "",
                        entity.ActivityID,
                        entity.TraceID,
                    }
            })).ConfigureAwait(false);
            if (anyResult.Code == 1)
            {
                flag = true;
                var _anyResData = JsonConvert.DeserializeAnonymousType(anyResult.Data, new { data = new { exchangeId = "" } });
                entity.HDExchangeId = _anyResData.data.exchangeId;
                entity.HDStatus = Enum.Coupon.XYTGHGiftCouponHDExchangeStatus.ExchangeSuccess;
            }
            else
            {
                flag = false;
                entity.HDStatus = Enum.Coupon.XYTGHGiftCouponHDExchangeStatus.ExchangeFaild;
            }
            await xytghGiftCouponRecordRepo.SaveOne(entity);
            return flag;
        }
        private static async Task<bool> XYTGHGiftCouponSyncFinish(XYTGHGiftCouponRecord entity)
        {
            bool flag;
            var anyResult = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam()
            {
                MallID = entity.MallID,
                Method = "ExchangeGiftFinish",
                Args = new List<string>()
                {
                    entity.CardNo,
                    entity.HDExchangeId,
                }
            })).ConfigureAwait(false);

            if (anyResult.Code == 1)
            {
                flag = true;
                entity.HDStatus = Enum.Coupon.XYTGHGiftCouponHDExchangeStatus.FinishSuccess;
            }
            else
            {
                flag = false;
                entity.HDStatus = Enum.Coupon.XYTGHGiftCouponHDExchangeStatus.FinishFaild;
            }
            await xytghGiftCouponRecordRepo.SaveOne(entity);
            return flag;
        }

        public static async Task<Service.ContractModel.ResponseModel> XYTGHGiftCouponRecordImport(ContractModel.Import.BaseImportRequest request)
        {
            var res = await XYTGHGiftCouponRecordImport_MallcooCoupon(request);
            if (res.Code != 1)
            {
                await ImportService<BasicCouponInfo>.ChangeStatus(request.ID, 2);
            }
            else
            {
                await ImportService<BasicCouponInfo>.RemoveImportTempRecord(request.ID);
            }
            return res;
        }
        private static async Task<Service.ContractModel.ResponseModel> XYTGHGiftCouponRecordImport_MallcooCoupon(ContractModel.Import.BaseImportRequest request)
        {
            if (request.ID <= 0)
            {
                return new ContractModel.ResponseModel() { Message = "参数错误" };
            }
            var importData = await ImportService<BasicCouponInfo>.GetImportTempData(request.ID);
            if (importData == null)
            {
                return new ContractModel.ResponseModel() { Message = "未找到对应数据" };
            }

            //查询券信息
            var coupon = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.CouponByIDOrVCodeAsync(new Mc.Coupon.API.ContractModel.DTO.V1.QueryCoupon.CouponByIDOrVCodeParam()
            {
                MallID = importData.MallID,
                VCode = importData.VCode
            });
            if (coupon.Code != Mc.Coupon.API.ClientCode.APIClientCode.Success)
            {
                return new ContractModel.ResponseModel() { Code = (int)coupon.Code, Message = coupon.Message };
            }

            //导入所有状态的券
            //if (coupon.Data.UseState != CouponCenter.Enum.UseCouponState.Used && coupon.Data.UseState != CouponCenter.Enum.UseCouponState.Normal)
            //{
            //    return new ContractModel.ResponseModel() { Code = 1, Message = coupon.Data.UseState.Description() };
            //}

            var entity = new XYTGHGiftCouponRecord()
            {
                MallID = importData.MallID,
                UID = importData.UID,
                //CardNo = importData.CardNo,
                //Mobile = importData.Mobile,
                CardVoucherRuleNo = importData.CardVoucherRuleNo,
                CouponName = importData.CouponName,
                Cost = importData.Cost,
                SendTime = DateTime.Parse(importData.SendTime),
                CouponType = coupon.Data.Type,
                TraceID = importData.TraceID,
                //OverdueTime = importData.OverdueTime,
                UseCouponStatus = coupon.Data.UseState,

                OverdueTime = coupon.Data.OverdueTime,
            };
            if (coupon.Data.UseState == CouponCenter.Enum.UseCouponState.Used)
            {
                entity.UseTime = coupon.Data.OperatorTime;
            }

            if (coupon.Data.UseState == CouponCenter.Enum.UseCouponState.Used)
            {
                entity.UseTime = coupon.Data.OperatorTime;
            }

            var mallcardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new MallCardGetRequest()
            {
                MallID = importData.MallID,
                UserID = importData.UID,
            });
            if (mallcardRes.Code == 1)
            {
                entity.CardNo = mallcardRes.Data.RefID;
                entity.Mobile = mallcardRes.Data.Mobile;
            }

            //已保存的券记录
            XYTGHGiftCouponRecord oldRecord = null;

            //查询券规则同步设置表
            var setting = await xytghGiftCouponSettingRepo.GetAsync(entity.MallID, entity.CardVoucherRuleNo, entity.SendTime);
            if (setting != null)
            {
                entity.XYTGHGiftCouponSettingID = setting.ID;
                entity.ActivityID = setting.ActivityID;
                entity.ActivityName = setting.ActivityName;
                entity.GiftID = setting.GiftID;
                entity.GiftName = setting.GiftName;
                entity.ActivityStartTime = setting.StartTime;
                entity.ActivityEndTime = setting.EndTime;
                entity.CardVoucherRuleID = setting.CardVoucherRuleID;
                entity.CardVoucherRuleNo = setting.CardVoucherRuleNo;

                //获取已保存的券记录
                oldRecord = await xytghGiftCouponRecordRepo.GetAsync(importData.MallID, importData.UID, importData.TraceID);
            }


            await xytghGiftCouponRecordRepo.SaveOne(entity);

            //如果有配置，就通知海鼎
            if (setting != null)
            {
                //不存在记录或线下CRM兑换失败则通知
                if (oldRecord == null || oldRecord.HDStatus == Enum.Coupon.XYTGHGiftCouponHDExchangeStatus.ExchangeFaild)
                {
                    //通知海鼎领券
                    var anyResult = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam()
                    {
                        MallID = entity.MallID,
                        Method = "ExchangeGiftV2",
                        Args = new List<string>()
                    {
                        "1",
                        entity.GiftID,
                        entity.CardNo,
                        "",
                        entity.ActivityID,
                    }
                    })).ConfigureAwait(false);


                    //ExchangeGift(new MVip.Contract.Param.ExchangeGiftParam()
                    //{
                    //    MallID = request.MallID,
                    //    Count = 1,
                    //    QueryType = MVip.Code.Enum.QueryType.Mobile,
                    //    Query = entity.Mobile,
                    //    Code = entity.GiftID,
                    //    Other = entity.ActivityID,
                    //})


                    if (anyResult.Code != 1)
                    {
                        //等待1秒
                        await Task.Delay(1000);
                        //重试一次
                        anyResult = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam()
                        {
                            MallID = entity.MallID,
                            Method = "ExchangeGiftV2",
                            Args = new List<string>()
                        {
                            "1",
                            entity.GiftID,
                            entity.CardNo,
                            "",
                            entity.ActivityID,
                        }
                        })).ConfigureAwait(false);
                        if (anyResult.Code != 1)
                        {
                            entity.HDStatus = Enum.Coupon.XYTGHGiftCouponHDExchangeStatus.ExchangeFaild;
                            await xytghGiftCouponRecordRepo.SaveOne(entity);
                            //return new Service.ContractModel.ResponseModel() { Code = 0, Message = anyResult.Message };

                            //兑换失败
                            return new Service.ContractModel.ResponseModel() { Code = 1, Message = anyResult.Message };
                        }
                    }
                    var anyResData = JsonConvert.DeserializeAnonymousType(anyResult.Data, new { data = new { exchangeId = "" } });
                    entity.HDExchangeId = anyResData.data.exchangeId;
                    entity.HDStatus = Enum.Coupon.XYTGHGiftCouponHDExchangeStatus.ExchangeSuccess;
                    await xytghGiftCouponRecordRepo.SaveOne(entity);
                }
                else
                {
                    entity.HDStatus = oldRecord.HDStatus;
                    entity.HDExchangeId = oldRecord.HDExchangeId;
                }

                //已核销则通知
                if (coupon.Data.UseState == CouponCenter.Enum.UseCouponState.Used && entity.HDStatus == Enum.Coupon.XYTGHGiftCouponHDExchangeStatus.ExchangeSuccess)
                {
                    //已核销券

                    entity.UseTime = coupon.Data.OperatorTime;
                    entity.UseSource = coupon.Data.VerificationSource;
                    entity.UseFrom = coupon.Data.Verification;
                    entity.UseShop = coupon.Data.OperatorShopName;
                    entity.UseShopID = coupon.Data.OperatorShopID;
                    entity.UseCouponStatus = CouponCenter.Enum.UseCouponState.Used;

                    await xytghGiftCouponRecordRepo.SaveOne(entity);

                    if (entity.HDStatus != Enum.Coupon.XYTGHGiftCouponHDExchangeStatus.ExchangeSuccess)
                    {
                        return new Service.ContractModel.MQ.MQNoResultResponse() { Code = 0, Message = "线下接口未兑换成功" };
                    }
                    //通知海鼎核销券
                    var anyResult2 = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam()
                    {
                        MallID = entity.MallID,
                        Method = "ExchangeGiftFinish",
                        Args = new List<string>()
                        {
                            entity.CardNo,
                            entity.HDExchangeId,
                        }
                    })).ConfigureAwait(false);

                    if (anyResult2.Code != 1)
                    {
                        //等待1秒
                        await Task.Delay(1000);
                        //重试一次

                        anyResult2 = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam()
                        {
                            MallID = entity.MallID,
                            Method = "ExchangeGiftFinish",
                            Args = new List<string>()
                            {
                                entity.CardNo,
                                entity.HDExchangeId,
                            }
                        })).ConfigureAwait(false);

                        if (anyResult2.Code != 1)
                        {
                            entity.HDStatus = Enum.Coupon.XYTGHGiftCouponHDExchangeStatus.FinishFaild;
                            await xytghGiftCouponRecordRepo.SaveOne(entity);
                            //线下核销失败
                            return new Service.ContractModel.MQ.MQNoResultResponse() { Code = 1, Message = anyResult2.Message };
                        }
                    }
                    entity.HDStatus = Enum.Coupon.XYTGHGiftCouponHDExchangeStatus.FinishSuccess;
                    await xytghGiftCouponRecordRepo.SaveOne(entity);
                }
                //return new ContractModel.ResponseModel() { Code = 1 };

            }

            return new ContractModel.ResponseModel() { Code = 1 };
        }


        #endregion

        #endregion

        #region 河心岛 券规则 相关
        HXDCouponRuleRepo hxdRuleRepo => RepositoryContainer.Resolve<HXDCouponRuleRepo>();
        HXDCouponRecordRepo hxdRecordRepo => RepositoryContainer.Resolve<HXDCouponRecordRepo>();

        #region 通过手机号码查询可用券接口
        /// <summary>
        /// 手机号码查询可用券接口
        /// <param name="request"></param>
        /// <returns></returns>
        /// </summary>
        public async Task<HXDCouponRuleResponse> GetCanUseByMobile(HXDCouponRuleRequest request)
        {
            var res = new HXDCouponRuleResponse();

            var ruleData = await hxdRuleRepo.GetCouponRuleByShopID(request.MallID, request.ShopID);

            if (ruleData == null)
            {
                res.Code = 5;//配置错误
                res.Message = "未设置满减券上线规则";
                //res.Data = null;
                return res;
            }

            if (ruleData.RuleStartTime.HasValue && ruleData.RuleEndTime.HasValue)
            {
                var now = DateTime.Now;
                if (ruleData.RuleStartTime.Value > now || ruleData.RuleEndTime.Value < now)
                {
                    res.Code = 5;//配置错误
                    res.Message = "满减券上线规则未开始或已过期";
                    //res.Data = null;
                    return res;
                }
            }
            if (ruleData.RuleType == Enum.Coupon.HXCCouponRuleType.Period)
            {
                if (ruleData.ActivityStartTime.HasValue && ruleData.ActivityEndTime.HasValue)
                {
                    var now = DateTime.Now;
                    if (ruleData.ActivityStartTime.Value > now || ruleData.ActivityEndTime.Value < now)
                    {
                        res.Code = 5;//配置错误
                        res.Message = "满减抵扣活动未开始或已过期";
                        //res.Data = null;
                        return res;
                    }
                }
            }

            if (request.Amount < ruleData.RuleAmount)
            {
                //消费金额小于达标金额 
                res.Code = 2;//参数错误
                res.Message = "消费总金额未达标";
                //res.Data = null;
                return res;
            }

            //调用卡券接口查询数据  固定代金券
            var CouponResult = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.GetCouponByUserAndShop_OP(new Mc.Coupon.API.ContractModel.DTO.V1.OpenAPI.GetCouponByUserAndShopParam()
            {
                MallID = request.MallID,
                MinID = request.MinID,
                PageSize = request.PageSize,
                ShopID = request.ShopID,
                UserID = request.UID,
                Type = Mc.CouponCenter.Enum.CardVoucherType.Vouchers
            });
            if (CouponResult.Data == null)
            {
                res.Code = (int)CouponResult.Code;
                res.Message = CouponResult.Message;
                return res;
            }

            var coupons = Mc.Util.ModelConverter.ConvertObject<Mc.Coupon.API.ContractModel.DTO.V1.OpenAPI.GetCouponByUserAndShopModel, GetCanUseByMobileModel>(CouponResult.Data);
            //判断单张券的达标金额 剔除 大于消费金额的券
            if (coupons != null && coupons.Count > 0)
            {
                var couponlist = coupons.CouponInfoList.Where(o => o.Deductible <= request.Amount).Select(e => { return e; }).ToList();
                coupons.Count = couponlist.Count;
                coupons.CouponInfoList = couponlist;
            }

            if (coupons.Count <= 0)
            {
                res.Code = 6;//DataIsNull 暂无数据
                res.Message = "暂无可用券";
                //res.Data = null;
                return res;
            }

            res.Code = (int)CouponResult.Code;
            res.Message = CouponResult.Message;
            res.Data = coupons;// Mc.Util.ModelConverter.ConvertObject<Mc.Coupon.API.ContractModel.DTO.V1.OpenAPI.GetCouponByUserAndShopModel, GetCanUseByMobileModel>(CouponResult.Data);
            return res;


        }

        #endregion

        #region 通过手机号码查询可用折扣券券接口
        public async Task<HXDCouponRuleResponse> GetDiscountCouponListByMobile(HXDCouponRuleRequest request)
        {
            var res = new HXDCouponRuleResponse();

            var ruleData = await hxdRuleRepo.GetCouponRuleByShopID(request.MallID, request.ShopID, Enum.Coupon.HXCCouponType.DiscountCoupon);

            if (ruleData != null)
            {
                if (ruleData.RuleStartTime.HasValue && ruleData.RuleEndTime.HasValue)
                {
                    var now = DateTime.Now;
                    if (ruleData.RuleStartTime.Value > now || ruleData.RuleEndTime.Value < now)
                    {
                        res.Code = 5;//配置错误
                        res.Message = "折扣活动上线规则未开始或已过期";
                        return res;
                    }
                }
                if (ruleData.RuleType == Enum.Coupon.HXCCouponRuleType.Period)
                {
                    if (ruleData.ActivityStartTime.HasValue && ruleData.ActivityEndTime.HasValue)
                    {
                        var now = DateTime.Now;
                        if (ruleData.ActivityStartTime.Value > now || ruleData.ActivityEndTime.Value < now)
                        {
                            res.Code = 5;//配置错误
                            res.Message = "抵扣活动未开始或已过期";
                            return res;
                        }
                    }
                }

                if (request.Amount < ruleData.RuleAmount)
                {
                    //消费金额小于达标金额 
                    res.Code = 2;//参数错误
                    res.Message = "消费总金额未达标";
                    return res;
                }

            }
            //未设置折扣券 上线规则 则查询全部可用

            //调用卡券接口查询数据  固定折扣券
            var CouponResult = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.GetCouponByUserAndShop_OP(new Mc.Coupon.API.ContractModel.DTO.V1.OpenAPI.GetCouponByUserAndShopParam()
            {
                MallID = request.MallID,
                MinID = request.MinID,
                PageSize = request.PageSize,
                ShopID = request.ShopID,
                UserID = request.UID,
                Type = Mc.CouponCenter.Enum.CardVoucherType.DiscountCoupon // 折扣券
            });
            if (CouponResult.Data == null)
            {
                res.Code = (int)CouponResult.Code;
                res.Message = CouponResult.Message;
                return res;
            }

            var coupons = Mc.Util.ModelConverter.ConvertObject<Mc.Coupon.API.ContractModel.DTO.V1.OpenAPI.GetCouponByUserAndShopModel, GetCanUseByMobileModel>(CouponResult.Data);
            //判断单张券的折扣率，返回折扣金额
            if (coupons != null && coupons.CouponInfoList.Count > 0)
            {
                foreach (var couponinfo in coupons.CouponInfoList)
                {//计算每张券可抵扣的金额
                    couponinfo.DiscountMoney = request.Amount * (1 - couponinfo.DiscountAmount / 10);
                }
            }

            if (coupons.Count <= 0)
            {
                res.Code = 6;//DataIsNull 暂无数据
                res.Message = "暂无可用券";
                return res;
            }

            res.Code = (int)CouponResult.Code;
            res.Message = CouponResult.Message;
            res.Data = coupons;// Mc.Util.ModelConverter.ConvertObject<Mc.Coupon.API.ContractModel.DTO.V1.OpenAPI.GetCouponByUserAndShopModel, GetCanUseByMobileModel>(CouponResult.Data);
            return res;

        }

        #endregion


        #region 定制券核销
        public async Task<HXDBatchUseByVCodesResponse> BatchUseByVCodes(HXDBatchUserByCodesRequest request)
        {
            var response = new HXDBatchUseByVCodesResponse();


            #region 流水号判重
            var recordLog = await hxdRecordRepo.GetCouponRecordByTradeSerialNo(request.MallID, request.TradeSerialNo);
            if (recordLog != null)
            {
                response.Code = 3;//流水号重复
                response.Message = "该笔消费已使用券核销";
                return response;
            }
            #endregion

            #region 参数校验
            var ruleData = await hxdRuleRepo.GetCouponRuleByShopID(request.MallID, request.ShopID);
            if (ruleData == null)
            {
                response.Code = 5;//配置错误
                response.Message = "未设置满减券上线规则";
                return response;
            }

            if (ruleData.RuleStartTime.HasValue && ruleData.RuleEndTime.HasValue)
            {
                var now = DateTime.Now;
                if (ruleData.RuleStartTime.Value > now || ruleData.RuleEndTime.Value < now)
                {
                    response.Code = 5;//配置错误
                    response.Message = "满减券上线规则未开始或已过期";
                    return response;
                }
            }
            if (ruleData.RuleType == Enum.Coupon.HXCCouponRuleType.Period)
            {
                if (ruleData.ActivityStartTime.HasValue && ruleData.ActivityEndTime.HasValue)
                {
                    var now = DateTime.Now;
                    if (ruleData.ActivityStartTime.Value > now || ruleData.ActivityEndTime.Value < now)
                    {
                        response.Code = 5;//配置错误
                        response.Message = "满减抵扣活动未开始或已过期";
                        //res.Data = null;
                        return response;
                    }
                }
            }
            if (request.Amount < ruleData.RuleAmount)
            {
                //消费金额小于达标金额 
                response.Code = 2;//参数错误
                response.Message = "消费总金额未达标";
                return response;
            }

            #endregion

            #region 校验券 抵扣信息 
            double amountDeducted = 0;
            Hashtable ht = new Hashtable();
            foreach (var item in request.UseInfoList)
            {
                if (ht.Contains(item.VCode))
                {
                    response.Code = 2;//参数错误
                    response.Message = "券码不能重复";
                    return response;
                }
                else
                {
                    ht.Add(item.VCode, item.VCode);
                }

                //根据券码  查询单张券 是否达标
                var couponRequest = new Mc.Coupon.API.ContractModel.DTO.V1.OpenAPI.GetCouponByVCodeParam()
                {
                    MallID = request.MallID,
                    ShopID = request.ShopID,
                    VCode = item.VCode
                };
                //Mc.Coupon.API.ContractModel.OpenAPIResponse<Mc.Coupon.API.ContractModel.DTO.V1.OpenAPI.GetCouponByVCodeModel> CouponResult = null;
                var CouponResult = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.GetCouponByVCode_CanNotUsePark_OP(couponRequest);
                if (CouponResult.Code == Mc.Coupon.API.ClientCode.ClientCode_OpenAPI.Success)
                {
                    var couponMode = Mc.Util.ModelConverter.ConvertObject<Mc.Coupon.API.ContractModel.DTO.V1.OpenAPI.GetCouponByVCodeModel, GetCanUse_CouponInfo>(CouponResult.Data);

                    if (couponMode.CouponType != 1)
                    {
                        response.Code = 2;//参数错误
                        response.Message = "当前券码非代金券";
                        return response;
                    }

                    if (couponMode != null && couponMode.Deductible <= request.Amount && couponMode.ReduceMoney <= ruleData.DiscountAmount)
                    {   //券可用
                        //券累计 减免金额
                        amountDeducted += couponMode.ReduceMoney;

                    }
                    else
                    {
                        response.Code = 0;
                        response.Message = "券不符合使用规则";
                        return response;
                    }

                    if (amountDeducted > ruleData.DiscountAmount)
                    {
                        response.Code = 0;
                        response.Message = "券抵扣金额超标";
                        return response;
                    }

                }
                else
                {
                    //查询券失败
                    response.Code = (int)CouponResult.Code;
                    response.Message = CouponResult.Message;
                    return response;
                }
            }
            #endregion


            if (ruleData.RuleType == Enum.Coupon.HXCCouponRuleType.SingleDay)
            {
                //单日 活动区间
                var singleDayList = await hxdRecordRepo.GetCouponRecordBySingleDay(request.MallID, request.UID);
                if (singleDayList != null && singleDayList.Count > 0)
                {
                    double oldAmountDeducted = 0;
                    foreach (var sdRule in singleDayList)
                    {
                        oldAmountDeducted += sdRule.AmountDeducted;
                    }
                    //当天抵扣 金额大于后台设置 最大抵扣金额
                    if (amountDeducted + oldAmountDeducted > ruleData.DiscountAmount)
                    {
                        response.Code = 0;
                        response.Message = "可用券抵扣金额超标";
                        return response;
                    }
                }

            }
            else if (ruleData.RuleType == Enum.Coupon.HXCCouponRuleType.Period)
            {
                //区间活动 券 核销记录 
                var periodList = await hxdRecordRepo.GetCouponRecordByPeriod(request.MallID, request.UID, ruleData.ActivityStartTime, ruleData.ActivityEndTime);
                if (periodList != null && periodList.Count > 0)
                {
                    double oldPeriodListAmountDeducted = 0;
                    foreach (var sdRule in periodList)
                    {
                        oldPeriodListAmountDeducted += sdRule.AmountDeducted;
                    }
                    //当天抵扣 金额大于后台设置 最大抵扣金额
                    if (amountDeducted + oldPeriodListAmountDeducted > ruleData.DiscountAmount)
                    {
                        response.Code = 0;
                        response.Message = "可用券抵扣金额超标";
                        return response;
                    }
                }
            }

            //去券中心核销 券
            #region 调用卡券批量核销开放平台券接口
            request.IsAllSuccess = true;//固定 必须全部成功
            request.Verification = 3;
            var batchUseRequest = Mc.Util.ModelConverter.ConvertObject<HXDBatchUserByCodesRequest, Mc.Coupon.API.ContractModel.DTO.V2.OpenAPI.BatchUseCouponParam>(request);
            //batchUseRequest.MallID = basicInfo.MallID;
            //batchUseRequest.OperatorID = basicInfo.DevID;
            //batchUseRequest.OperatorName = basicInfo.DevName;
            var batchUseResponse = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.BatchUseCoupon_CanNotUsePark_OP(batchUseRequest);
            #endregion

            //增加 核销记录
            if (batchUseResponse.Code == Mc.Coupon.API.ClientCode.APIClientCode.Success)
            {
                var record = new HXDCouponRecord()
                {
                    CreatTime = DateTime.Now,
                    MallID = request.MallID,
                    UID = request.UID,
                    Mobile = request.Mobile,
                    RuleType = ruleData.RuleType,
                    CouponType = Enum.Coupon.HXCCouponType.Vouchers,
                    UseInfoList = Mc.Util.ModelConverter.ConvertObject<List<Mc.Coupon.API.ContractModel.DTO.V2.OpenAPI.BatchUseCoupon_In>, List<HXDBatchUseByVCodes_In>>(batchUseRequest.UseInfoList),
                    AmountDeducted = amountDeducted,
                    POSID = request.POSID,
                    TradeSerialNo = request.TradeSerialNo,
                    OrderNo = request.OrderNo,
                    RecordStatus = Enum.Coupon.HXCCouponRecordStatus.Success,
                };
                await hxdRecordRepo.InsertAsync(record);
            }

            #region 结果集拼接
            //response.Code = CouponTools.ConvervAPICode(batchUseResponse.Code);
            response.Code = (int)batchUseResponse.Code;
            response.Message = batchUseResponse.Message;
            response.Data = Mc.Util.ModelConverter.ConvertObject<Mc.Coupon.API.ContractModel.DTO.V2.OpenAPI.BatchUseCouponModel, HXDBatchUseByVCodesModel>(batchUseResponse.Data);

            #endregion

            return response;
        }

        #endregion

        #region 定制折扣券核销接口
        public async Task<HXDBatchUseByVCodesResponse> DiscountCouponBatchUseByVCodes(HXDBatchUserByCodesRequest request)
        {
            var response = new HXDBatchUseByVCodesResponse();

            #region 流水号判重
            var recordLog = await hxdRecordRepo.GetCouponRecordByTradeSerialNo(request.MallID, request.TradeSerialNo);
            if (recordLog != null)
            {
                response.Code = 3;//流水号重复
                response.Message = "该笔消费已使用券核销";
                return response;
            }
            #endregion

            #region 参数校验
            var ruleData = await hxdRuleRepo.GetCouponRuleByShopID(request.MallID, request.ShopID, Enum.Coupon.HXCCouponType.DiscountCoupon);
            if (ruleData != null)
            {
                if (ruleData.RuleStartTime.HasValue && ruleData.RuleEndTime.HasValue)
                {
                    var now = DateTime.Now;
                    if (ruleData.RuleStartTime.Value > now || ruleData.RuleEndTime.Value < now)
                    {
                        response.Code = 5;//配置错误
                        response.Message = "折扣活动上线规则未开始或已过期";
                        return response;
                    }
                }
                if (ruleData.RuleType == Enum.Coupon.HXCCouponRuleType.Period)
                {
                    if (ruleData.ActivityStartTime.HasValue && ruleData.ActivityEndTime.HasValue)
                    {
                        var now = DateTime.Now;
                        if (ruleData.ActivityStartTime.Value > now || ruleData.ActivityEndTime.Value < now)
                        {
                            response.Code = 5;//配置错误
                            response.Message = "抵扣活动未开始或已过期";
                            return response;
                        }
                    }
                }
                if (request.Amount < ruleData.RuleAmount)
                {
                    //消费金额小于达标金额 
                    response.Code = 2;//参数错误
                    response.Message = "消费总金额未达标";
                    return response;
                }
            }
            #endregion

            //未设置折扣券上线规则，则全场通用
            #region 校验券 抵扣信息 
            double amountDeducted = 0;
            Hashtable ht = new Hashtable();
            foreach (var item in request.UseInfoList)
            {
                if (ht.Contains(item.VCode))
                {
                    response.Code = 2;//参数错误
                    response.Message = "券码不能重复";
                    return response;
                }
                else
                {
                    ht.Add(item.VCode, item.VCode);
                }

                //根据券码  查询单张券 是否存在 是否达标
                var couponRequest = new Mc.Coupon.API.ContractModel.DTO.V1.OpenAPI.GetCouponByVCodeParam()
                {
                    MallID = request.MallID,
                    ShopID = request.ShopID,
                    VCode = item.VCode
                };
                var CouponResult = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.GetCouponByVCode_CanNotUsePark_OP(couponRequest);
                if (CouponResult.Code == Mc.Coupon.API.ClientCode.ClientCode_OpenAPI.Success)
                {
                    //券信息
                    var couponMode = Mc.Util.ModelConverter.ConvertObject<Mc.Coupon.API.ContractModel.DTO.V1.OpenAPI.GetCouponByVCodeModel, GetCanUse_CouponInfo>(CouponResult.Data);
                    if (couponMode == null)
                    {   //券不可用
                        response.Code = 0;
                        response.Message = "未查询到相关券";
                        return response;
                    }
                    if (couponMode.CouponType != 2)
                    {
                        response.Code = 2;//参数错误
                        response.Message = "当前券码非折扣券";
                        return response;
                    }
                }
                else
                {
                    //查询券失败
                    response.Code = (int)CouponResult.Code;
                    response.Message = CouponResult.Message;
                    return response;
                }
            }
            #endregion


            //去券中心核销 券
            #region 调用卡券批量核销开放平台券接口
            request.IsAllSuccess = true;//固定 必须全部成功
            request.Verification = 3;//固定核销方 商户核销
            var batchUseRequest = Mc.Util.ModelConverter.ConvertObject<HXDBatchUserByCodesRequest, Mc.Coupon.API.ContractModel.DTO.V2.OpenAPI.BatchUseCouponParam>(request);
            var batchUseResponse = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.BatchUseCoupon_CanNotUsePark_OP(batchUseRequest);
            #endregion

            //增加 核销记录
            if (batchUseResponse.Code == Mc.Coupon.API.ClientCode.APIClientCode.Success)
            {
                var record = new HXDCouponRecord()
                {
                    CreatTime = DateTime.Now,
                    MallID = request.MallID,
                    UID = request.UID,
                    Mobile = request.Mobile,
                    RuleType = Enum.Coupon.HXCCouponRuleType.Single,//单笔
                    CouponType = Enum.Coupon.HXCCouponType.DiscountCoupon,
                    UseInfoList = Mc.Util.ModelConverter.ConvertObject<List<Mc.Coupon.API.ContractModel.DTO.V2.OpenAPI.BatchUseCoupon_In>, List<HXDBatchUseByVCodes_In>>(batchUseRequest.UseInfoList),
                    AmountDeducted = amountDeducted,
                    POSID = request.POSID,
                    TradeSerialNo = request.TradeSerialNo,
                    OrderNo = request.OrderNo,
                    RecordStatus = Enum.Coupon.HXCCouponRecordStatus.Success,
                };
                await hxdRecordRepo.InsertAsync(record);
            }

            #region 结果集拼接
            response.Code = (int)batchUseResponse.Code;
            response.Message = batchUseResponse.Message;
            response.Data = Mc.Util.ModelConverter.ConvertObject<Mc.Coupon.API.ContractModel.DTO.V2.OpenAPI.BatchUseCouponModel, HXDBatchUseByVCodesModel>(batchUseResponse.Data);

            #endregion

            return response;
        }

        #endregion

        #region 定制券 消费订单同步接口
        public async Task<ResponseModel> ConsumerOrderSubmitOrderID(HXDConsumerOrderRequest request)
        {
            var res = new ResponseModel();
            if (request.Type == 1)
            {
                var record = await hxdRecordRepo.GetCouponRecordByTradeSerialNo(request.MallID, request.SerialNumber);
                if (record != null)
                {
                    record.OrderNo = request.OrderID;
                    record.UpdateOrderNoTime = DateTime.Now;
                    await hxdRecordRepo.FindOneAndUpdateAsync(e => e.ID == record.ID, record);

                    res.Code = 1;
                    res.Message = "同步成功";
                    return res;
                }

            }
            else if (request.Type == 2)
            {
                var record = await hxdRecordRepo.GetCouponRecordByRefundTradeSerialNo(request.MallID, request.SerialNumber);
                if (record != null)
                {
                    record.RefundOrderNo = request.OrderID;
                    record.UpdateRefundOrderNoTime = DateTime.Now;
                    await hxdRecordRepo.FindOneAndUpdateAsync(e => e.ID == record.ID, record);

                    res.Code = 1;
                    res.Message = "同步成功";
                    return res;
                }
            }

            res.Code = 0;
            res.Message = "同步失败";
            return res;

        }

        #endregion

        #region 券撤销核销接口
        public async Task<HXDCouponCancelUseResponse> CouponCancelUseBySerialNumber(HXDCouponCancelUseRequest request)
        {
            var res = new HXDCouponCancelUseResponse();

            if (request.Type != 1 && request.Type != 2)
            {
                res.Code = 0;
                res.Message = "退单类型参数错误";
                return res;
            }

            var record = await hxdRecordRepo.GetCouponRecordByTradeSerialNo(request.MallID, request.SerialNumber);
            if (record == null)
            {
                res.Code = 0;
                res.Message = "未查询到该笔交易记录";
                return res;
            }

            if (record.RecordStatus == Enum.Coupon.HXCCouponRecordStatus.RefundSuccess)
            {
                res.Code = 0;
                res.Message = "该笔交易已撤销核销";
                return res;
            }

            #region 调用券撤销核销开放平台券接口

            var couponInfoList = record.UseInfoList.Select(e => new CouponInfo_CancelVerifiParam
            {
                MallID = request.MallID,
                VCode = e.VCode,
                CancelDesc = request.Type == 1 ? "正常退单" : "异常退单"

            }).ToList();
            var param = new Mc.Coupon.API.ContractModel.DTO.V1.OpenAPI.CancelUseParam()
            {
                ChangePeople = request.ChangePeople,
                ChangePeopleID = request.ChangePeopleID,
                CouponInfoList = couponInfoList,
            };
            var cancelUseResponse = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.CancelUse_OP(param);
            #endregion

            if (cancelUseResponse.Code == Mc.Coupon.API.ClientCode.APIClientCode.Success)
            {
                var cancelUse = Mc.Util.ModelConverter.ConvertObject<List<CouponInfo_CancelVerifi>, List<HXDCancelUseByVCodes>>(cancelUseResponse.Data.CouponInfoList);

                res.Code = 1;
                res.Message = "券撤销核销成功";

                if (cancelUse.All(e => e.IsSuccess))
                {
                    record.RecordStatus = Enum.Coupon.HXCCouponRecordStatus.RefundSuccess;
                }
                else if (cancelUse.All(e => !e.IsSuccess))
                {
                    record.RecordStatus = Enum.Coupon.HXCCouponRecordStatus.RefundFail;

                    res.Code = 0;
                    res.Message = "券撤销核销失败";
                }
                else
                {
                    record.RecordStatus = Enum.Coupon.HXCCouponRecordStatus.RefundPartialSuccess;
                }

                record.RefundTradeSerialNo = request.RefundTradeSerialNo;
                record.RefundType = (Enum.Coupon.HXCRefundCouponType)request.Type;
                record.CancelUseList = cancelUse;
                record.RefundTime = DateTime.Now;

                //更新 核销记录表
                await hxdRecordRepo.FindOneAndUpdateAsync(e => e.ID == record.ID, record);

                res.Data = Mc.Util.ModelConverter.ConvertObject<List<HXDCancelUseByVCodes>, List<HXDCancelUse>>(cancelUse);
                return res;
            }

            res.Code = 0;
            res.Message = "券中心撤销核销失败," + cancelUseResponse.Message;
            return res;

        }

        #endregion


        #endregion


        #region 【三亚国际免税城二期】定制一期消费1000元返100元现金券活动
        CustomCouponRecordRepo couponRecord => RepositoryContainer.Resolve<CustomCouponRecordRepo>();

        /// <summary>
        /// 获取会员可获得券数量
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<SYGJMSCCouponCountResponse> GetCouponCount(SYGJMSCCouponRequest request)
        {

            var member = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
            {
                MallID = request.MallID,
                Method = "GetCouponSecond",
                Args = new List<string> { request.IDNumber, request.Mobile }
            })).ConfigureAwait(false);

            if (member.Code != 1)
            {
                return new SYGJMSCCouponCountResponse { Code = member.Code, Message = member.Message };
            }
            var memberResObj = Newtonsoft.Json.JsonConvert.DeserializeObject<SYGJMSCCouponCountModel>(member.Data);

            if (memberResObj == null)
            {
                return new SYGJMSCCouponCountResponse { Code = 0, Message = member.Message };
            }
            if (memberResObj.coupon_count == "0")
            {
                return new SYGJMSCCouponCountResponse { Code = 0, Message = "当前用户没有可领取券" };
            }

            //查表
            int coupon_count = 0;//发券数量
            int.TryParse(memberResObj.coupon_count, out coupon_count);
            if (coupon_count <= 0)
            {
                return new SYGJMSCCouponCountResponse { Code = 0, Message = "当前用户没有可领取券" };
            }
            var record = await couponRecord.GetCouponRecordAsync(request.MallID, request.Mobile, request.IDNumber);

            if (record != null && record.Count > 0)
            { //已有记录 验证可领取数量
                int oldGetCount = 0;
                foreach (CustomCouponRecord recordModel in record)
                {
                    oldGetCount += recordModel.GetCount;
                }
                if (oldGetCount >= coupon_count)
                {
                    return new SYGJMSCCouponCountResponse { Code = 0, Message = "当前用户没有可被领取券" };
                }
                coupon_count = coupon_count - oldGetCount;
            }
            #region 发券
            var sendCouonResMessage = "领取失败";
            if (coupon_count > 99)
            {
                //发券数量超了，分多次发
                int c1 = coupon_count / 99; //商
                int c2 = coupon_count % 99; //余数
                if (c1 > 0)
                {
                    for (int j = 0; j < c1; j++)
                    {
                        var userCouponList = new List<SendCoupon_UserInfo>();
                        for (int i = 0; i < 99; i++)
                        {
                            TimeSpan ts = DateTime.Now - new DateTime(1970, 1, 1, 0, 0, 0, 0);
                            var time = Convert.ToInt64(ts.TotalSeconds).ToString();
                            userCouponList.Add(new SendCoupon_UserInfo
                            {
                                Mobile = request.Mobile,
                                PICMID = request.CouponCode,
                                UserID = request.UID,
                                TraceID = memberResObj.seq_num + "-" + time + "-" + i + "-" + j,
                            });
                        }
                        var sendRes = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.SendCoupon(new Mc.Coupon.API.ContractModel.DTO.V1.OperatingCoupon.SendCouponParam
                        {
                            MallID = request.MallID,
                            ReceiveState = CouponCenter.Enum.ReceiveState.Receive,
                            ChangeChannel = CouponCenter.Enum.CouponChangeChannelV2.Activity,
                            IsAllSuccess = true,
                            ChangePlatform = CouponCenter.Enum.CouponChangePlatformV2.WiXin,
                            UserList = userCouponList
                        });
                        sendCouonResMessage = sendRes.Message;

                        if (sendRes.Code == Mc.Coupon.API.ClientCode.APIClientCode.Success)
                        {
                            request.SeqNumber = memberResObj.seq_num;
                            request.RetFlag = "1";
                            await GetCouponCheck(request);

                            //领取记录
                            var cRecord = new CustomCouponRecord
                            {
                                ID = 0,
                                UID = request.UID,
                                MallID = request.MallID,
                                IDNumber = request.IDNumber,
                                Mobile = request.Mobile,
                                SepNum = memberResObj.seq_num,
                                GetCount = 99,
                                UpdateTime = DateTime.Now
                            };
                            await couponRecord.SaveOneRecordAsync(cRecord);
                            if (c2 <= 0 && j == c1 - 1)
                            {
                                return new SYGJMSCCouponCountResponse { Code = 1, Message = "领取成功" };

                            }
                        }

                    }
                }
                if (c2 > 0)
                {

                    var userCouponList = new List<SendCoupon_UserInfo>();
                    for (int i = 0; i < c2; i++)
                    {
                        TimeSpan ts = DateTime.Now - new DateTime(1970, 1, 1, 0, 0, 0, 0);
                        var time = Convert.ToInt64(ts.TotalSeconds).ToString();
                        userCouponList.Add(new SendCoupon_UserInfo
                        {
                            Mobile = request.Mobile,
                            PICMID = request.CouponCode,
                            UserID = request.UID,
                            TraceID = memberResObj.seq_num + "-" + time + "-" + i + "-",
                        });
                    }
                    var sendRes = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.SendCoupon(new Mc.Coupon.API.ContractModel.DTO.V1.OperatingCoupon.SendCouponParam
                    {
                        MallID = request.MallID,
                        ReceiveState = CouponCenter.Enum.ReceiveState.Receive,
                        ChangeChannel = CouponCenter.Enum.CouponChangeChannelV2.Activity,
                        IsAllSuccess = true,
                        ChangePlatform = CouponCenter.Enum.CouponChangePlatformV2.WiXin,
                        UserList = userCouponList
                    });
                    sendCouonResMessage = sendRes.Message;

                    if (sendRes.Code == Mc.Coupon.API.ClientCode.APIClientCode.Success)
                    {
                        request.SeqNumber = memberResObj.seq_num;
                        request.RetFlag = "1";
                        await GetCouponCheck(request);

                        //领取记录
                        var cRecord = new CustomCouponRecord
                        {
                            ID = 0,
                            UID = request.UID,
                            MallID = request.MallID,
                            IDNumber = request.IDNumber,
                            Mobile = request.Mobile,
                            SepNum = memberResObj.seq_num,
                            GetCount = c2,
                            UpdateTime = DateTime.Now
                        };
                        await couponRecord.SaveOneRecordAsync(cRecord);

                        return new SYGJMSCCouponCountResponse { Code = 1, Message = "领取成功" };

                    }
                }

            }
            else
            {

                var userCouponList = new List<SendCoupon_UserInfo>();
                for (int i = 0; i < coupon_count; i++)
                {
                    TimeSpan ts = DateTime.Now - new DateTime(1970, 1, 1, 0, 0, 0, 0);
                    var time = Convert.ToInt64(ts.TotalSeconds).ToString();
                    userCouponList.Add(new SendCoupon_UserInfo
                    {
                        Mobile = request.Mobile,
                        PICMID = request.CouponCode,
                        UserID = request.UID,
                        TraceID = memberResObj.seq_num + "-" + time + "-" + i,
                    });
                }
                var sendRes = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.SendCoupon(new Mc.Coupon.API.ContractModel.DTO.V1.OperatingCoupon.SendCouponParam
                {
                    MallID = request.MallID,
                    ReceiveState = CouponCenter.Enum.ReceiveState.Receive,
                    ChangeChannel = CouponCenter.Enum.CouponChangeChannelV2.Activity,
                    IsAllSuccess = true,
                    ChangePlatform = CouponCenter.Enum.CouponChangePlatformV2.WiXin,
                    UserList = userCouponList
                });
                sendCouonResMessage = sendRes.Message;

                if (sendRes.Code == Mc.Coupon.API.ClientCode.APIClientCode.Success)
                {
                    request.SeqNumber = memberResObj.seq_num;
                    request.RetFlag = "1";
                    await GetCouponCheck(request);

                    //领取记录
                    var cRecord = new CustomCouponRecord
                    {
                        ID = 0,
                        UID = request.UID,
                        MallID = request.MallID,
                        IDNumber = request.IDNumber,
                        Mobile = request.Mobile,
                        SepNum = memberResObj.seq_num,
                        GetCount = coupon_count,
                        UpdateTime = DateTime.Now
                    };
                    await couponRecord.SaveOneRecordAsync(cRecord);

                    return new SYGJMSCCouponCountResponse { Code = 1, Message = "领取成功" };

                }
            }


            #endregion
            request.SeqNumber = memberResObj.seq_num;
            request.RetFlag = "0";//领取失败
            await GetCouponCheck(request);

            return new SYGJMSCCouponCountResponse { Code = 0, Message = sendCouonResMessage };

        }



        /// <summary>
        /// 领券结果回执
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ContractModel.ResponseModel> GetCouponCheck(SYGJMSCCouponRequest request)
        {

            var member = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
            {
                MallID = request.MallID,
                Method = "GetCouponCheck",
                Args = new List<string> { request.SeqNumber, request.RetFlag }
            })).ConfigureAwait(false);

            if (member.Code != 1)
            {
                return new ContractModel.ResponseModel { Code = member.Code, Message = member.Message };
            }

            return new ContractModel.ResponseModel { Code = 1, Message = member.Message };


        }


        #endregion

        #region 武商世贸 - 中台券
        /// <summary>
        /// 武商世贸 - 中台券同步
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<Service.ContractModel.MQ.MQNoResultResponse> WSSHCouponSendNotifyAsync(Service.ContractModel.Coupons.MQCouponSendNotifyModel request)
        {
            //排除指定券模板规则

            await WSService.CouponSendNotifySync(request);
            //Task.Run(async () =>
            //{
            //});

            return new ContractModel.MQ.MQNoResultResponse();

            ////获取当前券包，循环获取全部
            //int pageSize = 20;
            //long minId = 0;
            //DateTime todayStart = request.SendTime.Date;
            //DateTime todayEnd = request.SendTime.Date.AddDays(1);
            //Coupon.API.ContractModel.APIResponse<List<Mc.Coupon.API.ContractModel.DTO.V1.QueryCoupon.GetMyCouponListModel>> couponListRes;
            //List<Mc.Coupon.API.ContractModel.DTO.V1.QueryCoupon.GetMyCouponListModel> couponList = new List<Mc.Coupon.API.ContractModel.DTO.V1.QueryCoupon.GetMyCouponListModel>();
            //Coupon.API.ContractModel.DTO.V1.QueryCoupon.GetMyCouponListModel coupon;
            //do
            //{
            //    couponListRes = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.GetMyCouponListAsync(new Mc.Coupon.API.ContractModel.DTO.V1.QueryCoupon.GetMyCouponListParam()
            //    {
            //        MallID = request.MallID,
            //        UserID = request.UserID,
            //        SearchType = 1,
            //        UseState = CouponCenter.Enum.UseCouponState.Normal,
            //        MinID = minId,
            //        PageSize = pageSize,
            //    });

            //    if (couponListRes.Code == Mc.Coupon.API.ClientCode.APIClientCode.Success)
            //    {
            //        couponList = couponList.Union(couponListRes.Data.Where(o => o.EnableTime >= todayStart && o.EnableTime < todayEnd)).ToList();
            //        minId = couponListRes.Data.Min(o => o.CouponID);
            //    }
            //}
            //while (couponListRes.Code == Mc.Coupon.API.ClientCode.APIClientCode.Success && couponListRes.Data.Count == pageSize);

            //3rd接口

            //return new ContractModel.MQ.MQNoResultResponseSuccess() { Message = string.Join(",", couponList.Select(o => JsonConvert.SerializeObject(o))) };
        }
        #endregion
    }
}
