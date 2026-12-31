using Mallcoo.Core.Util;
using Mc.ClientUser.Service.ContractModel;
using Mc.Custom.ClientApp.API.HostCore.Util;
using Mc.Custom.ClientApp.Repository;
using Mc.Custom.ClientApp.Service.ContractModel;
using Mc.Custom.Entity;
using Mc.Mall.Code;
using Mc.MallCardHelper;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service
{
    public class PointExchangeService
    {
        PointExchangeRulesRepo pointExchangeRulesRepo => RepositoryContainer.Resolve<PointExchangeRulesRepo>();
        ExchangeRecordRepo exchangeRecordRepo => RepositoryContainer.Resolve<ExchangeRecordRepo>();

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

        /// <summary>
        /// 积分兑换礼金详情
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ExchangeDetailResponse> ExchangeDetail(ExchangeDetailRequest request)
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

        /// <summary>
        /// 积分兑换确认
        /// </summary>
        /// <param name=""></param>
        /// <returns></returns>
        public async Task<ContractModel.ResponseModel<double>> DoExchangeConfirm(DoExchangeRequest request)
        {
            if (request == null)
                return new ContractModel.ResponseModel<double> { Code = (int)CodeEnum.ParamsError, Message = CodeEnum.ParamsError.GetDesc() };

            string mobile = await GetUserMobile(request.MallID, request.UID);

            //request.MallID = 10133;
            var ret1 = await Task.Factory.StartNew(() => MallCardOutSideHelper.QueryUser(request.MallID, 0, mobile)).ConfigureAwait(false);
            if (ret1.m != (int)CodeEnum.Success)
                return new ContractModel.ResponseModel<double> { Code = (int)CodeEnum.Error, Message = ret1._e };

            var ret0 = await Task.Factory.StartNew(() => MallCardOutSideHelper.Any(request.MallID, getCouponAmount, new List<string>() { ret1.d.CardNo, request.UsePoint.ToString() })).ConfigureAwait(false);
            if (ret0.m != (int)CodeEnum.Success)
                return new ContractModel.ResponseModel<double> { Code = (int)CodeEnum.Error, Message = ret0._e };
            if (!ret0.d.IsSuccess)
                return new ContractModel.ResponseModel<double> { Code = (int)CodeEnum.Error, Message = ret0.d.ExceptionMessage };
            //var retSucc0 = ret0.m == (int)CodeEnum.Success && ret0.d.Response.GetXmlString(prepareVipProcPointCouponResult).ToLower() == "true";

            //if (!retSucc0)
            //    return new ContractModel.ResponseModel<double> { Code = (int)CodeEnum.Error, Message = ret0._e };

            double money = 0;
            double.TryParse(ret0.d.Response.GetXmlString(coupon_money), out money);
            //var bjskpMember = ObjectXmlSerializer.LoadFromXmlMessage<BjSKPMemberInfo>(string.Format("<{0}>{1}</{0}>", vip_info, content, vip_info));
            return new ContractModel.ResponseModel<double> { Data = money };
        }

        /// <summary>
        /// 获取验证码
        /// </summary>
        /// <param name=""></param>
        /// <returns></returns>
        public async Task<ContractModel.ResponseModel<int>> GetCode(CheckCodeRequest request)
        {
            if (request == null)
                return new ContractModel.ResponseModel<int> { Code = (int)CodeEnum.ParamsError, Message = CodeEnum.ParamsError.GetDesc() };
            request.Mobile = await GetUserMobile(request.MallID, request.UID);
            var sendSMSCodeReq = new SendSMSCodeRequest() { MallID = request.MallID, Mobile = request.Mobile, SMSType = request.SMSType };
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
        public async Task<ContractModel.ResponseModel> DoExchange(DoExchangeRequest request)
        {
            if (request == null || request.UsePoint <= 0)
                return new ContractModel.ResponseModel { Code = (int)CodeEnum.ParamsError, Message = CodeEnum.ParamsError.GetDesc() };

            string mobile = await GetUserMobile(request.MallID, request.UID);

            var verSMSCodeReq = new VerSMSCodeRequest() { MallID = request.MallID, Mobile = mobile, SMSType = ClientUser.Enum.SMSType.BonusExchange, VCode = request.Code };
            var verSMSCodeRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.VerSMSCodeAsync(verSMSCodeReq);
            if (verSMSCodeRes.Code != (int)CodeEnum.Success)
                return new ContractModel.ResponseModel { Code = (int)CodeEnum.Error, Message = verSMSCodeRes.Message };


            //request.MallID = 10133;
            var ret1 = await Task.Factory.StartNew(() => MallCardOutSideHelper.QueryUser(request.MallID, 0, mobile)).ConfigureAwait(false);
            if (ret1.m != (int)CodeEnum.Success)
                return new ContractModel.ResponseModel { Code = (int)CodeEnum.Error, Message = ret1._e };

            var ret0 = await Task.Factory.StartNew(() => MallCardOutSideHelper.Any(request.MallID, exchangeCouponAmount, new List<string>() { ret1.d.CardNo, request.UsePoint.ToString() })).ConfigureAwait(false);
            if (ret0.m != (int)CodeEnum.Success)
                return new ContractModel.ResponseModel { Code = (int)CodeEnum.Error, Message = ret0._e };

            DateTime effectivityTime = DateTime.MinValue;
            DateTime.TryParse(ret0.d.Response.GetXmlString(couponDate), out effectivityTime);
            double cash = 0;
            double.TryParse(ret0.d.Response.GetXmlString(coupon_money), out cash);

            var er = new ExchangeRecord
            {
                UID = request.UID,
                Mobile = mobile,
                MallID = request.MallID,
                CardID = ret1.d.CardNo,
                CardNo = ret1.d.DisplayCardNo,
                UsedPoint = request.UsePoint,
                Cash = cash,
                ExchangeTime = DateTime.Now,
                EffectivityTime = effectivityTime,
                GiftType = ret0.d.Response.GetXmlString("CouponName"),
                IsSuccess = ret0.d.IsSuccess,
                Message = ret0.d.IsSuccess ? "" : ret0.d.ExceptionMessage
            };
            await exchangeRecordRepo.Add(er);

            if (!ret0.d.IsSuccess)
                return new ContractModel.ResponseModel { Code = (int)CodeEnum.Error, Message = ret0.d.ExceptionMessage };
            return new ContractModel.ResponseModel() { Code = (int)CodeEnum.Success };
        }

        /// <summary>
        /// 获取会员礼金
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ContractModel.ResponseModel<double>> GetCouponMoney(CouponMoneyRequest request)
        {
            if (request == null)
                return new ContractModel.ResponseModel<double> { Code = (int)CodeEnum.ParamsError, Message = CodeEnum.ParamsError.GetDesc() };

            string mobile = await GetUserMobile(request.MallID, request.UID);

            //request.MallID = 10133;
            var ret1 = await Task.Factory.StartNew(() => MallCardOutSideHelper.QueryUser(request.MallID, 0, mobile)).ConfigureAwait(false);
            if (ret1.m != (int)CodeEnum.Success)
                return new ContractModel.ResponseModel<double> { Code = (int)CodeEnum.Error, Message = ret1._e };

            return new ContractModel.ResponseModel<double> { Data = ret1.d.Balance, };
        }

        /// <summary>
        /// 兑换明细列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ExchangeRecordResponse> GetExchangeRecord(ExchangeRecordRequest request)
        {
            if (request == null)
                return new ExchangeRecordResponse { Code = (int)CodeEnum.ParamsError, Message = CodeEnum.ParamsError.GetDesc() };

            //var modelList = await exchangeRecordRepo.GetList(request.MallID, request.UID, request.ID, request.Limit);
            string mobile = await GetUserMobile(request.MallID, request.UID);
            var ret1 = await Task.Factory.StartNew(() => MallCardOutSideHelper.QueryUser(request.MallID, 0, mobile)).ConfigureAwait(false);
            if (ret1.m != (int)CodeEnum.Success)
                return new ExchangeRecordResponse { Code = (int)CodeEnum.Error, Message = ret1._e };

            var ret0 = await Task.Factory.StartNew(() => MallCardOutSideHelper.Any(request.MallID, "GetCouponList", new List<string>() { ret1.d.CardNo, DateTime.Now.AddYears(-1).ToString("yyyy-MM-dd"), DateTime.Now.AddDays(1).ToString("yyyy-MM-dd") })).ConfigureAwait(false);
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
                vipPointCouponList = vipPointCouponList.Where(x => x.BillId > int.Parse(request.ID)).Take(request.Limit).ToList();
            else
                vipPointCouponList = vipPointCouponList.Take(request.Limit).ToList();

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
        /// 获取手机号
        /// </summary>
        /// <returns></returns>
        public async Task<string> GetUserMobile(long mallID, long uid)
        {
            if (uid <= 0)
            {
                return string.Empty;
            }
            var mallCardReq = new MallCardGetRequest() { MallID = mallID, UserID = uid };
            var mallCardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(mallCardReq);
            if (mallCardRes.Code != (int)CodeEnum.Success)
            {
                return string.Empty;
            }
            return mallCardRes.Data.Mobile;
        }

        /// <summary>
        /// 排号查询
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="no">编号</param>
        /// <returns></returns>
        public async Task<Mc.Custom.ClientApp.Service.ContractModel.ResponseModel<int>> QueryArranging(long mallID, string no)
        {
            var res = new Mc.Custom.ClientApp.Service.ContractModel.ResponseModel<int>();
            var ret = await Task.Factory.StartNew(() => MallCardOutSideHelper.Any(mallID, "QueryQueue", new List<string> { no })).ConfigureAwait(false);
            if (ret.m != 1)
            {
                res.Code = 0;
                res.Message = ret._e;
                return res;
            }

            if (ret.d != null)
            {
                if (!ret.d.IsSuccess)
                {
                    res.Code = 0;
                    res.Message = ret.d?.ExceptionMessage;
                    return res;
                }
                res.Data = Convert.ToInt32(ret.d.Response.GetXmlString("waitCount"));
                return res;
            }
            res.Code = 0;
            res.Message = "未知异常";
            return res;
        }

        /// <summary>
        /// 排号查询
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="no">编号</param>
        /// <returns></returns>
        public async Task<Mc.Custom.ClientApp.Service.ContractModel.ResponseModel<int>> QueueCountWait(long mallID, string no)
        {
            var res = new Mc.Custom.ClientApp.Service.ContractModel.ResponseModel<int>();
            var ret = await Task.Factory.StartNew(() => MallCardOutSideHelper.Any((mallID == 10232 ? 10524 : mallID), "QueueWaitCount", new List<string> { no })).ConfigureAwait(false);
            if (ret.m != 1)
            {
                res.Code = 0;
                res.Message = ret._e;
                return res;
            }

            if (ret.d.Response != null)
            {
                var code = ret.d.Response.ToObject().Value<string>("code");
                if (code == "01" || code == "03")
                {
                    res.Message = ret.d.Response.ToObject().Value<string>("msg");
                }
                res.Data = ret.d.Response.ToObject().Value<int>("waitCount");
                return res;
            }
            res.Code = 0;
            res.Message = "未知异常";
            return res;
        }
    }
}
