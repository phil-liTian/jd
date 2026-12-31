using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Park.Service.ContractModel;
using Mc.Park.ThirdParty;
using Mc.Mall.Code;

namespace Mc.Park.Service
{
    public class ParkAliPaySerivce : BasicParkService
    {
        protected static ParkDeduService parkDeduService = new ParkDeduService();
        protected static ParkFeeService parkFeeService = new ParkFeeService();

        #region 支付宝换取车牌
        /// <summary>
        /// 支付宝换取车牌
        /// </summary>
        /// <param name="auth_code"></param>
        /// <param name="parking_id"></param>
        /// <param name="car_id"></param>
        /// <returns></returns>
        public async Task<PlateNoQueryResponse> PlateNoQuery(string auth_code, string access_token, string parking_id, string car_id)
        {
            PlateNoQueryResponse result = new PlateNoQueryResponse();

            var park = await parkRepo.GetAsync(x => x.ThirdPayParkID == parking_id && x.Status == Park.Enum.Status.Normal);
            if (park == null)
            {
                result.Code = Code.CodeEnum.ParkNotExsit.GetValue();
                result.Message = Code.CodeEnum.ParkNotExsit.GetDesc();
                return result;
            }

            AlipayParkService parkService = new AlipayParkService(park.MallID, "", "", "");
            string user_id = "";
            if (string.IsNullOrWhiteSpace(access_token))
            {
                var tokenResult = await parkService.GetAccessTokenByAuthCode(auth_code);
                if (tokenResult.Code != 1)
                {
                    result.Code = tokenResult.Code;
                    result.Message = tokenResult.Message;
                    return result;
                }

                access_token = tokenResult.Data.Split(',')[0];
                user_id = tokenResult.Data.Split(',')[1];
            }

            var plateNoResult = await parkService.PlateNoQuery(car_id, access_token);
            if (plateNoResult.Code != 1)
            {
                result.Code = plateNoResult.Code;
                result.Message = plateNoResult.Message;
                return result;
            }

            result.Data = new PlateNoQueryModel()
            {
                mallId = park.MallID,
                parkId = park.ID,
                user_id = user_id,
                plateNo = plateNoResult.Data
            };

            return result;
        }
        #endregion

        #region 支付宝获取券
        /// <summary>
        /// 支付宝获取停车券
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="uid"></param>
        /// <param name="parkID"></param>
        /// <param name="plateNo"></param>
        /// <returns></returns>
        public async Task<GetParkCouponResponse> GetParkCouponInAlipay(long mallID, long uid, long parkID, string plateNo)
        {
            GetParkCouponResponse result = new GetParkCouponResponse();

            if (uid > 0)
            {
                return await parkDeduService.GetParkCoupon(mallID, uid, parkID);
            }

            result.Data = new List<ParkCouponModel>();
            return result;
        }
        #endregion

        #region 支付宝获取停车费
        /// <summary>
        /// 支付宝获取停车费
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="parkID"></param>
        /// <param name="openId"></param>
        /// <param name="plateNo"></param>
        /// <param name="barcode"></param>
        /// <param name="v"></param>
        /// <param name="couponID"></param>
        /// <param name="isUseBonus"></param>
        /// <param name="chooseBonus"></param>
        /// <param name="isUseMallAllowance"></param>
        /// <param name="isVerifyWaitPay"></param>
        /// <returns></returns>
        public async Task<GetParkFeeResponse> GetParkFeeInAlipay(long mallID, long uid, long parkID, string openId, string plateNo, string barcode, string cardNo, string couponCodes, bool isUseBonus, double chooseBonus, bool isUseMallAllowance, bool isUseVipRights, bool isVerifyWaitPay = false)
        {
            GetParkFeeResponse result = new GetParkFeeResponse();

            return await parkFeeService.GetParkFee(mallID, parkID, uid, openId, plateNo, barcode, "", couponCodes, isUseBonus, chooseBonus, isUseMallAllowance, isUseVipRights, isVerifyWaitPay);
        }
        #endregion

        #region 车辆代扣状态查询
        /// <summary>
        /// 支付宝车辆代扣状态获取
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="car_number"></param>
        /// <returns></returns>
        public async Task<AgreementQueryResponse> GetAgreementQuery(long mallID, string car_number)
        {
            AgreementQueryResponse result = new AgreementQueryResponse();

            try
            {
                AlipayParkService alipayParkService = new AlipayParkService(mallID, "", "", "");
                var agreementQuery = await alipayParkService.AgreementQuery(car_number);
                //if (agreementQuery.Code != 1)
                //{
                //    result.Code = agreementQuery.Code;
                //    result.Message = agreementQuery.Message;
                //    return result;
                //}

                //改成固定地址,待支付宝提供接口以后再改 edit by wulefu 2018-11-05
                //result.Data = new AgreementQueryModel()
                //{
                //    AgreementStatus = agreementQuery.Data.agreement_status.Equals("0") ? true : false,
                //    AgreementUrl = agreementQuery.Data.agreement_url
                //};
                result.Data = new AgreementQueryModel()
                {
                    AgreementStatus = agreementQuery.Data.agreement_status.Equals("0") ? true : false,
                    //AgreementUrl = "https://mycar-vbizplatform.alipay-eco.com/vbizplatform/parkingMiniPro/toNopwdpay"
                    AgreementUrl = alipayParkService.IsvNoSecPayOpen(mallID,car_number)
                };
            }
            catch (Exception ex)
            {
                result.Code = Mall.Code.CodeEnum.Error.GetValue();
                result.Message = ex.Message;
                return result;
            }
            return result;
        }
        #endregion

        #region 场内支付
        /// <summary>
        /// 支付宝车辆代扣状态获取
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="car_number"></param>
        /// <returns></returns>
        public async Task<AgreementQueryResponse> PaymentInfo(long mallID, string parking_id, string car_number, string serial_no, DateTime payment_time, int payment_free_minutes)
        {
            AgreementQueryResponse result = new AgreementQueryResponse();

            try
            {
                AlipayParkService alipayParkService = new AlipayParkService(mallID, "", "", "");
                var agreementQuery = await alipayParkService.PaymentInfo(mallID, parking_id, car_number, serial_no, payment_time, payment_free_minutes);
                result.Data = new AgreementQueryModel()
                {
                    AgreementStatus = !string.IsNullOrWhiteSpace(agreementQuery.Data) ? agreementQuery.Data.Equals("Success") : false,
                };
            }
            catch (Exception ex)
            {
                result.Code = Mall.Code.CodeEnum.Error.GetValue();
                result.Message = ex.Message;
                return result;
            }
            return result;
        }
        #endregion
    }
}
