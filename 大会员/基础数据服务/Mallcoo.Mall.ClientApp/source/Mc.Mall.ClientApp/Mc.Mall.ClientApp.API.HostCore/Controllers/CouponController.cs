using Mc.CardVoucher.ContractModel.DTO.Lapp;
using Mc.CardVoucher.Service.Client;
using Mc.Mall.ClientApp.API.HostCore.Filters;
using Mc.Mall.ClientApp.Service.ContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;
using Mc.CardVoucher.Enum;
using System.Web;
using Mc.Mall.ClientApp.Service;
using Mc.Mall.Code;
using Mc.Mall.ClientApp.API.HostCore.Util;
using Mc.CardVoucher.ContractModel;
using Mc.Mobile.API.Util.Filters;

namespace Mc.Mall.ClientApp.API.HostCore.Controllers
{
    /// <summary>
    /// 券接口
    /// </summary>
    [CheckUserToken]
    public class CouponController : BaseApiController
    {
        private static MallService mallService = new MallService();

        #region API

        #region 获取即将到期的券

        /// <summary>
        /// 获取即将到期的券
        /// </summary>
        /// <param name="bcpm"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<ResponseModel<List<Mc.CardVoucher.ContractModel.DTO.Lapp.CouponInfoModel>>> GetAboutToExpireCoupon(BaseCouponPagingModel bcpm)
        {
            var cscr = new CouponSearchCriteriaRequest();
            cscr.MallID = bcpm.mallID;
            cscr.UserID = UID;
            cscr.UseState = CardVoucher.Enum.UseCouponState.Normal;
            cscr.State = CardVoucher.Enum.State.Normal;
            cscr.ReceiveState = ReceiveState.Receive;
            cscr.PageSize = bcpm.pageSize;
            cscr.MinID = 0;
            cscr.VerdueTimeBegin = DateTime.Now.Date;
            cscr.VerdueTimeEnd = DateTime.Now.Date.AddDays(Util.WebConfig.CouponVerdueCount + 1).AddSeconds(-1);
            var rm = new ResponseModel<List<Mc.CardVoucher.ContractModel.DTO.Lapp.CouponInfoModel>>();

            //查询即将到期的券
            var data = await APIClient.GetInstance.GetUserCouponByMallList_Lapp(cscr);
            rm.Code = data.Code == CardVoucher.Enum.Code.Failure ? 0 : (int)data.Code;
            rm.Message = data.Message;
            rm.Data = data.Data != null ? data.Data.Item1 : null;

            return rm;
        }

        #endregion

        #region 查询非即将到期的券

        /// <summary>
        /// 查询非即将到期的券
        /// </summary>
        /// <param name="bcpm"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<ResponseModel<Tuple<List<Mc.CardVoucher.ContractModel.DTO.Lapp.CouponInfoModel>, long>>> GetNotAboutToExpireCoupon(BaseCouponPagingModel bcpm)
        {
            var cscr = new CouponSearchCriteriaRequest();
            cscr.MallID = bcpm.mallID;
            cscr.UserID = UID;
            cscr.UseState = CardVoucher.Enum.UseCouponState.Normal;
            cscr.State = CardVoucher.Enum.State.Normal;
            cscr.ReceiveState = ReceiveState.Receive;
            cscr.PageSize = bcpm.pageSize;
            cscr.MinID = bcpm.minID;
            cscr.VerdueTimeBegin = DateTime.Now.Date.AddDays(Util.WebConfig.CouponVerdueCount + 1);
            var rm = new ResponseModel<Tuple<List<Mc.CardVoucher.ContractModel.DTO.Lapp.CouponInfoModel>, long>>();

            //查询非即将到期的券
            var data = await APIClient.GetInstance.GetUserCouponByMallList_Lapp(cscr);
            rm.Code = data.Code == CardVoucher.Enum.Code.Failure ? 0 : (int)data.Code;
            rm.Message = data.Message;
            rm.Data = data.Data;

            return rm;
        }

        #endregion

        #region 获取分类下的券

        /// <summary>
        /// 获取分类下的券
        /// </summary>
        /// <param name="tcpm"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<ResponseModel<Tuple<List<Mc.CardVoucher.ContractModel.DTO.Lapp.CouponInfoModel>, long>>> GetCouponByType(TypeCouponPagingModel tcpm)
        {
            var cscr = new CouponSearchCriteriaRequest();
            cscr.MallID = tcpm.mallID;
            cscr.UserID = UID;
            cscr.Type = (CardVoucher.Enum.CardVoucherType)tcpm.type;
            cscr.UseState = CardVoucher.Enum.UseCouponState.Normal;
            cscr.ReceiveState = ReceiveState.Receive;
            cscr.State = CardVoucher.Enum.State.Normal;
            cscr.PageSize = tcpm.pageSize;
            cscr.MinID = tcpm.minID;
            cscr._UseState = tcpm._UseState;
            var rm = new ResponseModel<Tuple<List<Mc.CardVoucher.ContractModel.DTO.Lapp.CouponInfoModel>, long>>();

            //查询非即将到期的券
            var data = await APIClient.GetInstance.GetUserCouponByMallList_Lapp(cscr);
            rm.Code = data.Code == CardVoucher.Enum.Code.Failure ? 0 : (int)data.Code;
            rm.Message = data.Message;
            rm.Data = data.Data;

            return rm;
        }

        #endregion

        #region 获取历史券

        /// <summary>
        /// 获取历史券
        /// </summary>
        /// <param name="minID">当前页最小ID[因为是倒序](首页则填写0)</param>
        /// <param name="pageSize">每页显示的数量</param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<ResponseModel<Tuple<List<Mc.CardVoucher.ContractModel.DTO.Lapp.CouponInfoModel>, long>>> GetHistoryCoupon(BaseCouponPagingModel bcpm)
        {
            var rm = new ResponseModel<Tuple<List<Mc.CardVoucher.ContractModel.DTO.Lapp.CouponInfoModel>, long>>();

            var param = new GetUserHistoryCoupon_LappParam();
            param.mallID = bcpm.mallID;
            param.uid = UID;
            param.Type = (CardVoucherType)bcpm.Type;
            param.minID = bcpm.minID;

            //查询历史券
            var data = await APIClient.GetInstance.GetUserHistoryCoupon_Lapp(param);

            rm.Code = data.Code == CardVoucher.Enum.Code.Failure ? 0 : (int)data.Code;
            rm.Message = data.Message;
            rm.Data = data.Data;

            return rm;
        }

        #endregion

        #region 删除券

        /// <summary>
        /// 删除券
        /// </summary>
        /// <param name="id">券ID</param>
        /// <param name="mid">商场ID</param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<ResponseModel<Mc.CardVoucher.ContractModel.DTO.Lapp.CouponInfoModel>> DeleteCoupon(long id, long mid)
        {
            var rm = new ResponseModel<Mc.CardVoucher.ContractModel.DTO.Lapp.CouponInfoModel>();

            if (id < 1 || UID < 1)
            {
                rm.Code = (int)CardVoucher.Enum.Code.ParameterError;
                rm.Message = CardVoucher.Enum.Code.ParameterError.Description();
                return rm;
            }

            //查询券是否为当前用户的，如果不是则返回错误
            var couponinfo = await APIClient.GetInstance.GetMallByUser_Lapp(mid, UID, id);
            if (couponinfo == null || couponinfo.Data == null)
            {
                rm.Code = (int)CardVoucher.Enum.Code.ParameterError;
                rm.Message = CardVoucher.Enum.Code.ParameterError.Description();
                return rm;
            }

            //删除券
            var data = await APIClient.GetInstance.DeleteCoupon_Lapp(id, UID);
            rm.Code = data.Code == CardVoucher.Enum.Code.Failure ? 0 : (int)data.Code;
            rm.Message = data.Message;

            return rm;
        }

        #endregion

        #region 获取业态与商户信息

        /// <summary>
        /// 获取业态与商户信息
        /// </summary>
        /// <param name="id">券规则ID</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel<List<ShopAndCommercialTypeModel>>> GetShopAndCommercialType(long id)
        {
            var rm = new ResponseModel<List<ShopAndCommercialTypeModel>>();

            if (id < 1)
            {
                rm.Code = (int)CardVoucher.Enum.Code.ParameterError;
                rm.Message = CardVoucher.Enum.Code.ParameterError.Description();
                return rm;
            }

            //获取业态与商户信息
            var data = await APIClient.GetInstance.GetShopAndCommercialType_Lapp(id);
            rm.Code = data.Code == CardVoucher.Enum.Code.Failure ? 0 : (int)data.Code;
            rm.Message = data.Message;
            rm.Data = data.Data;

            return rm;
        }

        #endregion

        #region 口令核销

        /// <summary>
        /// 口令核销
        /// </summary>
        /// <param name="cpvm"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<ResponseModel<string>> PasswordVerification(CouponPwdVerifyModel cpvm)
        {
            var rm = new ResponseModel<string>();

            if (string.IsNullOrWhiteSpace(cpvm.vcode) || string.IsNullOrWhiteSpace(cpvm.pwd))
            {
                rm.Code = (int)CardVoucher.Enum.Code.ParameterError;
                rm.Message = CardVoucher.Enum.Code.ParameterError.Description();
                return rm;
            }

            var mall = await mallService.Get(cpvm.mallID);
            if (mall == null)
            {
                rm.Code = (int)CardVoucher.Enum.Code.ParameterError;
                rm.Message = CardVoucher.Enum.Code.ParameterError.Description();
                return rm;
            }

            //判断当前登录者的手机号码是否通过验证
            if (await GetMobileNumberAuth(cpvm.mallID))
            {
                var param = new CardVoucher.ContractModel.PasswordVerification_LappParam();
                param.mallID = cpvm.mallID;
                param.mallName = mall.Data.Name;
                param.vcode = cpvm.vcode;
                param.password = cpvm.pwd;
                param.uid = UID;
                param.verificationSource = VerificationSource.PassWord;
                //口令核销
                var data = await APIClient.GetInstance.PasswordVerification_Lapp(param);
                rm.Code = data.Code == CardVoucher.Enum.Code.Failure ? 0 : (int)data.Code;
                rm.Message = data.Message;
            }
            else
            {
                rm.Code = (int)CardVoucher.Enum.Code.MobileNotEmpty;
                rm.Message = CardVoucher.Enum.Code.MobileNotEmpty.Description();
            }

            return rm;
        }

        #endregion

        #region 获取用户手机号码是否通过验证

        /// <summary>
        /// 获取用户手机号码是否通过验证
        /// </summary>
        /// <returns></returns>
        private async Task<bool> GetMobileNumberAuth(long mallID)
        {
            var data = await ClientUser.Service.Client.APIClient.GetInstance.GetAuthStatusByOauthIDAsync(new ClientUser.Service.ContractModel.GetAuthStatusByOauthIDRequest() { MallID = mallID, UserID = UID });
            if (data.Code == 1)
            {
                return data.Data == ClientUser.Enum.AuthStatus.Authenticated ? true : false;
            }
            return false;
        }

        #endregion

        #region 获取券详情

        /// <summary>
        /// 获取券详情
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<ResponseModel<Service.ContractModel.CouponInfoModel>> GetCouponInfo(GetCouponInfoParam param)
        {
            var result = new ResponseModel<Service.ContractModel.CouponInfoModel>();
            var couponinfo = await APIClient.GetInstance.GetMallByUser_Lapp(param.MallID, UID, param.CouponID);
            if (couponinfo.Data == null)
            {
                result.Code = (int)CodeEnum.ParamsError;
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            string BarCodeUrl = string.Format("/service/CreateBarCode?code={0}&w={1}&h={2}", couponinfo.Data.VCode, 460, 152);
            string QrCodeUrl = string.Format("/service/CreateQrCode?code={0}&w={1}&h={2}", HttpUtility.UrlEncode(Mc.Web.Util.Common.WyDesEncrypt(couponinfo.Data.VCode, WebConfig.PwdKey)), 288, 288);

            string desc = string.Empty;
            switch (couponinfo.Data.Type)
            {
                case CardVoucherType.DiscountCoupon:
                    desc = string.Format("凭此券消费打{0}折", couponinfo.Data.DiscountAmount.ToString());
                    break;
                case CardVoucherType.ParkingTicket:
                    if (couponinfo.Data.InsteadTime == 0)
                    {
                        desc = string.Format("凭此券可以抵用停车费{0}元", couponinfo.Data.InsteadMoney.ToString());
                    }
                    else
                    {
                        desc = string.Format("凭此券可以免费停车{0}分钟;", couponinfo.Data.InsteadTime.ToString());
                    }
                    break;
                case CardVoucherType.Vouchers:
                    if (couponinfo.Data.Deductible == 0 || !couponinfo.Data.Deductible.HasValue)
                    {
                        desc = string.Format("价值{0}元代金券一张", couponinfo.Data.ReduceMoney.ToString());
                    }
                    else
                    {
                        desc = string.Format("价值{0}元代金券一张，满{1}元可以使用", couponinfo.Data.ReduceMoney.ToString(), couponinfo.Data.Deductible.ToString());
                    }
                    break;
                case CardVoucherType.ExchangeVoucher:
                    desc = couponinfo.Data.ExchangeInfo;
                    break;
                case CardVoucherType.Coupon:
                    desc = couponinfo.Data.YouHuiInfo;
                    break;
                default:
                    desc = couponinfo.Data.Desc;
                    break;
            }

            var typeName = couponinfo.Data.Type.Description().Substring(0, 1);
            typeName = typeName == "优" ? "惠" : typeName;

            var model = new Service.ContractModel.CouponInfoModel()
            {
                ID = couponinfo.Data.ID,
                TypeID = (int)couponinfo.Data.Type,
                TypeName = typeName,
                Name = couponinfo.Data.Name,
                Subtitle = couponinfo.Data.Subtitle,
                ValidityPeriod = couponinfo.Data.EnableTime.ToString("yyyy.MM.dd") + "-" + couponinfo.Data.OverdueTime.ToString("yyyy.MM.dd"),
                OverdueTime = couponinfo.Data.OverdueTime.ToString("yyyy.MM.dd HH:mm:ss"),
                OperatorTime = couponinfo.Data.OperatorTime.ToString("yyyy.MM.dd HH:mm:ss"),
                Desc = desc,
                PartTime = GetPartTime(couponinfo.Data.PartTimeList, couponinfo.Data.DPTList),
                ConsumerHotline = couponinfo.Data.ConsumerHotline,
                UseDesc = couponinfo.Data.UseDesc,
                UseState = (int)couponinfo.Data.UseState,
                IsPwdForVerify = couponinfo.Data.IsPwdForVerify,
                VCode = couponinfo.Data.VCode,
                Verification = (int)couponinfo.Data.Verification,
                imgUrl = (couponinfo.Data.ShowType == CouponShowType.BarCode ? BarCodeUrl : QrCodeUrl),
                cvrID = couponinfo.Data.CardVoucherRuleID
            };

            model.IsAuth = await GetMobileNumberAuth(param.MallID);

            result.Code = (int)CodeEnum.ParamsError;
            result.Message = CodeEnum.ParamsError.GetDesc();
            result.Data = model;
            return result;
        }

        #endregion

        #region 领券

        /// <summary>
        /// 领券
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<ResponseModel<Mc.CardVoucher.ContractModel.DTO.Lapp.CouponInfoModel>> GetCoupon(Service.ContractModel.GetCouponParam param)
        {
            var result = new ResponseModel<Mc.CardVoucher.ContractModel.DTO.Lapp.CouponInfoModel>();

            if (string.IsNullOrWhiteSpace(param.ID))
            {
                result.Code = (int)CodeEnum.ParamsError;
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            #region 获取用户信息

            var api_User_Param = new ClientUser.Service.ContractModel.UserGetRequest();
            api_User_Param.UID = UID;
            api_User_Param.MallID = param.MallID;
            var api_User_Data = await ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(api_User_Param);
            ClientUser.Service.ContractModel.UserCModel user = null;
            if (api_User_Data.Code == 1 && api_User_Data.Data != null)
            {
                user = api_User_Data.Data;
            }
            else
            {
                result.Code = (int)api_User_Data.Code;
                result.Message = api_User_Data.Message;
                return result;
            }

            #endregion

            #region 获取会员卡信息

            var api_MallCard_Param = new ClientUser.Service.ContractModel.MallCardGetRequest();
            api_MallCard_Param.MallID = param.MallID;
            api_MallCard_Param.UserID = UID;
            var api_MallCard_Data = await ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(api_MallCard_Param);
            ClientUser.Service.ContractModel.MallCardCModel mallCard = null;
            if (api_MallCard_Data.Code == 1 && api_MallCard_Data.Data != null)
            {
                mallCard = api_MallCard_Data.Data;
            }
            else
            {
                mallCard = new ClientUser.Service.ContractModel.MallCardCModel();
            }

            #endregion

            var getCouponParam = new GetCoupon_MGParam();
            getCouponParam.GetOPType = (OPType)param.OPType;
            getCouponParam.SCIID = param.ID;
            getCouponParam.UserID = UID;
            getCouponParam.NickName = user.NickName;
            getCouponParam.Mobile = user.Mobile;
            getCouponParam.UserName = user.Name;
            getCouponParam.CardNo = mallCard.CardNo;
            getCouponParam.Type = param.Type;
            var data = await APIClient.GetInstance.GetCoupon_MG(getCouponParam);

            result.Code = (int)data.Code;
            result.Message = data.Message;
            result.Data = data.Data;

            return result;
        }

        #endregion

        #endregion

        #region 获取时段

        /// <summary>
        /// 获取时段
        /// </summary>
        /// <param name="PartTimeList">每周可用时段</param>
        /// <param name="DPTList">每日可用时段</param>
        /// <returns></returns>
        private string GetPartTime(List<int> PartTimeList, List<DailyPartTime> DPTList)
        {
            string msg = string.Empty;

            if (PartTimeList.Count == 7 && PartTimeList.Contains(1) && PartTimeList.Contains(2) && PartTimeList.Contains(3) && PartTimeList.Contains(4) && PartTimeList.Contains(5) && PartTimeList.Contains(6) && PartTimeList.Contains(7))
            {
                msg = "周一至周日";
            }

            if (PartTimeList.Count == 6 && PartTimeList.Contains(1) && PartTimeList.Contains(2) && PartTimeList.Contains(3) && PartTimeList.Contains(4) && PartTimeList.Contains(5) && PartTimeList.Contains(6))
            {
                msg = "周一至周六";
            }

            if (PartTimeList.Count == 5 && PartTimeList.Contains(1) && PartTimeList.Contains(2) && PartTimeList.Contains(3) && PartTimeList.Contains(4) && PartTimeList.Contains(5))
            {
                msg = "周一至周五";
            }

            if (PartTimeList.Count == 4 && PartTimeList.Contains(1) && PartTimeList.Contains(2) && PartTimeList.Contains(3) && PartTimeList.Contains(4))
            {
                msg = "周一至周四";
            }


            if (PartTimeList.Count == 3 && PartTimeList.Contains(1) && PartTimeList.Contains(2) && PartTimeList.Contains(3))
            {
                msg = "周一至周三";
            }

            if (DPTList.Count > 0)
            {
                foreach (var item in DPTList.FindAll(x => x.Week == 1))
                {
                    msg += string.Format("  {0}:{1} - {2}:{3}、", TimeConvertToZero(item.TimeBegin.Hours), TimeConvertToZero(item.TimeBegin.Minutes), TimeConvertToZero(item.TimeEnd.Hours), TimeConvertToZero(item.TimeEnd.Minutes));
                }
                msg = msg.Substring(0, msg.Length - 1);
            }

            if (!string.IsNullOrEmpty(msg))
            {
                return msg;
            }

            string PartTime = "";
            int week = 0;

            if (PartTimeList.Contains(1))
            {
                PartTime += PartTime == "" ? "周一" : "、周一";
                week = 1;
            }
            if (PartTimeList.Contains(2))
            {
                PartTime += PartTime == "" ? "周二" : "、周二";
                week = 2;
            }
            if (PartTimeList.Contains(3))
            {
                PartTime += PartTime == "" ? "周三" : "、周三";
                week = 3;
            }
            if (PartTimeList.Contains(4))
            {
                PartTime += PartTime == "" ? "周四" : "、周四";
                week = 4;
            }
            if (PartTimeList.Contains(5))
            {
                PartTime += PartTime == "" ? "周五" : "、周五";
                week = 5;
            }
            if (PartTimeList.Contains(6))
            {
                PartTime += PartTime == "" ? "周六" : "、周六";
                week = 6;
            }
            if (PartTimeList.Contains(7))
            {
                PartTime += PartTime == "" ? "周日" : "、周日";
                week = 7;
            }

            if (DPTList.Count > 0)
            {
                foreach (var item in DPTList.FindAll(x => x.Week == week))
                {
                    PartTime += string.Format("  {0}:{1} - {2}:{3}、", TimeConvertToZero(item.TimeBegin.Hours), TimeConvertToZero(item.TimeBegin.Minutes), TimeConvertToZero(item.TimeEnd.Hours), TimeConvertToZero(item.TimeEnd.Minutes));
                }
                PartTime = PartTime.Substring(0, PartTime.Length - 1);
            }

            return PartTime;
        }

        /// <summary>
        /// 转换
        /// </summary>
        /// <param name="tiem"></param>
        /// <returns></returns>
        private string TimeConvertToZero(int tiem)
        {
            return tiem == 0 ? "00" : tiem.ToString();
        }

        #endregion
    }
}
