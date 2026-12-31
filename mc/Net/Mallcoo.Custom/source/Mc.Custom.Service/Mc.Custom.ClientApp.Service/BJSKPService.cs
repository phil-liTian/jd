using Mc.ClientUser.Service.ContractModel;
using Mc.Custom.ClientApp.Service.ContractModel;
using Mc.Custom.ClientApp.Service.ContractModel.BJSKP;
using Mc.Mall.Code;
using Mc.MallCardHelper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Mallcoo.Core.Util;
using Mc.Custom.Code;
using Mc.Custom.Entity;
using Mc.Custom.ClientApp.Repository;
using MongoDB.Repository;
using Newtonsoft.Json.Linq;

namespace Mc.Custom.ClientApp.Service
{
    public class BJSKPService
    {
        /// <summary>
        /// 积分兑换短信验证码类型
        /// </summary>
        const ClientUser.Enum.SMSType PointExchangeSMSType = ClientUser.Enum.SMSType.BonusExchange;
        #region skp会员属性
        /// <summary>
        /// 查询可兑换礼金金额
        /// </summary>
        private static readonly string getCouponAmount = "GetCouponAmount";
        /// <summary>
        /// 兑换礼金
        /// </summary>
        private static readonly string exchangeCouponAmount = "ExchangeCouponAmount";
        /// <summary>
        /// 礼金金额
        /// </summary>
        private static readonly string coupon_money = "Coupon_money";
        /// <summary>
        /// 有效日期
        /// </summary>
        private static readonly string couponDate = "CouponDate";
        #endregion
        static PointExchangeRulesRepo pointExchangeRulesRepo => RepositoryContainer.Resolve<PointExchangeRulesRepo>();
        static ExchangeRecordRepo exchangeRecordRepo => RepositoryContainer.Resolve<ExchangeRecordRepo>();
        public async static Task<PrepareVipProcPointCouponResponse> PrepareVipProcPointCoupon(PrepareVipProcPointCouponRequest request)
        {
            var result = new PrepareVipProcPointCouponResponse() { Code = 0 };
            //验证兑换积分
            var validRes = await PointExchangeValid(request.MallID, request.Point);
            if (validRes.Code == 0)
            {
                result.Message = validRes.Message;
                return result;
            }
            var mallcard = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new MallCardGetRequest()
            {
                MallID = request.MallID,
                UserID = request.UID,
                ISRealBonus = true
            });
            if (mallcard.Code != 1 || mallcard.Data == null)
            {
                result.Message = mallcard.Message;
                return result;
            };
            var response = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(request.MallID, "PrepareVipProcPointCoupon", new List<string>()
            { mallcard.Data.RefID,request.Point + "", "A1", "5" })).ConfigureAwait(false);
            if (response.m == 1)
            {
                var responseData = JsonConvert.DeserializeAnonymousType(response.d, new { PrepareVipProcPointCoupon2Result = false, Msg = "", Vip_info_out = new Vip_info_out() });
                if (responseData.PrepareVipProcPointCoupon2Result == true)
                {
                    result.Code = 1;
                    if (responseData.Vip_info_out != null && mallcard.Data != null && mallcard.Data.Mobile != null)
                    {
                        responseData.Vip_info_out.Mobile = mallcard.Data.Mobile.Substring(0, 3) + "****" + mallcard.Data.Mobile.Substring(mallcard.Data.Mobile.Length - 4);
                    }
                    result.Data = responseData.Vip_info_out;
                }
                else
                {
                    result.Message = responseData.Msg;
                }
            }
            else
            {
                result.Message = response._e;
            }

            return result;
        }

        /// <summary>
        /// 积分兑换礼金详情
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async static Task<ExchangeDetailResponse> ExchangeDetail(ExchangeDetailRequest request)
        {
            if (request == null)
                return new ExchangeDetailResponse { Code = (int)CodeEnum.ParamsError, Message = CodeEnum.ParamsError.GetDesc() };

            var mallCardReq = new MallCardGetRequest() { MallID = request.MallID, UserID = request.UID, ISRealBonus = true };
            var mallCardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(mallCardReq);
            if (mallCardRes.Code != (int)CodeEnum.Success)
                return new ExchangeDetailResponse { Code = (int)CodeEnum.Error, Message = mallCardRes.Message };

            var pointExchangeRule = await pointExchangeRulesRepo.Get(request.MallID);

            return new ExchangeDetailResponse
            {
                Data = new ExchangeDetailModel
                {
                    CurrentPoint = mallCardRes.Data.Bonus,
                    ExchangeRuleDesc = pointExchangeRule != null ? pointExchangeRule.Description : "",
                    //Mobile = mallCardRes.Data.Mobile,
                }
            };
        }

        private async static Task<ContractModel.ResponseModel> PointExchangeValid(long mallId, long point)
        {
            var result = new ContractModel.ResponseModel() { Code = 0 };
            var config = await MallExtentionConfigService.GetMallExtentionConfigValue<JToken>(new ContractModel.MallExtentionConfig.MallExtentionConfigRequest()
            {
                MallID = mallId,
                ConfigKey = "PointExchangeMinMaxGrade",
            });
            if (!config.Item1)
            {
                result.Message = "功能配置不正确";
                return result;
            }
            var min = config.Item2.Value<int>("min");
            var max = config.Item2.Value<int>("max");
            var grade = config.Item2.Value<int>("grade");
            if (point < min)
            {
                result.Message = "使用积分数低于单次兑换下限";
            }
            else if (point > max)
            {
                result.Message = "使用积分数高于单次兑换上限";
            }
            else if (point % grade != 0)
            {
                result.Message = $"使用积分数必须为{grade}的整倍数";
            }
            else
            {
                result.Code = 1;
            }
            return result;
        }

        /// <summary>
        /// 获取验证码
        /// </summary>
        /// <param name=""></param>
        /// <returns></returns>
        public async static Task<ContractModel.ResponseModel<int>> GetCode(CheckCodeRequest request, long uid)
        {
            if (request == null)
                return new ContractModel.ResponseModel<int> { Code = (int)CodeEnum.ParamsError, Message = CodeEnum.ParamsError.GetDesc() };
            var userRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(new UserGetRequest
                ()
            {
                MallID = request.MallID,
                UID = uid,
            });
            if (userRes.Code != 1)
            {
                return new ContractModel.ResponseModel<int> { Code = (int)CodeEnum.Error, Message = userRes.Message };
            }
            if (string.IsNullOrWhiteSpace(userRes.Data.Mobile))
            {
                return new ContractModel.ResponseModel<int> { Code = (int)CodeEnum.Error, Message = "未获取到有效手机号" };
            }
            var sendSMSCodeReq = new SendSMSCodeRequest() { MallID = request.MallID, Mobile = userRes.Data.Mobile, SMSType = PointExchangeSMSType };
            var sendSMSCodeRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.SendSMSCodeAsync(sendSMSCodeReq);
            if (sendSMSCodeRes.Code != (int)CodeEnum.Success)
                return new ContractModel.ResponseModel<int> { Code = (int)CodeEnum.Error, Message = sendSMSCodeRes.Message };

            return new ContractModel.ResponseModel<int>() { Data = sendSMSCodeRes.Data };
        }

        /// <summary>
        /// 积分兑换(检查验证码是否正确)
        /// </summary>
        /// <param name=""></param>
        /// <returns></returns>
        public async static Task<ContractModel.ResponseModel> DoExchange(DoExchangeRequest request)
        {
            var mallcard = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new MallCardGetRequest()
            {
                MallID = request.MallID,
                UserID = request.UID,
                ISRealBonus = true
            });
            if (mallcard.Code != 1 || mallcard.Data == null)
            {
                return new ContractModel.ResponseModel { Code = mallcard.Code, Message = mallcard.Message };
            };

            if (request == null || request.UsePoint <= 0 || string.IsNullOrWhiteSpace(request.CouponType))
                return new ContractModel.ResponseModel { Code = (int)CodeEnum.ParamsError, Message = CodeEnum.ParamsError.GetDesc() };

            var verSMSCodeReq = new VerSMSCodeRequest() { MallID = request.MallID, Mobile = mallcard.Data.Mobile, SMSType = PointExchangeSMSType, VCode = request.Code };
            var verSMSCodeRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.VerSMSCodeAsync(verSMSCodeReq);
            if (verSMSCodeRes.Code != (int)CodeEnum.Success)
                return new ContractModel.ResponseModel { Code = (int)CodeEnum.Error, Message = verSMSCodeRes.Message };


            //验证兑换积分
            var validRes = await PointExchangeValid(request.MallID, request.UsePoint);
            if (validRes.Code == 0)
            {
                return validRes;
            }

            var ret0 = await Task.Factory.StartNew(() => MallCardOutSideHelper.Any(request.MallID, "VipProcPointCoupon", new List<string>() { mallcard.Data.RefID, request.UsePoint + "", request.CouponType })).ConfigureAwait(false);
            if (ret0.m != (int)CodeEnum.Success)
                return new ContractModel.ResponseModel { Code = (int)CodeEnum.Error, Message = ret0._e };


            var coupons = ObjectXmlSerializer.LoadFromXmlMessage<CentToCouponlist>(string.Format("<CentToCouponlist>{0}</CentToCouponlist>", ret0.d.Response.GetXmlString("CentToCouponlist")));

            foreach (var item in coupons.CentToCoupon)
            {
                var er = new ExchangeRecord
                {
                    UID = request.UID,
                    Mobile = mallcard.Data.Mobile,
                    MallID = request.MallID,
                    CardID = mallcard.Data.RefID,
                    CardNo = mallcard.Data.CardNo,
                    UsedPoint = request.UsePoint,
                    ExchangeTime = DateTime.Now,
                    GiftType = item.CouponName,
                    IsSuccess = ret0.d.IsSuccess,
                    Message = ret0.d.IsSuccess ? "" : ret0.d.ExceptionMessage
                };
                DateTime effectivityTime = DateTime.MinValue;
                DateTime.TryParse(item.CouponDate, out effectivityTime);
                int cash = 0;
                int.TryParse(item.Couponbalance, out cash);
                er.EffectivityTime = effectivityTime;
                er.Cash = cash;
                await exchangeRecordRepo.Add(er);
            }
            if (!ret0.d.IsSuccess)
                return new ContractModel.ResponseModel { Code = (int)CodeEnum.Error, Message = ret0.d.ExceptionMessage };
            return new ContractModel.ResponseModel() { Code = (int)CodeEnum.Success };
        }


        /// <summary>
        /// 兑换明细列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async static Task<ExchangeRecordResponse> GetExchangeRecord(ExchangeRecordRequest request)
        {
            if (request == null)
                return new ExchangeRecordResponse { Code = (int)CodeEnum.ParamsError, Message = CodeEnum.ParamsError.GetDesc() };
            var mallcard = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new MallCardGetRequest()
            {
                MallID = request.MallID,
                UserID = request.UID,
                ISRealBonus = true
            });
            if (mallcard.Code != 1 || mallcard.Data == null)
            {
                return new ExchangeRecordResponse { Code = mallcard.Code, Message = mallcard.Message };
            };
            var ret0 = await Task.Factory.StartNew(() => MallCardOutSideHelper.Any(request.MallID, "GetVipPointCoupon", new List<string>() { mallcard.Data.RefID, DateTime.Now.AddYears(-1).ToString("yyyy-MM-dd"), DateTime.Now.AddDays(1).ToString("yyyy-MM-dd") })).ConfigureAwait(false);
            if (ret0.m != (int)CodeEnum.Success)
                return new ExchangeRecordResponse { Code = (int)CodeEnum.Error, Message = ret0._e };
            if (!ret0.d.IsSuccess)
                return new ExchangeRecordResponse { Code = (int)CodeEnum.Error, Message = ret0.d.ExceptionMessage };

            List<VipPointCoupon> vipPointCouponList = null;
            try
            {
                var vipPointCoupons = ObjectXmlSerializer.LoadFromXmlMessage<VipPointCoupons>(string.Format("<VipPointCoupons>{0}</VipPointCoupons>", ret0.d.Response.GetXmlString("VipPointCoupons")));
                if (vipPointCoupons != null)
                    vipPointCouponList = vipPointCoupons.VipPointCouponList;
            }
            catch (Exception ex)
            {
                return new ExchangeRecordResponse { Code = (int)CodeEnum.ParamsError, Message = CodeEnum.ParamsError.GetDesc() };
            }
            if (!string.IsNullOrEmpty(request.ID))
                vipPointCouponList = vipPointCouponList.Where(x => x.BillId > int.Parse(request.ID)).ToList();
            else
                vipPointCouponList = vipPointCouponList.ToList();

            return new ExchangeRecordResponse
            {
                Data = new ExchangeRecordModel
                {
                    LastID = vipPointCouponList != null && vipPointCouponList.Count > 0 ? vipPointCouponList.Last().BillId.ToString() : "",
                    ExchangeRecordList = vipPointCouponList
                }
            };
        }

        /// <summary>
        /// 获取会员礼金
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async static Task<GetVipCouponResponse> GetCouponMoney(CouponMoneyRequest request)
        {
            if (request == null)
                return new GetVipCouponResponse { Code = (int)CodeEnum.ParamsError, Message = CodeEnum.ParamsError.GetDesc() };

            var mallcard = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new MallCardGetRequest()
            {
                MallID = request.MallID,
                UserID = request.UID,
                ISRealBonus = true
            });
            if (mallcard.Code != 1 || mallcard.Data == null)
            {
                return new GetVipCouponResponse { Code = mallcard.Code, Message = mallcard.Message };
            };

            //request.MallID = 10133;
            var anyResponse = await Task.Factory.StartNew(() => MallCardOutSideHelper.Any(request.MallID, "GetVipCoupon", new List<string>()
                {
                    mallcard.Data.RefID
                })).ConfigureAwait(false);

            //var ret1 = await Task.Factory.StartNew(() => MallCardOutSideHelper.QueryUser(request.MallID, QueryType.CardNo, mallcard.Data.RefID)).ConfigureAwait(false);
            //if (ret1.m != (int)CodeEnum.Success)
            //    return new ContractModel.ResponseModel<double> { Code = (int)CodeEnum.Error, Message = ret1._e };

            return new GetVipCouponResponse
            {
                Data = new VipCouponModel()
                {
                    CouponBalance = anyResponse.d.Response.GetXmlString("CouponBalance"),
                    Coupons = ObjectXmlSerializer.LoadFromXmlMessage<VipCoupons>(string.Format("<VipCoupons>{0}</VipCoupons>", anyResponse.d.Response.GetXmlString("coupons")))
                }
            };
        }

        /// <summary>
        /// 获取动态二维码
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async static Task<GetQRCodeResponse> GetQrCode(CouponMoneyRequest request)
        {
            if (request == null)
                return new GetQRCodeResponse { Code = (int)CodeEnum.ParamsError, Message = CodeEnum.ParamsError.GetDesc() };

            var mallcard = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new MallCardGetRequest()
            {
                MallID = request.MallID,
                UserID = request.UID,
            });
            if (mallcard.Code != 1 || mallcard.Data == null)
            {
                return new GetQRCodeResponse { Code = mallcard.Code, Message = mallcard.Message };
            };

            request.MallID = 10134;
            mallcard.Data.RefID = "102032346";
            var anyResponse = await Task.Factory.StartNew(() => MallCardOutSideHelper.Any(request.MallID, "GetQrCode", new List<string>()
                {
                    mallcard.Data.RefID
                })).ConfigureAwait(false);

            return new GetQRCodeResponse
            {
                Data = new GetQRCodeModel()
                {
                    CardNo = mallcard.Data.CardNo,
                    CardTitle = mallcard.Data.CardTitle,
                    QRCode = anyResponse.d.Response.GetXmlString("QRCode"),
                    ValidityTime = anyResponse.d.Response.GetXmlString("expires_in")
                }
            };
        }
    }
}
