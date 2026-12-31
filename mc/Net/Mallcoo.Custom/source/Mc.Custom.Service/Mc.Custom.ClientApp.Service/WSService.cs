using Mc.ClientUser.Service.ContractModel;
using Mc.Custom.ClientApp.API.HostCore.Util;
using Mc.Custom.ClientApp.Repository.XTD;
using Mc.Custom.ClientApp.Service.ContractModel;
using Mc.Custom.ClientApp.Service.ContractModel.WS;
using Mc.Custom.Code;
using Mc.Custom.Enum;
using Mc.Custom.Enum.invite;
using Mc.Mall.Code;
using Mc.MallCardHelper;
using MongoDB.Repository;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service
{
    /// <summary>
    /// 
    /// </summary>
    public class WSService
    {
        private static InvitingRecordRepo invitingRecordRepo => RepositoryContainer.Resolve<InvitingRecordRepo>();

        /// <summary>
        /// 配置 - 券同步忽略的券规则ID
        /// </summary>
        const string ExCouponSyncSkipCVRID = "CouponSyncSkip_CVRID";
        /// <summary>
        /// 会员积分快兑签约
        /// </summary>
        public async Task<WSConvertMemSignupResponse> WSConvertMemSignupMethod(WSConvertMemSignupRequest signupRequest)
        {
            var cardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new MallCardGetRequest
            {
                MallID = signupRequest.MallID,
                UserID = signupRequest.UID
            });

            if (cardRes.Code != 1)
            {
                return new WSConvertMemSignupResponse
                {
                    Code = cardRes.Code,
                    Message = cardRes.Message
                };
            }

            var member = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
            {
                MallID = signupRequest.MallID,
                Method = "ConvertMemSignup",
                Args = new List<string> { cardRes.Data.RefID }
            })).ConfigureAwait(false);


            if (member.Code == -1)
            {
                return new WSConvertMemSignupResponse { Code = (int)CodeEnum.TimeOut, Message = "服务繁忙，请稍后重试" };
            }

            if (member.Code != (int)CodeEnum.Success)
            {
                return new WSConvertMemSignupResponse { Code = (int)CodeEnum.Error, Message = member.Message.Contains("接口被禁用") ? "服务繁忙，请稍后重试" : member.Message };
            }
            string jsonret = member.Data;
            var bindResObj = Newtonsoft.Json.JsonConvert.DeserializeObject<ConvertMemSignupModel>(jsonret);
            if (bindResObj == null)
            {
                return new WSConvertMemSignupResponse()
                {
                    Code = 0,
                    Message = member.Message
                };
            }
            if (bindResObj.errcode != 0)
            {
                return new WSConvertMemSignupResponse()
                {
                    Code = bindResObj.errcode,
                    Message = bindResObj.errtext
                };
            }

            return new WSConvertMemSignupResponse { Code = 1, Data = bindResObj, Message = member.Message };
        }

        /// <summary>
        /// 获取积点明细信息列表
        /// </summary>
        public async Task<WSConvertGetValueListResponse> WSConvertGetValueListMethod(WSConvertGetValueListRequest valueListRequest)
        {
            var cardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new MallCardGetRequest
            {
                MallID = valueListRequest.MallID,
                UserID = valueListRequest.UID
            });

            if (cardRes.Code != 1)
            {
                return new WSConvertGetValueListResponse
                {
                    Code = cardRes.Code,
                    Message = cardRes.Message
                };
            }

            var member = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
            {
                MallID = valueListRequest.MallID,
                Method = "ConvertGetValueList",
                Args = new List<string> { cardRes.Data.RefID, valueListRequest.Starttime, valueListRequest.Endtime, valueListRequest.Pageindex, valueListRequest.Pagesize }
            })).ConfigureAwait(false);


            if (member.Code == -1)
            {
                return new WSConvertGetValueListResponse { Code = (int)CodeEnum.TimeOut, Message = "服务繁忙，请稍后重试" };
            }

            if (member.Code != (int)CodeEnum.Success)
            {
                return new WSConvertGetValueListResponse { Code = (int)CodeEnum.Error, Message = member.Message.Contains("接口被禁用") ? "服务繁忙，请稍后重试" : member.Message };
            }
            string jsonret = member.Data;
            var bindResObj = Newtonsoft.Json.JsonConvert.DeserializeObject<ConvertGetValueListModel>(jsonret);
            if (bindResObj == null)
            {
                return new WSConvertGetValueListResponse()
                {
                    Code = 0,
                    Message = member.Message
                };
            }
            if (bindResObj.errcode != 0)
            {
                return new WSConvertGetValueListResponse()
                {
                    Code = bindResObj.errcode,
                    Message = bindResObj.errtext
                };
            }

            return new WSConvertGetValueListResponse { Code = 1, Data = bindResObj, Message = member.Message };
        }

        /// <summary>
        /// 验证是否绑定身份证
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<ContractModel.ResponseModel<WSSelfServiceGetMemInfoModel>> WSSelfServiceGetMemInfo(WSSelfServiceGetMemInfoRequest request)
        {
            ContractModel.ResponseModel<WSSelfServiceGetMemInfoModel> response = new ContractModel.ResponseModel<WSSelfServiceGetMemInfoModel>();
            try
            {
                var cardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new ClientUser.Service.ContractModel.MallCardGetRequest
                {
                    MallID = request.MallID,
                    UserID = request.UID
                });
                if (cardRes.Code != 1 || cardRes.Data == null)
                {
                    response.Code = cardRes.Code;
                    response.Message = cardRes.Message;
                    return response;
                }
                var result = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
                {
                    MallID = request.MallID,
                    Method = "groupamt",
                    Args = new List<string> { cardRes.Data.RefID }
                })).ConfigureAwait(false);
                if (result.Code != 1)
                {
                    response.Code = 1001;
                    response.Message = result.Message;
                    return response;
                }
                string bound = Newtonsoft.Json.JsonConvert.DeserializeObject<dynamic>(result.Data).bound;
                response.Data = new WSSelfServiceGetMemInfoModel()
                {
                    IsBind = (bound.Equals("1"))
                };
                response.Code = 1;
                return response;
            }
            catch (System.Exception ex)
            {
                response.Code = 500;
                response.Message = ex.Message;
                return response;
            }
        }


        public static async Task<ContractModel.ResponseModel<CouponV2Result>> GetCount(BaseMallIdUIDRequest request)
        {
            var response = new ContractModel.ResponseModel<CouponV2Result>();
            response.Data = new CouponV2Result();
            var cardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new ClientUser.Service.ContractModel.MallCardGetRequest
            {
                MallID = request.Mallid,
                UserID = request.UID
            });
            if (cardRes.Code != 1 || cardRes.Data == null)
            {
                response.Code = cardRes.Code;
                response.Message = cardRes.Message;
                return response;
            }
            request.CardNo = cardRes.Data.RefID;

            var zhongtaiData = await Mc.MallCardHelper.MallCardOutSideHelper.AnyMallCardAsync(new MVip.Contract.Param.AnyParam()
            {
                MallID = request.Mallid,
                Method = "GetCouponsList",
                Args = new List<string>() { request.CardNo, "1", (int.MaxValue + ""), "03", "01,05", "Y", "" }
            });
            if (zhongtaiData.Code != 1)
            {
                response.Code = zhongtaiData.Code;
                response.Message = zhongtaiData.Message;
                return response;
            }
            var wSCoupons = zhongtaiData.Data.ToJsonObject<WSCouponsModelV2>();
            response.Data.ConsumerCount = wSCoupons.rows_count;
            var data = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.GetMyCouponListAsync(new Coupon.API.ContractModel.DTO.V1.QueryCoupon.GetMyCouponListParam()
            {
                PlatformTypeList = new List<CouponCenter.Enum.PlatformType>() { CouponCenter.Enum.PlatformType.Mallcoo, CouponCenter.Enum.PlatformType.Weixin },
                MallID = request.Mallid,
                UserID = request.UID,
                IsThirdVCode = true,
                SearchType = 1,
                CouponTypeList = new List<CouponCenter.Enum.CardVoucherType>() { CouponCenter.Enum.CardVoucherType.Coupon },
                PageSize = 200,
            });
            if (data.Code == Coupon.API.ClientCode.APIClientCode.Success && data.Data != null)
            {
                response.Data.ConsumerCount += data.Data.Count;
            }

            var data2 = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.GetMyCouponListAsync(new Coupon.API.ContractModel.DTO.V1.QueryCoupon.GetMyCouponListParam()
            {
                MallID = request.Mallid,
                UserID = request.UID,
                IsThirdVCode = false,
                SearchType = 1,
                CouponTypeList = new List<CouponCenter.Enum.CardVoucherType>() { CouponCenter.Enum.CardVoucherType.ParkingTicket },
                PageSize = 200
            });
            if (data2.Code == Coupon.API.ClientCode.APIClientCode.Success && data2.Data != null)
            {
                response.Data.ParkCount = data2.Data.Count;

            }

            var data3 = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.GetMyCouponListAsync(new Coupon.API.ContractModel.DTO.V1.QueryCoupon.GetMyCouponListParam()
            {
                MallID = request.Mallid,
                UserID = request.UID,
                SearchType = 1,
                IsThirdVCode = false,
                CouponTypeList = new List<CouponCenter.Enum.CardVoucherType>() {
                            CouponCenter.Enum.CardVoucherType.Coupon,
                            CouponCenter.Enum.CardVoucherType.BuyCoupons,
                            CouponCenter.Enum.CardVoucherType.DiscountCoupon,
                            CouponCenter.Enum.CardVoucherType.EntranceVoucher,
                            CouponCenter.Enum.CardVoucherType.ExchangeVoucher,
                            CouponCenter.Enum.CardVoucherType.Vouchers },
                PageSize = 200,
                PlatformTypeList = new List<CouponCenter.Enum.PlatformType>() {
                            CouponCenter.Enum.PlatformType.Mallcoo,
                            CouponCenter.Enum.PlatformType.Weixin
                        }
            });
            if (data.Code == Coupon.API.ClientCode.APIClientCode.Success && data3.Data != null)
            {
                var WS_misCouponTitle = await Mc.Custom.ClientApp.Service.MallExtentionConfigService.GetMallExtentionConfig(new ContractModel.MallExtentionConfig.MallExtentionConfigRequest() { ConfigKey = "WS_misCouponTitle", MallID = request.Mallid });
                if (WS_misCouponTitle.Code != 1)
                {
                    WS_misCouponTitle.Data = new ContractModel.MallExtentionConfig.MallExtentionConfigModel()
                    {
                        ConfigValue = "武商活动券"
                    };
                }
                response.Data.OtherCount = data3.Data.Where(x => (!(x.Subtitle + "").Contains(WS_misCouponTitle.Data.ConfigValue)) && !(x.Type == CouponCenter.Enum.CardVoucherType.Coupon && x.PlatformType == CouponCenter.Enum.PlatformType.WuShang) && !(x.Type == CouponCenter.Enum.CardVoucherType.Coupon && (x.IsThirdVCode.HasValue && x.IsThirdVCode.Value) && x.PlatformType == CouponCenter.Enum.PlatformType.Mallcoo)).Count();
            }
            return response;
        }

        public static async Task<List<CouponV2>> getMisCoupon(MisRequest misRequest, long mallid)
        {
            List<CouponV2> temp = new List<CouponV2>();
            var MisCouponResp = await Mc.MallCardHelper.MallCardOutSideHelper.AnyMallCardAsync(new MVip.Contract.Param.AnyParam()
            {
                MallID = mallid,
                Method = "GetCouponByMenber",
                Args = new List<string>() { JsonConvert.SerializeObject(misRequest) }
            });
            if (MisCouponResp.Code == 1)
            {
                var data = JsonConvert.DeserializeObject<MisResponse<MisData>>(MisCouponResp.Data);
                if (data.data != null && data.data.categoryPackages != null)
                {
                    foreach (var item in data.data.categoryPackages)
                    {
                        temp.AddRange(item.coupons.Select(x => new CouponV2()
                        {
                            amount = x.amount / 100 + "",
                            batch_id = "",
                            canpayback = "",
                            CouponChannel = 3,
                            CouponID = 0,
                            couponkind = "",
                            coupon_name = x.name,
                            coupon_no = x.code,
                            coupon_pic_url = "",
                            coupon_type_code = "",
                            coupon_type_name = "",
                            eff_date = x.effectBegin + "",
                            expire_prompt = "",
                            exp_date = x.effectEnd + "",
                            facemode = "",
                            facevalue = "",
                            last_orderno = "",
                            occur_date = null,
                            promotion_type_code = "",
                            simple_usage_desc = "",
                            simple_usage_rule = "",
                            status = "01",
                            usertype = ""
                        }));
                    }
                }
            }
            return temp;
        }



        public static async Task<ContractModel.ResponseModel<List<CouponV2>>> WSGetCouponsListV2(WSGetCouponsListV2Reuqest request)
        {
            var response = new ContractModel.ResponseModel<List<CouponV2>>();
            var cardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new ClientUser.Service.ContractModel.MallCardGetRequest
            {
                MallID = request.Mallid,
                UserID = request.UID
            });
            if (cardRes.Code != 1 || cardRes.Data == null)
            {
                response.Code = cardRes.Code;
                response.Message = cardRes.Message;
                return response;
            }
            request.CardNo = cardRes.Data.RefID;
            List<CouponV2> result = new List<CouponV2>();
            switch (request.Type)
            {
                case 1:
                    //昂捷券
                    List<CouponV2> tempList_angjie = new List<CouponV2>();
                    var angjie_Data = await Mc.MallCardHelper.MallCardOutSideHelper.AnyMallCardAsync(new MVip.Contract.Param.AnyParam()
                    {
                        MallID = request.Mallid,
                        Method = "getCupons_new",
                        Args = new List<string>() { cardRes.Data.CardNo, request.IsHis ? "1" : "0" }
                    });
                    if (angjie_Data.Code == 1 && !string.IsNullOrEmpty(angjie_Data.Data))
                    {
                        var Coupon_angjies = angjie_Data.Data.ToJsonObject<List<Coupon_angjie>>();
                        foreach (var item in Coupon_angjies)
                        {
                            tempList_angjie.Add(item.Convert());
                        }
                    }
                    result.AddRange(tempList_angjie);


                    //中台券
                    List<CouponV2> tempList = new List<CouponV2>();
                    var zhongtaiData = await Mc.MallCardHelper.MallCardOutSideHelper.AnyMallCardAsync(new MVip.Contract.Param.AnyParam()
                    {
                        MallID = request.Mallid,
                        Method = "GetCouponsList",
                        Args = new List<string>() { request.CardNo, "1", request.IsHis ? "100" : (int.MaxValue + ""), "03", request.middleground, "Y", "" }
                    });
                    if (zhongtaiData.Code == 1)
                    {
                        var wSCoupons = zhongtaiData.Data.ToJsonObject<WSCouponsModelV2>();
                        wSCoupons.datalist.ForEach(x =>
                        {
                            x.CouponChannel = 2;
                            x.exp_date = x.exp_date.Substring(0, 10) + " 23:59:59";
                        });
                        tempList = wSCoupons.datalist;
                    }
                    result.AddRange(tempList);

                    //猫酷券
                    var data = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.GetMyCouponListAsync(new Coupon.API.ContractModel.DTO.V1.QueryCoupon.GetMyCouponListParam()
                    {
                        PlatformTypeList = new List<CouponCenter.Enum.PlatformType>() { CouponCenter.Enum.PlatformType.Mallcoo, CouponCenter.Enum.PlatformType.Weixin },
                        MallID = request.Mallid,
                        UserID = request.UID,
                        IsThirdVCode = true,
                        SearchType = request.IsHis ? 3 : 1,
                        CouponTypeList = new List<CouponCenter.Enum.CardVoucherType>() { CouponCenter.Enum.CardVoucherType.Coupon },
                        PageSize = 200,
                    });
                    if (data.Code == Coupon.API.ClientCode.APIClientCode.Success && data.Data != null)
                    {
                        result.AddRange(data.Data.Select(x => new CouponV2()
                        {
                            amount = x.InsteadMoney + "",
                            batch_id = "",
                            canpayback = "",
                            CouponChannel = 1,
                            CouponID = x.CouponID,
                            couponkind = "",
                            coupon_name = x.Name,
                            coupon_no = x.VCode,
                            coupon_pic_url = x.MallLogo,
                            coupon_type_code = "",
                            coupon_type_name = "",
                            eff_date = x.EnableTime + "",
                            expire_prompt = "",
                            exp_date = x.OverdueTime + "",
                            facemode = "",
                            facevalue = x.SingleCosts + "",
                            last_orderno = "",
                            occur_date = null,
                            promotion_type_code = "",
                            simple_usage_desc = "",
                            simple_usage_rule = "",
                            status = "01",
                            usertype = ""
                        }));
                    }
                    string WS_FromOrgId = "102";
                    var config = await Mc.Custom.ClientApp.Service.MallExtentionConfigService.GetMallExtentionConfig(new ContractModel.MallExtentionConfig.MallExtentionConfigRequest() { ConfigKey = "WS_FromOrgId", MallID = request.Mallid });
                    if (config.Code == 1)
                    {
                        WS_FromOrgId = config.Data.ConfigValue;
                    }

                    //MIS券
                    var misRequest = new MisRequest()
                    {
                        orgCode = WS_FromOrgId,
                        memberId = cardRes.Data.RefID,
                        state = "",
                        typeList = new List<string> { "coupon", "cash" }
                    };
                    if (request.IsHis)
                    {
                        misRequest.state = "used";
                        var list1 = await getMisCoupon(misRequest, request.Mallid);
                        result.AddRange(list1);
                        misRequest.state = "expired";
                        var list2 = await getMisCoupon(misRequest, request.Mallid);
                        result.AddRange(list2);
                    }
                    else
                    {
                        misRequest.state = "enable";
                        var list1 = await getMisCoupon(misRequest, request.Mallid);
                        result.AddRange(list1);
                    }

                    break;
                case 2:
                    var data2 = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.GetMyCouponListAsync(new Coupon.API.ContractModel.DTO.V1.QueryCoupon.GetMyCouponListParam()
                    {
                        MallID = request.Mallid,
                        UserID = request.UID,
                        IsThirdVCode = false,
                        SearchType = request.IsHis ? 3 : 1,
                        CouponTypeList = new List<CouponCenter.Enum.CardVoucherType>() { CouponCenter.Enum.CardVoucherType.ParkingTicket },
                        PageSize = 200
                    });
                    if (data2.Code == Coupon.API.ClientCode.APIClientCode.Success && data2.Data != null)
                    {
                        result.AddRange(data2.Data.Select(x => new CouponV2()
                        {
                            amount = x.InsteadMoney + "",
                            batch_id = "",
                            canpayback = "",
                            CouponChannel = 1,
                            CouponID = x.CouponID,
                            couponkind = "",
                            coupon_name = x.Name,
                            coupon_no = x.VCode,
                            coupon_pic_url = x.MallLogo,
                            coupon_type_code = "",
                            coupon_type_name = "",
                            eff_date = x.EnableTime + "",
                            expire_prompt = "",
                            exp_date = x.OverdueTime + "",
                            facemode = "",
                            facevalue = x.SingleCosts + "",
                            last_orderno = "",
                            occur_date = null,
                            promotion_type_code = "",
                            simple_usage_desc = "",
                            simple_usage_rule = "",
                            status = "01",
                            usertype = ""
                        }));
                    }
                    break;
                case 3:
                    var data3 = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.GetMyCouponListAsync(new Coupon.API.ContractModel.DTO.V1.QueryCoupon.GetMyCouponListParam()
                    {
                        MallID = request.Mallid,
                        UserID = request.UID,
                        SearchType = request.IsHis ? 3 : 1,
                        CouponTypeList = new List<CouponCenter.Enum.CardVoucherType>() {
                            CouponCenter.Enum.CardVoucherType.Coupon,
                            CouponCenter.Enum.CardVoucherType.BuyCoupons,
                            CouponCenter.Enum.CardVoucherType.DiscountCoupon,
                            CouponCenter.Enum.CardVoucherType.EntranceVoucher,
                            CouponCenter.Enum.CardVoucherType.ExchangeVoucher,
                            CouponCenter.Enum.CardVoucherType.Vouchers },
                        PageSize = 200,
                        IsThirdVCode = false,
                        PlatformTypeList = new List<CouponCenter.Enum.PlatformType>() {
                            CouponCenter.Enum.PlatformType.Mallcoo,
                            CouponCenter.Enum.PlatformType.Weixin
                        }
                    });
                    if (data3.Code == Coupon.API.ClientCode.APIClientCode.Success && data3.Data != null)
                    {

                        var WS_misCouponTitle = await Mc.Custom.ClientApp.Service.MallExtentionConfigService.GetMallExtentionConfig(new ContractModel.MallExtentionConfig.MallExtentionConfigRequest() { ConfigKey = "WS_misCouponTitle", MallID = request.Mallid });
                        if (WS_misCouponTitle.Code != 1)
                        {
                            WS_misCouponTitle.Data = new ContractModel.MallExtentionConfig.MallExtentionConfigModel()
                            {
                                ConfigValue = "武商活动券"
                            };
                        }
                        result.AddRange(data3.Data.Where(x => (!(x.Subtitle + "").Contains(WS_misCouponTitle.Data.ConfigValue)) && !(x.Type == CouponCenter.Enum.CardVoucherType.Coupon && x.PlatformType == CouponCenter.Enum.PlatformType.WuShang) && !(x.Type == CouponCenter.Enum.CardVoucherType.Coupon && (x.IsThirdVCode.HasValue && x.IsThirdVCode.Value) && x.PlatformType == CouponCenter.Enum.PlatformType.Mallcoo)).Select(x => new CouponV2()
                        {
                            amount = x.InsteadMoney + "",
                            batch_id = "",
                            canpayback = "",
                            CouponChannel = 1,
                            CouponID = x.CouponID,
                            couponkind = "",
                            coupon_name = x.Name,
                            coupon_no = x.VCode,
                            coupon_pic_url = x.MallLogo,
                            coupon_type_code = "",
                            coupon_type_name = "",
                            eff_date = x.EnableTime + "",
                            expire_prompt = "",
                            exp_date = x.OverdueTime + "",
                            facemode = "",
                            facevalue = x.SingleCosts + "",
                            last_orderno = "",
                            occur_date = null,
                            promotion_type_code = "",
                            simple_usage_desc = "",
                            simple_usage_rule = "",
                            status = "01",
                            usertype = ""
                        }));
                    }
                    break;
            }
            if (request.IsHis)
            {
                result = result.OrderByDescending(x => x.timeoccur_date).ToList();
            }
            else
            {
                result = result.OrderBy(x => x.begin).ToList();
            }
            response.Data = result;
            return response;
        }


        /// <summary>
        /// 
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<ContractModel.ResponseModel<WSCouponsModel>> WSGetCouponsList(WSCouponsRequest request)
        {
            ContractModel.ResponseModel<WSCouponsModel> response = new ContractModel.ResponseModel<WSCouponsModel>();
            try
            {
                var cardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new ClientUser.Service.ContractModel.MallCardGetRequest
                {
                    MallID = request.MallID,
                    UserID = request.UID
                });
                if (cardRes.Code != 1 || cardRes.Data == null)
                {
                    response.Code = cardRes.Code;
                    response.Message = cardRes.Message;
                    return response;
                }
                request.CardNo = cardRes.Data.RefID;
                request.CouponChannelID = "03";
                var mallExtention = await MallExtentionConfigService.GetMallExtentionConfigHasCache(new ContractModel.MallExtentionConfig.MallExtentionConfigRequest()
                {
                    MallID = request.MallID,
                    ConfigKey = "WSCoupon_Channel_ID"
                });
                if (mallExtention.Code == 1 && mallExtention.Data != null)
                {
                    request.CouponChannelID = mallExtention.Data.ConfigValue;
                }
                var result = await Task.Factory.StartNew(() => Mc.MallCardHelper.MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam()
                {
                    MallID = request.MallID,
                    Method = "GetCouponsList",
                    Args = new List<string>() { request.CardNo, request.PageIndex, request.PageSize, request.CouponChannelID, request.CouponStatus, request.CanPresent, request.CouponType }
                })).ConfigureAwait(false);
                if (result.Code != 1)
                {
                    response.Code = result.Code;
                    response.Message = response.Message;
                    return response;
                }
                var wSCoupons = result.Data.ToJsonObject<WSCouponsModel>();
                response.Code = 1;
                response.Data = wSCoupons;
                return response;
            }
            catch (Exception ex)
            {
                response.Code = 500;
                response.Message = ex.Message;
                return response;
            }
        }

        /// <summary>
        /// 获取券信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<ContractModel.ResponseModel<WSCouponInfoModel>> WSGetCouponDetails(WSCouponInfoRequest request)
        {
            ContractModel.ResponseModel<WSCouponInfoModel> response = new ContractModel.ResponseModel<WSCouponInfoModel>();
            try
            {
                var cardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new ClientUser.Service.ContractModel.MallCardGetRequest
                {
                    MallID = request.MallID,
                    UserID = request.UID
                });
                if (cardRes.Code != 1 || cardRes.Data == null)
                {
                    response.Code = cardRes.Code;
                    response.Message = cardRes.Message;
                    return response;
                }
                request.CardNo = cardRes.Data.RefID;
                request.CouponChannelID = "03";
                var mallExtention = await MallExtentionConfigService.GetMallExtentionConfigHasCache(new ContractModel.MallExtentionConfig.MallExtentionConfigRequest()
                {
                    MallID = request.MallID,
                    ConfigKey = "WSCoupon_Channel_ID"
                });
                if (mallExtention.Code == 1 && mallExtention.Data != null)
                {
                    request.CouponChannelID = mallExtention.Data.ConfigValue;
                }
                var result = await Task.Factory.StartNew(() => Mc.MallCardHelper.MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam()
                {
                    MallID = request.MallID,
                    Method = "GetCouponDetails",
                    Args = new List<string>() { request.CouponNo, request.CardNo, request.CouponChannelID }
                })).ConfigureAwait(false);
                if (result.Code != 1)
                {
                    response.Code = result.Code;
                    response.Message = response.Message;
                    return response;
                }
                var wSCoupon = result.Data.ToJsonObject<WSCouponInfoModel>();
                wSCoupon.exp_date = wSCoupon.exp_date.Substring(0, 10) + " 23:59:59";
                response.Code = 1;
                response.Data = wSCoupon;
                return response;
            }
            catch (Exception)
            {

                throw;
            }
        }


        public static async Task<ContractModel.ResponseModel<WSCouponInfoModel>> WSGetMISCouponDetail(WSCouponInfoRequest request)
        {
            ContractModel.ResponseModel<WSCouponInfoModel> response = new ContractModel.ResponseModel<WSCouponInfoModel>();
            var result = await Task.Factory.StartNew(() => Mc.MallCardHelper.MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam()
            {
                MallID = request.MallID,
                Method = "QueryCoupon",
                Args = new List<string>() { request.CouponNo, request.CardNo, request.CouponChannelID }
            })).ConfigureAwait(false);
            if (result.Code != 1)
            {
                response.Code = result.Code;
                response.Message = response.Message;
                return response;
            }
            var MISCoupon = Newtonsoft.Json.JsonConvert.DeserializeObject<MisResponse<MISCouponInfoModel>>(result.Data);
            if (MISCoupon.Success() && MISCoupon.data != null)
            {
                response.Code = 1;
                response.Data = new WSCouponInfoModel()
                {
                    amount = MISCoupon.data.amount.HasValue ? (MISCoupon.data.amount / 100) + "" : "",
                    coupon_name = MISCoupon.data.name,
                    coupon_no = MISCoupon.data.code,
                    coupon_type_code = MISCoupon.data.type,
                    detail_usage_desc = MISCoupon.data.remark,
                    detail_usage_rule = String.Join(";", MISCoupon.data.businessMutexTypes),
                    eff_date = MISCoupon.data.effectBegin,
                    exp_date = MISCoupon.data.effectEnd,
                    facevalue = MISCoupon.data.facedAmt.ToString(),
                    simple_usage_desc = MISCoupon.data.remark,
                    qrcode = MISCoupon.data.code,
                    simple_usage_rule = String.Join(";", MISCoupon.data.businessMutexTypes),
                    status = MISCoupon.data.CStatus(),
                };
            }
            return response;
        }



        public static async Task<ContractModel.ResponseModel<WSCouponInfoModel>> AJGetCouponDetails(WSCouponInfoRequest request)
        {
            ContractModel.ResponseModel<WSCouponInfoModel> response = new ContractModel.ResponseModel<WSCouponInfoModel>();
            //昂捷券
            var angjie_Data = await Mc.MallCardHelper.MallCardOutSideHelper.AnyMallCardAsync(new MVip.Contract.Param.AnyParam()
            {
                MallID = request.MallID,
                Method = "getCoupon_new",
                Args = new List<string>() { request.CouponNo }
            });

            var angjie_Code = await Mc.MallCardHelper.MallCardOutSideHelper.AnyMallCardAsync(new MVip.Contract.Param.AnyParam()
            {
                MallID = request.MallID,
                Method = "getCouponQrCode_new",
                Args = new List<string>() { request.CouponNo }
            });
            if (angjie_Data.Code == 1 && angjie_Code.Code == 1)
            {
                var Coupon_angjies = angjie_Data.Data.ToJsonObject<coupon_detail_angjie>();
                response.Data = Coupon_angjies.Convert(angjie_Code.Data);
            }
            else
            {
                response.Code = 0;
                response.Message = angjie_Data.Message ?? angjie_Code.Message;
            }
            return response;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<ContractModel.ResponseModel<string>> WSCouponActivation(WSCouponInfoRequest request)
        {
            ContractModel.ResponseModel<string> response = new ContractModel.ResponseModel<string>();
            try
            {
                var cardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new ClientUser.Service.ContractModel.MallCardGetRequest
                {
                    MallID = request.MallID,
                    UserID = request.UID
                });
                if (cardRes.Code != 1 || cardRes.Data == null)
                {
                    response.Code = cardRes.Code;
                    response.Message = cardRes.Message;
                    return response;
                }
                request.CardNo = cardRes.Data.RefID;
                request.CouponChannelID = "03";
                var mallExtention = await MallExtentionConfigService.GetMallExtentionConfigHasCache(new ContractModel.MallExtentionConfig.MallExtentionConfigRequest()
                {
                    MallID = request.MallID,
                    ConfigKey = "WSCoupon_Channel_ID"
                });
                if (mallExtention.Code == 1 && mallExtention.Data != null)
                {
                    request.CouponChannelID = mallExtention.Data.ConfigValue;
                }
                var result = await Task.Factory.StartNew(() => Mc.MallCardHelper.MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam()
                {
                    MallID = request.MallID,
                    Method = "CouponActivation",
                    //Args = new List<string>() { request.CardNo, request.CouponChannelID, request.CouponNo, request.EffDate, request.ExpDate }
                    Args = new List<string>() { request.CardNo, request.CouponChannelID, request.CouponNo, "", "" }
                })).ConfigureAwait(false);
                if (result.Code != 1)
                {
                    response.Code = result.Code;
                    response.Message = response.Message;
                    return response;
                }
                response.Code = 1;
                response.Data = result.Data;
                return response;
            }
            catch (Exception)
            {

                throw;
            }
        }

        /// <summary>
        /// 券发放通知处理
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task CouponSendNotifySync(Service.ContractModel.Coupons.MQCouponSendNotifyModel request)
        {
            //跳过无券码
            if (string.IsNullOrWhiteSpace(request.VCode))
            {
                return;
            }
            //跳过非第三方券
            if (!request.IsThirdVCode.HasValue || !request.IsThirdVCode.Value)
            {
                return;
            }
            //跳过【优惠券】
            if (request.Type == CouponCenter.Enum.CardVoucherType.Coupon)
            {
                return;
            }
            List<string> skipCVRNo = null;
            var exConfig = await MallExtentionConfigService.GetMallExtentionConfig(new ContractModel.MallExtentionConfig.MallExtentionConfigRequest()
            {
                MallID = request.MallID,
                ConfigKey = ExCouponSyncSkipCVRID,
            });
            if (exConfig.Code == 1)
            {
                skipCVRNo = JsonConvert.DeserializeObject<List<string>>(exConfig.Data.ConfigValue);
            }
            if (skipCVRNo == null || (!skipCVRNo.Contains(request.RuleNo)))
            {
                await CouponNotifySyncByMQNotifyService.SendSync.CouponSyncByCouponNotify(request, 3, async (notify, num) =>
                 {
                     return await CouponSync(notify, num);
                     //bool isRetry = false;
                     //ContractModel.ResponseModel<string> res;
                     //do
                     //{
                     //    if (isRetry == true)
                     //    {
                     //        await Task.Delay(3000);
                     //    }
                     //    res = await WSCouponActivation(new WSCouponInfoRequest()
                     //    {
                     //        MallID = notify.MallID,
                     //        UID = notify.UserID,
                     //        CouponNo = notify.VCode.Replace(" ", ""),
                     //        EffDate = notify.EnableTime.ToDateTimeString(),
                     //        ExpDate = notify.OverdueTime.ToDateTimeString(),
                     //    });
                     //    num--;
                     //    isRetry = true;
                     //}
                     //while (res.Code != 1 && num > 0);

                     //return res;
                 });
            }
        }

        /// <summary>
        /// 券同步重试处理
        /// </summary>
        /// <param name="request"></param>
        /// <param name="tryNum"></param>
        /// <returns></returns>
        public static async Task<ContractModel.MQ.MQNoResultResponse> CouponSyncRetry(Service.ContractModel.MQ.MQCouponSyncRequest request, int tryNum = 1)
        {
            switch (request.Data.Type)
            {
                case Enum.Coupon.MQCouponNotifyType.Send:
                    var notify = JsonConvert.DeserializeObject<ContractModel.Coupons.MQCouponSendNotifyModel>(request.Data.Data);
                    var syncRes = await CouponNotifySyncByMQNotifyService.SendSync.CouponSyncByCouponNotify(notify, 1, async (_notify, num) => { return await CouponSync(_notify, num); }, request.Data.ErrorRecordID);
                    if (syncRes.Code == 1)
                    {
                        return ContractModel.MQ.MQNoResultResponse.MQNoResultResponseSuccess();
                    }
                    else
                    {
                        return new ContractModel.MQ.MQNoResultResponseFail(syncRes.Message);
                    }
            }
            return new ContractModel.MQ.MQNoResultResponseFail($"不支持处理【{request.Data.Type.GetDesc()}】类型");
        }

        /// <summary>
        /// 券同步操作
        /// </summary>
        /// <param name="notify"></param>
        /// <param name="tryNum"></param>
        /// <returns></returns>
        public static async Task<ContractModel.ResponseModel<string>> CouponSync(Service.ContractModel.Coupons.MQCouponSendNotifyModel notify, int tryNum = 1)
        {
            bool isRetry = false;
            ContractModel.ResponseModel<string> res;
            do
            {
                if (isRetry == true)
                {
                    await Task.Delay(3000);
                }
                res = await WSCouponActivation(new WSCouponInfoRequest()
                {
                    MallID = notify.MallID,
                    UID = notify.UserID,
                    CouponNo = notify.VCode.Replace(" ", ""),
                    EffDate = notify.EnableTime.ToDateTimeString(),
                    ExpDate = notify.OverdueTime.ToDateTimeString(),
                });
                tryNum--;
                isRetry = true;
                if (res.Code != 1)
                {
                    //未找到券号，不重试
                    try
                    {
                        var jsonRes = JsonConvert.DeserializeObject<JToken>(res.Data);
                        if (jsonRes.Value<string>("returncode") == "10000")
                        {
                            break;
                        }
                    }
                    catch
                    {
                        //异常则重试
                    }
                }
            }
            while (res.Code != 1 && tryNum > 0);
            return res;
        }
        #region 订阅开绑卡事件
        /// <summary>
        /// 订阅开绑卡事件
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<ContractModel.MallCard.MQOpenOrBindingMallCardResponse> WSOpenOrBindingMallCard(ContractModel.MallCard.MQOpenOrBindingMallCardRequest request)
        {
            if (request.Data.IsBindCard)//判断是否绑卡
            {
                //查询是否有邀请记录
                var record = await InviteService.GetInvitingRecordByUID(request.Data.MallID, request.Data.UID);
                #region 绑卡的时候没有邀请ID
                if (request.Data.InvitedUID <= 0) //绑卡的时候没有邀请ID
                {
                    if (record == null)
                    {
                        return new ContractModel.MallCard.MQOpenOrBindingMallCardResponse()
                        {
                            Code = 0,
                            Message = "没有查询到邀请中的邀请记录"
                        };
                    }
                    //邀请中，改变状态并发奖励
                    var result = await InviteService.ChangeInviteSuccess(record.ID);
                    return new ContractModel.MallCard.MQOpenOrBindingMallCardResponse() { Code = result.Item1 ? 1 : 0, Message = result.Item2 };
                }
                #endregion
                //
                if (record != null && record.InviteUID == request.Data.InvitedUID)
                {
                    //邀请中，改变状态并发奖励
                    var result = await InviteService.ChangeInviteSuccess(record.ID);
                    return new ContractModel.MallCard.MQOpenOrBindingMallCardResponse() { Code = result.Item1 ? 1 : 0, Message = result.Item2 };
                }
                if (record != null && record.InviteUID != request.Data.InvitedUID)
                { //之前的邀请记录存在且跟现有不相同， 变更状态
                    await InviteService.ChangeInvitingRecordStatus(record.ID, InvitingRecordStatus.InviteFail);
                }
                //写入邀新记录
                var res = await InviteService.AddInvitingRecord(new Mc.Custom.ClientApp.Service.ContractModel.Invite.InvitSuccessRequest()
                {
                    MallID = request.Data.MallID,
                    UID = request.Data.UID,
                    InvitedUID = request.Data.InvitedUID,
                    Mobile = request.Data.Mobile,
                    UserName = request.Data.UserName,
                    CardNo = request.Data.CardNo,
                    RefID = request.Data.RefID,
                    ApplyTime = request.Data.ApplyTime.Value,
                    CreateTime = request.Data.CreateTime,
                    RecordStatus = InvitingRecordStatus.InviteSuccess,
                    InviteType = Enum.InviteRecordType.BindIDNum
                });
                if (res.Code != 1)
                {
                    return new ContractModel.MallCard.MQOpenOrBindingMallCardResponse()
                    {
                        Code = res.Code,
                        Message = res.Message,
                    };
                }
            }
            else //注册直接写入邀请记录
            {
                //写入邀新记录
                var res = await InviteService.AddInvitingRecord(new Mc.Custom.ClientApp.Service.ContractModel.Invite.InvitSuccessRequest()
                {
                    MallID = request.Data.MallID,
                    UID = request.Data.UID,
                    InvitedUID = request.Data.InvitedUID,
                    Mobile = request.Data.Mobile,
                    UserName = request.Data.UserName,
                    CardNo = request.Data.CardNo,
                    RefID = request.Data.RefID,
                    ApplyTime = request.Data.ApplyTime.Value,
                    CreateTime = request.Data.CreateTime,
                    RecordStatus = InvitingRecordStatus.Inviting,
                    InviteType = Enum.InviteRecordType.BindIDNum
                });
                if (res.Code != 1)
                {
                    return new ContractModel.MallCard.MQOpenOrBindingMallCardResponse()
                    {
                        Code = res.Code,
                        Message = res.Message,
                    };
                }
            }
            return new ContractModel.MallCard.MQOpenOrBindingMallCardResponse();
        }
        #endregion

        #region 武商邀请刷数据（只用一次，之后弃用）
        /// <summary>
        /// 变更武商  邀请记录的InviteType为InviteRecordType.BindIDNum
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<ContractModel.ResponseModel<string>> changeInviteType(ContractModel.BaseMallIdRequest request)
        {
            var res = await invitingRecordRepo.UpdateManyAsync(x => x.MallID == request.Mallid, InvitingRecordRepo.Update.Set(x => x.InviteType, InviteRecordType.BindIDNum));
            return new ContractModel.ResponseModel<string>() { };
        }
        #endregion

        #region 武商邀请有礼
        /// <summary>
        /// 更新会员资料通知
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<ContractModel.ResponseModel> UpdateMemberNotify(UpdateMemberNotifyRequest request)
        {
            #region 判断是否绑定身份证
            var WSSelfServiceGetMemInfoRes = await WSSelfServiceGetMemInfo(new WSSelfServiceGetMemInfoRequest()
            {
                MallID = request.MallID,
                UID = request.UserID
            });
            if (WSSelfServiceGetMemInfoRes == null)
            {
                return new ContractModel.ResponseModel()
                {
                    Code = 1,
                    Message = "验证是否绑定身份证失败"
                };
            }
            if (WSSelfServiceGetMemInfoRes.Code != 1)
            {
                return new ContractModel.ResponseModel()
                {
                    Code = 1,
                    Message = $"{WSSelfServiceGetMemInfoRes.Message}【{WSSelfServiceGetMemInfoRes.Code}】"
                };
            }
            if (WSSelfServiceGetMemInfoRes.Data == null)
            {
                return new ContractModel.ResponseModel()
                {
                    Code = 1,
                    Message = "验证是否绑定身份证失败,返回会为空"
                };
            }
            if (WSSelfServiceGetMemInfoRes.Data.IsBind)
            {
                var userRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(new UserGetRequest()
                {
                    MallID = request.MallID,
                    UID = request.UserID
                });
                if (userRes == null || userRes.Code != 1 || userRes.Data == null)
                {
                    return new ContractModel.ResponseModel()
                    {
                        Code = 1,
                        Message = "获取用户信息失败"
                    };
                }
                var cardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new ClientUser.Service.ContractModel.MallCardGetRequest
                {
                    MallID = request.MallID,
                    UserID = request.UserID
                });
                if (cardRes == null || cardRes.Code != 1 || cardRes.Data == null)
                {
                    return new ContractModel.ResponseModel()
                    {
                        Code = 1,
                        Message = "获取会员信息失败"
                    };
                }
                try
                {
                    long InvitedUID = 0L;
                    try
                    {
                        InvitedUID = long.Parse(userRes.Data.Remark20);
                    }
                    catch (Exception)
                    {

                        InvitedUID = 0L;
                    }
                    //查询是否有邀请记录
                    var record = await InviteService.GetInvitingRecordByUID(request.MallID, request.UserID);
                    #region 绑卡的时候没有邀请ID
                    if (InvitedUID <= 0) //绑卡的时候没有邀请ID
                    {
                        if (record == null)
                        {
                            return new ContractModel.ResponseModel()
                            {
                                Code = 1,
                                Message = "没有查询到邀请中的邀请记录"
                            };
                        }
                        //邀请中，改变状态并发奖励
                        var result = await InviteService.ChangeInviteSuccess(record.ID);
                        return new ContractModel.ResponseModel() { Code = 1, Message = result.Item2 };
                    }
                    #endregion
                    //
                    if (record != null && record.InviteUID == InvitedUID)
                    {
                        //邀请中，改变状态并发奖励
                        var result = await InviteService.ChangeInviteSuccess(record.ID);
                        return new ContractModel.ResponseModel() { Code = 1, Message = result.Item2 };
                    }
                    if (record != null && record.InviteUID != InvitedUID)
                    { //之前的邀请记录存在且跟现有不相同， 变更状态
                        await InviteService.ChangeInvitingRecordStatus(record.ID, InvitingRecordStatus.InviteFail);
                    }
                    //写入邀新记录
                    var res = await InviteService.AddInvitingRecord(new Mc.Custom.ClientApp.Service.ContractModel.Invite.InvitSuccessRequest()
                    {
                        MallID = request.MallID,
                        UID = request.UserID,
                        InvitedUID = InvitedUID,
                        Mobile = userRes.Data.Mobile,
                        UserName = userRes.Data.UserName,
                        CardNo = cardRes.Data.CardNo,
                        RefID = cardRes.Data.RefID,
                        ApplyTime = cardRes.Data.ApplyTime,
                        CreateTime = cardRes.Data.CreateTime,
                        RecordStatus = InvitingRecordStatus.InviteSuccess,
                        InviteType = Enum.InviteRecordType.BindIDNum
                    });
                    if (res.Code != 1)
                    {
                        return new ContractModel.MallCard.MQOpenOrBindingMallCardResponse()
                        {
                            Code = res.Code,
                            Message = res.Message,
                        };
                    }
                    return new ContractModel.MallCard.MQOpenOrBindingMallCardResponse();
                }
                catch (Exception ex)
                {

                    return new ContractModel.ResponseModel()
                    {
                        Code = 1,
                        Message = "发送邀请奖励失败" + ex.Message
                    };
                }
            }
            else
            {
                return new ContractModel.ResponseModel()
                {
                    Code = 1,
                    Message = "未绑定身份证"
                };

            }
            #endregion
        }


        /// <summary>
        /// 更新会员资料通知
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<ContractModel.ResponseModel> UpdateMemberNotifyV2(UpdateMemberNotifyRequest request)
        {
            #region 判断是否绑定身份证
            var WSSelfServiceGetMemInfoRes = await WSSelfServiceGetMemInfo(new WSSelfServiceGetMemInfoRequest()
            {
                MallID = request.MallID,
                UID = request.UserID
            });
            if (WSSelfServiceGetMemInfoRes == null)
            {
                return new ContractModel.ResponseModel()
                {
                    Code = 1,
                    Message = "验证是否绑定身份证失败"
                };
            }
            if (WSSelfServiceGetMemInfoRes.Code != 1)
            {
                return new ContractModel.ResponseModel()
                {
                    Code = 1,
                    Message = $"{WSSelfServiceGetMemInfoRes.Message}【{WSSelfServiceGetMemInfoRes.Code}】"
                };
            }
            if (WSSelfServiceGetMemInfoRes.Data == null)
            {
                return new ContractModel.ResponseModel()
                {
                    Code = 1,
                    Message = "验证是否绑定身份证失败,返回会为空"
                };
            }
            if (WSSelfServiceGetMemInfoRes.Data.IsBind)
            {

                //查询是否有邀请记录
                var record = await InviteService.GetInvitingRecordByUID(request.MallID, request.UserID);
                if (record == null)
                {
                    return new ContractModel.ResponseModel()
                    {
                        Code = 1,
                        Message = "没有查询到邀请中的邀请记录"
                    };
                }
                //邀请中，改变状态并发奖励
                var result = await InviteService.ChangeInviteSuccess_v2(record.ID);
                return new ContractModel.ResponseModel() { Code = 1, Message = result.Item2 };
            }
            else
            {
                return new ContractModel.ResponseModel()
                {
                    Code = 1,
                    Message = "未绑定身份证"
                };

            }
            #endregion
        }
        #endregion
    }
}
