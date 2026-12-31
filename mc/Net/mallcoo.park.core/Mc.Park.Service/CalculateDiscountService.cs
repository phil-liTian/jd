using Mc.CacheEntity;
using Mc.ClientUser.Service.ContractModel;
using Mc.Mall.Code;
using Mc.Park.Service.ContractModel;
using Mc.Park.Entity;
using Mc.Park.ThirdParty;
using Mc.Park.ThirdParty.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;
using Mc.PayCenter.Client;
using Mc.Park.Enum;
using Mc.Park.DiscountService.ContractModel;
using Raven.Rpc.HttpProtocol.Exceptions;
using Mc.PayCenter.Protocol.Std;
using Mc.PayCenter.Protocol.Std.Responses;
using Mc.Park.ThirdService.ContractModel;
using MallCoo.Framework.MongoDB;

namespace Mc.Park.Service
{
    /// <summary>
    /// 新版计算优惠
    /// </summary>
    public class CalculateDiscountService : BasicParkService
    {
        protected static ParkDeduService parkDeduService = new ParkDeduService();
        protected static ParkFeeService parkFeeService = new ParkFeeService();
        protected static ParkThirdService parkThirdService = new ParkThirdService();

        protected WXPayPonitService wxPayPonitService = RepositoryContainer.Resolve<WXPayPonitService>();
        protected BindCarService bindCarService = RepositoryContainer.Resolve<BindCarService>();
        protected OrderNodeTaskService orderNodeTaskService = RepositoryContainer.Resolve<OrderNodeTaskService>();
        protected static ParkOpenService parkOpenService = new ParkOpenService();

        const int aliNoSecPayTimeout = 4000;
        const int wxNoSecPayTimeout = 6000;

        #region 日志前缀

        protected string busi_prefix = "业务系统--->";

        protected string refund_prefix = "退款服务--->";

        #endregion

        #region 查费

        /// <summary>
        /// 获取车费信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetFeeCheckResponse> GetOnlyFee(GetFeeCheckRequest request)
        {
            GetFeeCheckResponse result = new GetFeeCheckResponse();

            var parkFee = await _GetParkFee(request.MallID, request.ParkID, 0, request.PlateNo, "", 0, 0);
            result.Code = parkFee.Code;
            result.Message = parkFee.Message;
            if (parkFee.Code == 1)
            {
                result.Data = new FeeCheckModel
                {
                    ParkingTotalFee = parkFee.Data.ParkingTotalFee,
                    ParkingFee = parkFee.Data.ParkingFee,
                    ParkingMinutes = parkFee.Data.ParkingMinutes,
                };
            }

            return result;

        }

        /// <summary>
        /// 进入缴费页时的数据准备(不包括优惠信息，直接访问discount.api获取) 
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetDiscountInitResponse> GetParkFeeInit(GetParkFeeV3Request request)
        {
            System.Diagnostics.Stopwatch sw = new System.Diagnostics.Stopwatch();
            sw.Start();
            bool IsUseRights = true;//增加是否使用权益开关，默认是可以使用

            GetDiscountInitResponse result = new GetDiscountInitResponse() { Data = new GetDiscountInitModel() };

            if (request == null || request.MallID <= 0 || request.ParkID <= 0)
            {
                result.Code = Mall.Code.CodeEnum.ParamsError.GetValue();
                result.Message = Mall.Code.CodeEnum.ParamsError.GetDesc();
                return result;
            }

            var park = await parkRepo.GetAsync(x => x.ID == request.ParkID && x.MallID == request.MallID);
            if (park == null)
            {
                result.Code = Code.CodeEnum.ParkNotExsit.GetValue();
                result.Message = Code.CodeEnum.ParkNotExsit.GetDesc();
                return result;
            }
            //车场名称，C端显示
            result.Data.ParkName = park.ParkName;

            //获取用户和会员
            UserCModel userModel = null;
            MallCardCModel mallCardModel = null;
            MallRights mallRights = null;
            bool isUseFall = false, isCardFall = false;
            //ParkFeeOrderLog orderLog = new ParkFeeOrderLog();
            try
            {

                #region 查询待支付订单
                if (request.IsVerifyWaitPay)
                {
                    if (request.UID > 0)
                    {
                        ParkFeeOrder waitPayOrder = await parkFeeOrderRepo.GetAsync(x => x.MallID == request.MallID && x.UID == request.UID && x.OrderStatus == Enum.PayOrderStatus.WaitPay && x.VerifyStatus == Enum.VerifyStatus.VerifySuccess && x.CreateTime > DateTime.Now.AddMinutes(-Mc.Park.Service.ConfigUtil.ExpireMinutes));

                        if (waitPayOrder != null)
                        {
                            result.Data.WaitPayOrderId = waitPayOrder.ID;
                            result.Data.PlateNo = waitPayOrder.PlateNo;
                            result.Data.Barcode = waitPayOrder.Barcode;
                            result.Data.ParkingFee = waitPayOrder.OrderPrice;//暂用ParkingFee来作为订单金额返回
                            result.Data.FreeAmount = waitPayOrder.FreeAmount;
                            //if ((!string.IsNullOrWhiteSpace(request.PlateNo) && waitPayOrder.PlateNo == request.PlateNo)
                            //    || (!string.IsNullOrWhiteSpace(request.Barcode) && waitPayOrder.Barcode == request.Barcode))
                            //{
                            result.Code = Code.CodeEnum.WaitPayOrderExist.GetValue();
                            result.Message = Code.CodeEnum.WaitPayOrderExist.GetDesc();
                            return result;
                            //}
                        }
                    }
                    else if (!string.IsNullOrWhiteSpace(request.UUID))
                    {
                        ParkFeeOrder waitPayOrder = await parkFeeOrderRepo.GetAsync(x => x.MallID == request.MallID && x.UUID == request.UUID && x.OrderStatus == Enum.PayOrderStatus.WaitPay && x.VerifyStatus == Enum.VerifyStatus.VerifySuccess && x.CreateTime > DateTime.Now.AddMinutes(-Mc.Park.Service.ConfigUtil.ExpireMinutes));

                        if (waitPayOrder != null)
                        {
                            result.Data.WaitPayOrderId = waitPayOrder.ID;
                            result.Data.PlateNo = waitPayOrder.PlateNo;
                            result.Data.Barcode = waitPayOrder.Barcode;
                            result.Data.ParkingFee = waitPayOrder.OrderPrice;//暂用ParkingFee来作为订单金额返回
                            result.Data.FreeAmount = waitPayOrder.FreeAmount;
                            
                            result.Code = Code.CodeEnum.WaitPayOrderExist.GetValue();
                            result.Message = Code.CodeEnum.WaitPayOrderExist.GetDesc();
                            return result;
                        }
                    }
                }
                #endregion

                #region 车牌无效,单字处理。（注意：定制项目传入车牌字段有非车牌字段）

                if (CommonUtil.CheckPlateNo(request.PlateNo))
                {
                    result.Code = Mall.Code.CodeEnum.Error.GetValue();
                    result.Message = "车牌无效";
                    return result;
                }

                #endregion

                UserGetResponse user = new UserGetResponse();
                if (request.UID > 0)
                {
                    try
                    {
                        user = await Mc.ClientUser.Service.StandardClient.APIClient.GetInstance.GetUserAsync(new UserGetRequest() { MallID = request.MallID, UID = request.UID });
                    }
                    catch (Exception ex)
                    {
                        isUseFall = true;
                        user.Code = -1;
                        user.Message = "查询用户中心异常，暂时无法使用用户信息";
                        //result.Code = -1;
                    }
                }
                //if (request.PlateNo == "鄂A00003")//测试代码
                //{
                //    string key = request.MallID + "_A00003";
                //    var cacheObj = await Cache.ParkLoginTokenCache.Instance.GetAsync(key);
                //    if (cacheObj == null)
                //    {
                //        cacheObj = new CacheEntity.ParkLoginToken_CE(request.MallID, key, "test redis");
                //        await Cache.ParkLoginTokenCache.Instance.SetAsync(cacheObj, DateTimeOffset.Now.AddMinutes(2));
                //        orderLog = new ParkFeeOrderLog(DateTime.Now.ToString("yyyyMMddHHmmss") + "_1", Newtonsoft.Json.JsonConvert.SerializeObject(request));
                //        await new ParkFeeOrderLogRepo().InsertAsync(orderLog);
                //    }
                //    else
                //    {
                //        orderLog = new ParkFeeOrderLog(DateTime.Now.ToString("yyyyMMddHHmmss") + "_2", Newtonsoft.Json.JsonConvert.SerializeObject(request) + "|" + Newtonsoft.Json.JsonConvert.SerializeObject(cacheObj));
                //        await new ParkFeeOrderLogRepo().InsertAsync(orderLog);
                //    }
                //}
                //if (request.PlateNo == "鄂A00002")
                //{
                //    orderLog = new ParkFeeOrderLog(DateTime.Now.ToString("yyyyMMddHHmmss"), Newtonsoft.Json.JsonConvert.SerializeObject(request) + "|" + Newtonsoft.Json.JsonConvert.SerializeObject(user));
                //    await new ParkFeeOrderLogRepo().InsertAsync(orderLog);
                //}
                if (user.Code == 1 && user.Data != null)
                {
                    #region 判断是否只有当前会员的绑定车辆才可使用优惠的逻辑，只有开关打开时才有效(绑定开关只对车牌有影响，即request.PlateNo)
                    if (!string.IsNullOrWhiteSpace(request.PlateNo))
                    {
                        mallRights = await mallRightsRepo.GetAsync(x => x.mallID == request.MallID);
                        if (mallRights != null && mallRights.IsRightsUsedOnlyByMember)
                        {
                            var bindCar = await bindCarInfoRepo.GetAsync(x => x.UID == request.UID && x.PlateNo == request.PlateNo && x.MallID == request.MallID && x.IsDel == false);
                            if (bindCar == null)
                            {
                                IsUseRights = false;
                            }
                        }
                    }
                    #endregion

                    userModel = user.Data;
                    //获取会员卡
                    try
                    {
                        var mallCardRes = await Mc.ClientUser.Service.StandardClient.APIClient.GetInstance.GetMallCardAsync(new MallCardGetRequest() { MallID = request.MallID, UserID = request.UID, ISRealBonus = false });
                        //添加会员卡冻结判断，提供参数
                        if (mallCardRes.Code == (int)Mall.Code.CodeEnum.MallCardIsNull)
                        {
                            isCardFall = true;
                        }
                        mallCardModel = mallCardRes.Data;
                    }
                    catch (Exception ex)
                    {
                        isUseFall = true;
                        user.Code = -1;
                        user.Message = "查询用户中心异常，暂时无法使用用户信息";
                        //result.Code = -1;
                    }
                    //if (request.PlateNo == "鄂A00002") //测试代码
                    //{
                    //    orderLog = new ParkFeeOrderLog(DateTime.Now.ToString("yyyyMMddHHmmss"), request.UID + "|" + Newtonsoft.Json.JsonConvert.SerializeObject(mallCardModel));
                    //    await new ParkFeeOrderLogRepo().InsertAsync(orderLog);
                    //}
                }
                else
                {
                    #region 判断非会员的情况下，绑定车辆才可使用优惠的逻辑，只有开关打开时才有效(绑定开关只对车牌有影响，即request.PlateNo)
                    if (!string.IsNullOrWhiteSpace(request.PlateNo))
                    {
                        mallRights = await mallRightsRepo.GetAsync(x => x.mallID == request.MallID);
                        if (mallRights != null && mallRights.IsRightsUsedOnlyByMember)
                        {
                            IsUseRights = false;
                        }
                    }
                    #endregion
                }

                var parkFeeRes = await _GetParkFee(request.MallID, request.ParkID, request.UID, request.PlateNo, request.Barcode, 0, 0, park, mallCardModel);
                if (parkFeeRes.Code != 1)
                {
                    result.Code = parkFeeRes.Code;
                    result.Message = parkFeeRes.Message;
                    return result;
                }

                var parkFee = parkFeeRes.Data;
                result.Data.PlateNo = string.IsNullOrWhiteSpace(request.PlateNo) ? "" : string.IsNullOrEmpty(parkFee.PlateNo) ? request.PlateNo : parkFee.PlateNo;
                result.Data.Barcode = string.IsNullOrWhiteSpace(request.Barcode) ? "" : string.IsNullOrEmpty(parkFee.Barcode) ? request.Barcode : parkFee.Barcode;
                result.Data.MallName = park.MallName;
                result.Data.ParkName = park.ParkName;
                result.Data.IsUseRights = IsUseRights;
                result.Data.ParkTel = string.IsNullOrWhiteSpace(park.Tel) ? "" : park.Tel.Trim();
                result.Data.IsAccessPC = park.IsAccessPC;
                result.Data.RegisterGuide = park.RegisterGuide;

                result.Data.DelayTime = park.DelayTime;
                result.Data.ParkingTotalFee = parkFee.ParkingTotalFee;
                result.Data.ParkingFee = parkFee.ParkingFee;
                result.Data.ParkingMinutes = parkFee.ParkingMinutes;
                result.Data.EntryTime = parkFee.EntryTime;
                result.Data.PaidAmount = parkFee.PaidAmount;
                result.Data.FreeAmount = parkFee.FreeAmount;
                result.Data.OfflineDeduction = parkFee.OfflineDeduction;
                result.Data.IsShowParkZeroPay = park.IsShowParkZeroPay;
                result.Data.FeeId = parkFee.FeeId;
                if (!string.IsNullOrWhiteSpace(parkFee.FeeAttachID))
                {
                    result.Data.Ext = Newtonsoft.Json.JsonConvert.SerializeObject(new
                    {
                        FeeAttachID = parkFee.FeeAttachID
                    });
                }
            }
            catch (Exception ex)
            {
                result.Code = Mall.Code.CodeEnum.Error.GetValue();
                result.Message = ex.Message;
                return result;
            }
            sw.Stop();
            long milliseconds = sw.ElapsedMilliseconds;
            return result;
        }

        /// <summary>
        /// 3.1进入缴费页时的数据准备-查费(2020025优惠2.0一起) （2.0查费同时返回优惠列表）暂未使用，待废弃
        /// </summary>
        /// <param name="request.MallID"></param>
        /// <param name="request.ParkID"></param>
        /// <param name="request.UID"></param>
        /// <param name="request.PlateNo"></param>
        /// <param name="request.Barcode"></param>
        /// <returns></returns>
        public async Task<GetDiscountInitResponse> GetParkFeeDiscount2Init(GetParkFeeV3Request request/*long request.MallID, long request.ParkID, long request.UID, string request.PlateNo, string request.Barcode, bool isVerifyWaitPay = true, string openId = null*/)
        {
            System.Diagnostics.Stopwatch sw = new System.Diagnostics.Stopwatch();
            sw.Start();
            bool IsUseRights = true;//增加是否使用权益开关，默认是可以使用

            GetDiscountInitResponse result = new GetDiscountInitResponse() { Data = new GetDiscountInitModel() };

            if (request == null || request.MallID <= 0 || request.ParkID <= 0)
            {
                result.Code = Mall.Code.CodeEnum.ParamsError.GetValue();
                result.Message = Mall.Code.CodeEnum.ParamsError.GetDesc();
                return result;
            }

            var park = await parkRepo.GetAsync(x => x.ID == request.ParkID && x.MallID == request.MallID);
            if (park == null)
            {
                result.Code = Code.CodeEnum.ParkNotExsit.GetValue();
                result.Message = Code.CodeEnum.ParkNotExsit.GetDesc();
                return result;
            }
            //车场名称，C端显示
            result.Data.ParkName = park.ParkName;

            //获取用户和会员
            UserCModel userModel = null;
            MallCardCModel mallCardModel = null;
            MallRights mallRights = null;
            bool isUseFall = false, isCardFall = false;
            try
            {

                #region 查询待支付订单
                if (request.IsVerifyWaitPay)
                {
                    if (request.UID > 0)
                    {
                        ParkFeeOrder waitPayOrder = await parkFeeOrderRepo.GetAsync(x => x.MallID == request.MallID && x.UID == request.UID && x.OrderStatus == Enum.PayOrderStatus.WaitPay && x.VerifyStatus == Enum.VerifyStatus.VerifySuccess && x.CreateTime > DateTime.Now.AddMinutes(-Mc.Park.Service.ConfigUtil.ExpireMinutes));

                        if (waitPayOrder != null)
                        {
                            result.Data.WaitPayOrderId = waitPayOrder.ID;
                            result.Data.PlateNo = waitPayOrder.PlateNo;
                            result.Data.Barcode = waitPayOrder.Barcode;
                            result.Data.ParkingFee = waitPayOrder.OrderPrice;//暂用ParkingFee来作为订单金额返回
                            result.Data.FreeAmount = waitPayOrder.FreeAmount;
                            //if ((!string.IsNullOrWhiteSpace(request.PlateNo) && waitPayOrder.PlateNo == request.PlateNo)
                            //    || (!string.IsNullOrWhiteSpace(request.Barcode) && waitPayOrder.Barcode == request.Barcode))
                            //{
                            result.Code = Code.CodeEnum.WaitPayOrderExist.GetValue();
                            result.Message = Code.CodeEnum.WaitPayOrderExist.GetDesc();
                            return result;
                            //}
                        }
                    }
                }
                #endregion

                #region 车牌无效,单字处理。（注意：定制项目传入车牌字段有非车牌字段）

                if (CommonUtil.CheckPlateNo(request.PlateNo))
                {
                    result.Code = Mall.Code.CodeEnum.Error.GetValue();
                    result.Message = "车牌无效";
                    return result;
                }

                #endregion

                UserGetResponse user = new UserGetResponse();
                if (request.UID > 0)
                {
                    try
                    {
                        user = await Mc.ClientUser.Service.StandardClient.APIClient.GetInstance.GetUserAsync(new UserGetRequest() { MallID = request.MallID, UID = request.UID });
                    }
                    catch (Exception ex)
                    {
                        isUseFall = true;
                        user.Code = -1;
                        user.Message = "查询用户中心异常，暂时无法使用用户信息";
                        //result.Code = -1;
                    }
                }
                if (user.Code == 1 && user.Data != null)
                {
                    #region 判断是否只有当前会员的绑定车辆才可使用优惠的逻辑，只有开关打开时才有效(绑定开关只对车牌有影响，即request.PlateNo)
                    if (!string.IsNullOrWhiteSpace(request.PlateNo))
                    {
                        mallRights = await mallRightsRepo.GetAsync(x => x.mallID == request.MallID);
                        if (mallRights != null && mallRights.IsRightsUsedOnlyByMember)
                        {
                            var bindCar = await bindCarInfoRepo.GetAsync(x => x.UID == request.UID && x.PlateNo == request.PlateNo && x.MallID == request.MallID && x.IsDel == false);
                            if (bindCar == null)
                            {
                                IsUseRights = false;
                            }
                        }
                    }

                    #endregion

                    userModel = user.Data;
                    //获取会员卡
                    try
                    {
                        var mallCardRes = await Mc.ClientUser.Service.StandardClient.APIClient.GetInstance.GetMallCardAsync(new MallCardGetRequest() { MallID = request.MallID, UserID = request.UID, ISRealBonus = true });
                        //添加会员卡冻结判断，提供参数
                        if (mallCardRes.Code == (int)Mall.Code.CodeEnum.MallCardIsNull)
                        {
                            isCardFall = true;
                        }
                        mallCardModel = mallCardRes.Data;
                    }
                    catch (Exception ex)
                    {
                        isUseFall = true;
                        user.Code = -1;
                        user.Message = "查询用户中心异常，暂时无法使用用户信息";
                        //result.Code = -1;
                    }
                }
                else
                {
                    #region 判断非会员的情况下，绑定车辆才可使用优惠的逻辑，只有开关打开时才有效(绑定开关只对车牌有影响，即request.PlateNo)
                    if (!string.IsNullOrWhiteSpace(request.PlateNo))
                    {
                        mallRights = await mallRightsRepo.GetAsync(x => x.mallID == request.MallID);
                        if (mallRights != null && mallRights.IsRightsUsedOnlyByMember)
                        {
                            IsUseRights = false;
                        }
                    }
                    #endregion
                }

                var parkFeeRes = await _GetParkFee(request.MallID, request.ParkID, request.UID, request.PlateNo, request.Barcode, 0, 0, park, mallCardModel);
                if (parkFeeRes.Code != 1)
                {
                    result.Code = parkFeeRes.Code;
                    result.Message = parkFeeRes.Message;
                    return result;
                }

                var parkFee = parkFeeRes.Data;
                result.Data.PlateNo = string.IsNullOrWhiteSpace(request.PlateNo) ? "" : string.IsNullOrEmpty(parkFee.PlateNo) ? request.PlateNo : parkFee.PlateNo;
                result.Data.Barcode = string.IsNullOrWhiteSpace(request.Barcode) ? "" : string.IsNullOrEmpty(parkFee.Barcode) ? request.Barcode : parkFee.Barcode;
                result.Data.MallName = park.MallName;
                result.Data.ParkName = park.ParkName;
                result.Data.IsUseRights = IsUseRights;
                result.Data.ParkTel = string.IsNullOrWhiteSpace(park.Tel) ? "" : park.Tel.Trim();
                result.Data.IsAccessPC = park.IsAccessPC;
                result.Data.RegisterGuide = park.RegisterGuide;

                result.Data.DelayTime = park.DelayTime;
                result.Data.ParkingTotalFee = parkFee.ParkingTotalFee;
                result.Data.ParkingFee = parkFee.ParkingFee;
                result.Data.ParkingMinutes = parkFee.ParkingMinutes;
                result.Data.EntryTime = parkFee.EntryTime;
                result.Data.PaidAmount = parkFee.PaidAmount;
                result.Data.FreeAmount = parkFee.FreeAmount;
                result.Data.OfflineDeduction = parkFee.OfflineDeduction;
                result.Data.IsShowParkZeroPay = park.IsShowParkZeroPay;

                string extendFields = Newtonsoft.Json.JsonConvert.SerializeObject(new
                {
                    PlateNo = parkFee.PlateNo,
                    FeeId = parkFee.FeeId,
                    Barcode = parkFee.Barcode,
                });
                var discountListModel = await GetParkFeeDiscountListV31(request.MallID, request.ParkID, request.UID, result.Data.NeedPayAmount, result.Data.ParkingMinutes, extendFields);
                result.Data = discountListModel;
            }
            catch (Exception ex)
            {
                result.Code = Mall.Code.CodeEnum.Error.GetValue();
                result.Message = ex.Message;
                return result;
            }
            sw.Stop();
            long milliseconds = sw.ElapsedMilliseconds;
            return result;
        }

        /// <summary>
        /// 进入缴费页时的数据准备(2020025优惠1.0一起) （1.0查费同时返回优惠列表）已废弃
        /// </summary>
        /// <param name="request.MallID"></param>
        /// <param name="request.ParkID"></param>
        /// <param name="request.UID"></param>
        /// <param name="request.PlateNo"></param>
        /// <param name="request.Barcode"></param>
        /// <returns></returns>
        public async Task<GetParkFeeDiscountInitResponse> GetParkFeeDiscountInit(GetParkFeeV3Request request/*long request.MallID, long request.ParkID, long request.UID, string request.PlateNo, string request.Barcode, bool isVerifyWaitPay = true, string openId = null*/)
        {
            System.Diagnostics.Stopwatch sw = new System.Diagnostics.Stopwatch();
            sw.Start();
            bool IsUseRights = true;//增加是否使用权益开关，默认是可以使用

            GetParkFeeDiscountInitResponse result = new GetParkFeeDiscountInitResponse() { Data = new GetParkFeeDiscountInitModel() };

            if (request == null || request.MallID <= 0 || request.ParkID <= 0)
            {
                result.Code = Mall.Code.CodeEnum.ParamsError.GetValue();
                result.Message = Mall.Code.CodeEnum.ParamsError.GetDesc();
                return result;
            }

            var park = await parkRepo.GetAsync(x => x.ID == request.ParkID && x.MallID == request.MallID);
            if (park == null)
            {
                result.Code = Code.CodeEnum.ParkNotExsit.GetValue();
                result.Message = Code.CodeEnum.ParkNotExsit.GetDesc();
                return result;
            }
            //车场名称，C端显示
            result.Data.ParkName = park.ParkName;

            //获取用户和会员
            UserCModel userModel = null;
            MallCardCModel mallCardModel = null;
            MallRights mallRights = null;
            bool isUseFall = false, isCardFall = false;
            try
            {

                #region 查询待支付订单
                if (request.IsVerifyWaitPay)
                {
                    if (request.UID > 0)
                    {
                        ParkFeeOrder waitPayOrder = await parkFeeOrderRepo.GetAsync(x => x.MallID == request.MallID && x.UID == request.UID && x.OrderStatus == Enum.PayOrderStatus.WaitPay && x.VerifyStatus == Enum.VerifyStatus.VerifySuccess && x.CreateTime > DateTime.Now.AddMinutes(-Mc.Park.Service.ConfigUtil.ExpireMinutes));

                        if (waitPayOrder != null)
                        {
                            result.Data.WaitPayOrderId = waitPayOrder.ID;
                            result.Data.PlateNo = waitPayOrder.PlateNo;
                            result.Data.Barcode = waitPayOrder.Barcode;
                            result.Data.ParkingFee = waitPayOrder.OrderPrice;//暂用ParkingFee来作为订单金额返回
                            result.Data.FreeAmount = waitPayOrder.FreeAmount;
                            //if ((!string.IsNullOrWhiteSpace(request.PlateNo) && waitPayOrder.PlateNo == request.PlateNo)
                            //    || (!string.IsNullOrWhiteSpace(request.Barcode) && waitPayOrder.Barcode == request.Barcode))
                            //{
                            result.Code = Code.CodeEnum.WaitPayOrderExist.GetValue();
                            result.Message = Code.CodeEnum.WaitPayOrderExist.GetDesc();
                            return result;
                            //}
                        }
                    }
                }
                #endregion

                #region 车牌无效,单字处理。（注意：定制项目传入车牌字段有非车牌字段）

                if (CommonUtil.CheckPlateNo(request.PlateNo))
                {
                    result.Code = Mall.Code.CodeEnum.Error.GetValue();
                    result.Message = "车牌无效";
                    return result;
                }

                #endregion

                UserGetResponse user = new UserGetResponse();
                if (request.UID > 0)
                {
                    try
                    {
                        user = await Mc.ClientUser.Service.StandardClient.APIClient.GetInstance.GetUserAsync(new UserGetRequest() { MallID = request.MallID, UID = request.UID });
                    }
                    catch (Exception ex)
                    {
                        isUseFall = true;
                        user.Code = -1;
                        user.Message = "查询用户中心异常，暂时无法使用用户信息";
                        //result.Code = -1;
                    }
                }
                if (user.Code == 1 && user.Data != null)
                {
                    #region 判断是否只有当前会员的绑定车辆才可使用优惠的逻辑，只有开关打开时才有效(绑定开关只对车牌有影响，即request.PlateNo)
                    if (!string.IsNullOrWhiteSpace(request.PlateNo))
                    {
                        mallRights = await mallRightsRepo.GetAsync(x => x.mallID == request.MallID);
                        if (mallRights != null && mallRights.IsRightsUsedOnlyByMember)
                        {
                            var bindCar = await bindCarInfoRepo.GetAsync(x => x.UID == request.UID && x.PlateNo == request.PlateNo && x.MallID == request.MallID && x.IsDel == false);
                            if (bindCar == null)
                            {
                                IsUseRights = false;
                            }
                        }
                    }

                    #endregion

                    userModel = user.Data;
                    //获取会员卡
                    try
                    {
                        var mallCardRes = await Mc.ClientUser.Service.StandardClient.APIClient.GetInstance.GetMallCardAsync(new MallCardGetRequest() { MallID = request.MallID, UserID = request.UID, ISRealBonus = true });
                        //添加会员卡冻结判断，提供参数
                        if (mallCardRes.Code == (int)Mall.Code.CodeEnum.MallCardIsNull)
                        {
                            isCardFall = true;
                        }
                        mallCardModel = mallCardRes.Data;
                    }
                    catch (Exception ex)
                    {
                        isUseFall = true;
                        user.Code = -1;
                        user.Message = "查询用户中心异常，暂时无法使用用户信息";
                        //result.Code = -1;
                    }
                }

                var parkFeeRes = await _GetParkFee(request.MallID, request.ParkID, request.UID, request.PlateNo, request.Barcode, 0, 0, park, mallCardModel);
                if (parkFeeRes.Code != 1)
                {
                    result.Code = parkFeeRes.Code;
                    result.Message = parkFeeRes.Message;
                    return result;
                }

                var parkFee = parkFeeRes.Data;
                result.Data.PlateNo = string.IsNullOrWhiteSpace(request.PlateNo) ? "" : string.IsNullOrEmpty(parkFee.PlateNo) ? request.PlateNo : parkFee.PlateNo;
                result.Data.Barcode = string.IsNullOrWhiteSpace(request.Barcode) ? "" : string.IsNullOrEmpty(parkFee.Barcode) ? request.Barcode : parkFee.Barcode;
                result.Data.MallName = park.MallName;
                result.Data.ParkName = park.ParkName;
                result.Data.IsUseRights = IsUseRights;
                result.Data.ParkTel = string.IsNullOrWhiteSpace(park.Tel) ? "" : park.Tel.Trim();
                result.Data.IsAccessPC = park.IsAccessPC;
                result.Data.RegisterGuide = park.RegisterGuide;

                result.Data.DelayTime = park.DelayTime;
                result.Data.ParkingTotalFee = parkFee.ParkingTotalFee;
                result.Data.ParkingFee = parkFee.ParkingFee;
                result.Data.ParkingMinutes = parkFee.ParkingMinutes;
                result.Data.EntryTime = parkFee.EntryTime;
                result.Data.PaidAmount = parkFee.PaidAmount;
                result.Data.FreeAmount = parkFee.FreeAmount;
                result.Data.OfflineDeduction = parkFee.OfflineDeduction;
                result.Data.IsShowParkZeroPay = park.IsShowParkZeroPay;

                string extendFields = Newtonsoft.Json.JsonConvert.SerializeObject(new
                {
                    PlateNo = parkFee.PlateNo,
                    FeeId = parkFee.FeeId,
                    Barcode = parkFee.Barcode,
                });

                if (result.Data.NeedPayAmount > 0)
                //if (userModel != null && result.Data.NeedPayAmount > 0)
                {
                    var resFeeDiscountList = await GetParkFeeDiscountList(request.MallID, request.ParkID, request.UID, result.Data.NeedPayAmount, result.Data.ParkingMinutes, mallCardModel, mallRights, extendFields, isUseFall, isCardFall);
                    result.Data.RightsRuleModelList = resFeeDiscountList.Data;
                }
            }
            catch (Exception ex)
            {
                result.Code = Mall.Code.CodeEnum.Error.GetValue();
                result.Message = ex.Message;
                return result;
            }
            sw.Stop();
            long milliseconds = sw.ElapsedMilliseconds;
            return result;
        }

        /// <summary>
        /// 查车费
        /// </summary>
        /// <param name="request.MallID"></param>
        /// <param name="request.ParkID"></param>
        /// <param name="request.UID"></param>
        /// <param name="request.PlateNo"></param>
        /// <param name="request.Barcode"></param>
        /// <param name="freeMinutes"></param>
        /// <param name="freeAmount"></param>
        /// <param name="park"></param>
        /// <param name="mallCard"></param>
        /// <returns></returns>
        public async Task<GetParkFeeV3Response> GetParkFee(GetParkFeeV3Request request)
        {
            ///车牌号判断
            //if (!CommonUtil.IsVehicleNumber(request.PlateNo))
            //{
            //    GetParkFeeV3Response result = new GetParkFeeV3Response();
            //    result.Code = Code.CodeEnum.PlateNoError.GetValue();
            //    result.Message = Code.CodeEnum.PlateNoError.GetDesc();
            //    return result;
            //}
            return await _GetParkFee(request.MallID, request.ParkID, request.UID, request.PlateNo, request.Barcode, request.FreeMinutes, request.FreeAmount);
        }

        public async Task<GetParkFeeV3Response> _GetParkFee(long mallID, long parkID, long uid, string plateNo, string barcode, int freeMinutes, double freeAmount, Entity.Park park = null, MallCardCModel mallCard = null)
        {
            GetParkFeeV3Response result = new GetParkFeeV3Response();
            if (park == null)
            {
                park = await parkRepo.GetAsync(x => x.ID == parkID && x.MallID == mallID);
                if (park == null)
                {
                    result.Code = Code.CodeEnum.ParkNotExsit.GetValue();
                    result.Message = Code.CodeEnum.ParkNotExsit.GetDesc();
                    return result;
                }
            }
            if (mallCard == null && uid > 0)
            {
                try
                {
                    var mallCardRes = await Mc.ClientUser.Service.StandardClient.APIClient.GetInstance.GetMallCardAsync(new MallCardGetRequest() { MallID = mallID, UserID = uid, ISRealBonus = false });
                    mallCard = mallCardRes.Data;
                }
                catch (Exception)
                {

                }
            }

            string cardNo = (mallCard != null && !string.IsNullOrWhiteSpace(mallCard.CardNo)) ? mallCard.CardNo : "";
            string cardId = (mallCard != null && !string.IsNullOrWhiteSpace(mallCard.RefID)) ? mallCard.RefID : "";
            string mobile = (mallCard != null && !string.IsNullOrWhiteSpace(mallCard.Mobile)) ? mallCard.Mobile : "";

            //var parkService = await Mc.Park.Service.ParkServiceFactory.CreateParkService(mallID);
            //ThirdParty.ResponseModel<ParkingFeeInfo> parkFeeRes = await parkService.GetParkingPaymentInfo(plateNo, barcode, cardNo, cardId, cardNo, mobile, freeMinutes, freeAmount, parkId: park.ParkCode);
            //改用新的方法来访问第三方接口
            GetPaymentRequest request = new GetPaymentRequest();
            request.MallID = mallID;
            request.PID = parkID;
            request.PlateNo = plateNo;
            request.Barcode = barcode;
            request.CardNo = cardNo;
            request.MemberCardID = cardId;
            request.MemberCardNo = cardNo;
            request.MemberMobile = mobile;
            request.FreeMinutes = freeMinutes;
            request.FreeAmount = freeAmount;
            request.ParkCode = park.ParkCode;
            ThirdParty.ResponseModel<ParkingFeeInfo> parkFeeRes = await parkThirdService.GetParkingPaymentInfo(request);

            if (parkFeeRes.Code == 1)
            {
                var parkFee = parkFeeRes.Data;
                result.Data = new GetParkFeeV3Model
                {
                    PlateNo = plateNo,
                    Barcode = barcode,
                    ParkName = park.ParkName,
                    //IsUseRights = IsUseRights,
                    ParkCode = park.ParkCode,
                    FeeId = parkFee.FeeId,
                    FeeAttachID = parkFee.FeeAttachID,
                    DelayTime = park.DelayTime,
                    ParkingTotalFee = parkFee.ParkingTotalFee,
                    //ParkingFee = 3000,
                    //ParkingFee = 1000,
                    ParkingFee = parkFee.ParkingFee,
                    ParkingMinutes = parkFee.ParkingMinutes,
                    EntryTime = parkFee.EntryTime,
                    PaidAmount = parkFee.PaidAmount,
                    FreeAmount = parkFee.FreeAmount,
                    OfflineDeduction = parkFee.OfflineDeduction,

                };
                if (parkFeeRes.Extension.Count > 0)
                {
                    result.Data.Extension = parkFeeRes.Extension.First(o => o.Key.Equals("ThirdPartyResponse")).Value;
                }
            }
            else
            {
                result.Code = parkFeeRes.Code;
                result.Message = parkFeeRes.Message;
            }
            return result;
        }

        /// <summary>
        /// 获取停车费快照
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="parkID"></param>
        /// <param name="uid"></param>
        /// <param name="orderID"></param>
        /// <returns></returns>
        public async Task<GetParkFeeV3Response> GetParkFeeSnapShot(GetParkFeeV3Request request)
        {
            GetParkFeeV3Response result = new GetParkFeeV3Response();

            #region 状态判断

            var park = await parkRepo.GetAsync(x => x.ID == request.ParkID && x.MallID == request.MallID);
            if (park == null)
            {
                result.Code = Code.CodeEnum.ParkNotExsit.GetValue();
                result.Message = Code.CodeEnum.ParkNotExsit.GetDesc();
                return result;
            }

            var order = await parkFeeOrderRepo.GetAsync(x => x.ID == request.OrderID && x.MallID == request.MallID && x.UID == request.UID);
            if (order == null)
            {
                result.Code = Code.CodeEnum.OrderNotExsit.GetValue();
                result.Message = Code.CodeEnum.OrderNotExsit.GetDesc();
                return result;
            }

            if (((DateTime.Now - order.CreateTime).TotalMinutes > Mc.Park.Service.ConfigUtil.ExpireMinutes && order.OrderStatus == Enum.PayOrderStatus.WaitPay)
                 || order.OrderStatus == Enum.PayOrderStatus.Refunding
                )
            {
                result.Code = Code.CodeEnum.OrderOut.GetValue();
                result.Message = Code.CodeEnum.OrderOut.GetDesc();
                return result;
            }

            if (order.OrderStatus == Enum.PayOrderStatus.Payed)
            {
                result.Message = Enum.PayOrderStatus.Payed.GetDesc();
                return result;
            }

            if (order.ParkOrderStatus == ParkOrderStatus.Fail)
            {
                result.Code = Code.CodeEnum.OrderCancel.GetValue();
                result.Message = Code.CodeEnum.OrderCancel.GetDesc();
                return result;
            }

            if (order.ParkOrderStatus == ParkOrderStatus.Success)
            {
                result.Code = Code.CodeEnum.ParkOrderCompleted.GetValue();
                result.Message = Code.CodeEnum.ParkOrderCompleted.GetDesc();
                return result;
            }

            #endregion
            var parkFeeRes = await _GetParkFee(request.MallID, request.ParkID, request.UID, order.PlateNo, order.Barcode, 0, 0, park);
            if (parkFeeRes.Code != 1)
            {
                result.Code = parkFeeRes.Code;
                result.Message = parkFeeRes.Message;
                return result;
            }
            if (parkFeeRes.Data.ParkingTotalFee != order.ParkingTotalFee)
            {
                await parkDeduService.CreateRefundOrder("", 0, $"{busi_prefix}停车费发生变动，系统自动发起取消订单，创建回滚单", "由于停车费发生变动，系统自动发起取消订单", order);

                result.Code = Code.CodeEnum.ParkFeeChange.GetValue();
                result.Message = Code.CodeEnum.ParkFeeChange.GetDesc();
                return result;
            }
            result.Data = Mc.Util.ModelConverter.ConvertObject<ParkFeeOrder, GetParkFeeV3Model>(order);
            if (order.DeductionDetails?.Count > 0)
            {
                result.Data.RightsModelList = new List<RightsModel>();
                foreach (var item in order.DeductionDetails)
                {
                    string rightsName = "";
                    int RuleShowType = 0;
                    if (int.Parse(item.OrderRecord) <= 10)
                    {
                        rightsName = GetModelValue(string.Concat("StandardFeeName", item.OrderRecord), order);
                        int.TryParse(GetModelValue(string.Concat("StandardFeeRuleShowType", item.OrderRecord), order), out RuleShowType);
                    }
                    else
                    {
                        rightsName = GetModelValue(string.Concat("CustomFeeName", item.OrderRecord), order);
                        int.TryParse(GetModelValue(string.Concat("CustomFeeRuleShowType", item.OrderRecord), order), out RuleShowType);
                    }

                    result.Data.RightsModelList.Add(new RightsModel
                    {
                        OrderRecord = item.OrderRecord,
                        RightsID = item.Identify,
                        RightsName = rightsName,
                        Amount = item.Amount,
                        Minutes = item.Minutes,
                        RuleShowType = RuleShowType
                    });
                }
            }
            result.Data.ExpireTime = (order.CreateTime.AddMinutes(Mc.Park.Service.ConfigUtil.ExpireMinutes) - DateTime.Now).TotalSeconds.ToString();//order.CreateTime.AddMinutes(Mc.Park.Service.ConfigUtil.ExpireMinutes).ToString();
            result.Data.ParkTel = string.IsNullOrWhiteSpace(park.Tel) ? "" : park.Tel.Trim();
            result.Data.DelayTime = park.DelayTime;
            result.Data.CreateTime = order.CreateTime.ToString();
            result.Data.ExpireDate = order.CreateTime.AddMinutes(Mc.Park.Service.ConfigUtil.ExpireMinutes).ToString("yyyy-MM-dd HH:mm:ss");
            //服务器当前时间
            result.Data.timetip = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            //result.Data = Mc.Util.ModelConverter.ConvertObject<ParkFeeOrder, ParkFeeModel>(order);
            //result.Data.MallAllowanceAmount = order.MallAmountOffset;
            //result.Data.MallAllowanceTime = order.MallTimeOffset;
            //result.Data.CouponCode = order.CouponCodes;
            //result.Data.CouponName = order.CouponNames;
            //result.Data.CouponTimeOffset = order.CouponTimeOffset;
            //result.Data.CouponAmountOffset = order.CouponAmountOffset;
            //result.Data.BonusOffsetAmount = order.BonusAmountOffset;
            //result.Data.BonusOffsetTime = order.BonusTimeOffset;
            //result.Data.MemberRightAmount = order.MemberRightAmountOffset;
            //result.Data.MemberRightTime = order.MemberRightTimeOffset;
            //result.Data.MemberRights = order.MemberRights;
            //result.Data.ThirdPrivilegesAmount = order.ThirdPrivilegeAmountOffset;
            //result.Data.ThirdPrivilegesTime = order.ThirdPrivilegeTimeOffset;
            //result.Data.ThirdPrivilegeDescribe = order.ThirdPrivilegeDescribe;
            //result.Data.ThirdPrivileges = order.ThirdPrivileges;
            //result.Data.NeedPayAmount = order.OrderPrice;
            //result.Data.IsAccessPC = park.IsAccessPC;
            //result.Data.ExpireTime = order.CreateTime.AddMinutes(Mc.Park.Service.ConfigUtil.ExpireMinutes).ToString();

            //result.Data.MallName = park.MallName;
            //result.Data.ParkName = park.ParkName;
            //result.Data.ParkTel = string.IsNullOrWhiteSpace(park.Tel) ? "" : park.Tel.Trim();
            //result.Data.DelayTime = park.DelayTime;

            return result;
        }

        /// <summary>
        /// 此函数只取优惠列表用于页面上展示，如果开通了积分，则会包含查费（要慎重使用查费接口，有部分第三方车场不希望多次调用查费接口）
        /// 不包含当前页面上选中的优惠内容
        /// </summary>
        /// <returns></returns>
        public async Task<GetParkFeeDiscountListResponse> GetParkFeeDiscountList(long mallID, long parkID, long uid, double? needPayAmount = 0, int? parkingMinutes = null, MallCardCModel mallCard = null, MallRights mallRights = null, string extendFileds = null, bool userIsFall = false, bool isCardFall = false)
        {
            GetParkFeeDiscountListResponse result = new GetParkFeeDiscountListResponse() { Data = new List<RightsRuleModel>() };
            result.Code = 0;
            result.Message = "优惠规则配置为空";

            #region 优惠项获取
            if (mallRights == null) { mallRights = await mallRightsRepo.GetAsync(x => x.mallID == mallID); }

            List<ParkDiscountSetting> discountSettingList = new List<ParkDiscountSetting>();
            if (mallRights != null && mallRights.Standard != null && mallRights?.Standard.Count > 0)
            {
                List<string> orderRecords = mallRights.Standard.Where(x => x.isOpen).Select(x => x.OrderRecord).ToList();
                discountSettingList = await parkDiscountSettingRepo.GetList(mallID, parkID, true, orderRecords);
                if (discountSettingList?.Count > 0)
                {
                    result.Code = 1;
                    result.Message = "";
                }
            }
            if (result.Code == 0)
                return result;

            #endregion

            //GetStandardRightsRequest request = new GetStandardRightsRequest();
            //request.MallID = mallID;
            //request.ParkID = parkID;
            //request.UID = uid;
            //request.RefID = mallCard != null ? mallCard.RefID : "";
            //request.CardNo = mallCard != null ? mallCard.CardNo : "";
            //request.Mobile = mallCard != null ? mallCard.Mobile : "";
            //request.CardTitle = mallCard != null ? mallCard.CardTitle : "";
            //request.Bonus = mallCard != null ? mallCard.Bonus : 0;
            //request.NeedPayAmount = needPayAmount ?? 0;
            //request.ParkingMinutes = parkingMinutes ?? 0;

            discountSettingList = discountSettingList.OrderByDescending(x => x.SortWeight).ToList();
            Task<RightsRuleModel>[] tasks = new Task<RightsRuleModel>[discountSettingList.Count];
            for (int i = 0; i < discountSettingList.Count; i++)
            {
                int j = i;
                GetStandardRightsRequest request = new GetStandardRightsRequest();
                request.MallID = mallID;
                request.ParkID = parkID;
                request.UID = uid;
                request.RefID = (userIsFall ? Code.CodeEnum.Exception.GetDesc() : (mallCard != null ? mallCard.RefID : ""));
                request.CardNo = (userIsFall ? Code.CodeEnum.Exception.GetDesc() : (mallCard != null ? mallCard.CardNo : ""));
                request.Mobile = (userIsFall ? Code.CodeEnum.Exception.GetDesc() : (mallCard != null ? mallCard.Mobile : ""));
                request.CardTitle = (userIsFall ? Code.CodeEnum.Exception.GetDesc() : (mallCard != null ? mallCard.CardTitle : ""));
                request.CardTypeID = mallCard != null ? (mallCard.CardTypeID ?? 0) : 0;
                request.Bonus = (userIsFall ? -1 : (isCardFall ? -2 : (mallCard != null ? mallCard.Bonus : 0)));
                request.NeedPayAmount = needPayAmount ?? 0;
                request.ParkingMinutes = parkingMinutes ?? 0;
                request.OrderRecord = discountSettingList[j].OrderRecord;
                request.DiscountName = discountSettingList[j].DiscountName;
                request.ExtendFields = extendFileds;
                string queryUrl = discountSettingList[j].QueryUrl;

#if DEBUG
                //queryUrl = queryUrl.Replace("http://park.discount-t.mallcoo.cn/", "http://localhost:56913/");
#endif
                if (ConfigUtil.EnvironmentType == 1)//预发布
                {
                    queryUrl = queryUrl.Replace("http://park.discount.mallcoo.cn/", "http://park.discount-p.mallcoo.cn/");
                }
                if (queryUrl.Contains("/Third/"))
                {
                    request._ServiceName = queryUrl.Split('=')[1];
                }

                tasks[j] = Task.Run(() => GetParkFeeDiscountItem(queryUrl, request));
                //result.Data.Add(await GetParkFeeDiscountItem(queryUrl, request));
            }
            //Task.WaitAll(tasks);
            tasks.ToList().ForEach(x => result.Data.Add(x.Result));

            //result.Data = result.Data.OrderBy(x => x.DisplayOrder).ToList();
            ////foreach (var item in discountSettingList)
            ////{
            ////    request.OrderRecord = item.OrderRecord;
            ////    var discountModel = await GetParkFeeDiscountItem(item.QueryUrl, request);
            ////    discountModel.RuleName = item.DiscountName;
            ////    result.Data.Add(discountModel);
            ////    //if (discountModel.Status && discountModel.RightsList != null)
            ////    //{
            ////    //    request.NeedPayAmount -= discountModel.RightsList.Sum(x => x.Amount);
            ////    //}
            ////}
            return result;
        }

        /// <summary>
        ///  3.1获取抵扣优惠
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="parkID"></param>
        /// <param name="uid"></param>
        /// <param name="needPayAmount"></param>
        /// <param name="parkingMinutes"></param>
        /// <param name="extendFileds"></param>
        /// <returns></returns>
        public async Task<GetDiscountInitModel> GetParkFeeDiscountListV31(long mallID, long parkID, long uid, double needPayAmount = 0, int parkingMinutes = 0, string extendFileds = null, MallCardCModel mallCardModel = null, bool isUseFall = false, bool isCardFall = false, long bindUID = 0, bool isNosec = false)
        {
            GetDiscountInitModel discountInitModel = new GetDiscountInitModel();
            if (needPayAmount > 0)
            {
                GetDiscountInitResponse resDiscounts = await Mc.Park.DiscountService.Client.ServiceClient.GetInstance.GetDiscounts(new GetDiscountRequest
                {
                    MallID = mallID,
                    BusiType = 0,
                    BusiID = parkID.ToString(),
                    ParkingMinutes = parkingMinutes,
                    NeedPayAmount = needPayAmount,
                    UID = uid,
                    ExtendFields = extendFileds,
                    BindUID = bindUID,
                    isNoSec = isNosec,
                    RefID = (isUseFall ? Code.CodeEnum.Exception.GetDesc() : (mallCardModel != null ? mallCardModel.RefID : "")),
                    CardNo = (isUseFall ? Code.CodeEnum.Exception.GetDesc() : (mallCardModel != null ? mallCardModel.CardNo : "")),
                    Mobile = (isUseFall ? Code.CodeEnum.Exception.GetDesc() : (mallCardModel != null ? mallCardModel.Mobile : "")),
                    CardTitle = mallCardModel != null ? mallCardModel.CardTitle : "",
                    CardTypeID = mallCardModel != null ? (mallCardModel.CardTypeID ?? 0) : 0,
                    CardCode = mallCardModel != null ? mallCardModel.CardCode : "",
                    Bonus = (isUseFall ? -1 : (isCardFall ? -2 : (mallCardModel != null ? mallCardModel.Bonus : 0))),
                });
                if (resDiscounts.Code == 1 && resDiscounts.Data != null)
                {
                    discountInitModel = resDiscounts.Data;
                }
            }
            return discountInitModel;
        }


        /// <summary>
        /// 获取某一种优惠
        /// </summary>
        /// <param name="url"></param>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<RightsRuleModel> GetParkFeeDiscountItem(string url, GetStandardRightsRequest request)
        {
            RightsRuleModel result = null;

            try
            {
                DiscountService.ContractModel.ResponseModel<ParkExternCall> call = await DoPost(Newtonsoft.Json.JsonConvert.SerializeObject(request), url, request.MallID);

                if (call.Code == 1)
                {
                    GetStandardRightsResponse response = Newtonsoft.Json.JsonConvert.DeserializeObject<GetStandardRightsResponse>(call.Data.Response);
                    //if (response.Code == 1)
                    //{
                    //    result = response.Data;
                    //}
                    result = response.Data;
                }
            }
            catch (Exception ex)
            {

            }
            if (result == null)
            {
                result = new RightsRuleModel();
            }
            return result;
        }
        #endregion

        #region 缴费

        /// <summary>
        /// 3.0中用到的缴费接口 已废弃
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<PayParkFeeV3Response> PayParkFee(PayParkFeeV3Request request)
        {
            PayParkFeeV3Response result = new PayParkFeeV3Response();
            result.Data = new PayParkFeeV3Model();
            ParkFeeOrderLog log = null;
            ParkFeeOrder order = null;
            EnterInfo enterInfo = null;

            if (request == null || request.MallID <= 0 || request.ParkID <= 0)
            {
                result.Code = Mall.Code.CodeEnum.ParamsError.GetValue();
                result.Message = Mall.Code.CodeEnum.ParamsError.GetDesc();
                return result;
            }

            try
            {
                var park = await parkRepo.GetAsync(x => x.ID == request.ParkID && x.MallID == request.MallID);
                if (park == null)
                {
                    result.Code = Code.CodeEnum.ParkNotExsit.GetValue();
                    result.Message = Code.CodeEnum.ParkNotExsit.GetDesc();
                    return result;
                }
                ///车牌号判断
                //if (!CommonUtil.IsVehicleNumber(request.PlateNo))
                //{
                //    result.Code = Code.CodeEnum.PlateNoError.GetValue();
                //    result.Message = Code.CodeEnum.PlateNoError.GetDesc();
                //    return result;
                //}
                if (request.OrderID == 0)
                {
                    if (request.UID > 0)
                    {
                        ParkFeeOrder waitPayOrder = await parkFeeOrderRepo.GetAsync(x => x.MallID == request.MallID && x.UID == request.UID && x.OrderStatus == Enum.PayOrderStatus.WaitPay && x.VerifyStatus == Enum.VerifyStatus.VerifySuccess && x.CreateTime > DateTime.Now.AddMinutes(-Mc.Park.Service.ConfigUtil.ExpireMinutes));
                        if (waitPayOrder != null)
                        {
                            if ((!string.IsNullOrWhiteSpace(request.PlateNo) && waitPayOrder.PlateNo == request.PlateNo)
                                || (!string.IsNullOrWhiteSpace(request.Barcode) && waitPayOrder.Barcode == request.Barcode))
                            {
                                result.Code = Code.CodeEnum.WaitPayOrderExist.GetValue();
                                result.Message = Code.CodeEnum.WaitPayOrderExist.GetDesc();
                                return result;
                            }
                        }
                    }
                }
                else
                {
                    order = await parkFeeOrderRepo.GetAsync(x => x.MallID == request.MallID && x.ID == request.OrderID);
                    if (order == null)
                    {
                        result.Code = Code.CodeEnum.OrderNotExsit.GetValue();
                        result.Message = Code.CodeEnum.OrderNotExsit.GetDesc();
                        return result;
                    }
                    if ((DateTime.Now - order.CreateTime).TotalMinutes > Mc.Park.Service.ConfigUtil.ExpireMinutes)
                    {
                        result.Code = Code.CodeEnum.OrderOut.GetValue();
                        result.Message = Code.CodeEnum.OrderOut.GetDesc();
                        return result;
                    }
                    if (string.IsNullOrEmpty(request.PlateNo))
                    {
                        request.PlateNo = order.PlateNo;
                    }
                }
                MallCardGetResponse mallCardRes = new MallCardGetResponse();
                MallCardCModel mallCardModel = null;
                try
                {
                    if (request.UID > 0)
                    {
                        mallCardRes = await Mc.ClientUser.Service.StandardClient.APIClient.GetInstance.GetMallCardAsync(new MallCardGetRequest() { MallID = request.MallID, UserID = request.UID, ISRealBonus = false });
                        mallCardModel = mallCardRes.Data;
                    }
                }
                catch (Exception)
                {

                }

                var parkFeeRes = await _GetParkFee(request.MallID, request.ParkID, request.UID, request.PlateNo, request.Barcode, request.FreeMinutes, request.FreeAmount, park, mallCardModel);
                if (parkFeeRes.Code != 1)
                {
                    result.Code = parkFeeRes.Code;
                    result.Message = parkFeeRes.Message;
                    return result;
                }
                var parkFee = parkFeeRes.Data;

                if (!park.IsShowParkZeroPay && parkFee.ParkingFee == 0)
                {
                    result.Code = Code.CodeEnum.ZeroOrder.GetValue();
                    result.Message = Code.CodeEnum.ZeroOrder.GetDesc();
                    return result;
                }

                if (parkFee.NeedPayAmount != request.OrderPrice)
                {
                    result.Code = Code.CodeEnum.OrderPriceError.GetValue();
                    result.Message = Code.CodeEnum.OrderPriceError.GetDesc();
                    return result;
                }

                #region 校验优惠传入值
                // 0408 目前前端处理优惠的方式，对下拉选择的优惠进行了汇总计算，导致下拉RightsType失效，前端没有传入对应标识下拉选择的字段，只能通过RightsID的数量值来进行区分。
                if (request.RightsModelList?.Count > 0)
                {
                    #region 检查绑定使用优惠按钮

                    if (!string.IsNullOrWhiteSpace(request.PlateNo))
                    {
                        var mallRights = await mallRightsRepo.GetAsync(x => x.mallID == request.MallID);
                        if (mallRights != null && mallRights.IsRightsUsedOnlyByMember)
                        {
                            if (request.UID > 0)
                            {
                                var bindCar = await bindCarInfoRepo.GetAsync(x => x.UID == request.UID && x.PlateNo == request.PlateNo && x.MallID == request.MallID && x.IsDel == false);
                                if (bindCar == null)
                                {
                                    result.Code = Code.CodeEnum.NotHasedItem.GetValue();
                                    result.Message = "请确认车辆绑定信息，再使用权益";
                                    return result;
                                }
                            }
                            else
                            {
                                result.Code = Code.CodeEnum.NotHasedItem.GetValue();
                                result.Message = "请确认车辆绑定信息，再使用权益";
                                return result;
                            }
                        }
                    }

                    #endregion
                }
                else if ((request.FreeAmount > 0 || request.FreeMinutes > 0) && order == null)
                {
                    result.Code = Code.CodeEnum.OrderPriceError.GetValue();
                    result.Message = Code.CodeEnum.OrderPriceError.GetDesc() + "error";
                    return result;
                }

                #endregion

                #region 创建订单

                //ParkFeeOrder order = null;
                //if (request.OrderID > 0)
                //{
                //    order = await parkFeeOrderRepo.GetAsync(x => x.MallID == request.MallID && x.ID == request.OrderID);
                //    if (order == null)
                //    {
                //        result.Code = Code.CodeEnum.OrderNotExsit.GetValue();
                //        result.Message = Code.CodeEnum.OrderNotExsit.GetDesc();
                //        return result;
                //    }
                //    if ((DateTime.Now - order.CreateTime).TotalMinutes > Mc.Park.Service.ConfigUtil.ExpireMinutes)
                //    {
                //        result.Code = Code.CodeEnum.OrderOut.GetValue();
                //        result.Message = Code.CodeEnum.OrderOut.GetDesc();
                //        return result;
                //    }
                //}
                //else
                if (order == null)
                {
                    var freeMinutesCvrAmount = Math.Round(parkFee.FreeAmount - request.FreeAmount, 2, MidpointRounding.AwayFromZero);
                    freeMinutesCvrAmount = freeMinutesCvrAmount < 0 ? 0 : freeMinutesCvrAmount;

                    order = await _CreateOrder(string.IsNullOrWhiteSpace(parkFee.PlateNo) ? request.PlateNo : parkFee.PlateNo, parkFee.FeeId, parkFee.NeedPayAmount, parkFee.PaidAmount,
                        parkFee.ParkingFee, parkFee.ParkingTotalFee, parkFee.ParkingMinutes, parkFee.EntryTime.ToString("yyyy-MM-dd HH:mm:ss"), "", PayType.NoSelect, park, "");
                    //order = new ParkFeeOrder();
                    order.FreeMinutes = request.FreeMinutes;
                    order.FreeMinutesValue = freeMinutesCvrAmount;//< 0 ? 0 : freeMinutesCvrAmount;
                    order.FreeAmount = parkFee.FreeAmount;
                    //order.PlateNo = string.IsNullOrWhiteSpace(parkFee.PlateNo) ? request.PlateNo : parkFee.PlateNo;
                    order.Barcode = string.IsNullOrWhiteSpace(parkFee.Barcode) ? request.Barcode : parkFee.Barcode;
                    //order.EntryTime = parkFee.EntryTime.ToString("yyyy-MM-dd HH:mm:ss");

                    //add by wulefu 201811-15
                    order.TotalDiscount = (int)(order.ParkingFee - order.OrderPrice);

                    //order.Extensions = parkFeeRes.Data.Extension;//.First(o => o.Key.Equals("ThirdPartyResponse")).Value;
                    //order.FeeID = parkFee.FeeId;
                    order.FeeAttachID = parkFee.FeeAttachID;
                    //order.MallID = request.MallID;
                    //order.MallName = park.MallName;
                    //order.OrderNo = await IncrementedService.GetInstance.GetOrderNo(request.MallID);
                    //order.OrderTradeNo = await IncrementedService.GetInstance.GetOrderTradeNo(request.MallID, PayType.NoSelect);
                    //order.OrderPrice = parkFee.NeedPayAmount;
                    //order.ParkID = request.ParkID;
                    //order.ThirdParkCode = string.IsNullOrWhiteSpace(parkFee.ParkCode) ? park.ParkCode : parkFee.ParkCode;
                    //order.ThirdPayParkID = park.ThirdPayParkID;
                    //order.PaidAmount = parkFee.PaidAmount;
                    //order.ParkingFee = parkFee.ParkingFee;
                    //order.ParkingTotalFee = parkFee.ParkingTotalFee;
                    //order.ParkingMinutes = parkFee.ParkingMinutes;
                    //order.PayType = payType;
                    order.UID = request.UID;
                    order.OpenId = request.OpenId;
                    order.FWSIdentity = request.MCOpenId;
                    //order.ParkName = park.ParkName;

                    //当没有会员时，单独取一下用户
                    UserGetResponse user = new UserGetResponse();
                    if (mallCardModel == null || (mallCardModel != null && string.IsNullOrEmpty(mallCardModel.Mobile)))
                    {
                        try
                        {
                            user = await Mc.ClientUser.Service.StandardClient.APIClient.GetInstance.GetUserAsync(new UserGetRequest() { MallID = request.MallID, UID = request.UID });
                        }
                        catch (Exception ex)
                        {
                        }
                    }
                    order.MemberInfo = new ParkMemberInfo(
                        mallCardModel != null ? mallCardModel.Mobile : (user.Code == 1 && user.Data != null ? user.Data.Mobile : ""),
                        mallCardModel != null ? mallCardModel.Mobile : (user.Code == 1 && user.Data != null ? user.Data.Mobile : ""),
                        mallCardModel != null ? mallCardModel.RefID : "",
                        mallCardModel != null ? mallCardModel.CardNo : "",
                        mallCardModel != null ? mallCardModel.CardTitle : "",
                        mallCardModel != null ? mallCardModel.Bonus : 0
                    );
                    //order.DeductionDetails.Add(new DeductionDetail(Enum.DeductionType.Right, order.MemberRightsID, (int)order.MemberRightTimeOffset, order.MemberRightAmountOffset));
                    //order.DeductionDetails.Add(new DeductionDetail(Enum.DeductionType.ThirdPrivilege, order.ThirdPrivilegeID, (int)order.ThirdPrivilegeTimeOffset, order.ThirdPrivilegeAmountOffset));
                    //order.DeductionDetails.Add(new DeductionDetail(Enum.DeductionType.Allowance, allowanceID, (int)order.MallTimeOffset, order.MallAmountOffset));
                    //order.DeductionDetails.Add(new DeductionDetail(Enum.DeductionType.Coupon, order.CouponCodes, (int)order.CouponTimeOffset, order.CouponAmountOffset));
                    //order.DeductionDetails.Add(new DeductionDetail(Enum.DeductionType.Bonus, order.Bonus.ToString(), (int)order.BonusTimeOffset, order.BonusAmountOffset));
                    order.ParkOrderStatus = ParkOrderStatus.WaitPay;// add by wulefu 2018-04-20
                    //order.NewVersion = 1;

                    //#region 优惠项获取

                    //var mallRights = await mallRightsRepo.GetAsync(x => x.mallID == request.MallID);
                    //List<ParkDiscountSetting> discountSettingList = new List<ParkDiscountSetting>();
                    //if (mallRights != null && mallRights.Standard != null && mallRights.Standard.Count > 0 && request.RightsModelList != null)
                    //{
                    //    List<string> OrderRecords = mallRights.Standard.Where(x => x.isOpen).Select(x => x.OrderRecord).ToList();
                    //    discountSettingList = await discountSettingRepo.GetList(request.MallID, request.ParkID, true, OrderRecords);
                    //    discountSettingList = discountSettingList.Where(x => request.RightsModelList.Select(y => y.OrderRecord).ToList().Contains(x.OrderRecord)).ToList();
                    //}

                    //#endregion

                    //if (discountSettingList?.Count > 0)
                    //{
                    //    foreach (var discountSetting in discountSettingList)
                    //    {
                    //        RightsModel item = request.RightsModelList.Find(x => x.OrderRecord == discountSetting.OrderRecord);
                    //        if (int.Parse(item.OrderRecord) <= 10)
                    //        {
                    //            SetModelValue($"StandardFeeIDs{item.OrderRecord}", item.RightsID, order);
                    //            SetModelValue($"StandardFeeName{item.OrderRecord}", item.RightsName, order);
                    //            SetModelValue($"StandardFeeAmountOffest{item.OrderRecord}", item.Amount.ToString(), order);
                    //            SetModelValue($"StandardFeeTimeOffset{item.OrderRecord}", item.Minutes.ToString(), order);
                    //        }
                    //        else
                    //        {
                    //            SetModelValue($"CustomFeeIDs{item.OrderRecord}", item.RightsID, order);
                    //            SetModelValue($"CustomFeeName{item.OrderRecord}", item.RightsName, order);
                    //            SetModelValue($"CustomFeeAmountOffest{item.OrderRecord}", item.Amount.ToString(), order);
                    //            SetModelValue($"CustomFeeTimeOffset{item.OrderRecord}", item.Minutes.ToString(), order);
                    //        }
                    //        #region 兼容以前版本，接口有使用order.DeductionDetails
                    //        switch (item.OrderRecord)
                    //        {
                    //            case "1": order.DeductionDetails.Add(new DeductionDetail(Enum.DeductionType.Allowance, item.RightsID, item.Minutes, item.Amount, item.OrderRecord, item.RightsName)); break;
                    //            case "2": order.DeductionDetails.Add(new DeductionDetail(Enum.DeductionType.Right, item.RightsID, item.Minutes, item.Amount, item.OrderRecord, item.RightsName)); break;
                    //            case "3": order.DeductionDetails.Add(new DeductionDetail(Enum.DeductionType.Coupon, item.RightsID, item.Minutes, item.Amount, item.OrderRecord, item.RightsName)); break;
                    //            case "4": order.DeductionDetails.Add(new DeductionDetail(Enum.DeductionType.Bonus, item.RightsID, item.Minutes, item.Amount, item.OrderRecord, item.RightsName)); break;
                    //            default: order.DeductionDetails.Add(new DeductionDetail((DeductionType)int.Parse(item.OrderRecord), item.RightsID, item.Minutes, item.Amount, item.OrderRecord, item.RightsName)); break;
                    //        }
                    //        #endregion
                    //    }
                    //}

                    #region 订单中增加流水号
                    //add by wulefu 2018-04-20
                    enterInfo = await enterInfoRepo.GetAsync(x => x.MallID == order.MallID && x.PlateNo == order.PlateNo && x.ParkID == order.ParkID && x.CarStatus == 1, null, x => x.ID, SortType.Descending);
                    if (enterInfo != null)
                    {
                        order.SerialNumber = enterInfo.GlobalSerialNumber;
                        order.ThirdSerialNumber = enterInfo.TradeID;
                    }
                    #endregion
                    await parkFeeOrderRepo.InsertAsync(order, MongoDB.Driver.WriteConcern.Acknowledged);
                    log = new ParkFeeOrderLog(order, $"{busi_prefix}用户确认订单，成功创建停车场订单");
                    parkFeeOrderLogRepo.InsertAsync(log);

                    #region 成功创建订单后，把车牌放进无感停车禁止的缓存中
                    try
                    {
                        string cacheKey = string.Format("ParkNoSec_{0}_{1}", request.MallID, request.PlateNo);
                        //if (Cache.ParkPayCache.Instance.Get(cacheKey) == null)
                        //{
                        int VehicleIsInPayMinutes = ConfigUtil.EnvironmentType == 2 ? 390 : 60;//390s过期
                        var cacheObj = new CacheEntity.ParkPayCache_CE(request.MallID, cacheKey, true);
                        await Cache.ParkPayCache.Instance.SetAsync(cacheObj, DateTimeOffset.Now.AddSeconds(VehicleIsInPayMinutes));
                        //}
                    }
                    catch (Exception e)
                    {
                    }
                    #endregion

                    #region 核销权益
                    var deduParkFeeRes = await DeduParkFeeDiscountList(request.MallID, request.ParkID, request.UID, order, mallCardModel, request.RightsModelList);
                    if (deduParkFeeRes.Code != 1)
                    {
                        return deduParkFeeRes;
                    }

                    #endregion
                }
                #endregion
                result.Data.OrderID = order.ID;
                if (order.OrderPrice == 0)
                {
                    await parkFeeService.PayParkFeeNotifyV2(order.OrderTradeNo, order.OrderPrice, "", DateTime.Now, PayType.NoSelect, order);
                }
                else
                {
                    bool isSupportWX = false;//车场和个人车牌是否满足微信免密支付
                    bool isSupportAli = false;
                    

                    #region 请求支付中心生成支付订单
                    PayOrderRequest payOrder = new PayOrderRequest();
                    payOrder.OrderNo = order.OrderTradeNo;
                    payOrder.Amount = (decimal)order.OrderPrice / (decimal)100.0;
                    payOrder.MallId = order.MallID;
                    payOrder.OrderDes = string.Format("停车费用-{1}-{2}-{0}元", payOrder.Amount, order.MallName, order.PlateNo);
                    if (string.IsNullOrEmpty(order.PlateNo))
                    {
                        payOrder.ExtendStr = "{\"小票号\":\"" + order.Barcode + "\",\"时长\":\"" + order.ParkingMinutes + "分钟\",\"费用\":\"" + payOrder.Amount + "元\"}";//详细
                    }
                    else
                    {
                        payOrder.ExtendStr = "{\"车牌号\":\"" + order.PlateNo + "\",\"时长\":\"" + order.ParkingMinutes + "分钟\",\"费用\":\"" + payOrder.Amount + "元\"}";//详细
                    }
                    payOrder.UserId = order.UID;
                    payOrder.ExpireMintues = Mc.Park.Service.ConfigUtil.ExpireMinutes; //订单过期时间
                    payOrder.PayTarget = 3;
                    payOrder.ReturnUrl = string.Concat(request.ReturnUrl, order.ID, "&orid=", order.ID);
                    payOrder.CreateTime = DateTime.Now;
                    payOrder.RouteParam = new Dictionary<string, string>();
                    payOrder.RouteParam.Add("ParkID", order.ParkID.ToString());
                    payOrder.RouteParam.Add("parkingid", order.ParkID.ToString());

                    //edit by wulefu 2018-09-14 主动支付中支持无感支付
                    var parkAuthConfig = await parkAuthConfigRepo.GetAsync(x => x.MallID == park.MallID && x.ParkID == park.ID);
                    if (parkAuthConfig == null)
                    {
                        //add by wulefu 2018-01-31产品需要传车场ID
                        payOrder.ParkingExtend = new ParkingExtenssion()
                        {
                            AllowNoSecPay = false,
                            CarNumber = order.PlateNo,
                            ParkingId = order.ParkID.ToString(),
                            AliParkingId = park.ThirdPayParkID,
                            CanUseWxSecPay = isSupportWX,
                            ChargingTime = order.ParkingMinutes * 60,
                            ParkPlace = park.MallAddress
                        };
                    }
                    else
                    {
                        var parkingExtenssion = new ParkingExtenssion()
                        {
                            AllowNoSecPay = false,
                            AllowWxNoSecPay = false,
                            CanUseWxSecPay = false,
                            CarNumber = order.PlateNo,
                            ParkingId = order.ParkID.ToString(),
                            AliParkingId = park.ThirdPayParkID,
                            ChargingTime = order.ParkingMinutes * 60,
                            ParkPlace = park.MallAddress
                        };

                        if (parkAuthConfig.AuthChannels.Contains(AuthChannel.AliPay) && !string.IsNullOrWhiteSpace(order.PlateNo) && order.OrderPrice <= 500 * 100)
                        {
                            #region 进行车牌代扣状态查询
                            if (enterInfo == null)
                            {
                                enterInfo = await enterInfoRepo.GetEnterInfo(order.MallID, order.ParkID, order.PlateNo);
                            }
                            if (enterInfo != null && await CanUseOrder(enterInfo, AuthChannel.AliPay))
                            {
                                AlipayParkService alipayParkService = new AlipayParkService(mallID: order.MallID, appid: "", privatekey: "", publickey: "");
                                //支付宝代扣状态同步
                                var agreementStatus = await alipayParkService.AgreementQuery(car_number: order.PlateNo);
                                if (agreementStatus.Code == 1 && agreementStatus.Data.agreement_status.Equals("0"))
                                {
                                    parkingExtenssion.AliParkingId = park.ThirdPayParkID;
                                    isSupportAli = true;
                                    parkingExtenssion.StartTime = enterInfo.InTime;
                                    parkingExtenssion.PlateColor = WXPayPonitService.getPlateNoColor(order.PlateNo);
                                    parkingExtenssion.PlateColorType = WXPayPonitService.getPlateNoColorType(order.PlateNo);
                                    parkingExtenssion.AliSerialNo = enterInfo.AuthDetail.First(x => x.AuthChannel == AuthChannel.AliPay).ThirdID;
                                    parkingExtenssion.AllowNoSecPay = true;
                                }
                            }
                            #endregion
                        }

                        if (parkAuthConfig.AuthChannels.Contains(AuthChannel.WeiXinPay))
                        {
                            #region 车场支持微信免密的时候，进行车牌代扣状态查询
                            if (parkAuthConfig.IsSupportNoPwdPay && !string.IsNullOrWhiteSpace(order.PlateNo))
                            {
                                var statusRes = await BindCarService.GetWXStatus(order.MallID, park.ID, order.FWSIdentity, order.PlateNo);
                                if (statusRes.Code == 1 && string.IsNullOrWhiteSpace(statusRes.Data))
                                {
                                    isSupportWX = true;
                                }
                            }
                            #endregion
                            parkingExtenssion.AllowWxNoSecPay = true;
                            parkingExtenssion.CanUseWxSecPay = isSupportWX;
                        }

                        if (parkAuthConfig.AuthChannels.Contains(AuthChannel.WXPayPointPark))
                        {
                            #region 车场支持微信支付分免密的时候，进行车牌代扣状态查询
                            if (parkAuthConfig.IsSupportNoPwdPay && !string.IsNullOrWhiteSpace(order.PlateNo))
                            {
                                if (enterInfo == null)
                                {
                                    enterInfo = await enterInfoRepo.GetEnterInfo(order.MallID, order.ParkID, order.PlateNo);
                                }
                                if (enterInfo != null && await CanUseOrder(enterInfo, AuthChannel.WXPayPointPark) && order.UID > 0)
                                {
                                    var statusRes = await bindCarService.GetWXPayPointStatus(order.MallID, park.ID, order.UID, order.PlateNo);
                                    if (statusRes.Code == 1)
                                    {
                                        isSupportWX = true;
                                    }
                                }
                            }
                            #endregion
                            if (isSupportWX)
                            {
                                if (enterInfo != null)
                                {
                                    parkingExtenssion.StartTime = enterInfo.InTime;
                                    parkingExtenssion.EndTime = DateTime.Now;
                                    parkingExtenssion.CarNumber = order.PlateNo;
                                    parkingExtenssion.ParkingId = order.ParkName;
                                    parkingExtenssion.ChargingTime = order.ParkingMinutes * 60;
                                    parkingExtenssion.PlateColor = WXPayPonitService.getPlateNoColor(order.PlateNo);
                                    parkingExtenssion.ParkingEntryId = enterInfo.AuthDetail.First(x => x.AuthChannel == AuthChannel.WXPayPointPark).ThirdID;
                                    parkingExtenssion.DeviceId = order.ThirdParkCode;
                                    parkingExtenssion.ParkingName = order.ParkName;
                                }
                                else
                                {
                                    isSupportWX = false;
                                }
                            }
                            parkingExtenssion.AllowWxPointNosecPay = true;
                            parkingExtenssion.CanUseWxPointNosecPay = isSupportWX;
                        }

                        //增加执行状态
                        if (parkAuthConfig.AuthChannels.Contains(AuthChannel.CMB) && order.UID > 0)//因为查招行一定要有UID
                        {//招行代扣状态同步
                            CMBCarService cmbService = new CMBCarService();
                            await cmbService.GetCMBPayParam(order.MallID, order.ParkID);
                            var cmsStatus = await cmbService.QueryState(order.MallID, order.UID);
                            //此处和其他地方不同，需要多增加一条车主平台记录
                            if (cmsStatus.Code == 1 && cmsStatus.Data != null && cmsStatus.Data == "Y")
                            {
                                parkingExtenssion.AllowCmbNoSecPay = true;
                            }
                            else
                            {
                                parkingExtenssion.AllowCmbNoSecPay = false;
                            }
                        }
                        
                        if (parkAuthConfig.AuthChannels.Contains(AuthChannel.JDPAY) && order.UID > 0)
                        {//代扣状态同步
                            JDPayCarService cmbService = new JDPayCarService();
                            await cmbService.GetJDPayParam(order.MallID, order.ParkID);
                            var cmsStatus = await cmbService.QueryState(order.MallID, order.UID);
                            parkingExtenssion.AllowJdNoSecPay = false;
                            //此处和其他地方不同，需要多增加一条车主平台记录
                            if (cmsStatus.Code == 1 && cmsStatus.Data != null && cmsStatus.Data == "Y")
                            {
                                var model = await cmbService.GetCUPBindStatus(new JDPayBindInfoRequest() { MallID = order.MallID, UID = order.UID });
                                if(model != null && model.Data != null && !string.IsNullOrWhiteSpace(model.Data.SignId))
                                {
                                    parkingExtenssion.AllowJdNoSecPay = true;
                                    parkingExtenssion.JdNoSecAgrNo = model.Data.SignId;
                                }
                            }
                        }

                        payOrder.ParkingExtend = parkingExtenssion;
                    }
                    PayResponse<PayOrderResponse> createPayOrder = new PayResponse<PayOrderResponse>();
                    try
                    {
                        createPayOrder = await PayService.Instance.CreatePayOrderAsync(payOrder);
                        if (createPayOrder.Code != 1)
                        {
                            //订单设置：交易失败
                            await parkFeeOrderRepo.FindOneAndUpdateAsync(x => x.ID == order.ID, x => x.Set(u => u.ParkOrderStatus, ParkOrderStatus.Fail).Set(u => u.UpdateTime, DateTime.Now), writeConcern: WriteConcern.Acknowledged);
                            // 创建退款单
                            //parkDeduService.CreateRefundOrder(order.OrderTradeNo, 0, string.Format("业务系统--->创建支付中心支付单失败，原因：{0}，创建回滚单", createPayOrder.Message), "发起支付失败", order);
                            await parkDeduService.CreateRefundOrder(order.OrderTradeNo, 0, $"{busi_prefix}向支付中心申请创建支付单，支付单创建失败", "发起支付失败", order);
                            //result.Code = createPayOrder.Code;
                            //result.Message = createPayOrder.Message;
                            result.Code = Code.CodeEnum.CreatePayOrderFail.GetValue();
                            result.Message = Code.CodeEnum.CreatePayOrderFail.GetDesc();
                            return result;
                        }
                    }
                    catch (Exception ex)
                    {
                        //订单设置：交易失败
                        await parkFeeOrderRepo.FindOneAndUpdateAsync(x => x.ID == order.ID, x => x.Set(u => u.ParkOrderStatus, ParkOrderStatus.Fail).Set(u => u.UpdateTime, DateTime.Now), writeConcern: WriteConcern.Acknowledged);
                        // 创建退款单
                        //parkDeduService.CreateRefundOrder(order.OrderTradeNo, 0, string.Format("业务系统--->创建支付中心支付单失败，原因：{0}，创建回滚单", createPayOrder.Message), "发起支付失败", order);
                        await parkDeduService.CreateRefundOrder(order.OrderTradeNo, 0, $"{busi_prefix}向支付中心申请创建支付单，支付单创建失败", "发起支付失败", order);
                        //result.Code = createPayOrder.Code;
                        //result.Message = createPayOrder.Message;
                        result.Code = Code.CodeEnum.CreatePayOrderFail.GetValue();
                        result.Message = Code.CodeEnum.CreatePayOrderFail.GetDesc();
                        return result;
                    }
                    result.Data.PayOrderId = createPayOrder.Data.PayOrderId;
                    await parkFeeOrderRepo.FindOneAndUpdateAsync(x => x.ID == order.ID, x => x.Set(u => u.PayOrderID, result.Data.PayOrderId).Set(u => u.UpdateTime, DateTime.Now));
                    //await parkFeeOrderLogRepo.InsertAsync(new ParkFeeOrderLog(order, string.Format("业务系统--->创建支付中心支付单,更新PayOrderID为{0}", result.Data.PayOrderId)));
                    await parkFeeOrderLogRepo.InsertAsync(new ParkFeeOrderLog(order, $"{busi_prefix}向支付中心申请创建支付单，支付单创建成功"));
                    #endregion
                }
            }
            catch (Exception ex)
            {
                result.Code = Mall.Code.CodeEnum.Error.GetValue();
                result.Message = ex.Message;
                return result;
            }
            return result;
        }

        /// <summary>
        /// 3.1中用到的缴费接口
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<PayParkFeeV3Response> PayParkFeeV31(PayParkFeeV3Request request)
        {
            System.Diagnostics.Stopwatch sw = new System.Diagnostics.Stopwatch();
            sw.Start();
            PayParkFeeV3Response result = new PayParkFeeV3Response() { Data = new PayParkFeeV3Model() };
            ParkFeeOrderLog log = null;
            ParkFeeOrder order = null;
            EnterInfo enterInfo = null;

            if (request == null || request.MallID <= 0 || request.ParkID <= 0)
            {
                result.Code = Mall.Code.CodeEnum.ParamsError.GetValue();
                result.Message = Mall.Code.CodeEnum.ParamsError.GetDesc();
                return result;
            }

            try
            {
                var park = await parkRepo.GetAsync(x => x.ID == request.ParkID && x.MallID == request.MallID && x.Status == Status.Normal);
                if (park == null)
                {
                    result.Code = Code.CodeEnum.ParkNotExsit.GetValue();
                    result.Message = Code.CodeEnum.ParkNotExsit.GetDesc();
                    return result;
                }
                ///车牌号判断
                //if (!CommonUtil.IsVehicleNumber(request.PlateNo))
                //{
                //    result.Code = Code.CodeEnum.PlateNoError.GetValue();
                //    result.Message = Code.CodeEnum.PlateNoError.GetDesc();
                //    return result;
                //}
                if (request.OrderID == 0)
                {
                    if (request.UID > 0)
                    {
                        ParkFeeOrder waitPayOrder = await parkFeeOrderRepo.GetAsync(x => x.MallID == request.MallID && x.UID == request.UID && x.OrderStatus == Enum.PayOrderStatus.WaitPay && x.VerifyStatus == Enum.VerifyStatus.VerifySuccess && x.CreateTime > DateTime.Now.AddMinutes(-Mc.Park.Service.ConfigUtil.ExpireMinutes));
                        if (waitPayOrder != null)
                        {
                            if ((!string.IsNullOrWhiteSpace(request.PlateNo) && waitPayOrder.PlateNo == request.PlateNo)
                                || (!string.IsNullOrWhiteSpace(request.Barcode) && waitPayOrder.Barcode == request.Barcode))
                            {
                                result.Code = Code.CodeEnum.WaitPayOrderExist.GetValue();
                                result.Message = Code.CodeEnum.WaitPayOrderExist.GetDesc();
                                return result;
                            }
                        }
                    }
                }
                else
                {
                    order = await parkFeeOrderRepo.GetAsync(x => x.MallID == request.MallID && x.ID == request.OrderID);
                    if (order == null)
                    {
                        result.Code = Code.CodeEnum.OrderNotExsit.GetValue();
                        result.Message = Code.CodeEnum.OrderNotExsit.GetDesc();
                        return result;
                    }
                    if ((DateTime.Now - order.CreateTime).TotalMinutes > Mc.Park.Service.ConfigUtil.ExpireMinutes)
                    {
                        result.Code = Code.CodeEnum.OrderOut.GetValue();
                        result.Message = Code.CodeEnum.OrderOut.GetDesc();
                        return result;
                    }
                    if (string.IsNullOrEmpty(request.PlateNo))
                    {
                        request.PlateNo = order.PlateNo;
                    }
                }
                MallCardCModel mallCardModel = null;

                if (request.UID > 0)
                {
                    try
                    {
                        MallCardGetResponse mallCardRes = await Mc.ClientUser.Service.StandardClient.APIClient.GetInstance.GetMallCardAsync(new MallCardGetRequest() { MallID = request.MallID, UserID = request.UID, ISRealBonus = false });
                        mallCardModel = mallCardRes.Data;
                    }
                    catch (Exception)
                    {
                    }
                }

                var parkFeeRes = await _GetParkFee(request.MallID, request.ParkID, request.UID, request.PlateNo, request.Barcode, request.FreeMinutes, request.FreeAmount, park, mallCardModel);
                if (parkFeeRes.Code != 1)
                {
                    result.Code = parkFeeRes.Code;
                    result.Message = parkFeeRes.Message;
                    return result;
                }
                var parkFee = parkFeeRes.Data;

                if (!park.IsShowParkZeroPay && parkFee.ParkingFee == 0)
                {
                    result.Code = Code.CodeEnum.ZeroOrder.GetValue();
                    result.Message = Code.CodeEnum.ZeroOrder.GetDesc();
                    return result;
                }

                var parkNeedPay = Math.Max(request.OrderPrice - request.ChargeAmount, 0);
                if (parkFee.NeedPayAmount != parkNeedPay)
                {
                    result.Code = Code.CodeEnum.OrderPriceError.GetValue();
                    result.Message = Code.CodeEnum.OrderPriceError.GetDesc();
                    return result;
                }

                #region 校验优惠传入值
                // 0408 目前前端处理优惠的方式，对下拉选择的优惠进行了汇总计算，导致下拉RightsType失效，前端没有传入对应标识下拉选择的字段，只能通过RightsID的数量值来进行区分。
                if (request.RightsModelList?.Count > 0)
                {
                    #region 检查绑定使用优惠按钮

                    if (!string.IsNullOrWhiteSpace(request.PlateNo))
                    {
                        var mallRights = await mallRightsRepo.GetAsync(x => x.mallID == request.MallID);
                        if (mallRights != null && mallRights.IsRightsUsedOnlyByMember)
                        {
                            if (request.UID > 0)
                            {
                                var bindCar = await bindCarInfoRepo.GetAsync(x => x.UID == request.UID && x.PlateNo == request.PlateNo && x.MallID == request.MallID && x.IsDel == false);
                                if (bindCar == null)
                                {
                                    result.Code = Code.CodeEnum.NotHasedItem.GetValue();
                                    result.Message = "请确认车辆绑定信息，再使用权益";
                                    return result;
                                }
                            }
                            else
                            {
                                result.Code = Code.CodeEnum.NotHasedItem.GetValue();
                                result.Message = "请确认车辆绑定信息，再使用权益";
                                return result;
                            }
                        }
                    }

                    #endregion

                    var rTotalFreeAmount = 0;
                    var rTotalFreeMinutes = 0;
                    var rTotalChargeAmount = 0;

                    #region 检验优惠单项是否存在重复
                    var orderRecordHas = request.RightsModelList.Select(x => x.OrderRecord);
                    if (orderRecordHas.Count() != orderRecordHas.Distinct().Count())
                    {
                        result.Code = Code.CodeEnum.OrderPriceError.GetValue();
                        result.Message = Code.CodeEnum.OrderPriceError.GetDesc() + "discount error";
                        return result;
                    }
                    #endregion
                    request.RightsModelList.ForEach(item =>
                    {
                        if (item.RuleShowType == 2)
                        {
                            rTotalChargeAmount += item.Amount;
                        }
                        else
                        {
                            if (item.RightsID.Split(',').Length > 1)
                            {
                                rTotalFreeAmount += item.Amount;
                                rTotalFreeMinutes += item.Minutes;
                            }
                            else
                            {
                                if (item.RightsType == 0)
                                {
                                    rTotalFreeAmount += item.Amount;
                                }
                                else if (item.RightsType == 1)
                                {
                                    rTotalFreeMinutes += item.Minutes;
                                }
                            }
                        }
                    });
                    if (request.FreeAmount != rTotalFreeAmount || request.FreeMinutes != rTotalFreeMinutes || request.ChargeAmount != rTotalChargeAmount)
                    {
                        result.Code = Code.CodeEnum.OrderPriceError.GetValue();
                        result.Message = Code.CodeEnum.OrderPriceError.GetDesc() + "error";
                        return result;
                    }
                }
                else if ((request.FreeAmount > 0 || request.FreeMinutes > 0) && order == null)
                {
                    result.Code = Code.CodeEnum.OrderPriceError.GetValue();
                    result.Message = Code.CodeEnum.OrderPriceError.GetDesc() + "error";
                    return result;
                }
               
                #endregion

                #region 创建订单

                if (order == null)
                {
                    var freeMinutesCvrAmount = Math.Round(parkFee.FreeAmount - request.FreeAmount, 2, MidpointRounding.AwayFromZero);
                    freeMinutesCvrAmount = freeMinutesCvrAmount < 0 ? 0 : freeMinutesCvrAmount;

                    order = await _CreateOrder(string.IsNullOrWhiteSpace(parkFee.PlateNo) ? request.PlateNo : parkFee.PlateNo, parkFee.FeeId, parkFee.NeedPayAmount + request.ChargeAmount, parkFee.PaidAmount,
                        parkFee.ParkingFee, parkFee.ParkingTotalFee, parkFee.ParkingMinutes, parkFee.EntryTime.ToString("yyyy-MM-dd HH:mm:ss"), "", PayType.NoSelect, park, "", 2);
                    order.FreeMinutes = request.FreeMinutes;
                    order.FreeMinutesValue = freeMinutesCvrAmount;//< 0 ? 0 : freeMinutesCvrAmount;
                    order.FreeAmount = parkFee.FreeAmount;
                    order.ChargeAmount = request.ChargeAmount;
                    order.Barcode = string.IsNullOrWhiteSpace(parkFee.Barcode) ? request.Barcode : parkFee.Barcode;

                    //add by wulefu 201811-15
                    order.TotalDiscount = (int)(order.ParkingFee - (order.OrderPrice - order.ChargeAmount));

                    //order.Extensions = parkFeeRes.Data.Extension;//.First(o => o.Key.Equals("ThirdPartyResponse")).Value;
                    order.FeeAttachID = parkFee.FeeAttachID;
                    order.UID = request.UID;
                    order.OpenId = request.OpenId;
                    order.FWSIdentity = request.MCOpenId;
                    order.UUID = request.UUID;
                    order.AuthApplyId = request.AuthApplyId ?? "";
                    order.CarInputType = request.CarInputType;

                    //当没有会员时，单独取一下用户
                    UserGetResponse user = new UserGetResponse();
                    if (mallCardModel == null || (mallCardModel != null && string.IsNullOrEmpty(mallCardModel.Mobile)))
                    {
                        try
                        {
                            user = await Mc.ClientUser.Service.StandardClient.APIClient.GetInstance.GetUserAsync(new UserGetRequest() { MallID = request.MallID, UID = request.UID });
                            if (!(user.Code == 1 && user.Data != null))
                            {
                                // 查出用户不正常
                                order.UID = 0;
                                request.UID = 0;
                            }
                        }
                        catch (Exception ex)
                        {
                            // 异常的时候也清空
                            order.UID = 0;
                            request.UID = 0;
                        }
                    }
                    order.MemberInfo = new ParkMemberInfo(
                        mallCardModel != null && !string.IsNullOrWhiteSpace(mallCardModel.Mobile) ? mallCardModel.Mobile : (user.Code == 1 && user.Data != null ? user.Data.Mobile : ""),
                        mallCardModel != null && !string.IsNullOrWhiteSpace(mallCardModel.Mobile) ? mallCardModel.Mobile : (user.Code == 1 && user.Data != null ? user.Data.Mobile : ""),
                        mallCardModel != null ? mallCardModel.RefID : "",
                        mallCardModel != null ? mallCardModel.CardNo : "",
                        mallCardModel != null ? mallCardModel.CardTitle : "",
                        mallCardModel != null ? mallCardModel.Bonus : 0
                    );
                    order.ParkOrderStatus = ParkOrderStatus.WaitPay;// add by wulefu 2018-04-20

                    #region 订单中增加流水号
                    //add by wulefu 2018-04-20
                    enterInfo = await enterInfoRepo.GetAsync(x => x.MallID == order.MallID && x.PlateNo == order.PlateNo && x.ParkID == order.ParkID && x.CarStatus == 1, null, x => x.ID, SortType.Descending);
                    if (enterInfo != null)
                    {
                        order.SerialNumber = enterInfo.GlobalSerialNumber;
                        order.ThirdSerialNumber = enterInfo.TradeID;
                    }
                    #endregion

                    await parkFeeOrderRepo.InsertAsync(order, MongoDB.Driver.WriteConcern.Acknowledged);
                    log = new ParkFeeOrderLog(order, $"{busi_prefix}用户确认订单，成功创建停车场订单");
                    await parkFeeOrderLogRepo.InsertAsync(log);

                    #region 成功创建订单后，把车牌放进无感停车禁止的缓存中
                    try
                    {
                        string cacheKey = string.Format("ParkNoSec_{0}_{1}", request.MallID, request.PlateNo);
                        //if (Cache.ParkPayCache.Instance.Get(cacheKey) == null)
                        //{
                        int VehicleIsInPayMinutes = ConfigUtil.EnvironmentType == 2 ? 390 : 60;// 390s过期
                        var cacheObj = new CacheEntity.ParkPayCache_CE(request.MallID, cacheKey, true);
                        await Cache.ParkPayCache.Instance.SetAsync(cacheObj, DateTimeOffset.Now.AddSeconds(VehicleIsInPayMinutes));
                        //}
                    }
                    catch (Exception e)
                    {
                    }
                    #endregion

                    #region 核销权益
                    if (((request.FreeMinutes > 0 || request.FreeAmount > 0) && request.RightsModelList?.Count > 0 && request.RightsModelList.Count(x => x.RuleShowType != 2) > 0) || (request.ChargeAmount >= 0 && request.RightsModelList?.Count > 0 && request.RightsModelList.Count(x => x.RuleShowType == 2) > 0))
                    {
                        var deduParkFeeRes = await DeduParkFeeDiscountListV31(request.MallID, request.ParkID, request.UID, order, request.RightsModelList, FreeAmount: request.FreeAmount, FreeMinutes: request.FreeMinutes, ChargeAmount: request.ChargeAmount);
                        if (deduParkFeeRes.Code != 1)
                        {
                            // 创建退款单
                            var refundOrder = await parkDeduService.CreateRefundOrder(order.OrderTradeNo, 0, $"{busi_prefix}交易失败，订单准备回滚", "抵扣核销失败", order);
                            return deduParkFeeRes;
                        }
                    }
                    else
                    {
                        log = new ParkFeeOrderLog(order, $"{busi_prefix}用户未使用任何优惠规则");
                        await parkFeeOrderLogRepo.InsertAsync(log);
                    }

                    #endregion

                    //更新order表
                    order.VerifyStatus = Enum.VerifyStatus.VerifySuccess;
                    await parkFeeOrderRepo.UpdateOneAsync(x => x.ID == order.ID, order, writeConcern: WriteConcern.Acknowledged);
                    if ((request.FreeMinutes > 0 || request.FreeAmount > 0) && request.RightsModelList?.Count > 0)
                    {
                        var desc = $"{busi_prefix}订单所有优惠规则核销成功";
                        log = new ParkFeeOrderLog(order, desc);
                        await parkFeeOrderLogRepo.InsertAsync(log);
                    }
                }
                #endregion

                result.Data.OrderID = order.ID;
                //测试代码
                //if (order.MemberInfo!=null && order.MemberInfo.Mobile == "15901996270")
                //{
                //    await parkFeeService.PayParkFeeNotifyV2(order.OrderTradeNo, order.OrderPrice, "", DateTime.Now, PayType.NoSelect, order);
                //    return result;
                //}
                if (order.OrderPrice == 0 && !park.IsSupportZeroPay)
                {
                    await parkFeeService.PayParkFeeNotifyV2(order.OrderTradeNo, order.OrderPrice + order.ChargeAmount, "", DateTime.Now, Enum.PayType.NoSelect, order);
                }
                else
                {
                    bool isSupportWX = false;//车场和个人车牌是否满足微信免密支付
                    bool isSupportAli = false;

                    #region 请求支付中心生成支付订单
                    PayOrderRequest payOrder = new PayOrderRequest();
                    payOrder.OrderNo = order.OrderTradeNo;
                    payOrder.Amount = (decimal)order.OrderPrice / (decimal)100.0;
                    payOrder.MallId = order.MallID;
                    payOrder.OrderDes = string.Format("停车费用-{1}-{2}-{0}元", payOrder.Amount, order.MallName, order.PlateNo);
                    //payOrder.Body = new Dictionary<string, string>();
                    //payOrder.Body.Add("项目", order.MallName.ToString());
                    //payOrder.Body.Add("费用", payOrder.Amount.ToString());
                    if (string.IsNullOrEmpty(order.PlateNo))
                    {
                        //payOrder.Body.Add("小票号", order.Barcode.ToString());
                        payOrder.ExtendStr = "{\"小票号\":\"" + order.Barcode + "\",\"时长\":\"" + order.ParkingMinutes + "分钟\",\"费用\":\"" + payOrder.Amount + "元\"}";//详细
                    }
                    else
                    {
                        //payOrder.Body.Add("车牌号", order.PlateNo.ToString());
                        payOrder.ExtendStr = "{\"车牌号\":\"" + order.PlateNo + "\",\"时长\":\"" + order.ParkingMinutes + "分钟\",\"费用\":\"" + payOrder.Amount + "元\"}";//详细
                    }
                    payOrder.UserId = order.UID;
                    payOrder.ExpireMintues = Mc.Park.Service.ConfigUtil.ExpireMinutes; //订单过期时间
                    payOrder.PayTarget = 3;
                    payOrder.ReturnUrl = string.Concat(request.ReturnUrl, order.ID, "&orid=", order.ID);
                    payOrder.CreateTime = DateTime.Now;
                    payOrder.RouteParam = new Dictionary<string, string>();
                    payOrder.RouteParam.Add("ParkID", order.ParkID.ToString());
                    payOrder.RouteParam.Add("parkingid", order.ParkID.ToString());

                    //edit by wulefu 2018-09-14 主动支付中支持无感支付
                    var parkAuthConfig = await parkAuthConfigRepo.GetAsync(x => x.MallID == park.MallID && x.ParkID == park.ID);
                    if (parkAuthConfig == null)
                    {
                        //add by wulefu 2018-01-31产品需要传车场ID
                        payOrder.ParkingExtend = new ParkingExtenssion()
                        {
                            AllowNoSecPay = false,
                            CarNumber = order.PlateNo,
                            ParkingId = order.ParkID.ToString(),
                            AliParkingId = park.ThirdPayParkID,
                            CanUseWxSecPay = isSupportWX,
                            ChargingTime = order.ParkingMinutes * 60,
                            ParkPlace = park.MallAddress,
                            FeeID = order.FeeID,
                            DelayTime = (int)park.DelayTime
                        };
                    }
                    else
                    {
                        var parkingExtenssion = new ParkingExtenssion()
                        {
                            AllowNoSecPay = false,
                            AllowWxNoSecPay = false,
                            CanUseWxSecPay = false,
                            CarNumber = order.PlateNo,
                            ParkingId = order.ParkID.ToString(),
                            AliParkingId = park.ThirdPayParkID,
                            ChargingTime = order.ParkingMinutes * 60,
                            ParkPlace = park.MallAddress,
                            EndTime = DateTime.Now,
                            FeeID = order.FeeID,
                            DelayTime = (int)park.DelayTime
                        };

                        if (parkAuthConfig.AuthChannels.Contains(AuthChannel.AliPay) && !string.IsNullOrWhiteSpace(order.PlateNo) && order.OrderPrice <= 500 * 100)
                        {
                            #region 进行车牌代扣状态查询
                            if (enterInfo == null)
                            {
                                enterInfo = await enterInfoRepo.GetEnterInfo(order.MallID, order.ParkID, order.PlateNo);
                            }
                            if (enterInfo != null && await CanUseOrder(enterInfo, AuthChannel.AliPay))
                            {
                                AlipayParkService alipayParkService = new AlipayParkService(mallID: order.MallID, appid: "", privatekey: "", publickey: "");
                                //支付宝代扣状态同步
                                var agreementStatus = await alipayParkService.AgreementQuery(car_number: order.PlateNo);
                                if (agreementStatus.Code == 1 && agreementStatus.Data.agreement_status.Equals("0"))
                                {
                                    parkingExtenssion.AliParkingId = park.ThirdPayParkID;
                                    isSupportAli = true;
                                    parkingExtenssion.StartTime = enterInfo.InTime;
                                    parkingExtenssion.PlateColor = WXPayPonitService.getPlateNoColor(order.PlateNo);
                                    parkingExtenssion.PlateColorType = WXPayPonitService.getPlateNoColorType(order.PlateNo);
                                    parkingExtenssion.AliSerialNo = enterInfo.AuthDetail.First(x => x.AuthChannel == AuthChannel.AliPay).ThirdID;
                                    parkingExtenssion.AllowNoSecPay = true;
                                }
                            }
                            #endregion
                        }

                        if (parkAuthConfig.AuthChannels.Contains(AuthChannel.WeiXinPay))
                        {
                            #region 车场支持微信免密的时候，进行车牌代扣状态查询
                            if (parkAuthConfig.IsSupportNoPwdPay && !string.IsNullOrWhiteSpace(order.PlateNo))
                            {
                                var statusRes = await BindCarService.GetWXStatus(order.MallID, park.ID, order.FWSIdentity, order.PlateNo);
                                if (statusRes.Code == 1 && string.IsNullOrWhiteSpace(statusRes.Data))
                                {
                                    isSupportWX = true;
                                }
                            }
                            #endregion
                            parkingExtenssion.AllowWxNoSecPay = true;
                            parkingExtenssion.CanUseWxSecPay = isSupportWX;
                        }

                        if (parkAuthConfig.AuthChannels.Contains(AuthChannel.WXPayPointPark))
                        {
                            #region 车场支持微信支付分免密的时候，进行车牌代扣状态查询
                            if (parkAuthConfig.IsSupportNoPwdPay && !string.IsNullOrWhiteSpace(order.PlateNo))
                            {
                                if (enterInfo == null)
                                {
                                    enterInfo = await enterInfoRepo.GetEnterInfo(order.MallID, order.ParkID, order.PlateNo);
                                }
                                if (enterInfo != null && await CanUseOrder(enterInfo, AuthChannel.WXPayPointPark) && order.UID > 0)
                                {
                                    var statusRes = await bindCarService.GetWXPayPointStatus(order.MallID, park.ID, order.UID, order.PlateNo);
                                    if (statusRes.Code == 1)
                                    {
                                        isSupportWX = true;
                                    }
                                }
                            }
                            #endregion
                            if (isSupportWX)
                            {
                                if (enterInfo != null && await CanUseOrder(enterInfo, AuthChannel.WXPayPointPark))
                                {
                                    parkingExtenssion.StartTime = enterInfo.InTime;
                                    parkingExtenssion.EndTime = DateTime.Now;
                                    parkingExtenssion.CarNumber = order.PlateNo;
                                    parkingExtenssion.ParkingId = order.ParkName;
                                    parkingExtenssion.ChargingTime = order.ParkingMinutes * 60;
                                    parkingExtenssion.PlateColor = WXPayPonitService.getPlateNoColor(order.PlateNo);
                                    parkingExtenssion.ParkingEntryId = enterInfo.AuthDetail.First(x => x.AuthChannel == AuthChannel.WXPayPointPark).ThirdID;
                                    parkingExtenssion.DeviceId = order.ThirdParkCode;
                                    parkingExtenssion.ParkingName = order.ParkName;
                                }
                                else
                                {
                                    isSupportWX = false;
                                }
                            }
                            parkingExtenssion.AllowWxPointNosecPay = true;
                            parkingExtenssion.CanUseWxPointNosecPay = isSupportWX;
                        }

                        //增加执行状态
                        if (parkAuthConfig.AuthChannels.Contains(AuthChannel.CMB) && order.UID > 0)//因为查招行一定要有UID
                        {//招行代扣状态同步
                            CMBCarService cmbService = new CMBCarService();
                            await cmbService.GetCMBPayParam(order.MallID, order.ParkID);
                            var cmsStatus = await cmbService.QueryState(order.MallID, order.UID);
                            //此处和其他地方不同，需要多增加一条车主平台记录
                            if (cmsStatus.Code == 1 && cmsStatus.Data != null && cmsStatus.Data == "Y")
                            {
                                parkingExtenssion.AllowCmbNoSecPay = true;
                            }
                            else
                            {
                                parkingExtenssion.AllowCmbNoSecPay = false;
                            }
                        }

                        if (parkAuthConfig.AuthChannels.Contains(AuthChannel.JDPAY) && order.UID > 0)
                        {//代扣状态同步
                            JDPayCarService cmbService = new JDPayCarService();
                            await cmbService.GetJDPayParam(order.MallID, order.ParkID);
                            var cmsStatus = await cmbService.QueryState(order.MallID, order.UID);
                            parkingExtenssion.AllowJdNoSecPay = false;
                            //此处和其他地方不同，需要多增加一条车主平台记录
                            if (cmsStatus.Code == 1 && cmsStatus.Data != null && cmsStatus.Data == "Y")
                            {
                                var model = await cmbService.GetCUPBindStatus(new JDPayBindInfoRequest() { MallID = order.MallID, UID = order.UID });
                                if (model != null && model.Data != null && !string.IsNullOrWhiteSpace(model.Data.SignId))
                                {
                                    parkingExtenssion.AllowJdNoSecPay = true;
                                    parkingExtenssion.JdNoSecAgrNo = model.Data.SignId;
                                }
                            }
                        }

                        payOrder.ParkingExtend = parkingExtenssion;
                    }
                    PayResponse<PayOrderResponse> createPayOrder = new PayResponse<PayOrderResponse>();
                    try
                    {
                        createPayOrder = await PayService.Instance.CreatePayOrderAsync(payOrder);
                        if (createPayOrder.Code != 1)
                        {
                            //订单设置：交易失败
                            await parkFeeOrderRepo.FindOneAndUpdateAsync(x => x.ID == order.ID, x => x.Set(u => u.ParkOrderStatus, ParkOrderStatus.Fail).Set(u => u.UpdateTime, DateTime.Now), writeConcern: WriteConcern.Acknowledged);
                            // 创建退款单
                            //parkDeduService.CreateRefundOrder(order.OrderTradeNo, 0, string.Format("业务系统--->创建支付中心支付单失败，原因：{0}，创建回滚单", createPayOrder.Message), "发起支付失败", order);
                            await parkDeduService.CreateRefundOrder(order.OrderTradeNo, 0, $"{busi_prefix}向支付中心申请创建支付单，支付单创建失败", "发起支付失败", order);
                            //result.Code = createPayOrder.Code;
                            //result.Message = createPayOrder.Message;
                            result.Code = Code.CodeEnum.CreatePayOrderFail.GetValue();
                            result.Message = Code.CodeEnum.CreatePayOrderFail.GetDesc();
                            return result;
                        }
                    }
                    catch (Exception ex)
                    {
                        //订单设置：交易失败
                        await parkFeeOrderRepo.FindOneAndUpdateAsync(x => x.ID == order.ID, x => x.Set(u => u.ParkOrderStatus, ParkOrderStatus.Fail).Set(u => u.UpdateTime, DateTime.Now), writeConcern: WriteConcern.Acknowledged);
                        // 创建退款单
                        //parkDeduService.CreateRefundOrder(order.OrderTradeNo, 0, string.Format("业务系统--->创建支付中心支付单失败，原因：{0}，创建回滚单", createPayOrder.Message), "发起支付失败", order);
                        await parkDeduService.CreateRefundOrder(order.OrderTradeNo, 0, $"{busi_prefix}向支付中心申请创建支付单，支付单创建失败", "发起支付失败", order);
                        //result.Code = createPayOrder.Code;
                        //result.Message = createPayOrder.Message;
                        result.Code = Code.CodeEnum.CreatePayOrderFail.GetValue();
                        result.Message = Code.CodeEnum.CreatePayOrderFail.GetDesc();
                        return result;
                    }
                    result.Data.PayOrderId = createPayOrder.Data.PayOrderId;
                    await parkFeeOrderRepo.FindOneAndUpdateAsync(x => x.ID == order.ID, x => x.Set(u => u.PayOrderID, result.Data.PayOrderId).Set(u => u.UpdateTime, DateTime.Now));
                    //await parkFeeOrderLogRepo.InsertAsync(new ParkFeeOrderLog(order, string.Format("业务系统--->创建支付中心支付单,更新PayOrderID为{0}", result.Data.PayOrderId)));
                    await parkFeeOrderLogRepo.InsertAsync(new ParkFeeOrderLog(order, $"{busi_prefix}向支付中心申请创建支付单，支付单创建成功"));
                    #endregion
                }
            }
            catch (Exception ex)
            {
                result.Code = Mall.Code.CodeEnum.Error.GetValue();
                result.Message = ex.Message;
                return result;
            }
            sw.Stop();
            long milliseconds = sw.ElapsedMilliseconds;
            return result;
        }

        /// <summary>
        ///  
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<PayParkFeeV3Response> TDPayParkFeeV31(PayParkFeeV3Request request)
        {
            System.Diagnostics.Stopwatch sw = new System.Diagnostics.Stopwatch();
            sw.Start();
            PayParkFeeV3Response result = new PayParkFeeV3Response() { Data = new PayParkFeeV3Model() };
            ParkFeeOrderLog log = null;
            ParkFeeOrder order = null;
            EnterInfo enterInfo = null;

            if (request == null || request.MallID <= 0 || request.ParkID <= 0)
            {
                result.Code = Mall.Code.CodeEnum.ParamsError.GetValue();
                result.Message = Mall.Code.CodeEnum.ParamsError.GetDesc();
                return result;
            }

            try
            {
                var park = await parkRepo.GetAsync(x => x.ID == request.ParkID && x.MallID == request.MallID);
                if (park == null)
                {
                    result.Code = Code.CodeEnum.ParkNotExsit.GetValue();
                    result.Message = Code.CodeEnum.ParkNotExsit.GetDesc();
                    return result;
                }
                ///车牌号判断
                //if (!CommonUtil.IsVehicleNumber(request.PlateNo))
                //{
                //    result.Code = Code.CodeEnum.PlateNoError.GetValue();
                //    result.Message = Code.CodeEnum.PlateNoError.GetDesc();
                //    return result;
                //}
                if (request.OrderID == 0)
                {
                    if (request.UID > 0)
                    {
                        ParkFeeOrder waitPayOrder = await parkFeeOrderRepo.GetAsync(x => x.MallID == request.MallID && x.UID == request.UID && x.OrderStatus == Enum.PayOrderStatus.WaitPay && x.VerifyStatus == Enum.VerifyStatus.VerifySuccess && x.CreateTime > DateTime.Now.AddMinutes(-Mc.Park.Service.ConfigUtil.ExpireMinutes));
                        if (waitPayOrder != null)
                        {
                            if ((!string.IsNullOrWhiteSpace(request.PlateNo) && waitPayOrder.PlateNo == request.PlateNo)
                                || (!string.IsNullOrWhiteSpace(request.Barcode) && waitPayOrder.Barcode == request.Barcode))
                            {
                                result.Code = Code.CodeEnum.WaitPayOrderExist.GetValue();
                                result.Message = Code.CodeEnum.WaitPayOrderExist.GetDesc();
                                return result;
                            }
                        }
                    }
                }
                else
                {
                    order = await parkFeeOrderRepo.GetAsync(x => x.MallID == request.MallID && x.ID == request.OrderID);
                    if (order == null)
                    {
                        result.Code = Code.CodeEnum.OrderNotExsit.GetValue();
                        result.Message = Code.CodeEnum.OrderNotExsit.GetDesc();
                        return result;
                    }
                    if ((DateTime.Now - order.CreateTime).TotalMinutes > Mc.Park.Service.ConfigUtil.ExpireMinutes)
                    {
                        result.Code = Code.CodeEnum.OrderOut.GetValue();
                        result.Message = Code.CodeEnum.OrderOut.GetDesc();
                        return result;
                    }
                    if (string.IsNullOrEmpty(request.PlateNo))
                    {
                        request.PlateNo = order.PlateNo;
                    }
                }
                MallCardCModel mallCardModel = null;

                if (request.UID > 0)
                {
                    try
                    {
                        MallCardGetResponse mallCardRes = await Mc.ClientUser.Service.StandardClient.APIClient.GetInstance.GetMallCardAsync(new MallCardGetRequest() { MallID = request.MallID, UserID = request.UID, ISRealBonus = false });
                        mallCardModel = mallCardRes.Data;
                    }
                    catch (Exception)
                    {
                    }
                }

                var parkFeeRes = await _GetParkFee(request.MallID, request.ParkID, request.UID, request.PlateNo, request.Barcode, request.FreeMinutes, request.FreeAmount, park, mallCardModel);
                if (parkFeeRes.Code != 1)
                {
                    result.Code = parkFeeRes.Code;
                    result.Message = parkFeeRes.Message;
                    return result;
                }
                var parkFee = parkFeeRes.Data;

                if (!park.IsShowParkZeroPay && parkFee.ParkingFee == 0)
                {
                    result.Code = Code.CodeEnum.ZeroOrder.GetValue();
                    result.Message = Code.CodeEnum.ZeroOrder.GetDesc();
                    return result;
                }

                var parkNeedPay = Math.Max(request.OrderPrice - request.ChargeAmount, 0);
                if (parkFee.NeedPayAmount != parkNeedPay)
                {
                    result.Code = Code.CodeEnum.OrderPriceError.GetValue();
                    result.Message = Code.CodeEnum.OrderPriceError.GetDesc();
                    return result;
                }

                #region 校验优惠传入值
                // 0408 目前前端处理优惠的方式，对下拉选择的优惠进行了汇总计算，导致下拉RightsType失效，前端没有传入对应标识下拉选择的字段，只能通过RightsID的数量值来进行区分。
                if (request.RightsModelList?.Count > 0)
                {
                    #region 检查绑定使用优惠按钮

                    if (!string.IsNullOrWhiteSpace(request.PlateNo))
                    {
                        var mallRights = await mallRightsRepo.GetAsync(x => x.mallID == request.MallID);
                        if (mallRights != null && mallRights.IsRightsUsedOnlyByMember)
                        {
                            if (request.UID > 0)
                            {
                                var bindCar = await bindCarInfoRepo.GetAsync(x => x.UID == request.UID && x.PlateNo == request.PlateNo && x.MallID == request.MallID && x.IsDel == false);
                                if (bindCar == null)
                                {
                                    result.Code = Code.CodeEnum.NotHasedItem.GetValue();
                                    result.Message = "请确认车辆绑定信息，再使用权益";
                                    return result;
                                }
                            }
                            else
                            {
                                result.Code = Code.CodeEnum.NotHasedItem.GetValue();
                                result.Message = "请确认车辆绑定信息，再使用权益";
                                return result;
                            }
                        }
                    }

                    #endregion

                    var rTotalFreeAmount = 0;
                    var rTotalFreeMinutes = 0;
                    var rTotalChargeAmount = 0;

                    #region 检验优惠单项是否存在重复
                    var orderRecordHas = request.RightsModelList.Select(x => x.OrderRecord);
                    if (orderRecordHas.Count() != orderRecordHas.Distinct().Count())
                    {
                        result.Code = Code.CodeEnum.OrderPriceError.GetValue();
                        result.Message = Code.CodeEnum.OrderPriceError.GetDesc() + "discount error";
                        return result;
                    }
                    #endregion
                    request.RightsModelList.ForEach(item =>
                    {
                        if (item.RuleShowType == 2)
                        {
                            rTotalChargeAmount += item.Amount;
                        }
                        else
                        {
                            if (item.RightsID.Split(',').Length > 1)
                            {
                                rTotalFreeAmount += item.Amount;
                                rTotalFreeMinutes += item.Minutes;
                            }
                            else
                            {
                                if (item.RightsType == 0)
                                {
                                    rTotalFreeAmount += item.Amount;
                                }
                                else if (item.RightsType == 1)
                                {
                                    rTotalFreeMinutes += item.Minutes;
                                }
                            }
                        }
                    });
                    if (request.FreeAmount != rTotalFreeAmount || request.FreeMinutes != rTotalFreeMinutes || request.ChargeAmount != rTotalChargeAmount)
                    {
                        result.Code = Code.CodeEnum.OrderPriceError.GetValue();
                        result.Message = Code.CodeEnum.OrderPriceError.GetDesc() + "error";
                        return result;
                    }
                }
                else if ((request.FreeAmount > 0 || request.FreeMinutes > 0) && order == null)
                {
                    result.Code = Code.CodeEnum.OrderPriceError.GetValue();
                    result.Message = Code.CodeEnum.OrderPriceError.GetDesc() + "error";
                    return result;
                }

                #endregion

                string orderTradeNoFirst = string.Empty;
                #region 铜盾
                string province = string.Empty;
                string city = string.Empty;
                if (!string.IsNullOrWhiteSpace(request.PlateNo))
                {
                    LicensePlateAnalyzer.TryParse(request.PlateNo, out province, out city);
                }
                StringBuilder ext_discount_methods = new StringBuilder();
                StringBuilder ext_points_count = new StringBuilder();
                StringBuilder ext_deduct_points = new StringBuilder();
                StringBuilder ext_coupon_type = new StringBuilder();
                try
                {
                    if (request.RightsModelList?.Count > 0)
                    {
                        ext_discount_methods.Append($"{String.Join(",", request.RightsModelList.Select(x => x.RightsName).ToArray())}");
                        // 使用的积分数
                        var deductPoints = request.RightsModelList.Where(x => x.DiscountDetailType == 1)
                            .Select(x => {
                                int.TryParse(x.RightsID, out int result);
                                return result;
                            })
                            .Sum();
                        ext_deduct_points.Append($"{deductPoints}");
                        var deductCouponList = request.RightsModelList.Where(x => x.DiscountDetailType == 2).ToList();
                        if (deductCouponList?.Count > 0)
                        {
                            // 统计同时满足两种条件的优惠券数量
                            int amountCouponCount = 0;
                            int minutesCouponCount = 0;
                            foreach (var coupon in deductCouponList)
                            {
                                if (coupon.Amount > 0) amountCouponCount++;
                                if (coupon.Minutes > 0) minutesCouponCount++;
                            }

                            // 动态构建券类型字符串
                            if (amountCouponCount > 0)
                            {
                                ext_coupon_type.Append("金额券");
                            }

                            if (minutesCouponCount > 0)
                            {
                                if (amountCouponCount > 0)
                                    ext_coupon_type.Append("、"); // 如果已有金额券，添加分隔符

                                ext_coupon_type.Append("时长券");
                            }
                        }
                    }
                    else
                    {
                        ext_discount_methods.Append("无优惠");
                        ext_deduct_points.Append("");
                    }
                    ext_points_count.Append($"{mallCardModel?.Bonus}");
                }
                catch { }
                // 铜盾处理
                Mc.Park.Service.ContractModel.TONGDUN.Ext ext = new Mc.Park.Service.ContractModel.TONGDUN.Ext()
                {
                    ext_plate_number = request.PlateNo,
                    ext_plate_province = province,
                    ext_platep_city = city,
                    ext_discount_methods = ext_discount_methods.ToString(),
                    ext_points_count = ext_points_count.ToString(),
                    ext_deduct_points = ext_deduct_points.ToString(),
                    ext_coupon_type = ext_coupon_type.ToString(),
                    ext_account_level = mallCardModel?.CardTitle,
                    ext_is_member = mallCardModel == null ? "否" : "是"
                };
               
                if (null != order)
                {
                    orderTradeNoFirst = order.OrderTradeNo;
                }
                else
                {
                    orderTradeNoFirst = await IncrementedService.GetInstance.GetOrderTradeNo(park.MallID, PayType.NoSelect);
                }
                TDIdentifyUtil.Intercept(request.MallID, (request.UID > 0 ? request.UID.ToString() : request.UUID), 2, ext, mallCardModel?.Mobile, orderTradeNoFirst, request.OrderPrice / 100.0);

                #endregion

                #region 创建订单

                if (order == null)
                {
                    var freeMinutesCvrAmount = Math.Round(parkFee.FreeAmount - request.FreeAmount, 2, MidpointRounding.AwayFromZero);
                    freeMinutesCvrAmount = freeMinutesCvrAmount < 0 ? 0 : freeMinutesCvrAmount;

                    order = await _CreateOrder(string.IsNullOrWhiteSpace(parkFee.PlateNo) ? request.PlateNo : parkFee.PlateNo, parkFee.FeeId, parkFee.NeedPayAmount + request.ChargeAmount, parkFee.PaidAmount,
                        parkFee.ParkingFee, parkFee.ParkingTotalFee, parkFee.ParkingMinutes, parkFee.EntryTime.ToString("yyyy-MM-dd HH:mm:ss"), "", PayType.NoSelect, park, "", 2, orderTradeNoFirst);
                    order.FreeMinutes = request.FreeMinutes;
                    order.FreeMinutesValue = freeMinutesCvrAmount;//< 0 ? 0 : freeMinutesCvrAmount;
                    order.FreeAmount = parkFee.FreeAmount;
                    order.ChargeAmount = request.ChargeAmount;
                    order.Barcode = string.IsNullOrWhiteSpace(parkFee.Barcode) ? request.Barcode : parkFee.Barcode;

                    //add by wulefu 201811-15
                    order.TotalDiscount = (int)(order.ParkingFee - (order.OrderPrice - order.ChargeAmount));

                    //order.Extensions = parkFeeRes.Data.Extension;//.First(o => o.Key.Equals("ThirdPartyResponse")).Value;
                    order.FeeAttachID = parkFee.FeeAttachID;
                    order.UID = request.UID;
                    order.OpenId = request.OpenId;
                    order.FWSIdentity = request.MCOpenId;
                    order.UUID = request.UUID;
                    order.AuthApplyId = request.AuthApplyId ?? "";
                    order.CarInputType = request.CarInputType;

                    //当没有会员时，单独取一下用户
                    UserGetResponse user = new UserGetResponse();
                    if (mallCardModel == null || (mallCardModel != null && string.IsNullOrEmpty(mallCardModel.Mobile)))
                    {
                        try
                        {
                            user = await Mc.ClientUser.Service.StandardClient.APIClient.GetInstance.GetUserAsync(new UserGetRequest() { MallID = request.MallID, UID = request.UID });
                            if (!(user.Code == 1 && user.Data != null))
                            {
                                // 查出用户不正常
                                order.UID = 0;
                                request.UID = 0;
                            }
                        }
                        catch (Exception ex)
                        {
                            // 异常的时候也清空
                            order.UID = 0;
                            request.UID = 0;
                        }
                    }
                    order.MemberInfo = new ParkMemberInfo(
                        mallCardModel != null && !string.IsNullOrWhiteSpace(mallCardModel.Mobile) ? mallCardModel.Mobile : (user.Code == 1 && user.Data != null ? user.Data.Mobile : ""),
                        mallCardModel != null && !string.IsNullOrWhiteSpace(mallCardModel.Mobile) ? mallCardModel.Mobile : (user.Code == 1 && user.Data != null ? user.Data.Mobile : ""),
                        mallCardModel != null ? mallCardModel.RefID : "",
                        mallCardModel != null ? mallCardModel.CardNo : "",
                        mallCardModel != null ? mallCardModel.CardTitle : "",
                        mallCardModel != null ? mallCardModel.Bonus : 0
                    );
                    order.ParkOrderStatus = ParkOrderStatus.WaitPay;// add by wulefu 2018-04-20

                    #region 订单中增加流水号
                    //add by wulefu 2018-04-20
                    enterInfo = await enterInfoRepo.GetAsync(x => x.MallID == order.MallID && x.PlateNo == order.PlateNo && x.ParkID == order.ParkID && x.CarStatus == 1, null, x => x.ID, SortType.Descending);
                    if (enterInfo != null)
                    {
                        order.SerialNumber = enterInfo.GlobalSerialNumber;
                        order.ThirdSerialNumber = enterInfo.TradeID;
                    }
                    #endregion

                    await parkFeeOrderRepo.InsertAsync(order, MongoDB.Driver.WriteConcern.Acknowledged);
                    log = new ParkFeeOrderLog(order, $"{busi_prefix}用户确认订单，成功创建停车场订单");
                    await parkFeeOrderLogRepo.InsertAsync(log);

                    #region 成功创建订单后，把车牌放进无感停车禁止的缓存中
                    try
                    {
                        string cacheKey = string.Format("ParkNoSec_{0}_{1}", request.MallID, request.PlateNo);
                        //if (Cache.ParkPayCache.Instance.Get(cacheKey) == null)
                        //{
                        int VehicleIsInPayMinutes = ConfigUtil.EnvironmentType == 2 ? 390 : 60;// 390s过期
                        var cacheObj = new CacheEntity.ParkPayCache_CE(request.MallID, cacheKey, true);
                        await Cache.ParkPayCache.Instance.SetAsync(cacheObj, DateTimeOffset.Now.AddSeconds(VehicleIsInPayMinutes));
                        //}
                    }
                    catch (Exception e)
                    {
                    }
                    #endregion

                    #region 核销权益
                    if (((request.FreeMinutes > 0 || request.FreeAmount > 0) && request.RightsModelList?.Count > 0 && request.RightsModelList.Count(x => x.RuleShowType != 2) > 0) || (request.ChargeAmount >= 0 && request.RightsModelList?.Count > 0 && request.RightsModelList.Count(x => x.RuleShowType == 2) > 0))
                    {
                        var deduParkFeeRes = await DeduParkFeeDiscountListV31(request.MallID, request.ParkID, request.UID, order, request.RightsModelList, FreeAmount: request.FreeAmount, FreeMinutes: request.FreeMinutes, ChargeAmount: request.ChargeAmount);
                        if (deduParkFeeRes.Code != 1)
                        {
                            // 创建退款单
                            var refundOrder = await parkDeduService.CreateRefundOrder(order.OrderTradeNo, 0, $"{busi_prefix}交易失败，订单准备回滚", "抵扣核销失败", order);
                            return deduParkFeeRes;
                        }
                    }
                    else
                    {
                        log = new ParkFeeOrderLog(order, $"{busi_prefix}用户未使用任何优惠规则");
                        await parkFeeOrderLogRepo.InsertAsync(log);
                    }

                    #endregion

                    //更新order表
                    order.VerifyStatus = Enum.VerifyStatus.VerifySuccess;
                    await parkFeeOrderRepo.UpdateOneAsync(x => x.ID == order.ID, order, writeConcern: WriteConcern.Acknowledged);
                    if ((request.FreeMinutes > 0 || request.FreeAmount > 0) && request.RightsModelList?.Count > 0)
                    {
                        var desc = $"{busi_prefix}订单所有优惠规则核销成功";
                        log = new ParkFeeOrderLog(order, desc);
                        await parkFeeOrderLogRepo.InsertAsync(log);
                    }
                }
                #endregion

                result.Data.OrderID = order.ID;
                //测试代码
                //if (order.MemberInfo!=null && order.MemberInfo.Mobile == "15901996270")
                //{
                //    await parkFeeService.PayParkFeeNotifyV2(order.OrderTradeNo, order.OrderPrice, "", DateTime.Now, PayType.NoSelect, order);
                //    return result;
                //}
                if (order.OrderPrice == 0 && !park.IsSupportZeroPay)
                {
                    await parkFeeService.PayParkFeeNotifyV2(order.OrderTradeNo, order.OrderPrice + order.ChargeAmount, "", DateTime.Now, Enum.PayType.NoSelect, order);
                }
                else
                {
                    bool isSupportWX = false;//车场和个人车牌是否满足微信免密支付
                    bool isSupportAli = false;

                    #region 请求支付中心生成支付订单
                    PayOrderRequest payOrder = new PayOrderRequest();
                    payOrder.OrderNo = order.OrderTradeNo;
                    payOrder.Amount = (decimal)order.OrderPrice / (decimal)100.0;
                    payOrder.MallId = order.MallID;
                    payOrder.OrderDes = string.Format("停车费用-{1}-{2}-{0}元", payOrder.Amount, order.MallName, order.PlateNo);
                    //payOrder.Body = new Dictionary<string, string>();
                    //payOrder.Body.Add("项目", order.MallName.ToString());
                    //payOrder.Body.Add("费用", payOrder.Amount.ToString());
                    if (string.IsNullOrEmpty(order.PlateNo))
                    {
                        //payOrder.Body.Add("小票号", order.Barcode.ToString());
                        payOrder.ExtendStr = "{\"小票号\":\"" + order.Barcode + "\",\"时长\":\"" + order.ParkingMinutes + "分钟\",\"费用\":\"" + payOrder.Amount + "元\"}";//详细
                    }
                    else
                    {
                        //payOrder.Body.Add("车牌号", order.PlateNo.ToString());
                        payOrder.ExtendStr = "{\"车牌号\":\"" + order.PlateNo + "\",\"时长\":\"" + order.ParkingMinutes + "分钟\",\"费用\":\"" + payOrder.Amount + "元\"}";//详细
                    }
                    payOrder.UserId = order.UID;
                    payOrder.ExpireMintues = Mc.Park.Service.ConfigUtil.ExpireMinutes; //订单过期时间
                    payOrder.PayTarget = 3;
                    payOrder.ReturnUrl = string.Concat(request.ReturnUrl, order.ID, "&orid=", order.ID);
                    payOrder.CreateTime = DateTime.Now;
                    payOrder.RouteParam = new Dictionary<string, string>();
                    payOrder.RouteParam.Add("ParkID", order.ParkID.ToString());
                    payOrder.RouteParam.Add("parkingid", order.ParkID.ToString());

                    //edit by wulefu 2018-09-14 主动支付中支持无感支付
                    var parkAuthConfig = await parkAuthConfigRepo.GetAsync(x => x.MallID == park.MallID && x.ParkID == park.ID);
                    if (parkAuthConfig == null)
                    {
                        //add by wulefu 2018-01-31产品需要传车场ID
                        payOrder.ParkingExtend = new ParkingExtenssion()
                        {
                            AllowNoSecPay = false,
                            CarNumber = order.PlateNo,
                            ParkingId = order.ParkID.ToString(),
                            AliParkingId = park.ThirdPayParkID,
                            CanUseWxSecPay = isSupportWX,
                            ChargingTime = order.ParkingMinutes * 60,
                            ParkPlace = park.MallAddress,
                            FeeID = order.FeeID,
                            DelayTime = (int)park.DelayTime
                        };
                    }
                    else
                    {
                        var parkingExtenssion = new ParkingExtenssion()
                        {
                            AllowNoSecPay = false,
                            AllowWxNoSecPay = false,
                            CanUseWxSecPay = false,
                            CarNumber = order.PlateNo,
                            ParkingId = order.ParkID.ToString(),
                            AliParkingId = park.ThirdPayParkID,
                            ChargingTime = order.ParkingMinutes * 60,
                            ParkPlace = park.MallAddress,
                            EndTime = DateTime.Now,
                            FeeID = order.FeeID,
                            DelayTime = (int)park.DelayTime
                        };

                        if (parkAuthConfig.AuthChannels.Contains(AuthChannel.AliPay) && !string.IsNullOrWhiteSpace(order.PlateNo) && order.OrderPrice <= 500 * 100)
                        {
                            #region 进行车牌代扣状态查询
                            if (enterInfo == null)
                            {
                                enterInfo = await enterInfoRepo.GetEnterInfo(order.MallID, order.ParkID, order.PlateNo);
                            }
                            if (enterInfo != null && await CanUseOrder(enterInfo, AuthChannel.AliPay))
                            {
                                AlipayParkService alipayParkService = new AlipayParkService(mallID: order.MallID, appid: "", privatekey: "", publickey: "");
                                //支付宝代扣状态同步
                                var agreementStatus = await alipayParkService.AgreementQuery(car_number: order.PlateNo);
                                if (agreementStatus.Code == 1 && agreementStatus.Data.agreement_status.Equals("0"))
                                {
                                    parkingExtenssion.AliParkingId = park.ThirdPayParkID;
                                    isSupportAli = true;
                                    parkingExtenssion.StartTime = enterInfo.InTime;
                                    parkingExtenssion.PlateColor = WXPayPonitService.getPlateNoColor(order.PlateNo);
                                    parkingExtenssion.PlateColorType = WXPayPonitService.getPlateNoColorType(order.PlateNo);
                                    parkingExtenssion.AliSerialNo = enterInfo.AuthDetail.First(x => x.AuthChannel == AuthChannel.AliPay).ThirdID;
                                    parkingExtenssion.AllowNoSecPay = true;
                                }
                            }
                            #endregion
                        }

                        if (parkAuthConfig.AuthChannels.Contains(AuthChannel.WeiXinPay))
                        {
                            #region 车场支持微信免密的时候，进行车牌代扣状态查询
                            if (parkAuthConfig.IsSupportNoPwdPay && !string.IsNullOrWhiteSpace(order.PlateNo))
                            {
                                var statusRes = await BindCarService.GetWXStatus(order.MallID, park.ID, order.FWSIdentity, order.PlateNo);
                                if (statusRes.Code == 1 && string.IsNullOrWhiteSpace(statusRes.Data))
                                {
                                    isSupportWX = true;
                                }
                            }
                            #endregion
                            parkingExtenssion.AllowWxNoSecPay = true;
                            parkingExtenssion.CanUseWxSecPay = isSupportWX;
                        }

                        if (parkAuthConfig.AuthChannels.Contains(AuthChannel.WXPayPointPark))
                        {
                            #region 车场支持微信支付分免密的时候，进行车牌代扣状态查询
                            if (parkAuthConfig.IsSupportNoPwdPay && !string.IsNullOrWhiteSpace(order.PlateNo))
                            {
                                if (enterInfo == null)
                                {
                                    enterInfo = await enterInfoRepo.GetEnterInfo(order.MallID, order.ParkID, order.PlateNo);
                                }
                                if (enterInfo != null && await CanUseOrder(enterInfo, AuthChannel.WXPayPointPark) && order.UID > 0)
                                {
                                    var statusRes = await bindCarService.GetWXPayPointStatus(order.MallID, park.ID, order.UID, order.PlateNo);
                                    if (statusRes.Code == 1)
                                    {
                                        isSupportWX = true;
                                    }
                                }
                            }
                            #endregion
                            if (isSupportWX)
                            {
                                if (enterInfo != null && await CanUseOrder(enterInfo, AuthChannel.WXPayPointPark))
                                {
                                    parkingExtenssion.StartTime = enterInfo.InTime;
                                    parkingExtenssion.EndTime = DateTime.Now;
                                    parkingExtenssion.CarNumber = order.PlateNo;
                                    parkingExtenssion.ParkingId = order.ParkName;
                                    parkingExtenssion.ChargingTime = order.ParkingMinutes * 60;
                                    parkingExtenssion.PlateColor = WXPayPonitService.getPlateNoColor(order.PlateNo);
                                    parkingExtenssion.ParkingEntryId = enterInfo.AuthDetail.First(x => x.AuthChannel == AuthChannel.WXPayPointPark).ThirdID;
                                    parkingExtenssion.DeviceId = order.ThirdParkCode;
                                    parkingExtenssion.ParkingName = order.ParkName;
                                }
                                else
                                {
                                    isSupportWX = false;
                                }
                            }
                            parkingExtenssion.AllowWxPointNosecPay = true;
                            parkingExtenssion.CanUseWxPointNosecPay = isSupportWX;
                        }

                        //增加执行状态
                        if (parkAuthConfig.AuthChannels.Contains(AuthChannel.CMB) && order.UID > 0)//因为查招行一定要有UID
                        {//招行代扣状态同步
                            CMBCarService cmbService = new CMBCarService();
                            await cmbService.GetCMBPayParam(order.MallID, order.ParkID);
                            var cmsStatus = await cmbService.QueryState(order.MallID, order.UID);
                            //此处和其他地方不同，需要多增加一条车主平台记录
                            if (cmsStatus.Code == 1 && cmsStatus.Data != null && cmsStatus.Data == "Y")
                            {
                                parkingExtenssion.AllowCmbNoSecPay = true;
                            }
                            else
                            {
                                parkingExtenssion.AllowCmbNoSecPay = false;
                            }
                        }

                        if (parkAuthConfig.AuthChannels.Contains(AuthChannel.JDPAY) && order.UID > 0)
                        {//代扣状态同步
                            JDPayCarService cmbService = new JDPayCarService();
                            await cmbService.GetJDPayParam(order.MallID, order.ParkID);
                            var cmsStatus = await cmbService.QueryState(order.MallID, order.UID);
                            parkingExtenssion.AllowJdNoSecPay = false;
                            //此处和其他地方不同，需要多增加一条车主平台记录
                            if (cmsStatus.Code == 1 && cmsStatus.Data != null && cmsStatus.Data == "Y")
                            {
                                var model = await cmbService.GetCUPBindStatus(new JDPayBindInfoRequest() { MallID = order.MallID, UID = order.UID });
                                if (model != null && model.Data != null && !string.IsNullOrWhiteSpace(model.Data.SignId))
                                {
                                    parkingExtenssion.AllowJdNoSecPay = true;
                                    parkingExtenssion.JdNoSecAgrNo = model.Data.SignId;
                                }
                            }
                        }

                        payOrder.ParkingExtend = parkingExtenssion;
                    }
                    PayResponse<PayOrderResponse> createPayOrder = new PayResponse<PayOrderResponse>();
                    try
                    {
                        createPayOrder = await PayService.Instance.CreatePayOrderAsync(payOrder);
                        if (createPayOrder.Code != 1)
                        {
                            //订单设置：交易失败
                            await parkFeeOrderRepo.FindOneAndUpdateAsync(x => x.ID == order.ID, x => x.Set(u => u.ParkOrderStatus, ParkOrderStatus.Fail).Set(u => u.UpdateTime, DateTime.Now), writeConcern: WriteConcern.Acknowledged);
                            // 创建退款单
                            //parkDeduService.CreateRefundOrder(order.OrderTradeNo, 0, string.Format("业务系统--->创建支付中心支付单失败，原因：{0}，创建回滚单", createPayOrder.Message), "发起支付失败", order);
                            await parkDeduService.CreateRefundOrder(order.OrderTradeNo, 0, $"{busi_prefix}向支付中心申请创建支付单，支付单创建失败", "发起支付失败", order);
                            //result.Code = createPayOrder.Code;
                            //result.Message = createPayOrder.Message;
                            result.Code = Code.CodeEnum.CreatePayOrderFail.GetValue();
                            result.Message = Code.CodeEnum.CreatePayOrderFail.GetDesc();
                            return result;
                        }
                    }
                    catch (Exception ex)
                    {
                        //订单设置：交易失败
                        await parkFeeOrderRepo.FindOneAndUpdateAsync(x => x.ID == order.ID, x => x.Set(u => u.ParkOrderStatus, ParkOrderStatus.Fail).Set(u => u.UpdateTime, DateTime.Now), writeConcern: WriteConcern.Acknowledged);
                        // 创建退款单
                        //parkDeduService.CreateRefundOrder(order.OrderTradeNo, 0, string.Format("业务系统--->创建支付中心支付单失败，原因：{0}，创建回滚单", createPayOrder.Message), "发起支付失败", order);
                        await parkDeduService.CreateRefundOrder(order.OrderTradeNo, 0, $"{busi_prefix}向支付中心申请创建支付单，支付单创建失败", "发起支付失败", order);
                        //result.Code = createPayOrder.Code;
                        //result.Message = createPayOrder.Message;
                        result.Code = Code.CodeEnum.CreatePayOrderFail.GetValue();
                        result.Message = Code.CodeEnum.CreatePayOrderFail.GetDesc();
                        return result;
                    }
                    result.Data.PayOrderId = createPayOrder.Data.PayOrderId;
                    await parkFeeOrderRepo.FindOneAndUpdateAsync(x => x.ID == order.ID, x => x.Set(u => u.PayOrderID, result.Data.PayOrderId).Set(u => u.UpdateTime, DateTime.Now));
                    //await parkFeeOrderLogRepo.InsertAsync(new ParkFeeOrderLog(order, string.Format("业务系统--->创建支付中心支付单,更新PayOrderID为{0}", result.Data.PayOrderId)));
                    await parkFeeOrderLogRepo.InsertAsync(new ParkFeeOrderLog(order, $"{busi_prefix}向支付中心申请创建支付单，支付单创建成功"));
                    #endregion
                }
            }
            catch (Exception ex)
            {
                if (ex is TDIdentifyException)
                {
                    throw;
                }
                result.Code = Mall.Code.CodeEnum.Error.GetValue();
                result.Message = ex.Message;
                return result;
            }
            sw.Stop();
            long milliseconds = sw.ElapsedMilliseconds;
            return result;
        }

        /// <summary>
        /// 优惠核销
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="parkID"></param>
        /// <param name="uid"></param>
        /// <param name="order"></param>
        /// <param name="rightsList">需要核销的优惠列表</param>
        /// <param name="dList"></param>
        /// <param name="mallCardModel">会员模型</param>
        /// <param name="isUseFall"></param>
        /// <param name="isCardFall"></param>
        /// <returns></returns>
        public async Task<PayParkFeeV3Response> DeduParkFeeDiscountListV31(long mallID, long parkID, long uid, ParkFeeOrder order, List<RightsModel> rightsList = null, List<DeductionLog> dList = null, MallCardCModel mallCardModel = null, bool isUseFall = false, bool isCardFall = false
            , double FreeAmount = 0, int FreeMinutes = 0, bool isNoSec = false, double ChargeAmount = 0)
        {
            PayParkFeeV3Response result = new PayParkFeeV3Response();
            ParkFeeOrderLog log = null;
            string memo = string.Empty;
            StringBuilder memo_two = new StringBuilder();
            memo_two.Append($"{busi_prefix}需核销用户选择权益：");
            StringBuilder deductMsg = new StringBuilder();
            if (order == null)
            {
                result.Code = Code.CodeEnum.OrderNotExsit.GetValue();
                result.Message = Code.CodeEnum.OrderNotExsit.GetDesc();
                return result;
            }
            if (rightsList?.Count == 0)
            {
                result.Code = 1;
                result.Message = "无优惠可用";
                return result;
            }
            StringBuilder sbOrderRecord = new StringBuilder();
            try
            {
                bool isDeduct = false;
              

                DeductDiscountResponse deduRes = await DiscountService.Client.ServiceClient.GetInstance.DeductDiscounts(new DeductDiscountRequest
                {
                    MallID = mallID,
                    BusiType = 0,
                    BusiID = parkID.ToString(),
                    BusinessID = order.ID.ToString(),
                    ParkId = parkID,
                    OrderId = order.ID,
                    UID = uid,
                    rightsList = rightsList,
                    RefID = (isUseFall ? Code.CodeEnum.Exception.GetDesc() : (mallCardModel != null ? mallCardModel.RefID : "")),
                    CardNo = (isUseFall ? Code.CodeEnum.Exception.GetDesc() : (mallCardModel != null ? mallCardModel.CardNo : "")),
                    Mobile = (isUseFall ? Code.CodeEnum.Exception.GetDesc() : (mallCardModel != null ? mallCardModel.Mobile : "")),
                    CardTitle = mallCardModel != null ? mallCardModel.CardTitle : "",
                    CardTypeID = mallCardModel != null ? (mallCardModel.CardTypeID ?? 0) : 0,
                    CardCode = mallCardModel != null ? mallCardModel.CardCode : "",
                    BindUID = order.PayChannel == 2 ? order.UID : 0,
                    isNoSec = isNoSec
                });
                //if (!(deduRes.Code == 1 && deduRes.Data != null && deduRes.Data.IsSuc))
                if (deduRes.Code == 1 && deduRes.Data != null)
                {
                    isDeduct = deduRes.Data.IsSuc;
                    foreach (var item in rightsList)
                    {
                        var deduItem = deduRes.Data.DeductResultList.FirstOrDefault(x => x.OrderRecord == item.OrderRecord);
                        var rightName = !string.IsNullOrWhiteSpace(deduItem.RightsName) ? deduItem.RightsName : item.RightsName;

                        #region 订单记录
                        // 只有核销成功的优惠进行订单表记录(核销超时也需要记录，便于回滚)
                        if (!isNoSec || (isNoSec && (deduItem.DeductStates == 1 || deduItem.DeductStates == 2)))
                        {
                            if (int.Parse(item.OrderRecord) <= 10)
                            {
                                SetModelValue($"StandardFeeIDs{item.OrderRecord}", item.RightsID, order);
                                SetModelValue($"StandardFeeName{item.OrderRecord}", rightName, order);
                                SetModelValue($"StandardFeeAmountOffest{item.OrderRecord}", item.Amount.ToString(), order);
                                SetModelValue($"StandardFeeTimeOffset{item.OrderRecord}", item.Minutes.ToString(), order);
                                SetModelValue($"StandardFeeRuleShowType{item.OrderRecord}", item.RuleShowType.ToString(), order);
                            }
                            else
                            {
                                SetModelValue($"CustomFeeIDs{item.OrderRecord}", item.RightsID, order);
                                SetModelValue($"CustomFeeName{item.OrderRecord}", rightName, order);
                                SetModelValue($"CustomFeeAmountOffest{item.OrderRecord}", item.Amount.ToString(), order);
                                SetModelValue($"CustomFeeTimeOffset{item.OrderRecord}", item.Minutes.ToString(), order);
                                SetModelValue($"CustomFeeRuleShowType{item.OrderRecord}", item.RuleShowType.ToString(), order);
                            }
                            #region 兼容以前版本，接口有使用order.DeductionDetails ,回滚时候会用到order.DeductionDetails
                            switch (item.OrderRecord)
                            {
                                case "1": order.DeductionDetails.Add(new DeductionDetail(Enum.DeductionType.Allowance, item.RightsID, item.Minutes, item.Amount, item.OrderRecord, rightName)); break;
                                case "2": order.DeductionDetails.Add(new DeductionDetail(Enum.DeductionType.Right, item.RightsID, item.Minutes, item.Amount, item.OrderRecord, rightName)); break;
                                case "3": order.DeductionDetails.Add(new DeductionDetail(Enum.DeductionType.Coupon, item.RightsID, item.Minutes, item.Amount, item.OrderRecord, rightName)); break;
                                case "4": order.DeductionDetails.Add(new DeductionDetail(Enum.DeductionType.Bonus, item.RightsID, item.Minutes, item.Amount, item.OrderRecord, rightName)); break;
                                default: order.DeductionDetails.Add(new DeductionDetail((DeductionType)int.Parse(item.OrderRecord), item.RightsID, item.Minutes, item.Amount, item.OrderRecord, rightName)); break;
                            }
                            #endregion
                            //核销成功 有返回核销编号
                            if (!string.IsNullOrEmpty(item.RightsID))
                                SetModelValue($"CustomFeeIDs{item.OrderRecord}", item.RightsID, order);

                        }
                        #endregion
                        // 0:失败 1:成功 2:超时
                        switch (deduItem.DeductStates)
                        {
                            case 0:
                                sbOrderRecord.Append($"{item.OrderRecord},");
                                if (!string.IsNullOrWhiteSpace(deduItem.Msg))
                                {
                                    deductMsg.Append($"{deduItem.Msg},");
                                }
                                memo = $"{busi_prefix}{rightName}{"核销失败"}{(string.IsNullOrWhiteSpace(deduRes.Message) ? "" : ",失败原因" + deduRes.Message)},优惠内容“{rightName}”{(item.Amount > 0 ? "优惠" + (item.Amount / 100.0).ToString("f2") + "元" : "")}{(item.Minutes > 0 ? "优惠" + CommonUtil.Revert(item.Minutes) : "")}；";
                                log = new ParkFeeOrderLog(order, memo);
                                await parkFeeOrderLogRepo.InsertAsync(log);

                                memo_two.Append($"{memo.Replace(busi_prefix, "")},");
                                break;
                            case 1:
                                if (item.RuleShowType == 2)
                                {
                                    memo = $"{rightName}{"核销成功"},计费内容“{rightName}”{(item.Amount > 0 ? "计费" + (item.Amount / 100.0).ToString("f2") + "元" : "")}；";
                                }
                                else
                                {
                                    memo = $"{rightName}{"核销成功"},优惠内容“{rightName}”{(item.Amount > 0 ? "优惠" + (item.Amount / 100.0).ToString("f2") + "元" : "")}{(item.Minutes > 0 ? "优惠" + CommonUtil.Revert(item.Minutes) : "")}；";
                                }
                                order.Memo += memo;

                                log = new ParkFeeOrderLog(order, $"{busi_prefix}{memo}");
                                await parkFeeOrderLogRepo.InsertAsync(log);

                                memo_two.Append($"{memo.Replace(busi_prefix, "")}");

                                //核销成功，记录下优惠信息 PayOrder
                                if (dList != null)
                                {
                                    var deductionLog = new DeductionLog()
                                    {
                                        Identify = item.RightsID,
                                        Name = rightName,
                                        Amount = item.Amount.ToString(),
                                        Time = item.Minutes.ToString(),
                                        CreateTime = DateTime.Now,
                                        UID = order.UID,
                                        PlateNo = order.PlateNo,
                                        PayType = order.PayType,
                                        PayChannel = order.PayChannel,
                                        OrderCreateTime = order.CreateTime,
                                        MallID = order.MallID,
                                        OrderID = order.ID
                                    };
                                    dList.Add(deductionLog);
                                }
                                break;
                            case 2:
                                //sbOrderRecord.Append($"{item.OrderRecord},");
                                if (!string.IsNullOrWhiteSpace(deduItem.Msg))
                                {
                                    deductMsg.Append($"{deduItem.Msg},");
                                }
                                memo = $"{busi_prefix}{rightName}{"核销-失败"}{(string.IsNullOrWhiteSpace(deduRes.Message) ? "" : ",失败原因" + deduRes.Message)},优惠内容“{rightName}”{(item.Amount > 0 ? "优惠" + (item.Amount / 100.0).ToString("f2") + "元" : "")}{(item.Minutes > 0 ? "优惠" + CommonUtil.Revert(item.Minutes) : "")}；";
                                log = new ParkFeeOrderLog(order, memo);
                                await parkFeeOrderLogRepo.InsertAsync(log);

                                memo_two.Append($"{memo.Replace(busi_prefix, "")},");

                                //核销超时，记录下优惠信息 PayOrder
                                if (dList != null)
                                {
                                    var deductionLog = new DeductionLog()
                                    {
                                        Identify = item.RightsID,
                                        Name = rightName,
                                        Amount = item.Amount.ToString(),
                                        Time = item.Minutes.ToString(),
                                        CreateTime = DateTime.Now,
                                        UID = order.UID,
                                        PlateNo = order.PlateNo,
                                        PayType = order.PayType,
                                        PayChannel = order.PayChannel,
                                        OrderCreateTime = order.CreateTime,
                                        MallID = order.MallID,
                                        OrderID = order.ID
                                    };
                                    dList.Add(deductionLog);
                                }

                                break;
                        }
                    }

                    #region 检查优惠核心返回的优惠总值

                    if (deduRes.Data.TotalFreeAmount != FreeAmount || deduRes.Data.TotalFreeMinutes != FreeMinutes || deduRes.Data.TotalChargeAmount != ChargeAmount)
                    {
                        isDeduct = false;
                        deductMsg.Append($"优惠整体核销失败,");
                    }
                    
                    #endregion
                }
                if (!isDeduct)
                {
                    //更新order表
                    order.VerifyFailRecord = sbOrderRecord.ToString().TrimEnd(',');
                    order.VerifyStatus = Enum.VerifyStatus.VerifyFail;
                    
                    await parkFeeOrderRepo.UpdateOneAsync(x => x.ID == order.ID, order, writeConcern: WriteConcern.Acknowledged);

                    //// 创建退款单
                    //await parkDeduService.CreateRefundOrder(order.OrderTradeNo, 0, $"{busi_prefix}交易失败，订单准备回滚", "抵扣核销失败", order);

                    result.Code = Mall.Code.CodeEnum.Fail.GetValue();
                    if (deduRes.Code != 1 && deductMsg.Length == 0)
                    {
                        deductMsg.AppendFormat(deduRes.Message);
                    }
                    result.Message = deductMsg.ToString().TrimEnd(',');
                    return result;
                }
            }
            catch (Exception ex)
            {

                #region 可能超时，将所有待核销记录设置为核销超时，以便回滚时进行相应回滚

                foreach (var item in rightsList)
                {
                    if (int.Parse(item.OrderRecord) <= 10)
                    {
                        SetModelValue($"StandardFeeIDs{item.OrderRecord}", item.RightsID, order);
                        SetModelValue($"StandardFeeName{item.OrderRecord}", item.RightsName, order);
                        SetModelValue($"StandardFeeAmountOffest{item.OrderRecord}", item.Amount.ToString(), order);
                        SetModelValue($"StandardFeeTimeOffset{item.OrderRecord}", item.Minutes.ToString(), order);
                    }
                    else
                    {
                        SetModelValue($"CustomFeeIDs{item.OrderRecord}", item.RightsID, order);
                        SetModelValue($"CustomFeeName{item.OrderRecord}", item.RightsName, order);
                        SetModelValue($"CustomFeeAmountOffest{item.OrderRecord}", item.Amount.ToString(), order);
                        SetModelValue($"CustomFeeTimeOffset{item.OrderRecord}", item.Minutes.ToString(), order);
                    }
                    #region 兼容以前版本，接口有使用order.DeductionDetails ,回滚时候会用到order.DeductionDetails
                    switch (item.OrderRecord)
                    {
                        case "1": order.DeductionDetails.Add(new DeductionDetail(Enum.DeductionType.Allowance, item.RightsID, item.Minutes, item.Amount, item.OrderRecord, item.RightsName)); break;
                        case "2": order.DeductionDetails.Add(new DeductionDetail(Enum.DeductionType.Right, item.RightsID, item.Minutes, item.Amount, item.OrderRecord, item.RightsName)); break;
                        case "3": order.DeductionDetails.Add(new DeductionDetail(Enum.DeductionType.Coupon, item.RightsID, item.Minutes, item.Amount, item.OrderRecord, item.RightsName)); break;
                        case "4": order.DeductionDetails.Add(new DeductionDetail(Enum.DeductionType.Bonus, item.RightsID, item.Minutes, item.Amount, item.OrderRecord, item.RightsName)); break;
                        default: order.DeductionDetails.Add(new DeductionDetail((DeductionType)int.Parse(item.OrderRecord), item.RightsID, item.Minutes, item.Amount, item.OrderRecord, item.RightsName)); break;
                    }
                    #endregion

                    memo = $"{busi_prefix}{item.RightsName}{"核销-失败,失败原因超时"},优惠内容“{item.RightsName}”{(item.Amount > 0 ? "优惠" + (item.Amount / 100.0).ToString("f2") + "元" : "")}{(item.Minutes > 0 ? "优惠" + CommonUtil.Revert(item.Minutes) : "")}；";
                    log = new ParkFeeOrderLog(order, memo);
                    await parkFeeOrderLogRepo.InsertAsync(log);

                    memo_two.Append($"{memo.Replace(busi_prefix, "")},");

                    //核销超时，记录下优惠信息 PayOrder
                    if (dList != null)
                    {
                        var deductionLog = new DeductionLog()
                        {
                            Identify = item.RightsID,
                            Name = item.RightsName,
                            Amount = item.Amount.ToString(),
                            Time = item.Minutes.ToString(),
                            CreateTime = DateTime.Now,
                            UID = order.UID,
                            PlateNo = order.PlateNo,
                            PayType = order.PayType,
                            PayChannel = order.PayChannel,
                            OrderCreateTime = order.CreateTime,
                            MallID = order.MallID,
                            OrderID = order.ID
                        };
                        dList.Add(deductionLog);
                    }
                }

                //更新order表
                order.VerifyFailRecord = sbOrderRecord.ToString().TrimEnd(',');
                order.VerifyStatus = Enum.VerifyStatus.VerifyFail;
                await parkFeeOrderRepo.UpdateOneAsync(x => x.ID == order.ID, order, writeConcern: WriteConcern.Acknowledged);

                #endregion

                result.Code = Mall.Code.CodeEnum.Error.GetValue();
                result.Message = ex.Message;
                return result;
            }
            finally
            {
                log = new ParkFeeOrderLog(order, memo_two.ToString());
                await parkFeeOrderLogRepo.InsertAsync(log);

                log = new ParkFeeOrderLog(order, $"{busi_prefix}优惠核心执行完毕");
                await parkFeeOrderLogRepo.InsertAsync(log);
            }

            return result;
        }

        /// <summary>
        /// 已废弃
        /// </summary>
        /// <returns></returns>
        public async Task<PayParkFeeV3Response> DeduParkFeeDiscountList(long mallID, long parkID, long uid, ParkFeeOrder order, MallCardCModel mallCard = null, List<RightsModel> rightsList = null)
        {
            PayParkFeeV3Response result = new PayParkFeeV3Response();
            ParkFeeOrderLog log = null;
            if (order == null)
            {
                result.Code = Code.CodeEnum.OrderNotExsit.GetValue();
                result.Message = Code.CodeEnum.OrderNotExsit.GetDesc();
                return result;
            }

            try
            {
                #region 优惠项获取

                var mallRights = await mallRightsRepo.GetAsync(x => x.mallID == mallID);
                List<ParkDiscountSetting> discountSettingList = new List<ParkDiscountSetting>();
                if (mallRights != null && mallRights.Standard != null && mallRights.Standard.Count > 0 && rightsList != null)
                {
                    List<string> OrderRecords = mallRights.Standard.Where(x => x.isOpen).Select(x => x.OrderRecord).ToList();
                    discountSettingList = await parkDiscountSettingRepo.GetList(mallID, parkID, true, OrderRecords);
                    discountSettingList = discountSettingList.Where(x => rightsList.Select(y => y.OrderRecord).ToList().Contains(x.OrderRecord)).ToList();
                }

                #endregion

                if (discountSettingList?.Count > 0 && rightsList?.Count > 0)
                {
                    DeductStandardRightsRequest request = new DeductStandardRightsRequest();
                    request.MallID = mallID;
                    request.ParkID = parkID;
                    request.OrderId = order.ID;
                    request.UID = uid;
                    request.RefID = mallCard != null ? mallCard.RefID : "";
                    request.CardNo = mallCard != null ? mallCard.CardNo : "";
                    request.Mobile = mallCard != null ? mallCard.Mobile : "";
                    request.CardTitle = mallCard != null ? mallCard.CardTitle : "";
                    request.CardTypeID = mallCard != null ? (mallCard.CardTypeID ?? 0) : 0;
                    string memo = string.Empty;
                    foreach (var discountSetting in discountSettingList)
                    {
                        RightsModel item = rightsList.Find(x => x.OrderRecord == discountSetting.OrderRecord);
                        //if (discountSetting != null)
                        //{
                        request.OrderRecord = discountSetting.OrderRecord;
                        request.RightID = item.RightsID;
                        request.Amount = item.Amount;
                        request.Minutes = item.Minutes;
                        string deductUrl = discountSetting.DeductUrl;
#if DEBUG
                        //deductUrl = deductUrl.Replace("http://park.discount-t.mallcoo.cn/", "http://localhost:56913/");
#endif
                        if (ConfigUtil.EnvironmentType == 1)//预发布
                        {
                            deductUrl = deductUrl.Replace("http://park.discount.mallcoo.cn/", "http://park.discount-p.mallcoo.cn/");
                        }
                        if (deductUrl.Contains("/Third/"))
                        {
                            request._ServiceName = deductUrl.Split('=')[1];
                        }

                        var deduRes = await DeduParkFeeDiscountItem(deductUrl, request);
                        if (deduRes.Code != 1)
                        {
                            order.VerifyFailRecord = discountSetting.OrderRecord;
                            await parkFeeOrderRepo.UpdateOneAsync(x => x.ID == order.ID, order, writeConcern: WriteConcern.Acknowledged);

                            memo = $"{busi_prefix}{discountSetting.DiscountName}{"核销失败"}{(string.IsNullOrWhiteSpace(deduRes.Message) ? "" : ",失败原因" + deduRes.Message)},优惠内容“{item.RightsName}”{(item.Amount > 0 ? "优惠" + (item.Amount / 100.0).ToString("f2") + "元" : "")}{(item.Minutes > 0 ? "优惠" + CommonUtil.Revert(item.Minutes) : "")}；";
                            log = new ParkFeeOrderLog(order, memo);
                            parkFeeOrderLogRepo.InsertAsync(log);

                            // 创建退款单
                            await parkDeduService.CreateRefundOrder(order.OrderTradeNo, 0, $"{busi_prefix}交易失败，订单准备回滚", "抵扣核销失败", order);

                            result.Code = deduRes.Code;
                            result.Message = deduRes.Message;
                            return result;
                        }
                        else
                        {
                            if (int.Parse(item.OrderRecord) <= 10)
                            {
                                SetModelValue($"StandardFeeIDs{item.OrderRecord}", item.RightsID, order);
                                SetModelValue($"StandardFeeName{item.OrderRecord}", item.RightsName, order);
                                SetModelValue($"StandardFeeAmountOffest{item.OrderRecord}", item.Amount.ToString(), order);
                                SetModelValue($"StandardFeeTimeOffset{item.OrderRecord}", item.Minutes.ToString(), order);
                            }
                            else
                            {
                                SetModelValue($"CustomFeeIDs{item.OrderRecord}", item.RightsID, order);
                                SetModelValue($"CustomFeeName{item.OrderRecord}", item.RightsName, order);
                                SetModelValue($"CustomFeeAmountOffest{item.OrderRecord}", item.Amount.ToString(), order);
                                SetModelValue($"CustomFeeTimeOffset{item.OrderRecord}", item.Minutes.ToString(), order);
                            }
                            #region 兼容以前版本，接口有使用order.DeductionDetails
                            switch (item.OrderRecord)
                            {
                                case "1": order.DeductionDetails.Add(new DeductionDetail(Enum.DeductionType.Allowance, item.RightsID, item.Minutes, item.Amount, item.OrderRecord, item.RightsName)); break;
                                case "2": order.DeductionDetails.Add(new DeductionDetail(Enum.DeductionType.Right, item.RightsID, item.Minutes, item.Amount, item.OrderRecord, item.RightsName)); break;
                                case "3": order.DeductionDetails.Add(new DeductionDetail(Enum.DeductionType.Coupon, item.RightsID, item.Minutes, item.Amount, item.OrderRecord, item.RightsName)); break;
                                case "4": order.DeductionDetails.Add(new DeductionDetail(Enum.DeductionType.Bonus, item.RightsID, item.Minutes, item.Amount, item.OrderRecord, item.RightsName)); break;
                                default: order.DeductionDetails.Add(new DeductionDetail((DeductionType)int.Parse(item.OrderRecord), item.RightsID, item.Minutes, item.Amount, item.OrderRecord, item.RightsName)); break;
                            }
                            #endregion
                        }
                        //else
                        //{
                        //    //第三方核销 存入兑换编号 在回滚的时候使用
                        //    if (deduRes.Data != null && !string.IsNullOrEmpty(deduRes.Data.RightsID))
                        //    {
                        //        string cacheKey = string.Format("{0}_RollbackDiscounts_{1}_{2}", mallID, order.ID, request.OrderRecord);
                        //        var cacheObj = new CacheEntity.ParkLoginToken_CE(mallID, cacheKey, deduRes.Data.RightsID);
                        //        await Cache.ParkLoginTokenCache.Instance.SetAsync(cacheObj, DateTimeOffset.Now.AddMinutes(20));
                        //    }
                        //}
                        memo = $"{discountSetting.DiscountName}{"核销成功"},优惠内容“{item.RightsName}”{(item.Amount > 0 ? "优惠" + (item.Amount / 100.0).ToString("f2") + "元" : "")}{(item.Minutes > 0 ? "优惠" + CommonUtil.Revert(item.Minutes) : "")}；";
                        order.Memo += memo;
                        log = new ParkFeeOrderLog(order, $"{busi_prefix}{memo}");
                        parkFeeOrderLogRepo.InsertAsync(log);
                        //}
                    }
                }
                else if (rightsList?.Count > 0)
                {
                    result.Code = 10001;
                    result.Message = "优惠规则核销失败";
                    return result;
                }
                order.VerifyStatus = Enum.VerifyStatus.VerifySuccess;
                await parkFeeOrderRepo.UpdateOneAsync(x => x.ID == order.ID, order, writeConcern: WriteConcern.Acknowledged);

                var desc = $"{busi_prefix}订单所有优惠规则核销成功";
                log = new ParkFeeOrderLog(order, desc);
                parkFeeOrderLogRepo.InsertAsync(log);
            }
            catch (Exception ex)
            {
                result.Code = Mall.Code.CodeEnum.Error.GetValue();
                result.Message = ex.Message;
                return result;
            }

            return result;
        }

        /// <summary>
        /// 核销某一种优惠
        /// </summary>
        /// <param name="url"></param>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<DeductStandardRightsResponse> DeduParkFeeDiscountItem(string url, DeductStandardRightsRequest request)
        {
            //DeductRightsModel res = new DeductRightsModel();
            DeductStandardRightsResponse result = null;

            try
            {
                DiscountService.ContractModel.ResponseModel<ParkExternCall> call = await DoPost(Newtonsoft.Json.JsonConvert.SerializeObject(request), url, request.MallID);

                if (call.Code == 1)
                {
                    result = Newtonsoft.Json.JsonConvert.DeserializeObject<DeductStandardRightsResponse>(call.Data.Response);
                    //if (response.Code == 1)
                    //{
                    //    res = response.Data;
                    //}
                }
            }
            catch (Exception ex)
            {
                //result.Code = Mall.Code.CodeEnum.Error.GetValue();
                //result.Message = ex.Message;
            }
            if (result == null)
            {
                result = new DeductStandardRightsResponse();
                result.Code = Code.CodeEnum.ThirdPartyEx.GetValue();
                result.Message = Code.CodeEnum.ThirdPartyEx.GetDesc() + "|" + request.OrderRecord;
            }
            return result;
        }
        #endregion

        #region 回滚
        /// <summary>
        /// 新版优惠停车抵扣回滚 已废弃
        /// </summary>
        /// <param name="order"></param>
        /// <param name="refundOrder"></param>
        /// <returns></returns>
        public async Task<ContractModel.ResponseModel> ParkRightsRollBack(ParkFeeOrder order, ParkFeeRefundOrder refundOrder)
        {
            ContractModel.ResponseModel result = new ContractModel.ResponseModel();
            #region 优惠项获取

            var mallRights = await mallRightsRepo.GetAsync(x => x.mallID == order.MallID);
            List<ParkDiscountSetting> discountSettingList = new List<ParkDiscountSetting>();
            if (order.PayChannel == 2)
            {
                if (mallRights != null && mallRights.Nosec != null && mallRights.Nosec.Count > 0)
                {
                    List<string> OrderRecords = mallRights.Nosec.Where(x => x.isOpen).Select(x => x.OrderRecord).ToList();
                    discountSettingList = await parkDiscountSettingRepo.GetList(order.MallID, order.ParkID, true, OrderRecords);
                }
            }
            else
            {
                if (mallRights != null && mallRights.Standard != null && mallRights.Standard.Count > 0)
                {
                    List<string> OrderRecords = mallRights.Standard.Where(x => x.isOpen).Select(x => x.OrderRecord).ToList();
                    discountSettingList = await parkDiscountSettingRepo.GetList(order.MallID, order.ParkID, true, OrderRecords);
                }
            }

            if (discountSettingList == null || discountSettingList?.Count == 0)
            {
                //无优惠可退，则返回优惠退款成功标识
                result.Code = 1;
                result.Message = "优惠规则配置为空";
                return result;
            }
            #endregion

            RollbackStandardRightsRequest request = new RollbackStandardRightsRequest();
            request.MallID = order.MallID;
            request.ParkID = order.ParkID;
            request.OrderId = order.ID;
            request.UID = order.UID;
            request.RefID = order.MemberInfo != null ? order.MemberInfo.CardID : "";
            request.CardNo = order.MemberInfo != null ? order.MemberInfo.CardNo : "";
            request.Mobile = order.MemberInfo != null ? order.MemberInfo.Mobile : "";
            request.CardTitle = order.MemberInfo != null ? order.MemberInfo.CardGrade : "";

            // 停车抵扣回滚
            int code = 1;
            List<string> msgs = new List<string>();
            foreach (var record in refundOrder.RefundOrderRecordList.Where(x => !refundOrder.RefundedOrderRecordList.Contains(x)))
            {
                ParkDiscountSetting discountSetting = discountSettingList.Find(x => x.OrderRecord == record);
                if (discountSetting != null && !string.IsNullOrEmpty(discountSetting.RollbackUrl))
                {
                    var rollbackUrl = discountSetting.RollbackUrl;
                    request.OrderRecord = discountSetting.OrderRecord;
#if DEBUG
                    //rollbackUrl = rollbackUrl.Replace("http://park.discount-t.mallcoo.cn/", "http://localhost:56913/");
#endif
                    if (ConfigUtil.EnvironmentType == 1)//预发布
                    {
                        rollbackUrl = rollbackUrl.Replace("http://park.discount.mallcoo.cn/", "http://park.discount-p.mallcoo.cn/");
                    }
                    if (rollbackUrl.Contains("/Third/"))
                    {
                        request._ServiceName = rollbackUrl.Split('=')[1];
                    }

                    var deduRollbackRes = await RollbackParkFeeDiscountItem(rollbackUrl, request);
                    if (deduRollbackRes.Code == 1)
                    {
                        refundOrder.RefundedOrderRecordList.Add(discountSetting.OrderRecord);
                        parkFeeRefundOrderLogRepo.InsertAsync(new ParkFeeRefundOrderLog(refundOrder, $"{refund_prefix}{discountSetting.DiscountName}回滚成功"));

                        var desc = $"{refund_prefix}{discountSetting.DiscountName}回滚成功";
                        var log = new ParkFeeOrderLog(order, desc);
                        await parkFeeOrderLogRepo.InsertAsync(log);
                    }
                    else
                    {
                        code = 0;
                        msgs.Add($"{discountSetting.DiscountName}回滚失败，原因：{deduRollbackRes.Message}");

                        parkFeeRefundOrderLogRepo.InsertAsync(new ParkFeeRefundOrderLog(refundOrder, $"{refund_prefix}{discountSetting.DiscountName}回滚失败，原因：{deduRollbackRes.Message}"));

                        var desc = $"{refund_prefix}{discountSetting.DiscountName}回滚失败，原因：{deduRollbackRes.Message}";
                        var log = new ParkFeeOrderLog(order, desc);
                        await parkFeeOrderLogRepo.InsertAsync(log);
                    }
                }
            }
            await parkFeeRefundOrderRepo.FindOneAndUpdateAsync(x => x.ID == refundOrder.ID, x => x.Inc(u => u.RefundTryTimes, 1).Set(u => u.RefundedOrderRecordList, refundOrder.RefundedOrderRecordList).Set(u => u.UpdateTime, DateTime.Now));

            result.Code = code;
            result.Message = string.Join(",", msgs);
            return result;
        }
        
        /// <summary>
        /// 3.1优惠停车抵扣回滚 
        /// </summary>
        /// <param name="order"></param>
        /// <param name="refundOrder"></param>
        /// <returns></returns>
        public async Task<ContractModel.ResponseModel> ParkRightsRollBackV31(ParkFeeOrder order, ParkFeeRefundOrder refundOrder)
        {
            ContractModel.ResponseModel result = new ContractModel.ResponseModel();

            // 停车抵扣回滚
            int code = 1;
            List<string> msgs = new List<string>();
            StringBuilder sbName = new StringBuilder();
            try
            {
                if (order.DeductionDetails?.Count > 0)
                {
                    RollBackDiscountResponse rollbackRes = await Mc.Park.DiscountService.Client.ServiceClient.GetInstance.RollBackDiscounts(new RollBackDiscountRequest
                    {
                        MallID = order.MallID,
                        BusiType = 0,
                        BusiID = order.ParkID.ToString(),
                        BusinessID = order.ID.ToString(),
                        UID = order.UID,
                        BindUID = order.PayChannel == 2 ? order.UID :0
                    });

                    if (rollbackRes.Code == 1 && rollbackRes.Data != null)
                    {
                        code = rollbackRes.Data.IsSuc ? 1 : 0;
                        foreach (var item in rollbackRes.Data.RollBackResultList)
                        {
                            sbName.Clear();
                            if (int.Parse(item.OrderRecord) <= 10)
                            {
                                sbName.Append(GetModelValue($"StandardFeeName{item.OrderRecord}", order));
                            }
                            else
                            {
                                sbName.Append(GetModelValue($"CustomFeeName{item.OrderRecord}", order));
                            }
                            if (item.IsSuc)
                            {
                                refundOrder.RefundedOrderRecordList.Add(item.OrderRecord);
                                refundOrder.RefundedFlag.Add(int.Parse(item.OrderRecord));

                                await parkFeeRefundOrderLogRepo.InsertAsync(new ParkFeeRefundOrderLog(refundOrder, $"{refund_prefix}{sbName.ToString()}回滚成功"));
                                var desc = $"{refund_prefix}{sbName.ToString()}回滚成功";
                                var log = new ParkFeeOrderLog(order, desc);
                                await parkFeeOrderLogRepo.InsertAsync(log);
                            }
                            else
                            {
                                msgs.Add($"{sbName.ToString()}回滚失败，原因：{item.Msg}");

                                await parkFeeRefundOrderLogRepo.InsertAsync(new ParkFeeRefundOrderLog(refundOrder, $"{refund_prefix}{sbName.ToString()}回滚失败，原因：{item.Msg}"));

                                var desc = $"{refund_prefix}{sbName.ToString()}回滚失败，原因：{item.Msg}";
                                var log = new ParkFeeOrderLog(order, desc);
                                await parkFeeOrderLogRepo.InsertAsync(log);
                            }
                        }

                    }
                }
                await parkFeeRefundOrderRepo.FindOneAndUpdateAsync(x => x.ID == refundOrder.ID, x => x.Inc(u => u.RefundTryTimes, 1).Set(u => u.RefundedOrderRecordList, refundOrder.RefundedOrderRecordList).Set(u => u.RefundedFlag, refundOrder.RefundedFlag).Set(u => u.UpdateTime, DateTime.Now));
            }
            catch (Exception ex)
            {
                code = 0;
                await parkFeeRefundOrderLogRepo.InsertAsync(new ParkFeeRefundOrderLog(refundOrder, $"{refund_prefix}{sbName.ToString()}回滚失败，原因：{ex.Message}"));
                var log = new ParkFeeOrderLog(order, $"{refund_prefix}{sbName.ToString()}回滚失败，原因：{ex.Message}");
                await parkFeeOrderLogRepo.InsertAsync(log);
            }

            result.Code = code;
            result.Message = string.Join(",", msgs);
            return result;
        }

        /// <summary>
        /// 回滚某一种优惠
        /// </summary>
        /// <param name="url"></param>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<RollbackStandardRightsResponse> RollbackParkFeeDiscountItem(string url, RollbackStandardRightsRequest request)
        {
            //DeductRightsModel res = new DeductRightsModel();
            RollbackStandardRightsResponse result = null;

            try
            {
                DiscountService.ContractModel.ResponseModel<ParkExternCall> call = await DoPost(Newtonsoft.Json.JsonConvert.SerializeObject(request), url, request.MallID);

                if (call.Code == 1)
                {
                    result = Newtonsoft.Json.JsonConvert.DeserializeObject<RollbackStandardRightsResponse>(call.Data.Response);
                    //if (response.Code == 1)
                    //{
                    //    res = response.Data;
                    //}
                }
            }
            catch (Exception ex)
            {
                //result.Code = Mall.Code.CodeEnum.Error.GetValue();
                //result.Message = ex.Message;
            }
            if (result == null)
            {
                result = new RollbackStandardRightsResponse();
                result.Code = Code.CodeEnum.ThirdPartyEx.GetValue();
                result.Message = Code.CodeEnum.ThirdPartyEx.GetDesc() + "|" + request.OrderRecord;
            }
            return result;
        }

        #endregion

        #region 代扣 
        
        /// <summary>
        ///  3.1 缴费代扣----edit by wulefu 2018-06-22
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="parkCode"></param>
        /// <param name="plateNo"></param>
        /// <param name="outOrderNo"></param>
        /// <param name="parkingMinutes"></param>
        /// <param name="parkingTotalFee"></param>
        /// <param name="parkingFee"></param>
        /// <param name="paidAmount"></param>
        /// <param name="carType">0蓝牌车，1新能源车，2黄牌车，3特殊车牌（军领学警），4两地车牌（粤港澳）  0.1.4可正常缴费,其他直接失败</param>
        /// <returns></returns>
        public async Task<Open.ContractModel.PayOrderOpenResponse> PayOrderV31(Open.ContractModel.PayOrderOpenRequest request)
        {
            System.Diagnostics.Stopwatch sw = new System.Diagnostics.Stopwatch();
            sw.Start();

            #region 车牌幂等性相关参数
            string cacheKey = string.Format("ParkNoSec_{0}_{1}", request.MallID, request.PlateNo);
            string cacheKey_result = string.Format("ParkNoSec_{0}_{1}_{2}", request.MallID, request.PlateNo, "result");
            int VehicleIsInPaySeconds = ConfigUtil.EnvironmentType == 2 ? 390 : 60;//5分钟过期---由5分钟改成6.5分钟，也就是390秒 edit by wulefu 2019-02-18
            var cacheObj = new ParkPayCache_CE();
            #endregion

            Open.ContractModel.PayOrderOpenResponse result = new Open.ContractModel.PayOrderOpenResponse();
            UserCModel userModel = null;
            MallCardCModel mallCardModel = null;
            ParkFeeOrder order = null;
            ParkFeeOrderLog log = null;
            List<DeductionLog> dList = new List<DeductionLog>();
            //DeductionLog deductionLog = null;
            string memo = string.Empty;

            if (request == null || request.MallID <= 0 || string.IsNullOrEmpty(request.ParkCode))
            {
                result.Code = Mall.Code.CodeEnum.ParamsError.GetValue();
                result.Message = Mall.Code.CodeEnum.ParamsError.GetDesc();
                return result;
            }

            if (!CommonUtil.IsVehicleNumber(request.PlateNo))
            {
                //如果不是车牌，则直接返回车牌信息有误
                result.Code = Code.CodeEnum.PlateNoError.GetValue();
                result.Message = Code.CodeEnum.PlateNoError.GetDesc();
                return result;
            }

            try
            {
                #region 基础验证
                var park = await parkRepo.GetAsync(x => x.MallID == request.MallID && x.ParkCode == request.ParkCode && x.Status == Mc.Park.Enum.Status.Normal);
                if (park == null)
                {
                    result.Code = Code.CodeEnum.ParkNotExsit.GetValue();
                    result.Message = Code.CodeEnum.ParkNotExsit.GetDesc();
                    return result;
                }

                var enterInfo = await enterInfoRepo.GetEnterInfo(request.MallID, park.ID, request.PlateNo);
                if (enterInfo == null)
                {
                    result.Code = Code.CodeEnum.CarIsNotIn.GetValue();
                    result.Message = Code.CodeEnum.CarIsNotIn.GetDesc();
                    return result;
                }
                enterInfo.TradeID = enterInfo.TradeID ?? "";//防止后面用到该参数时为Null

                var parkAuthConfig = await parkAuthConfigRepo.GetAsync(x => x.MallID == request.MallID && x.ParkID == park.ID);
                if (parkAuthConfig == null)
                {
                    result.Code = Code.CodeEnum.NoConfigInfo.GetValue();
                    result.Message = Code.CodeEnum.NoConfigInfo.GetDesc();
                    return result;
                }
                #endregion

                #region redis缓存方面处理 在基础验证以后再做车牌号的幂等
                //第一步,写入缓存，该车牌已正在缴费中 add by wulefu 2018-11-03
                cacheObj = Cache.ParkPayCache.Instance.Get(cacheKey);
                if (cacheObj != null)
                {
                    //如果已经正在缴费中，则此时取结果数据(订单号)，取不出来则报错，取出来了则返回，过期时间同样为5分钟
                    var cacheObj_result = Cache.ParkPayCache.Instance.Get(cacheKey_result);
                    if (cacheObj_result != null)
                    {
                        long orderid = cacheObj_result.OrderID;
                        order = await parkFeeOrderRepo.GetAsync(x => x.ID == orderid, readPreference: ReadPreference.PrimaryPreferred);
                        if (order.ParkOrderStatus == ParkOrderStatus.Success || order.ParkOrderStatus == ParkOrderStatus.Fail)
                        {
                            //当订单已经有结果时(不管成功还是失败)，直接返回，如果是中间状态，也当作处理中
                            result.Data = new Open.ContractModel.PayOrderOpenModel();
                            result.Data.OrderTradeNo = order.OrderTradeNo;
                            result.Data.PaymentTradeNo = order.PaymentPlatformTradeNo;
                            result.Data.ParkingFee = order.ParkingFee.ToString();
                            result.Data.PayMoney = order.ParkOrderStatus != ParkOrderStatus.Success ? "0" : order.OrderPrice.ToString();
                            result.Data.Deduction = order.TotalDiscount.ToString();//orderModel.DeductionDetails?.Count > 0 ? orderModel.DeductionDetails.Sum(x => x.Amount).ToString() : "0";
                            result.Data.RemainFee = order.ParkOrderStatus != ParkOrderStatus.Success ? order.OrderPrice.ToString() : "0";
                            result.Data.IsFixed = order.ParkOrderStatus == ParkOrderStatus.Success ? (int)OrderFixed.Fixed : (int)OrderFixed.UnFixed;
                            result.Data.PayType = (int)order.PayType;
                            return result;
                        }
                        else
                        {
                            result.Code = Mc.Park.Code.CodeEnum.VehicleIsInPay.GetValue();
                            result.Message = Mc.Park.Code.CodeEnum.VehicleIsInPay.GetDesc();
                            return result;
                        }
                    }
                    else
                    {
                        result.Code = Mc.Park.Code.CodeEnum.VehicleIsInPay.GetValue();
                        result.Message = Mc.Park.Code.CodeEnum.VehicleIsInPay.GetDesc();
                        return result;
                    }
                }
                else
                {
                    cacheObj = new CacheEntity.ParkPayCache_CE(request.MallID, cacheKey, true);
                    await Cache.ParkPayCache.Instance.SetAsync(cacheObj, DateTimeOffset.Now.AddSeconds(VehicleIsInPaySeconds));
                }
                #endregion

                #region 不正常缴费,返回失败
                //当停车费==0时，直接返回数据----add by wulefu 2018-03-15
                if (request.ParkingFee == 0)
                {
                    await Cache.ParkPayCache.Instance.RemoveAsync(cacheKey);//异常情况删除缓存
                    result = await RenderZeroOrder(request.PlateNo, request.OutOrderNo, request.PaidAmount, request.ParkingFee, request.ParkingTotalFee, request.ParkingMinutes, park, enterInfo, PayType.Cash);
                    return result;
                }
                //0.1.4可正常缴费,其他直接失败 add by wulefu 2018-06-22
                if (request.CarType.HasValue && (request.CarType != 0 && request.CarType != 1 && request.CarType != 4))
                {
                    await Cache.ParkPayCache.Instance.RemoveAsync(cacheKey);//异常情况删除缓存
                    result = await RenderCloseOrder(request.PlateNo, request.OutOrderNo, request.PaidAmount, request.ParkingFee, request.ParkingTotalFee, request.ParkingMinutes, park, enterInfo, PayType.Cash, "该车牌不在无感停车支持范围内，请线下缴费出场");
                    return result;
                }

                //商场未设置免密代扣
                if (!parkAuthConfig.IsSupportNoPwdPay)
                {
                    await Cache.ParkPayCache.Instance.RemoveAsync(cacheKey);//异常情况删除缓存
                    result = await RenderCloseOrder(request.PlateNo, request.OutOrderNo, request.PaidAmount, request.ParkingFee, request.ParkingTotalFee, request.ParkingMinutes, park, enterInfo, PayType.Cash, "商场未设置免密代扣");
                    return result;
                }
                #endregion

                BindCarInfo bindCar = await bindCarInfoRepo.GetAsync(x => x.MallID == request.MallID && x.PlateNo == request.PlateNo && x.Status == 1 && x.IsDel == false);

                //edit by wulefu 20200819 如果只限定绑定车辆才能使用无感停车的话，则直接失败
                if ((parkAuthConfig.IsOnlyBind || request.MallID == 11131) && bindCar == null)
                {
                    result = await RenderCloseOrder(request.PlateNo, request.OutOrderNo, request.PaidAmount, request.ParkingFee, request.ParkingTotalFee, request.ParkingMinutes, park, enterInfo, PayType.Cash, "当前车辆在本商场未绑定至用户，不可进行无感代扣");
                    return result;
                }

                // 重庆国金中心 定制逻辑
                // 额外判断如果当前用户授权的权益规则大于等于1个时才调用无感停车，一个都没授权时即使绑定了车牌也不调用支付渠道的无感停车带扣
                if (parkAuthConfig.IsOnlyBind && (request.MallID == 13001 || request.MallID == 10008))
                {
                    var userAuthInfo = await userAuthInfoRepo.GetAsync(x => x.MallID == request.MallID && x.UID == bindCar.UID);
                    if (userAuthInfo == null || userAuthInfo.AllowOrderRecord == null || userAuthInfo.AllowOrderRecord.Count == 0)
                    {
                        result = await RenderCloseOrder(request.PlateNo, request.OutOrderNo, request.PaidAmount, request.ParkingFee, request.ParkingTotalFee, request.ParkingMinutes, park, enterInfo, PayType.Cash, "当前车辆在本商场未进行用户权益授权，不可进行无感代扣", bindCar);
                        return result;
                    }
                }

                #region 创建订单

                string errorMsg = "该车辆未获得免密代扣授权";
                PayType payType = PayType.Cash;
                if (parkAuthConfig.AuthChannels.Contains(AuthChannel.AliPay))
                    payType = PayType.AliNoSec;
                else if (parkAuthConfig.AuthChannels.Contains(AuthChannel.WeiXinPay) || parkAuthConfig.AuthChannels.Contains(AuthChannel.WXPayPointPark))
                    payType = PayType.WxNoSec;

                order = await parkFeeOrderRepo.GetAsync(x => x.MallID == request.MallID && x.ThirdParkCode == request.ParkCode && x.FeeID == request.OutOrderNo);
                var idempotenceResult = IdempotenceOfOrder(order);
                if (idempotenceResult.Code != 0)
                {
                    await Cache.ParkPayCache.Instance.RemoveAsync(cacheKey);//异常情况删除缓存
                    return idempotenceResult;
                }

                order = await _CreateOrder(request.PlateNo, request.OutOrderNo, request.ParkingFee, request.PaidAmount, request.ParkingFee, request.ParkingTotalFee, request.ParkingMinutes, enterInfo.InTime.ToString("yyyy-MM-dd HH:mm:ss"), enterInfo.GlobalSerialNumber, payType, park, enterInfo.TradeID, 2);
                order.PayType = PayType.NoSelect;
                order.PayChannel = 2;//现在失败时也为无感停车，所以默认为无感停车
                order.ParkOrderStatus = ParkOrderStatus.WaitPay;//add by wulefu 2018-04-20
                order.VerifyStatus = VerifyStatus.VerifySuccess;//默认设置成核销成功，因为无感支付流程中核销失败也可以走下去。所以最后订单失败也要走到退单流程中 edit by wulefu 2018-05-22
                await parkFeeOrderRepo.InsertAsync(order, MongoDB.Driver.WriteConcern.Acknowledged);

                log = new ParkFeeOrderLog(order, $"{busi_prefix}收到车场代扣请求，创建车场订单");
                await parkFeeOrderLogRepo.InsertAsync(log);

                #endregion

                #region 用户权益抵扣，更新订单的会员信息

                string bindInfo = "该车牌在商场内无用户绑定";
                if (!parkAuthConfig.IsSupportRightsPay)
                {
                    var resultTempConfig = await PayOrderByAuthChannel(park, enterInfo, order, parkAuthConfig, errorMsg, bindCar);
                    order = resultTempConfig.Item2;
                    return resultTempConfig.Item1;
                }
                if (bindCar == null)
                {
                    log = new ParkFeeOrderLog(order, $"{busi_prefix}{bindInfo}");
                    await parkFeeOrderLogRepo.InsertAsync(log);
                    //没有查到用户, 也要进行优惠查询核销
                    order = await RightsUse(order, bindCar, mallCardModel, dList);
                    //优惠后处理
                    var resultTempNoCar = await PayOrderHandle(order, park, enterInfo, parkAuthConfig, errorMsg, bindCar, dList);
                    order = resultTempNoCar.Item2;
                    result = resultTempNoCar.Item1;
                    return result;
                }
                //获取用户
                UserGetResponse userRes = new UserGetResponse();
                try
                {
                    userRes = ClientUser.Service.StandardClient.APIClient.GetInstance.GetUser(new UserGetRequest() { MallID = request.MallID, UID = bindCar.UID });
                }
                catch (Exception ex)
                {
                    userRes.Code = -1;
                    log = new ParkFeeOrderLog(order, $"{busi_prefix}获取用户信息异常，原因：（{ex.Message}）");
                    await parkFeeOrderLogRepo.InsertAsync(log);
                }
                if (userRes.Code != 1 && userRes.Data == null)
                {
                    log = new ParkFeeOrderLog(order, $"{busi_prefix}{bindInfo}");
                    await parkFeeOrderLogRepo.InsertAsync(log);
                    ///没有查到用户, 也要进行优惠查询核销
                    order = await RightsUse(order, bindCar, mallCardModel, dList);
                    //优惠后处理
                    var resultTempFail = await PayOrderHandle(order, park, enterInfo, parkAuthConfig, errorMsg, bindCar, dList);
                    result = resultTempFail.Item1;
                    order = resultTempFail.Item2;
                    return result;
                }
                userModel = userRes.Data;
                //获取会员卡
                var mallCardRes = await ClientUser.Service.StandardClient.APIClient.GetInstance.GetMallCardAsync(new MallCardGetRequest() { MallID = request.MallID, UserID = bindCar.UID, ISRealBonus = true });
                if (mallCardRes.Code == 1 && mallCardRes.Data != null && mallCardRes.Data.SyncState == ClientUser.Enum.SyncState.Success)
                    mallCardModel = mallCardRes.Data;

                order.UID = userModel.ID;
                order.MemberInfo = new ParkMemberInfo(
                    mallCardModel != null ? mallCardModel.Mobile : (userModel != null ? userModel.Mobile : ""),
                    mallCardModel != null ? mallCardModel.Mobile : (userModel != null ? userModel.Mobile : ""),
                    mallCardModel != null ? mallCardModel.RefID : "",
                    mallCardModel != null ? mallCardModel.CardNo : "",
                    mallCardModel != null ? mallCardModel.CardTitle : "",
                    mallCardModel != null ? mallCardModel.Bonus : 0
                );

                //此处需要做更新，要不然会取不到订单中的UID
                order = await parkFeeOrderRepo.FindOneAndUpdateAsync(x => x.ID == order.ID, order, writeConcern: WriteConcern.Acknowledged);

                bindInfo = $"查询到该车牌在本商场的绑定用户（{bindCar.UID}）会员卡号：（{(mallCardModel != null ? mallCardModel.CardNo : "")}）";
                log = new ParkFeeOrderLog(order, $"{busi_prefix}{bindInfo}");
                await parkFeeOrderLogRepo.InsertAsync(log);
                #endregion

                //进行优惠查询核销
                order = await RightsUse(order, bindCar, mallCardModel, dList);

                #region 支付之前业务消耗时间超出，则订单直接失败，不调用支付中心
                sw.Stop();
                int _timeOut = parkAuthConfig.AuthChannels.Contains(AuthChannel.AliPay) ? aliNoSecPayTimeout : wxNoSecPayTimeout;//支付宝4秒，微信6秒
                if (sw.ElapsedMilliseconds > _timeOut)
                {
                    order.PayType = parkAuthConfig.AuthChannels.Contains(AuthChannel.AliPay) ? PayType.AliNoSec : PayType.WxNoSec;
                    order.UpdateTime = DateTime.Now;
                    order.ParkOrderStatus = ParkOrderStatus.Fail;
                    order = await parkFeeOrderRepo.FindOneAndUpdateAsync(x => x.ID == order.ID, order, writeConcern: WriteConcern.Acknowledged);

                    await parkFeeOrderLogRepo.InsertAsync(new ParkFeeOrderLog(order, $"{busi_prefix}代扣失败，原因：权益使用超过{_timeOut / 1000}秒"));

                    //失败以后生成一笔线下订单
                    await RenderNoSecOrder(park, enterInfo, order);

                    // 创建退款单
                    await parkDeduService.CreateRefundOrder(order.OrderTradeNo, 0, $"{busi_prefix}交易失败，订单准备回滚，原因：权益使用超时", "发起免密代扣失败", order);

                    #region 写入缓存，把处理结果写入缓存中 add by wulefu 2018-11-13
                    cacheObj = new CacheEntity.ParkPayCache_CE(order.MallID, cacheKey_result, order.ID);
                    await Cache.ParkPayCache.Instance.SetAsync(cacheObj, DateTimeOffset.Now.AddSeconds(VehicleIsInPaySeconds));
                    #endregion

                    result.Code = Code.CodeEnum.OrderOut.GetValue();
                    result.Message = "订单处理超时";
                    return result;
                }
                #endregion

                //优惠后处理
                var resultTemp = await PayOrderHandle(order, park, enterInfo, parkAuthConfig, errorMsg, bindCar, dList);
                order = resultTemp.Item2;
                result = resultTemp.Item1;
            }
            catch (InvokeTimeoutException itex)
            {
                // 创建退款单
                if (order != null)
                    await parkDeduService.CreateRefundOrder(order.OrderTradeNo, 0, string.Format("业务系统--->向支付中心发起免密代扣失败，原因：{0}，创建回滚单", itex.Message), "发起免密代扣失败", order);

                await Cache.ParkPayCache.Instance.RemoveAsync(cacheKey);//异常情况删除缓存

                result.Code = Mall.Code.CodeEnum.Fail.GetValue();
                result.Message = itex.Message;
                return result;
            }
            catch (Exception ex)
            {
                // 创建退款单
                if (order != null)
                    await parkDeduService.CreateRefundOrder(order.OrderTradeNo, 0, string.Format("业务系统--->向支付中心发起免密代扣失败，原因：{0}，创建回滚单", ex.Message), "发起免密代扣失败", order);

                await Cache.ParkPayCache.Instance.RemoveAsync(cacheKey);//异常情况删除缓存

                result.Code = Mall.Code.CodeEnum.Fail.GetValue();
                result.Message = ex.Message;
                return result;
            }
            finally
            {
                if (order != null)
                {
                    //订单节点任务，如果付款，则由通知接口进行订单节点创建
                    if (order.OrderPrice == 0)
                    {
                        await orderNodeTaskService.AddOrderNodeTask(order);
                    }
                }
            }

            #region 写入缓存，把处理结果写入缓存中 add by wulefu 2018-11-13
            cacheObj = new CacheEntity.ParkPayCache_CE(order.MallID, cacheKey_result, order.ID);
            await Cache.ParkPayCache.Instance.SetAsync(cacheObj, DateTimeOffset.Now.AddSeconds(VehicleIsInPaySeconds));
            #endregion

            return result;
        }

        #region 优惠权益

        private async Task<ParkFeeOrder> RightsUse(ParkFeeOrder order, BindCarInfo bindCar, MallCardCModel mallCardModel, List<DeductionLog> dList)
        {
            ParkFeeOrderLog log = null;
           // MallCardCModel mallCardModel = null;
           // List<DeductionLog> dList = new List<DeductionLog>();

            #region 优惠权益查询和抵扣

            double parkingFee = order.ParkingFee;
            string extendFields = Newtonsoft.Json.JsonConvert.SerializeObject(new { PlateNo = order.PlateNo, FeeId = order.FeeID });
            //获取优惠列表,无用户的情况下，bindUID传-1
            var bindUID = bindCar == null ? -1 : bindCar.UID;
            
            var discountListModel = await GetParkFeeDiscountListV31(order.MallID, order.ParkID, order.UID, order.ParkingFee, order.ParkingMinutes
                , extendFields, mallCardModel, bindUID: bindUID, isNosec: true);
            if (discountListModel != null && discountListModel.RightsRuleModelList?.Count > 0)
            {
                #region orderlog 用户授权使用的优惠
                await UserRightLog(order, bindUID);
                #endregion

                var tup = _GetUsableRightsList(parkingFee, discountListModel.RightsRuleModelList, discountListModel.DiscountLimit);
                var listTemp = tup.Item2;
                double freeTotalAmount = 0;
                int freeTotalMunites = 0;
                if (listTemp?.Count > 0)
                {
                    freeTotalAmount = listTemp.Where(x => x.RightsType == 0).Sum(x => x.Amount);
                    freeTotalMunites = listTemp.Where(x => x.RightsType == 1).Sum(x => x.Minutes);
                }
                // 无用户的情况下，bindUID传-1,重设UID
                if (order.UID == 0)
                {
                    order.UID = -1;
                }
                var deduParkFeeRes = await DeduParkFeeDiscountListV31(order.MallID, order.ParkID, order.UID, order, tup.Item2, dList, mallCardModel, FreeAmount: freeTotalAmount, FreeMinutes: freeTotalMunites, isNoSec: true);
                //只统计成功核销的金额
                var orderList = string.IsNullOrWhiteSpace(order.VerifyFailRecord) ? new List<string>() : order.VerifyFailRecord.Split(',').ToList();
                parkingFee -= order.DeductionDetails.Where(x => !orderList.Contains(x.OrderRecord)).Sum(x => x.Amount);
                //parkingFee = tup.Item1;
                for (int i = 0; i < tup.Item1.Count; i++)
                {
                    string logText = tup.Item1[i];
                    //测试代码
                    if (logText.StartsWith(busi_prefix))
                    {
                        log = new ParkFeeOrderLog(order, logText);
                        await parkFeeOrderLogRepo.InsertAsync(log);
                    }
                }
            }
            else
            {
                #region 用户授权使用的优惠不能使用，或无授权优惠
                await UserRightLog(order, bindUID, false);
                #endregion
            }
            order.VerifyStatus = VerifyStatus.VerifySuccess;
            order.OrderPrice = parkingFee < 0 ? 0 : parkingFee;
            order.Memo = string.IsNullOrEmpty(order.Memo) ? "业务系统--->交易号为:" + order.OrderTradeNo + "的待支付的订单未使用权益" : order.Memo;
            //加上总优惠金额 add by wulefu 2019-06-17
            order.TotalDiscount = (int)(order.ParkingFee - order.OrderPrice);


            #endregion
            return order;
        }

        private async Task UserRightLog(ParkFeeOrder order, long bindUID, bool canUseDis = true)
        {
            #region orderlog 用户授权使用的优惠
            // 查询用户启用的优惠规则
            StringBuilder prefixUserAuth = new StringBuilder();
            if (bindUID > 0)
            {
                prefixUserAuth.AppendFormat($"用户");
                var userAuthInfo = await userAuthInfoRepo.GetAsync(x => x.MallID == order.MallID && x.UID == bindUID);
                if (userAuthInfo != null)
                {
                    prefixUserAuth.AppendFormat($"{userAuthInfo.UpdateTime.ToString("yyyy-MM-dd HH:mm:ss")}");
                    if (userAuthInfo.AllowOrderRecord?.Count > 0)
                    {
                        if (!canUseDis)
                        {
                            prefixUserAuth.AppendFormat($"授权使用优惠已失效");
                        }
                        else
                        {
                            var discountSettingList = await discountSettingRepo.GetListForCore(order.MallID, 0, order.ParkID.ToString(), true, userAuthInfo.AllowOrderRecord);
                            if (discountSettingList?.Count > 0)
                            {
                                prefixUserAuth.AppendFormat($"保存授权使用的优惠：");
                                userAuthInfo.AllowOrderRecord.ForEach(itemA =>
                                {
                                    var itemN = discountSettingList.FirstOrDefault(x => x.OrderRecord == itemA);
                                    if (itemN != null)
                                    {
                                        prefixUserAuth.AppendFormat($"{itemN.DiscountName}、");
                                    }
                                });
                            }
                            else
                            {
                                prefixUserAuth.AppendFormat($"授权使用优惠已失效");
                            }
                        }
                    }
                    else
                    {
                        prefixUserAuth.AppendFormat($"取消授权使用优惠");
                    }
                }
                else
                {
                    prefixUserAuth.AppendFormat($"暂无授权信息");
                }
            }
            if (!string.IsNullOrWhiteSpace(prefixUserAuth.ToString().TrimEnd('、')))
            {
                var log = new ParkFeeOrderLog(order, $"{busi_prefix}{prefixUserAuth.ToString().TrimEnd('、')}");
                await parkFeeOrderLogRepo.InsertAsync(log);
            }
            #endregion
        }

        #endregion

        #region 优惠后支付处理

        /// <summary>
        /// 优惠后处理
        /// </summary>
        /// <param name="order"></param>
        /// <param name="park"></param>
        /// <param name="enterInfo"></param>
        /// <param name="parkAuthConfig"></param>
        /// <param name="errorMsg"></param>
        /// <param name="bindCar"></param>
        /// <param name="dList"></param>
        /// <returns></returns>
        private async Task<Tuple<Open.ContractModel.PayOrderOpenResponse, ParkFeeOrder>> PayOrderHandle(ParkFeeOrder order, Entity.Park park, EnterInfo enterInfo, ParkAuthConfig parkAuthConfig
            , string errorMsg, BindCarInfo bindCar, List<DeductionLog> dList)
        {
            Open.ContractModel.PayOrderOpenResponse result = new Open.ContractModel.PayOrderOpenResponse();
            Tuple<Open.ContractModel.PayOrderOpenResponse, ParkFeeOrder> res = new Tuple<Open.ContractModel.PayOrderOpenResponse, ParkFeeOrder>(result, order);
            ParkFeeOrderLog log = null;

            #region 订单金额大于0，去付款，返回数据
            //最后剩余的钱用免密支付
            if (order.OrderPrice > 0)
            {
                //先更新信息
                order = await parkFeeOrderRepo.FindOneAndUpdateAsync(x => x.ID == order.ID, order, writeConcern: WriteConcern.Acknowledged);
                // 支付代扣
                var resultTemp = await PayOrderByAuthChannel(park, enterInfo, order, parkAuthConfig, errorMsg, bindCar);
                result = resultTemp.Item1;
                order = resultTemp.Item2;

                // 注销入场车辆流水号
                if (result != null && result.Data != null && result.Data.IsFixed == 0)
                {
                    await parkOpenService.UpdateGSNStatus(enterInfo.ID);
                }
            }
            #endregion
            #region 订单金额等于0，无需付款，构建返回数据
            else
            {
                order.OrderStatus = Enum.PayOrderStatus.Payed;
                order.PayTime = DateTime.Now;
                order.PayType = PayType.NoSelect;//权益抵扣完成的全部显示成无
                order.UpdateTime = DateTime.Now;
                order.ExternCallStatus = ExternCallStatus.Success;
                //order.VerifyStatus = VerifyStatus.VerifySuccess;
                order.ParkOrderStatus = ParkOrderStatus.Success;//add by wulefu 2018-04-20
                order.PayChannel = 2;
                order = await parkFeeOrderRepo.FindOneAndUpdateAsync(x => x.ID == order.ID, order, writeConcern: WriteConcern.Acknowledged);

                log = new ParkFeeOrderLog(order, $"{busi_prefix}线上停车场订单完结，更新订单状态为：交易成功");
                await parkFeeOrderLogRepo.InsertAsync(log);


                result.Data = new Open.ContractModel.PayOrderOpenModel();
                result.Data.OrderTradeNo = order.OrderTradeNo;
                result.Data.PaymentTradeNo = order.PaymentPlatformTradeNo;
                result.Data.ParkingFee = order.ParkingFee.ToString();
                result.Data.PayMoney = order.OrderStatus == Enum.PayOrderStatus.WaitPay ? "0" : order.OrderPrice.ToString();
                //result.Data.Deduction = order.FreeAmount.ToString();
                result.Data.Deduction = order.TotalDiscount.ToString();//order.DeductionDetails?.Count > 0 ? order.DeductionDetails.Sum(x => x.Amount).ToString() : "0";
                result.Data.RemainFee = order.OrderStatus == Enum.PayOrderStatus.WaitPay ? order.OrderPrice.ToString() : "0";
                result.Data.IsFixed = order.OrderStatus == Enum.PayOrderStatus.Payed ? (int)OrderFixed.Fixed : (int)OrderFixed.UnFixed;
                result.Data.PayType = (int)order.PayType;
            }
            #endregion

            #region 后续操作

            //订阅入队
            PublicMsg(order);

            //优惠记录入库，转到任务中
            //if (result.Data != null && result.Data.IsFixed == 0 && dList?.Count > 0)
            //{
            //    if (order.OrderPrice > 0)
            //    {
            //        order = await parkFeeOrderRepo.GetAsync(x => x.ID == order.ID, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
            //        //修改优惠支付方式
            //        dList.ForEach(x => x.PayType = order.PayType);
            //    }
            //    await deductionLogRepo.InsertBatchAsync(dList);
            //}

            #endregion

            return new Tuple<Open.ContractModel.PayOrderOpenResponse, ParkFeeOrder>(result, order);
        }

        #endregion

        /// <summary>
        /// 订阅推送消息
        /// </summary>
        /// <param name="order"></param>
        private void PublicMsg(ParkFeeOrder order)
        {
            try
            {
                Open.ContractModel.PayParkFeeNotifyPubMsgModel enterOrExitNotifyPubMsgModel = new Open.ContractModel.PayParkFeeNotifyPubMsgModel
                {
                    MallID = order.MallID,
                    ParkName = order.ParkName,
                    PlateNo = order.PlateNo,
                    Time = DateTime.Now,
                    UID = order.UID,
                    OrderPrice = order.OrderPrice / 100.0,
                    FreeAmount = (order.TotalDiscount > 0 ? order.TotalDiscount : order.FreeAmount) / 100.0,
                    Action = 2,
                    OrderTradeNo = order.OrderTradeNo,
                    ParkingMinutes = order.ParkingMinutes,
                    InTime = order.EntryTime,
                    Barcode = order.Barcode,
                    CarType = CommonUtil.GetCarType(order.PlateNo).GetValue(),
                    ParkOrderStatus = order.ParkOrderStatus.GetValue(),
                    PayStatus = order.PayStatus.GetValue()
                };
                var publishResult = RabbitMqHelper.RabbitClient.Publish(enterOrExitNotifyPubMsgModel, ConfigUtil.RabbitMq_PayParkFee_RouteKey, ConfigUtil.RabbitMq_PayParkFee);
            }
            catch { }
        }

        /// <summary>
        /// 获取可用优惠列表
        /// </summary>
        /// <param name="parkingFee"></param>
        /// <param name="rightsRuleModelList"></param>
        /// <param name="discountLimit"></param>
        /// <returns></returns>
        private Tuple<List<string>, List<RightsModel>> _GetUsableRightsList(double parkingFee, List<RightsRuleModel> rightsRuleModelList, DiscountLimitModel discountLimit)
        {
            List<string> logs = new List<string>();
            var selectedRightsList = new List<RightsModel>();//已选的优惠列表
            var nutexDic = new Dictionary<string, List<string>>();//互斥组
            int n = 1;

            foreach (var item in rightsRuleModelList)
            {
                if (item.DiscountType != 0)
                {
                    continue;
                }
                if (!item.Status || item.RightsList?.Count == 0)
                    continue;
                item.RightsList = item.RightsList.Where(x => x.RightsType == 0).ToList();
                if (item.RightsList.Count == 0)
                    continue;

                #region orderlog 记录优惠项
                // 超时
                if (!item.Status && item.ShowType == -1)
                {
                    logs.Add($"{busi_prefix}{item.RuleName}查询失败，将跳过该优惠规则");
                }
                else
                {
                    logs.Add($"{busi_prefix}{item.RuleName}{(!item.Status ? "无" : "有")}可用优惠项");
                }
                #endregion

                if (parkingFee <= 0)
                    continue;

                var itemOrderRecord = item.RightsList.First().OrderRecord;

                #region  对互斥组验证，如果包含则跳过优惠
                bool nutexCheck = true;
                foreach (var v in nutexDic)
                {
                    if (v.Value.Contains(itemOrderRecord))
                    {
                        nutexCheck = false;
                        break;
                    }
                }
                if (!nutexCheck)
                {
                    #region orderLog
                    logs.Add($"{n++}.优惠{itemOrderRecord} 有互斥跳过");
                    #endregion
                    continue;
                }
                #endregion

                #region 存储当前互斥组数据，后续验证
                if (discountLimit != null && discountLimit.MutexList?.Count > 0)
                {
                    var mutexIncludeList = discountLimit.MutexList.Where(x => x.OrderRecordList.Contains(itemOrderRecord)).ToList();
                    //
                    for (int i = 0; i < mutexIncludeList.Count; i++)
                    {
                        var _item = mutexIncludeList[i];
                        for (int j = 0; j < _item.OrderRecordList.Count; j++)
                        {
                            var _orderRecord = _item.OrderRecordList[j];
                            if (_orderRecord != itemOrderRecord)
                            {
                                if (!nutexDic.ContainsKey(itemOrderRecord))
                                    nutexDic.Add(itemOrderRecord, new List<string>() { _orderRecord });
                                else
                                    nutexDic[itemOrderRecord].Add(_orderRecord);
                            }

                        }
                    }
                }
                #endregion

                #region 按上限规则，筛选可用的优惠选项
                RightsModel discountItem = null;
                if (discountLimit != null && discountLimit.UpperList?.Count > 0)
                {
                    var upperIncludeList = discountLimit.UpperList.Where(x => x.OrderRecordList.Contains(itemOrderRecord)).ToList();
                    //同一优惠可能多个配置，每一个配置都要进行刷选，留下能用的选项
                    for (int i = 0; i < upperIncludeList.Count; i++)
                    {
                        if (item.RightsList.Count == 0)
                            break;

                        var _item = upperIncludeList[i];
                        var limitValue = selectedRightsList.Where(x => _item.OrderRecordList.Contains(x.OrderRecord)).Sum(x => x.Amount);
                        item.RightsList = item.RightsList.Where(x => x.Amount <= (_item.UpperAmount - limitValue)).ToList();

                        #region orderLog
                        logs.Add($"{n++}.优惠{itemOrderRecord} 优惠明细过滤：优惠金额需小于等于{_item.UpperAmount - limitValue},列表数量{item.RightsList.Count}");
                        #endregion
                    }
                }

                #endregion

                #region 列表多选和勾选、列表单选。多选可能多条（优惠金额累加，rightsID逗号隔开）,每次选择需要验证是否超出上限
                if (item.ShowType == 2)
                {
                    if (item.IsIntellegent)
                    {
                        if (item.RightsList?.Count > 0)
                        {
                            var limitFee = _getOverLimitFee(discountLimit, selectedRightsList, item.RightsList[0].OrderRecord);
                            var _getUpAmount = limitFee <= parkingFee;
                            var upperAmount = limitFee < 0 ? 0 : (limitFee < parkingFee ? limitFee : parkingFee);
                            discountItem = _GetIntellegent(upperAmount, item, _getUpAmount, limitFee);
                            if (discountItem != null)
                            {
                                //金额递减
                                parkingFee -= discountItem.Amount;
                            }
                        }
                    }
                    else
                    {
                        //未打开智选按钮，多选逻辑
                        int selectedAmount = 0;
                        int selectedCount = 0;
                        while (item.RightsList.Count > 0)
                        {
                            //判断每日/每次最多使用  
                            if (item.SelectedMaxCount > 0 && item.SelectedMaxCount <= selectedCount)
                            {
                                logs.Add($"{n++}.优惠{itemOrderRecord} 每日或每次最多使用已超上限");
                                break;
                            }

                            var discountItemTemp = _GetRightsModelByType(parkingFee, item);
                            if (parkingFee <= 0)
                                break;

                            #region orderLog
                            logs.Add($"{n++}.优惠{itemOrderRecord} 优惠金额：{discountItemTemp.Amount},当前金额：{parkingFee}");
                            #endregion

                            selectedAmount += discountItemTemp.Amount;
                            if (_IsOverLimit(discountLimit, selectedRightsList, itemOrderRecord, selectedAmount))
                            {
                                #region orderLog
                                logs.Add($"{n++}.优惠{itemOrderRecord} 优惠金额：{discountItemTemp.Amount}已超上限");
                                #endregion
                                break;
                            }

                            //金额递减
                            parkingFee -= discountItemTemp.Amount;
                            item.RightsList.Remove(discountItemTemp);
                            selectedCount++;

                            #region orderLog
                            logs.Add($"{n++}.优惠{itemOrderRecord} 优惠金额：{discountItemTemp.Amount}未超上限,剩余金额：{parkingFee},列表数量{item.RightsList.Count}");
                            #endregion

                            if (discountItem == null)
                                discountItem = discountItemTemp;
                            else
                            {
                                discountItem.Amount += discountItemTemp.Amount;
                                discountItem.RightsID += "," + discountItemTemp.RightsID;
                            }
                        }
                    }
                }
                else
                {
                    discountItem = _GetRightsModelByType(parkingFee, item);
                    if (discountItem != null)
                    {
                        if (_IsOverLimit(discountLimit, selectedRightsList, itemOrderRecord, discountItem.Amount))
                        {
                            #region orderLog
                            logs.Add($"{n++}.优惠{itemOrderRecord} 优惠金额：{discountItem.Amount}已超上限");
                            #endregion
                            discountItem = null;
                        }
                        else//金额递减
                            parkingFee -= discountItem.Amount;
                    }
                }
                #endregion

                if (discountItem != null)
                {
                    discountItem.RightsName = item.RuleName;
                    selectedRightsList.Add(discountItem);
                }
                else
                {
                    if (nutexDic.ContainsKey(itemOrderRecord))//选择未生效，删除互斥条件
                        nutexDic.Remove(itemOrderRecord);
                }

                #region orderLog
                logs.Add($"{n++}.优惠{itemOrderRecord} |{(discountItem != null ? $"优惠金额:{discountItem.Amount},编号:{discountItem.RightsID}" : "无")}");
                #endregion
            }
            return new Tuple<List<string>, List<RightsModel>>(logs, selectedRightsList);
        }

        /// <summary>
        /// 获取相关限制上限
        /// </summary>
        /// <param name="discountLimit"></param>
        /// <param name="selectedRightsList"></param>
        /// <param name="itemOrderRecord"></param>
        /// <returns></returns>
        private double _getOverLimitFee(DiscountLimitModel discountLimit, List<RightsModel> selectedRightsList, string itemOrderRecord)
        {
            double limitFee = double.MaxValue;
            if (discountLimit != null && discountLimit.UpperList?.Count > 0)
            {
                var upperIncludeList = discountLimit.UpperList.Where(x => x.OrderRecordList.Contains(itemOrderRecord)).ToList();
                //同一优惠可能多个配置，每一个配置都要进行刷选，留下能用的选项
                for (int i = 0; i < upperIncludeList.Count; i++)
                {
                    var _item = upperIncludeList[i];
                    var limitValue = selectedRightsList.Where(x => _item.OrderRecordList.Contains(x.OrderRecord)).Sum(x => x.Amount);
                    double tempLimitFee = _item.UpperAmount - limitValue;
                    if (tempLimitFee  < limitFee)
                    {
                        limitFee = tempLimitFee;
                    }
                }
            }
            return limitFee;
        }



        private class Temp
        {
            public int index { get; set; }
            public int Amount { get; set; }
        }
        /// <summary>
        /// 获取多选具体优惠值
        /// </summary>
        /// <param name="parkingFee"></param>
        /// <param name="item"></param>
        /// <returns></returns>
        private RightsModel _GetIntellegent(double parkingFee, RightsRuleModel item, bool _getUpAmount, double tempNeedPay)
        {
            RightsModel rightsModel = null;
            var RightsList = item.RightsList == null ? new List<RightsModel>() : item.RightsList.Where(x => x.Amount > 0).ToList();
            if (RightsList.Count > 0)
            {
                bool canExceed = false;
                List<int> weightList = new List<int>();
                if (!string.IsNullOrWhiteSpace(item.IntellegentParams))
                {
                    Newtonsoft.Json.Linq.JObject IntellegentParams = Newtonsoft.Json.Linq.JObject.Parse(item.IntellegentParams);
                    bool.TryParse((string)IntellegentParams["canExceed"], out canExceed);
                    var weightListT = (string)IntellegentParams["weightList"];
                    if (!string.IsNullOrWhiteSpace(weightListT))
                    {
                        try
                        {
                            weightList = Newtonsoft.Json.JsonConvert.DeserializeObject<List<int>>(weightListT);
                        }
                        catch(Exception ex) { }
                    }
                }
                if (_getUpAmount)
                {
                    canExceed = false;
                }
                var temp = GetGreedyArr(RightsList, parkingFee, weightList, canExceed, item.SelectedMaxCount, tempNeedPay != double.MaxValue, tempNeedPay);
                if(temp.Count > 0)
                {
                    rightsModel = new RightsModel();
                    rightsModel.OrderRecord = RightsList[0].OrderRecord;
                    for (var i = 0; i < temp.Count; i++)
                    {
                        var index = temp[i];
                        rightsModel.Amount += RightsList[index].Amount;
                        rightsModel.RightsID += $"{(i == 0 ? "" : ",")}{RightsList[index].RightsID}";
                    }
                }
            }
            return rightsModel;
        }
        /// <summary>
        /// 获取智选项
        /// </summary>
        /// <param name="origin"></param>
        /// <param name="needPay"></param>
        /// <param name="weightListParam"></param>
        /// <param name="canExceedParam"></param>
        /// <param name="SelectedMaxCountParam"></param>
        /// <returns></returns>
        private static List<int> GetGreedyArr(List<RightsModel> origin, double needPay, List<int> weightListParam, bool canExceedParam, int SelectedMaxCountParam, bool isUserUpper, double UpperAmount)
        {
            var n = origin.Count;
            var canExceed = canExceedParam;
            var weightList = weightListParam;
            var SelectedMaxCount = SelectedMaxCountParam;
            if (weightList.Count == 0)
            {
                for (var i = 0; i < n; i++)
                {
                    weightList.Add(i);
                }
            }
            var totalTemp = 0;
            var resArr = new List<int>();
            for (var i = 0; i < n && totalTemp < needPay; i++)
            {
                if (origin[weightList[i]].Amount > 0)
                {
                    if (totalTemp + origin[weightList[i]].Amount <= needPay && (resArr.Count < SelectedMaxCount || SelectedMaxCount == 0))
                    {
                        totalTemp += origin[weightList[i]].Amount;
                        resArr.Add(weightList[i]);
                    }
                }
                if (resArr.Count == SelectedMaxCount && SelectedMaxCount != 0)
                {
                    break;
                }
            }
            var length = resArr.Count;
            if (length > 0 && length != n && totalTemp < needPay && canExceed)
            {
                var lastIndex = resArr[length - 1];
                var tempItem = origin[lastIndex];
                var waitSelect = new List<Temp>();
                for (var i = 0; i < n; i++)
                {
                    if (!resArr.Contains(weightList[i]) && totalTemp + origin[weightList[i]].Amount >= needPay)
                    {
                        if (!isUserUpper || (isUserUpper && totalTemp + origin[weightList[i]].Amount <= UpperAmount))
                        {
                            waitSelect.Add(new Temp()
                            {
                                index = weightList[i],
                                Amount = origin[weightList[i]].Amount
                            });
                        }
                    }
                }
                var waitSelectLen = waitSelect.Count;
                if (waitSelectLen > 0)
                {
                    waitSelect = waitSelect.OrderBy(x => x.Amount).ToList();
                    for (var j = 0; j < waitSelectLen; j++)
                    {
                        var tempT = waitSelect[j].Amount + totalTemp;
                        if (tempT >= needPay)
                        {
                            for (var k = length - 1; k >= 0; k--)
                            {
                                if (tempT - origin[weightList[resArr[k]]].Amount >= needPay)
                                {
                                    resArr.RemoveAt(k);
                                }
                            }
                            if ((SelectedMaxCount != 0 && resArr.Count < SelectedMaxCount) || SelectedMaxCount == 0)
                            {
                                resArr.Add(waitSelect[j].index);
                                break;
                            }
                            else
                            {
                                tempT = tempT - waitSelect[j].Amount;
                            }
                        }
                    }
                }
            }
            else if (length == 0 && canExceed)
            {
                var waitSelect = new List<Temp>();
                var tempNeedPay = int.MaxValue;
                var tempIndex = -1;
                var tempAmount = 0;
                for (var i = 0; i < n; i++)
                {
                    if (!resArr.Contains(weightList[i]) && origin[weightList[i]].Amount > 0 && origin[weightList[i]].Amount < tempNeedPay)
                    {
                        if (!isUserUpper || (isUserUpper && origin[weightList[i]].Amount <= UpperAmount))
                        {
                            tempIndex = weightList[i];
                            tempAmount = origin[weightList[i]].Amount;
                            tempNeedPay = tempAmount;
                        }
                    }
                }
                if (tempIndex > -1)
                {
                    waitSelect.Add(new Temp()
                    {
                        index = tempIndex,
                        Amount = tempAmount
                    });
                    resArr.Add(tempIndex);
                }
            }
            return resArr;
        }

        /// <summary>
        /// 取合适的优惠
        /// </summary>
        /// <param name="parkingFee">应付金额</param>
        /// <param name="item"></param>
        /// <param name="type"></param>
        /// <returns></returns>
        private RightsModel _GetRightsModelByType(double parkingFee, RightsRuleModel item, int type = 1)
        {
            RightsModel rightsModel = null;
            if (item.RightsList.Count > 0)
            {
                if (type == 0)//默认 取第一个
                {
                    rightsModel = item.RightsList.First();
                }
                else if (type == 1)//智选 最接近
                {
                    rightsModel = item.RightsList.OrderBy(x => x.Amount).FirstOrDefault(x => x.Amount >= parkingFee);
                    if (rightsModel == null)
                        rightsModel = item.RightsList.OrderByDescending(x => x.Amount).FirstOrDefault(x => x.Amount < parkingFee);
                }
            }
            if (rightsModel != null)
            {
                rightsModel.Minutes = 0;
            }
            return rightsModel;
        }

        /// <summary>
        /// 验证已选优惠是否超过规则上限
        /// </summary>
        /// <param name="discountLimit"></param>
        /// <param name="selectedRightsList"></param>
        /// <param name="itemOrderRecord"></param>
        /// <param name="totalDedu"></param>
        /// <returns></returns>
        private bool _IsOverLimit(DiscountLimitModel discountLimit, List<RightsModel> selectedRightsList, string itemOrderRecord, int amount)
        {
            if (discountLimit != null && discountLimit.UpperList?.Count > 0)
            {
                var upperIncludeList = discountLimit.UpperList.Where(x => x.OrderRecordList.Contains(itemOrderRecord)).ToList();
                //同一优惠可能多个配置，每一个配置都要进行刷选，留下能用的选项
                for (int i = 0; i < upperIncludeList.Count; i++)
                {
                    var _item = upperIncludeList[i];
                    var limitValue = selectedRightsList.Where(x => _item.OrderRecordList.Contains(x.OrderRecord)).Sum(x => x.Amount);
                    if (limitValue + amount > _item.UpperAmount)
                    {
                        return true;
                    }
                }
            }
            return false;
        }

        /// <summary>
        /// 获取 【车场配置】与【用户在C端授权】的 优惠列表的【交集】 待废弃
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="supportDeduction"></param>
        /// <param name="parkID"></param>
        /// <returns></returns>
        public async Task<List<ParkDiscountSetting>> _GetDiscountList(long mallID, List<string> supportDeduction, long parkID)
        {
            MallRights mallRights = await mallRightsRepo.GetAsync(x => x.mallID == mallID);
            List<ParkDiscountSetting> discountSettingList = new List<ParkDiscountSetting>();
            if (mallRights != null && mallRights.Nosec != null && mallRights.Nosec.Count > 0)
            {
                var OrderRecordsList = mallRights.Nosec.Where(x => x.isOpen).Select(x => x.OrderRecord).ToList();
                if (OrderRecordsList?.Count > 0)
                {
                    OrderRecordsList = OrderRecordsList.Intersect(supportDeduction).ToList();
                }
                discountSettingList = await parkDiscountSettingRepo.GetList(mallID, parkID, true, OrderRecordsList);
            }

            return discountSettingList;
        }

        /// <summary>
        /// 接口幂等性判断
        /// </summary>
        /// <param name="order"></param>
        /// <returns></returns>
        public Open.ContractModel.PayOrderOpenResponse IdempotenceOfOrder(ParkFeeOrder order)
        {
            Open.ContractModel.PayOrderOpenResponse result = new Open.ContractModel.PayOrderOpenResponse() { Code = 0 };
            if (order != null)
            {
                switch (order.OrderStatus)
                {
                    case Enum.PayOrderStatus.WaitPay:
                        result.Code = Code.CodeEnum.WaitPayOrderExist.GetValue();
                        result.Message = "订单已创建，支付中，请用同样参数重新发起调用获得支付结果";
                        return result;
                    case Enum.PayOrderStatus.Payed:
                        //判断是否超过15分钟，如果超过15分钟，则返回订单已完成
                        if (order.UpdateTime.AddMinutes(15) > DateTime.Now)
                        {
                            result.Code = 1;
                            result.Message = "";
                            result.Data = new Open.ContractModel.PayOrderOpenModel();
                            result.Data.OrderTradeNo = order.OrderTradeNo;
                            result.Data.PaymentTradeNo = order.PaymentPlatformTradeNo;
                            result.Data.ParkingFee = order.ParkingFee.ToString();
                            result.Data.PayMoney = order.OrderStatus == Enum.PayOrderStatus.WaitPay ? "0" : order.OrderPrice.ToString();
                            result.Data.Deduction = order.TotalDiscount.ToString();//order.FreeAmount.ToString();
                            result.Data.RemainFee = order.OrderStatus == Enum.PayOrderStatus.WaitPay ? order.OrderPrice.ToString() : "0";
                            result.Data.IsFixed = (order.ParkOrderStatus == ParkOrderStatus.Success && order.PayChannel != 1) ? (int)OrderFixed.Fixed : (int)OrderFixed.UnFixed;
                            result.Data.PayType = (int)order.PayType;
                            return result;
                        }
                        else
                        {
                            result.Code = Code.CodeEnum.ParkOrderCompleted.GetValue();
                            result.Message = "OutOrderNo重复，请更换后发起一笔新的交易请求";
                            return result;
                        }
                    default:
                        result.Code = Code.CodeEnum.NeedCreateOrderAgain.GetValue();
                        result.Message = "代扣失败，请更改订单号重新下单";
                        return result;
                }
            }
            return result;
        }

        /// <summary>
        /// 创建0元订单，并置为已支付状态
        /// </summary>
        private async Task<Open.ContractModel.PayOrderOpenResponse> RenderZeroOrder(string plateNo, string outOrderNo, double paidAmount, double parkingFee, double parkingTotalFee, int parkingMinutes, Entity.Park park, EnterInfo enterInfo, PayType payType)
        {
            Open.ContractModel.PayOrderOpenResponse result = new Open.ContractModel.PayOrderOpenResponse();

            var order = await parkFeeOrderRepo.GetAsync(x => x.MallID == park.MallID && x.CreateTime > DateTime.Now.AddMinutes(-Mc.Park.Service.ConfigUtil.ExpireMinutes) && x.ThirdParkCode == park.ParkCode && x.FeeID == outOrderNo);

            //判断订单幂等性
            var idempotenceResult = IdempotenceOfOrder(order);
            if (idempotenceResult.Code != 0)
            {
                return idempotenceResult;
            }

            order = await _CreateOrder(plateNo, outOrderNo, 0, paidAmount, parkingFee, parkingTotalFee, parkingMinutes, enterInfo.InTime.ToString("yyyy-MM-dd HH:mm:ss"), enterInfo.GlobalSerialNumber, payType, park, enterInfo.TradeID);
            order.PayChannel = 2;
            //order.DeductionDetails.Add(new DeductionDetail(Enum.DeductionType.Right, order.MemberRightsID, (int)order.MemberRightTimeOffset, order.MemberRightAmountOffset));
            //order.DeductionDetails.Add(new DeductionDetail(Enum.DeductionType.Allowance, order.MallAllowanceID, (int)order.MallTimeOffset, order.MallAmountOffset));
            //order.DeductionDetails.Add(new DeductionDetail(Enum.DeductionType.Coupon, order.CouponCodes, (int)order.CouponTimeOffset, order.CouponAmountOffset));
            //order.DeductionDetails.Add(new DeductionDetail(Enum.DeductionType.Bonus, order.Bonus.ToString(), (int)order.BonusTimeOffset, order.BonusAmountOffset));
            order.OrderStatus = Enum.PayOrderStatus.Payed;
            order.PayTime = DateTime.Now;
            order.PayType = PayType.Cash;
            order.ExternCallStatus = ExternCallStatus.Success;
            order.UpdateTime = DateTime.Now;
            order.VerifyStatus = VerifyStatus.VerifySuccess;
            order.ParkOrderStatus = ParkOrderStatus.Success;//add by wulefu 2018-04-20

            //await parkFeeOrderRepo.InsertAsync(order, MongoDB.Driver.WriteConcern.Acknowledged);

            #region 构建返回数据
            result.Data = new Open.ContractModel.PayOrderOpenModel();
            result.Data.OrderTradeNo = order.OrderTradeNo;
            result.Data.PaymentTradeNo = order.PaymentPlatformTradeNo;
            result.Data.ParkingFee = order.ParkingFee.ToString();
            result.Data.PayMoney = order.OrderStatus == Enum.PayOrderStatus.WaitPay ? "0" : order.OrderPrice.ToString();
            result.Data.Deduction = order.TotalDiscount.ToString();//order.FreeAmount.ToString();
            result.Data.RemainFee = order.OrderStatus == Enum.PayOrderStatus.WaitPay ? order.OrderPrice.ToString() : "0";
            result.Data.IsFixed = order.OrderStatus == Enum.PayOrderStatus.Payed ? (int)OrderFixed.Fixed : (int)OrderFixed.UnFixed;
            result.Data.PayType = (int)order.PayType;
            #endregion

            //await parkFeeOrderLogRepo.InsertAsync(new ParkFeeOrderLog(order, "业务系统--->订单已结清"));
            return result;
        }

        /// <summary>
        /// 创建关闭的订单，并置为现金支付
        /// </summary>
        private async Task<Open.ContractModel.PayOrderOpenResponse> RenderCloseOrder(string plateNo, string outOrderNo, double paidAmount, double parkingFee, double parkingTotalFee, int parkingMinutes, Entity.Park park, EnterInfo enterInfo, PayType payType, string memo, BindCarInfo bindCarInfo = null)
        {
            Open.ContractModel.PayOrderOpenResponse result = new Open.ContractModel.PayOrderOpenResponse();

            var order = await parkFeeOrderRepo.GetAsync(x => x.MallID == park.MallID && x.CreateTime > DateTime.Now.AddMinutes(-Mc.Park.Service.ConfigUtil.ExpireMinutes) && x.ThirdParkCode == park.ParkCode && x.FeeID == outOrderNo);

            //判断订单幂等性
            var idempotenceResult = IdempotenceOfOrder(order);
            if (idempotenceResult.Code != 0)
            {
                return idempotenceResult;
            }

            order = await _CreateOrder(plateNo, outOrderNo, parkingFee, paidAmount, parkingFee, parkingTotalFee, parkingMinutes, enterInfo.InTime.ToString("yyyy-MM-dd HH:mm:ss"), enterInfo.GlobalSerialNumber, payType, park, enterInfo.TradeID);
            order.PayChannel = 2;
            order.OrderStatus = Enum.PayOrderStatus.WaitPay;
            order.PayTime = null;
            order.PayType = Enum.PayType.NoSelect;
            order.ExternCallStatus = ExternCallStatus.Success;
            order.UpdateTime = DateTime.Now;
            order.VerifyStatus = VerifyStatus.NotVerify;
            order.ParkOrderStatus = ParkOrderStatus.Fail;//add by wulefu 2018-04-20
            if (null != bindCarInfo)
            {
                order.UID = bindCarInfo.UID;
                order.MemberInfo = new ParkMemberInfo()
                {
                    Mobile = bindCarInfo.Mobile,
                    UserMobile = bindCarInfo.Mobile,
                    CardNo = bindCarInfo.CardNo,
                    CardID = bindCarInfo.CardID
                };
            }
            await parkFeeOrderRepo.InsertAsync(order, MongoDB.Driver.WriteConcern.Acknowledged);
            await parkFeeOrderLogRepo.InsertAsync(new ParkFeeOrderLog(order, "业务系统--->" + memo));

            ParkFeeOrder Order_Offline = new ParkFeeOrder();
            Order_Offline = await _CreateOrder(plateNo, outOrderNo, parkingFee, paidAmount, parkingFee, parkingTotalFee, parkingMinutes, enterInfo.InTime.ToString("yyyy-MM-dd HH:mm:ss"), enterInfo.GlobalSerialNumber, payType, park, enterInfo.TradeID);
            Order_Offline.PayChannel = 1;
            Order_Offline.OrderStatus = Enum.PayOrderStatus.Payed;
            Order_Offline.PayTime = DateTime.Now;
            Order_Offline.PayType = Enum.PayType.Cash;
            Order_Offline.ExternCallStatus = ExternCallStatus.Success;
            Order_Offline.UpdateTime = DateTime.Now;
            Order_Offline.VerifyStatus = VerifyStatus.NotVerify;
            Order_Offline.ParkOrderStatus = ParkOrderStatus.Success;//add by wulefu 2018-04-20

            await parkFeeOrderRepo.InsertAsync(Order_Offline, MongoDB.Driver.WriteConcern.Acknowledged);

            #region 构建返回数据
            result.Data = new Open.ContractModel.PayOrderOpenModel();
            result.Data.OrderTradeNo = order.OrderTradeNo;
            result.Data.PaymentTradeNo = order.PaymentPlatformTradeNo;
            result.Data.ParkingFee = order.ParkingFee.ToString();
            result.Data.PayMoney = order.OrderStatus == Enum.PayOrderStatus.WaitPay ? "0" : order.OrderPrice.ToString();
            result.Data.Deduction = order.TotalDiscount.ToString();//order.FreeAmount.ToString();
            result.Data.RemainFee = order.OrderPrice.ToString();
            result.Data.IsFixed = (int)OrderFixed.UnFixed;//返回未结清
            result.Data.PayType = (int)order.PayType;
            #endregion

            return result;
        }

        /// <summary>
        /// 无感支付支付失败以后，生成一笔线下现金成功订单
        /// </summary>
        /// <returns></returns>
        public async Task<Open.ContractModel.PayOrderOpenResponse> RenderNoSecOrder(Entity.Park park, EnterInfo enterInfo, ParkFeeOrder orderOld)
        {
            Open.ContractModel.PayOrderOpenResponse result = new Open.ContractModel.PayOrderOpenResponse();
            ParkFeeOrder order = await _CreateOrder(orderOld.PlateNo, orderOld.FeeID, orderOld.ParkingFee, orderOld.PaidAmount, orderOld.ParkingFee, orderOld.ParkingTotalFee, orderOld.ParkingMinutes, enterInfo.InTime.ToString("yyyy-MM-dd HH:mm:ss"), enterInfo.GlobalSerialNumber, PayType.Cash, park, enterInfo.TradeID);

            //order.PayType = PayType.NoSelect;
            order.UID = orderOld.UID;
            order.OpenId = orderOld.OpenId;
            order.ParkName = orderOld.ParkName;
            order.PayChannel = 1;
            order.MemberInfo = orderOld.MemberInfo;
            //order.DeductionDetails.Add(new DeductionDetail(Enum.DeductionType.Right, order.MemberRightsID, (int)order.MemberRightTimeOffset, order.MemberRightAmountOffset));
            //order.DeductionDetails.Add(new DeductionDetail(Enum.DeductionType.Allowance, order.MallAllowanceID, (int)order.MallTimeOffset, order.MallAmountOffset));
            //order.DeductionDetails.Add(new DeductionDetail(Enum.DeductionType.Coupon, order.CouponCodes, (int)order.CouponTimeOffset, order.CouponAmountOffset));
            //order.DeductionDetails.Add(new DeductionDetail(Enum.DeductionType.Bonus, order.Bonus.ToString(), (int)order.BonusTimeOffset, order.BonusAmountOffset));

            order.OrderStatus = Enum.PayOrderStatus.Payed;
            order.PayTime = DateTime.Now;
            order.PayType = PayType.Cash;
            order.ExternCallStatus = ExternCallStatus.Success;
            order.UpdateTime = DateTime.Now;
            order.VerifyStatus = VerifyStatus.VerifySuccess;
            order.ParkOrderStatus = ParkOrderStatus.Success;//add by wulefu 2018-04-20

            await parkFeeOrderRepo.InsertAsync(order, MongoDB.Driver.WriteConcern.Acknowledged);

            return result;
        }

        public async Task<ParkFeeOrder> _CreateOrder(string plateNo, string outOrderNo, double orderPrice, double paidAmount, double parkingFee, double parkingTotalFee, int parkingMinutes
            , string entryTime, string entrySerialNumber, PayType payType, Entity.Park park, string thirdSerialNumber, int Version = 1, string orderTradeNoFirst = "")
        {
            ParkFeeOrder order = new ParkFeeOrder();
            //order.MemberRightsID = "";
            //order.MemberRights = "";
            //order.MemberRightTimeOffset = 0;
            //order.MemberRightAmountOffset = 0;
            //order.MallAllowanceID = "";
            //order.MallTimeOffset = 0;
            //order.MallAmountOffset = 0;
            //order.CouponCodes = "";
            //order.CouponAmountOffset = 0;
            //order.CouponTimeOffset = 0;
            //order.Bonus = 0;
            //order.BonusAmountOffset = 0;
            //order.BonusTimeOffset = 0;
            //order.FreeMinutes = 0;
            //order.FreeAmount = 0;
            order.UID = 0;
            order.PlateNo = plateNo;
            order.EntryTime = entryTime;// enterInfo.InTime.ToString("yyyy-MM-dd HH:mm:ss");
            order.SerialNumber = entrySerialNumber;//enterInfo.TradeID;//add by wulefu 2018-04-20
            order.ThirdSerialNumber = thirdSerialNumber;
            order.Memo = "";
            order.Extensions = "";
            order.FeeID = outOrderNo;
            order.MallID = park.MallID;
            order.MallName = park.MallName;
            order.ParkName = park.ParkName;
            order.ParkID = park.ID;
            order.ThirdParkCode = park.ParkCode;
            order.ThirdPayParkID = park.ThirdPayParkID;
            order.OrderNo = await IncrementedService.GetInstance.GetOrderNo(park.MallID);
            if (!string.IsNullOrWhiteSpace(orderTradeNoFirst))
            {
                order.OrderTradeNo = orderTradeNoFirst;
            }
            else
            {
                order.OrderTradeNo = await IncrementedService.GetInstance.GetOrderTradeNo(park.MallID, payType);
            }
            order.OrderPrice = orderPrice;
            order.PaidAmount = paidAmount;
            order.ParkingFee = parkingFee;
            order.ParkingTotalFee = parkingTotalFee;
            order.ParkingMinutes = parkingMinutes;
            order.OpenId = "";
            order.MemberInfo = new ParkMemberInfo("", "", "", "", "", 0);
            order.NewVersion = Version;
            return order;
        }

        /// <summary>
        /// 微信或支付宝免密支付，调起支付中心
        /// </summary>
        /// <param name="enterInfo"></param>
        /// <param name="order"></param>
        /// <param name="parkAuthConfig"></param>
        /// <returns></returns>
        public async Task<Tuple<Open.ContractModel.PayOrderOpenResponse, ParkFeeOrder>> PayOrderByAuthChannel(Entity.Park park, EnterInfo enterInfo, ParkFeeOrder order, ParkAuthConfig parkAuthConfig, string errorMsg, BindCarInfo bindCarInfo = null)
        {
            Open.ContractModel.PayOrderOpenResponse result = new Open.ContractModel.PayOrderOpenResponse();
            Tuple<Open.ContractModel.PayOrderOpenResponse, ParkFeeOrder> res = new Tuple<Open.ContractModel.PayOrderOpenResponse, ParkFeeOrder>(result, order);
            
            #region 待支付金额大于0的前提下,判断是否支持免密 并做代扣处理
            if (parkAuthConfig.IsSupportNoPwdPay)
            {
                var channel = Mc.Park.Enum.AuthChannel.NoChannel;
                //确定已开通免密的代扣顺序
                parkAuthConfig.AuthChannels = await new BindCarService().GetAuthOrder(order.MallID, parkAuthConfig.AuthChannels);
                //轮询查无感开通的情况
                var parking_id_Ali = string.Empty;
                var parking_id_Ali_err = string.Empty;
                var parking_id_WXPoint = string.Empty;
                var parking_id_WXPoint_err = string.Empty;

                foreach (var item in parkAuthConfig.AuthChannels)
                {
                    switch (item)
                    {
                        case AuthChannel.AliPay:
                            //渠道为支付宝
                            AlipayParkService alipayParkService = new AlipayParkService(mallID: order.MallID, appid: "", privatekey: "", publickey: "");
                            //测试环境用（10070）
                            if (!(ConfigUtil.EnvironmentType == 0 && order.MallID == 10070))
                            {
                                //支付宝无感停车优惠后发起代扣时，添加判断，如果实付金额超过500元，则认为用户未开启支付宝无感停车
                                if (order.OrderPrice <= 500 * 100)
                                {
                                    if (await CanUseOrder(enterInfo, item))
                                    {
                                        parking_id_Ali = enterInfo.AuthDetail.First(x => x.AuthChannel == AuthChannel.AliPay).ThirdID;
                                        var agreementStatus = await alipayParkService.AgreementQuery(car_number: order.PlateNo);
                                        bool isOpen = agreementStatus.Code == 1 && agreementStatus.Data.agreement_status.Equals("0") ? true : false;
                                        if (isOpen)
                                        {
                                            channel = AuthChannel.AliPay;
                                        }
                                    }
                                    else
                                    {
                                        parking_id_Ali_err = "e1";
                                    }
                                } 
                            }
                            break;
                        case AuthChannel.WeiXinPay:
                            //针对线上车场（11131）做定制处理，测试环境用（10070）
                            if (!(ConfigUtil.EnvironmentType == 0 && order.MallID == 10070))
                            {
                                //微信代扣状态同步
                                PayAccountWxMpRequest payRequest = new PayAccountWxMpRequest()
                                {
                                    MallId = order.MallID,
                                    PayTarget = 3,
                                    RouteParam = new Dictionary<string, string>() { }
                                };
                                payRequest.RouteParam = new Dictionary<string, string>();
                                payRequest.RouteParam.Add("ParkID", order.ParkID.ToString());
                                payRequest.RouteParam.Add("parkingid", order.ParkID.ToString());

                                //获取微信无感支付账号信息
                                try
                                {
                                    var account = await Mc.PayCenter.Client.PayService.Instance.GetPayAccountWxMpAsync(payRequest);

                                    if (account.Code == 1)
                                    {
                                        //微信渠道
                                        WeChatPayService wechatParkService = null;
                                        if (account.Data.IsSubAccount)
                                        {
                                            wechatParkService = new WeChatPayService(order.MallID, account.Data.ParentAppId, account.Data.ParentMchId, account.Data.AppId, account.Data.MchId);
                                        }
                                        else
                                        {
                                            wechatParkService = new WeChatPayService(order.MallID, account.Data.AppId, account.Data.MchId, "", "");
                                        }

                                        var agreementStatus_wx = await wechatParkService.QueryState(order.PlateNo);
                                        if (!string.IsNullOrEmpty(agreementStatus_wx.Data))
                                        {
                                            channel = AuthChannel.NoChannel;
                                        }
                                        else
                                        {
                                            channel = agreementStatus_wx.Code == 1 ? AuthChannel.WeiXinPay : AuthChannel.NoChannel;
                                        }
                                    }
                                }
                                catch (Exception)
                                {

                                }
                            }
                            break;
                        case AuthChannel.WXPayPointPark:
                            #region 微信支付分
                            //针对线上车场（11131）做定制处理，测试环境用（10070）
                            if (bindCarInfo != null)
                            {
                                try
                                {
                                    if (await CanUseOrder(enterInfo, item))
                                    {
                                        parking_id_WXPoint = enterInfo.AuthDetail.First(x => x.AuthChannel == AuthChannel.WXPayPointPark).ThirdID;
                                        // 从用户中心获取openid
                                        var user = await Mc.ClientUser.Service.StandardClient.APIClient.GetInstance.GetUserForOpenAsync(new GetUserForOpenRequest() { MallID = order.MallID, UID = bindCarInfo.UID, ISRealBonus = false });
                                        if (user.Code == 1 && user.Data != null && !string.IsNullOrWhiteSpace(user.Data.WXOPenID))
                                        {
                                            var agreementStatus_wxq = await wxPayPonitService.QueryState(order.MallID, order.ParkID, order.PlateNo, user.Data.WXOPenID);
                                            channel = agreementStatus_wxq.Code != 1 ? AuthChannel.NoChannel : AuthChannel.WXPayPointPark;
                                        }
                                    }
                                    else
                                    {
                                        parking_id_WXPoint_err = "e7";
                                    }
                                }
                                catch (Exception)
                                {
                                }
                            }
                            #endregion
                            break;
                        case AuthChannel.CMB:
                            if (bindCarInfo != null)
                            {
                                CMBCarService cmbService = new CMBCarService();
                                await cmbService.GetCMBPayParam(order.MallID, order.ParkID);
                                var cmsStatus = await cmbService.QueryState(order.MallID, bindCarInfo.UID);
                                bool isOpen = cmsStatus.Code == 1 && cmsStatus.Data != null && cmsStatus.Data == "Y" ? true : false;

                                if (isOpen)
                                {
                                    channel = AuthChannel.CMB;
                                }
                            }

                            break;
                        case AuthChannel.JDPAY:
                            if (bindCarInfo != null)
                            {
                                JDPayCarService cmbService = new JDPayCarService();
                                await cmbService.GetJDPayParam(order.MallID, order.ParkID);
                                var cmsStatus = await cmbService.QueryState(order.MallID, bindCarInfo.UID);
                              
                                if (cmsStatus.Code == 1 && cmsStatus.Data != null && cmsStatus.Data == "Y")
                                {
                                    channel = AuthChannel.JDPAY;
                                }
                            }

                            break;
                    }

                    //当已经赋值了，则不需要跑其他的渠道开通情况
                    if (channel != AuthChannel.NoChannel)
                    {
                        break;
                    }
                }
                string plateNoOrBarCode = string.Empty;
                if (!string.IsNullOrWhiteSpace(order.PlateNo))
                {
                    plateNoOrBarCode = order.PlateNo;
                }
                else if (!string.IsNullOrWhiteSpace(order.Barcode))
                {
                    plateNoOrBarCode = order.Barcode.Length > 8 ? order.Barcode.Substring(0, 8) + "…" : order.Barcode;
                }
                //进行真正的代扣，此时肯定是已经开通了状态
                switch (channel)
                {
                    case AuthChannel.AliPay:
                        await parkFeeOrderLogRepo.InsertAsync(new ParkFeeOrderLog(order, $"{busi_prefix}向支付中心发起代扣申请，免密支付方为支付宝无感停车"));

                        PayOrderRequest payOrder = new PayOrderRequest();
                        payOrder.OrderNo = order.OrderTradeNo;
                        payOrder.Amount = (decimal)order.OrderPrice / (decimal)100.0;
                        payOrder.MallId = order.MallID;
                        //payOrder.OrderDes = string.Format("停车费用：{0}元", payOrder.Amount);
                        payOrder.OrderDes = string.Format("{0}元-{1}-{2}", payOrder.Amount, order.MallName, plateNoOrBarCode);
                        payOrder.ExtendStr = "{\"车牌号\":\"" + order.PlateNo + "\",\"时长\":\"" + order.ParkingMinutes + "分钟\",\"费用\":\"" + payOrder.Amount + "元\"}";//详细
                        payOrder.UserId = order.UID;
                        payOrder.ExpireMintues = Mc.Park.Service.ConfigUtil.ExpireMinutes;
                        payOrder.PayTarget = 3;
                        payOrder.CreateTime = DateTime.Now;
                        payOrder.RouteParam = new Dictionary<string, string>();
                        payOrder.RouteParam.Add("ParkID", order.ParkID.ToString());
                        payOrder.RouteParam.Add("parkingid", order.ParkID.ToString());
                        payOrder.OrderType = "车场线下无感支付";
                        payOrder.ParkingExtend = new ParkingExtenssion()
                        {
                            AllowNoSecPay = true,
                            AllowWxNoSecPay = false,
                            CarNumber = order.PlateNo,
                            ParkingId = order.ParkID.ToString(),
                            AliParkingId = order.ThirdPayParkID,
                            AliSerialNo = parking_id_Ali,
                            PlateColor = WXPayPonitService.getPlateNoColor(order.PlateNo),
                            PlateColorType = WXPayPonitService.getPlateNoColorType(order.PlateNo),
                            StartTime = enterInfo.InTime,
                            EndTime = DateTime.Now,
                        };
                        var payRes = await Mc.PayCenter.Client.PayService.Instance.AliNoSecPayAsync(payOrder);
                        if (payRes.Code != 1 || !payRes.Data.Success)
                        {
                            order = await parkFeeOrderRepo.FindOneAndUpdateAsync(x => x.ID == order.ID, x => x
                                .Set(u => u.PayChannel, 2)
                                .Set(u => u.PayOrderID, (payRes.Data != null && !string.IsNullOrWhiteSpace(payRes.Data.PayOrderId)) ? payRes.Data.PayOrderId : "")
                                .Set(u => u.PayType, PayType.AliNoSec)
                                .Set(u => u.UpdateTime, DateTime.Now)
                                .Set(u => u.ParkOrderStatus, ParkOrderStatus.Fail), writeConcern: WriteConcern.Acknowledged);

                            errorMsg = payRes.Code != 1 ? payRes.Message : string.Format("下单结果：{0},查询结果：{1}", payRes.Data.Msg, payRes.Data.QueryMsg);
                            await parkFeeOrderLogRepo.InsertAsync(new ParkFeeOrderLog(order, $"{busi_prefix}无感停车代扣结果：失败，原因：{errorMsg}"));

                            //失败以后生成一笔线下订单
                            await RenderNoSecOrder(park, enterInfo, order);
                        }
                        else
                        {
                            order = await parkFeeOrderRepo.FindOneAndUpdateAsync(x => x.ID == order.ID, x => x
                                .Set(u => u.VerifyStatus, VerifyStatus.VerifySuccess)
                                .Set(u => u.OrderStatus, Enum.PayOrderStatus.Payed)
                                .Set(u => u.OpenId, payRes.Data.AliUserId)
                                .Set(u => u.FWSIdentity, payRes.Data.AliUserId)
                                .Set(u => u.PayTime, payRes.Data.TradeTime)
                                .Set(u => u.PayType, PayType.AliNoSec)
                                .Set(u => u.PayChannel, 2)
                                .Set(u => u.PaymentPlatformTradeNo, payRes.Data.TransactionId)
                                .Set(u => u.PayOrderID, (payRes.Data != null && !string.IsNullOrWhiteSpace(payRes.Data.PayOrderId)) ? payRes.Data.PayOrderId : "")
                                .Set(u => u.ExternCallStatus, ExternCallStatus.Success)
                                .Set(u => u.ParkOrderStatus, ParkOrderStatus.Success)//add by wulefu 2018-04-20
                                .Set(u => u.PayStatus, Enum.PayOrderStatus.Payed)//add by wulefu 2018-05-3
                                .Set(u => u.UpdateTime, DateTime.Now), writeConcern: WriteConcern.Acknowledged);
                            await parkFeeOrderLogRepo.InsertAsync(new ParkFeeOrderLog(order, $"{busi_prefix}无感停车代扣结果：成功"));

                            //var bindCarInfo = await bindCarInfoRepo.GetAsync(x => x.MallID == order.MallID && x.PlateNo == order.PlateNo && x.IsDel == false && x.Status == 1);

                            // 如果绑车牌记录存在则更新记录中的代扣状态
                            if (bindCarInfo != null)
                                await bindCarInfoRepo.FindOneAndUpdateAsync(x => x.ID == bindCarInfo.ID, x => x.Set(m => m.AuthChannel, AuthChannel.AliPay), writeConcern: WriteConcern.Acknowledged);

                            //现已不同步到支付宝 edit by wulefu 2019-11-21
                            //await parkFeeService.ParkFeeOrderSync("", "", "", "", DateTime.Now, order);
                        }
                        break;
                    case AuthChannel.WeiXinPay:
                        await parkFeeOrderLogRepo.InsertAsync(new ParkFeeOrderLog(order, $"{busi_prefix}向支付中心发起代扣申请，免密支付方为微信无感停车"));

                        payOrder = new PayOrderRequest();
                        payOrder.OrderNo = order.OrderTradeNo;
                        payOrder.Amount = (decimal)order.OrderPrice / (decimal)100.0;
                        payOrder.MallId = order.MallID;
                        payOrder.OrderDes = string.Format("{0}元-{1}-{2}", payOrder.Amount, order.MallName, plateNoOrBarCode);
                        payOrder.ExtendStr = "{\"车牌号\":\"" + order.PlateNo + "\",\"时长\":\"" + order.ParkingMinutes + "分钟\",\"费用\":\"" + payOrder.Amount + "元\"}";//详细
                        payOrder.UserId = order.UID;
                        payOrder.ExpireMintues = Mc.Park.Service.ConfigUtil.ExpireMinutes;
                        payOrder.PayTarget = 3;
                        payOrder.CreateTime = DateTime.Now;
                        payOrder.RouteParam = new Dictionary<string, string>();
                        payOrder.RouteParam.Add("ParkID", order.ParkID.ToString());
                        payOrder.RouteParam.Add("parkingid", order.ParkID.ToString());
                        payOrder.OrderType = "车场线下无感支付";
                        payOrder.ParkingExtend = new ParkingExtenssion()
                        {
                            AllowNoSecPay = false,
                            AllowWxNoSecPay = true,
                            CarNumber = order.PlateNo,
                            ParkingId = order.ParkName,
                            ChargingTime = order.ParkingMinutes * 60
                        };
                        var payRes_wx = await Mc.PayCenter.Client.PayService.Instance.WxNoSecPayAsync(payOrder);
                        if (payRes_wx.Code != 1 || !payRes_wx.Data.Success)
                        {
                            order = await parkFeeOrderRepo.FindOneAndUpdateAsync(x => x.ID == order.ID, x => x
                                .Set(u => u.PayChannel, 2)
                                .Set(u => u.PayOrderID, (payRes_wx.Data != null && !string.IsNullOrWhiteSpace(payRes_wx.Data.PayOrderId)) ? payRes_wx.Data.PayOrderId : "")
                                .Set(u => u.PayType, PayType.WxNoSec)
                                .Set(u => u.UpdateTime, DateTime.Now)
                                .Set(u => u.ParkOrderStatus, ParkOrderStatus.Fail), writeConcern: WriteConcern.Acknowledged);

                            errorMsg = payRes_wx.Code != 1 ? payRes_wx.Message : string.Format("失败代码：{0},失败描述：{1}", payRes_wx.Data.ErrorCode == "VEHICLE_NOT_EXIST" ? (payRes_wx.Data.ErrorCode + "(该车牌尚未绑定微信车主平台)") : payRes_wx.Data.ErrorCode, payRes_wx.Data.ErrorDesc);
                            await parkFeeOrderLogRepo.InsertAsync(new ParkFeeOrderLog(order, $"{busi_prefix}无感停车代扣结果：失败，原因：{errorMsg}"));

                            //失败以后生成一笔线下订单
                            await RenderNoSecOrder(park, enterInfo, order);
                        }
                        else
                        {
                            order = await parkFeeOrderRepo.FindOneAndUpdateAsync(x => x.ID == order.ID, x => x
                                .Set(u => u.VerifyStatus, VerifyStatus.VerifySuccess)
                                .Set(u => u.OrderStatus, Enum.PayOrderStatus.Payed)//此处直接设为已支付，不管后面微信是否扣款
                                                                                        //.Set(u => u.OpenId, "")
                                                                                        //.Set(u => u.PayTime, payRes_wx.Data.TradeTime)
                                .Set(u => u.PayType, PayType.WxNoSec)
                                .Set(u => u.PayChannel, 2)
                                .Set(u => u.PayOrderID, (payRes_wx.Data != null && !string.IsNullOrWhiteSpace(payRes_wx.Data.PayOrderId)) ? payRes_wx.Data.PayOrderId : "")
                                //.Set(u => u.PaymentPlatformTradeNo, payRes_wx.Data.TransactionId)
                                //.Set(u => u.PayOrderID, payRes_wx.Data.PayOrderId)
                                .Set(u => u.ExternCallStatus, ExternCallStatus.Success)
                                .Set(u => u.ParkOrderStatus, ParkOrderStatus.Success)//add by wulefu 2018-04-20
                                .Set(u => u.PayStatus, Enum.PayOrderStatus.Payed)//add by wulefu 2018-05-3
                                .Set(u => u.UpdateTime, DateTime.Now), writeConcern: WriteConcern.Acknowledged);
                            await parkFeeOrderLogRepo.InsertAsync(new ParkFeeOrderLog(order, $"{busi_prefix}无感停车代扣结果：成功"));

                            //var bindCarInfo = await bindCarInfoRepo.GetAsync(x => x.MallID == order.MallID && x.PlateNo == order.PlateNo && x.IsDel == false && x.Status == 1);

                            // 如果绑车牌记录存在则更新记录中的代扣状态
                            if (bindCarInfo != null)
                                await bindCarInfoRepo.FindOneAndUpdateAsync(x => x.ID == bindCarInfo.ID, x => x.Set(m => m.AuthChannel, AuthChannel.WeiXinPay), writeConcern: WriteConcern.Acknowledged);
                            //微信不用同步订单
                            //await parkFeeService.ParkFeeOrderSync("", "", "", "", DateTime.Now, order);
                        }
                        break;
                    case AuthChannel.WXPayPointPark:
                        
                        #region 微信支付分
                        await parkFeeOrderLogRepo.InsertAsync(new ParkFeeOrderLog(order, $"{busi_prefix}向支付中心发起代扣申请，免密支付方为微信支付分停车"));

                        payOrder = new PayOrderRequest();
                        payOrder.OrderNo = order.OrderTradeNo;
                        payOrder.Amount = (decimal)order.OrderPrice / (decimal)100.0;
                        payOrder.MallId = order.MallID;
                        payOrder.OrderDes = string.Format("{0}元-{1}-{2}", payOrder.Amount, order.MallName, plateNoOrBarCode);
                        payOrder.ExtendStr = "{\"车牌号\":\"" + order.PlateNo + "\",\"时长\":\"" + order.ParkingMinutes + "分钟\",\"费用\":\"" + payOrder.Amount + "元\"}";//详细
                        payOrder.UserId = order.UID;
                        payOrder.ExpireMintues = Mc.Park.Service.ConfigUtil.ExpireMinutes;
                        payOrder.PayTarget = 3;
                        payOrder.CreateTime = DateTime.Now;
                        payOrder.RouteParam = new Dictionary<string, string>();
                        payOrder.RouteParam.Add("ParkID", order.ParkID.ToString());
                        payOrder.RouteParam.Add("parkingid", order.ParkID.ToString());
                        payOrder.OrderType = "车场线下无感支付";
                        payOrder.ParkingExtend = new ParkingExtenssion()
                        { 
                            PlateColor = WXPayPonitService.getPlateNoColor(order.PlateNo),
                            ParkingName = order.ParkName,
                            DeviceId = order.ThirdParkCode,
                            ParkingEntryId = parking_id_WXPoint,
                            StartTime = enterInfo.InTime,
                            EndTime = DateTime.Now,
                            AllowNoSecPay = false,
                            AllowWxNoSecPay = false,
                            CanUseWxPointNosecPay = true,
                            AllowWxPointNosecPay = true,
                            CarNumber = order.PlateNo,
                            ParkingId = order.ParkName,
                            ChargingTime = order.ParkingMinutes * 60
                        };
                        var payRes_wx1 =  PayService.Instance.WxPointNoSecPayAsync(payOrder);
                        if (payRes_wx1.Code != 1 || !payRes_wx1.Data.Success)
                        {
                            order = await parkFeeOrderRepo.FindOneAndUpdateAsync(x => x.ID == order.ID, x => x
                                .Set(u => u.PayChannel, 2)
                                .Set(u => u.PayOrderID, (payRes_wx1.Data != null && !string.IsNullOrWhiteSpace(payRes_wx1.Data.PayOrderId)) ? payRes_wx1.Data.PayOrderId : "")
                                .Set(u => u.PayType, PayType.WxPointNoSec)
                                .Set(u => u.UpdateTime, DateTime.Now)
                                .Set(u => u.ParkOrderStatus, ParkOrderStatus.Fail), writeConcern: WriteConcern.Acknowledged);

                            errorMsg = payRes_wx1.Code != 1 ? payRes_wx1.Message : string.Format("失败代码：{0},失败描述：{1}", payRes_wx1.Data.ErrorCode == "VEHICLE_NOT_EXIST" ? (payRes_wx1.Data.ErrorCode + "(该车牌尚未绑定微信车主平台)") : payRes_wx1.Data.ErrorCode, payRes_wx1.Data.ErrorDesc);
                            await parkFeeOrderLogRepo.InsertAsync(new ParkFeeOrderLog(order, $"{busi_prefix}无感停车代扣结果：失败，原因：{errorMsg}"));

                            //失败以后生成一笔线下订单
                            await RenderNoSecOrder(park, enterInfo, order);
                        }
                        else
                        {
                            order = await parkFeeOrderRepo.FindOneAndUpdateAsync(x => x.ID == order.ID, x => x
                                .Set(u => u.VerifyStatus, VerifyStatus.VerifySuccess)
                                .Set(u => u.OrderStatus, Enum.PayOrderStatus.Payed)//此处直接设为已支付，不管后面微信是否扣款                                            
                                .Set(u => u.PayType, PayType.WxPointNoSec)
                                .Set(u => u.PayChannel, 2)
                                .Set(u => u.PayOrderID, (payRes_wx1.Data != null && !string.IsNullOrWhiteSpace(payRes_wx1.Data.PayOrderId)) ? payRes_wx1.Data.PayOrderId : "")
                                .Set(u => u.ExternCallStatus, ExternCallStatus.Success)
                                .Set(u => u.ParkOrderStatus, ParkOrderStatus.Success)
                                .Set(u => u.PayStatus, Enum.PayOrderStatus.Payed)
                                .Set(u => u.UpdateTime, DateTime.Now), writeConcern: WriteConcern.Acknowledged);
                            await parkFeeOrderLogRepo.InsertAsync(new ParkFeeOrderLog(order, $"{busi_prefix}无感停车代扣结果：成功"));

                            // 如果绑车牌记录存在则更新记录中的代扣状态
                            if (bindCarInfo != null)
                                await bindCarInfoRepo.FindOneAndUpdateAsync(x => x.ID == bindCarInfo.ID, x => x.Set(m => m.AuthChannel, AuthChannel.WXPayPointPark), writeConcern: WriteConcern.Acknowledged);
                        }

                        #endregion
                        break;
                    case AuthChannel.CMB:
                        await parkFeeOrderLogRepo.InsertAsync(new ParkFeeOrderLog(order, $"{busi_prefix}向支付中心发起代扣申请，免密支付方为招行无感停车"));

                        //此处现在待定
                        payOrder = new PayOrderRequest();
                        payOrder.OrderNo = order.OrderTradeNo;
                        payOrder.Amount = (decimal)order.OrderPrice / (decimal)100.0;
                        payOrder.MallId = order.MallID;
                        payOrder.OrderDes = string.Format("{0}元-{1}-{2}", payOrder.Amount, order.MallName, plateNoOrBarCode);
                        payOrder.ExtendStr = "{\"车牌号\":\"" + order.PlateNo + "\",\"时长\":\"" + order.ParkingMinutes + "分钟\",\"费用\":\"" + payOrder.Amount + "元\"}";//详细
                        payOrder.UserId = bindCarInfo.UID;
                        payOrder.ExpireMintues = Mc.Park.Service.ConfigUtil.ExpireMinutes;
                        payOrder.PayTarget = 3;
                        payOrder.CreateTime = DateTime.Now;
                        payOrder.RouteParam = new Dictionary<string, string>();
                        payOrder.RouteParam.Add("ParkID", order.ParkID.ToString());
                        payOrder.RouteParam.Add("parkingid", order.ParkID.ToString());
                        payOrder.OrderType = "车场线下无感支付";
                        payOrder.ParkingExtend = new ParkingExtenssion()
                        {
                            AllowNoSecPay = false,
                            AllowWxNoSecPay = false,
                            AllowCmbNoSecPay = true,
                            CarNumber = order.PlateNo,
                            ParkingId = order.ParkName,
                            ChargingTime = order.ParkingMinutes * 60
                        };
                        var payRes_cmb = await Mc.PayCenter.Client.PayService.Instance.CmbNoSecPayAsync(payOrder);
                        if (payRes_cmb.Code != 1 || !payRes_cmb.Data.Success)
                        {
                            order = await parkFeeOrderRepo.FindOneAndUpdateAsync(x => x.ID == order.ID, x => x
                                .Set(u => u.PayChannel, 2)
                                .Set(u => u.PayOrderID, (payRes_cmb.Data != null && !string.IsNullOrWhiteSpace(payRes_cmb.Data.PayOrderId)) ? payRes_cmb.Data.PayOrderId : "")
                                .Set(u => u.PayType, PayType.CmbNoSecPay)
                                .Set(u => u.UpdateTime, DateTime.Now)
                                .Set(u => u.ParkOrderStatus, ParkOrderStatus.Fail), writeConcern: WriteConcern.Acknowledged);

                            errorMsg = payRes_cmb.Code != 1 ? payRes_cmb.Message : string.Format("失败代码：{0},失败描述：{1}", payRes_cmb.Data.ErrorCode, payRes_cmb.Data.ErrorDesc);
                            await parkFeeOrderLogRepo.InsertAsync(new ParkFeeOrderLog(order, $"{busi_prefix}无感停车代扣结果：失败，原因：{errorMsg}"));

                            //失败以后生成一笔线下订单
                            await RenderNoSecOrder(park, enterInfo, order);
                        }
                        else
                        {
                            order = await parkFeeOrderRepo.FindOneAndUpdateAsync(x => x.ID == order.ID, x => x
                                .Set(u => u.VerifyStatus, VerifyStatus.VerifySuccess)
                                .Set(u => u.OrderStatus, Enum.PayOrderStatus.Payed)//此处直接设为已支付，不管后面微信是否扣款
                                                                                        //.Set(u => u.OpenId, "")
                                                                                        //.Set(u => u.PayTime, payRes_wx.Data.TradeTime)
                                .Set(u => u.PayType, PayType.CmbNoSecPay)
                                .Set(u => u.PayChannel, 2)
                                .Set(u => u.PayOrderID, (payRes_cmb.Data != null && !string.IsNullOrWhiteSpace(payRes_cmb.Data.PayOrderId)) ? payRes_cmb.Data.PayOrderId : "")
                                //.Set(u => u.PaymentPlatformTradeNo, payRes_wx.Data.TransactionId)
                                //.Set(u => u.PayOrderID, payRes_wx.Data.PayOrderId)
                                .Set(u => u.ExternCallStatus, ExternCallStatus.Success)
                                .Set(u => u.ParkOrderStatus, ParkOrderStatus.Success)//add by wulefu 2018-04-20
                                .Set(u => u.PayStatus, Enum.PayOrderStatus.Payed)//add by wulefu 2018-05-3
                                .Set(u => u.UpdateTime, DateTime.Now), writeConcern: WriteConcern.Acknowledged);
                            await parkFeeOrderLogRepo.InsertAsync(new ParkFeeOrderLog(order, $"{busi_prefix}无感停车代扣结果：成功"));

                            //var bindCarInfo = await bindCarInfoRepo.GetAsync(x => x.MallID == order.MallID && x.PlateNo == order.PlateNo && x.IsDel == false && x.Status == 1);

                            // 如果绑车牌记录存在则更新记录中的代扣状态
                            if (bindCarInfo != null)
                                await bindCarInfoRepo.FindOneAndUpdateAsync(x => x.ID == bindCarInfo.ID, x => x.Set(m => m.AuthChannel, AuthChannel.CMB), writeConcern: WriteConcern.Acknowledged);
                            //微信不用同步订单
                            //await parkFeeService.ParkFeeOrderSync("", "", "", "", DateTime.Now, order);
                        }

                        break;
                    case AuthChannel.JDPAY:
                        await parkFeeOrderLogRepo.InsertAsync(new ParkFeeOrderLog(order, $"{busi_prefix}向支付中心发起代扣申请，免密支付方为白条无感支付"));

                        //协议号
                        var model = await jdPayBindRepo.GetAsync(x => x.MallID == order.MallID && x.UID == bindCarInfo.UID && x.Status == CUPBindStatus.Normal);
                        string agreementNo = "";
                        if (model != null)
                        {
                            agreementNo = model.SignId;
                        }
                        payOrder = new PayOrderRequest();
                        payOrder.OrderNo = order.OrderTradeNo;
                        payOrder.Amount = (decimal)order.OrderPrice / (decimal)100.0;
                        payOrder.MallId = order.MallID;
                        payOrder.OrderDes = string.Format("{0}元-{1}-{2}", payOrder.Amount, order.MallName, plateNoOrBarCode);
                        payOrder.ExtendStr = "{\"车牌号\":\"" + order.PlateNo + "\",\"时长\":\"" + order.ParkingMinutes + "分钟\",\"费用\":\"" + payOrder.Amount + "元\"}";//详细
                        payOrder.UserId = bindCarInfo.UID;
                        payOrder.ExpireMintues = Mc.Park.Service.ConfigUtil.ExpireMinutes;
                        payOrder.PayTarget = 3;
                        payOrder.CreateTime = DateTime.Now;
                        payOrder.RouteParam = new Dictionary<string, string>();
                        payOrder.RouteParam.Add("ParkID", order.ParkID.ToString());
                        payOrder.RouteParam.Add("parkingid", order.ParkID.ToString());
                        payOrder.OrderType = "车场线下无感支付";
                        payOrder.ParkingExtend = new ParkingExtenssion()
                        {
                            AllowNoSecPay = false,
                            AllowWxNoSecPay = false,
                            AllowCmbNoSecPay = false,
                            AllowJdNoSecPay = true,
                            JdNoSecAgrNo = agreementNo,
                            CarNumber = order.PlateNo,
                            ParkingId = order.ParkName,
                            ChargingTime = order.ParkingMinutes * 60,
                            ParkPlace = park.MallAddress
                        };
                        var payRes_jd = await Mc.PayCenter.Client.PayService.Instance.JdNoSecPayAsync(payOrder);
                        if (payRes_jd.Code != 1 || !payRes_jd.Data.Success)
                        {
                            order = await parkFeeOrderRepo.FindOneAndUpdateAsync(x => x.ID == order.ID, x => x
                                .Set(u => u.PayChannel, 2)
                                .Set(u => u.PayOrderID, (payRes_jd.Data != null && !string.IsNullOrWhiteSpace(payRes_jd.Data.PayOrderId)) ? payRes_jd.Data.PayOrderId : "")
                                .Set(u => u.PayType, PayType.JdNoSecPay)
                                .Set(u => u.UpdateTime, DateTime.Now)
                                .Set(u => u.ParkOrderStatus, ParkOrderStatus.Fail), writeConcern: WriteConcern.Acknowledged);

                            errorMsg = payRes_jd.Code != 1 ? payRes_jd.Message : string.Format("失败代码：{0},失败描述：{1}", payRes_jd.Data.ErrorCode, payRes_jd.Data.ErrorDesc);
                            await parkFeeOrderLogRepo.InsertAsync(new ParkFeeOrderLog(order, $"{busi_prefix}无感停车代扣结果：失败，原因：{errorMsg}"));

                            //失败以后生成一笔线下订单
                            await RenderNoSecOrder(park, enterInfo, order);
                        }
                        else
                        {
                            order = await parkFeeOrderRepo.FindOneAndUpdateAsync(x => x.ID == order.ID, x => x
                                .Set(u => u.VerifyStatus, VerifyStatus.VerifySuccess)
                                .Set(u => u.OrderStatus, Enum.PayOrderStatus.Payed)//此处直接设为已支付，不管后面微信是否扣款
                                                                                        //.Set(u => u.OpenId, "")
                                                                                        //.Set(u => u.PayTime, payRes_wx.Data.TradeTime)
                                .Set(u => u.PayType, PayType.JdNoSecPay)
                                .Set(u => u.PayChannel, 2)
                                 .Set(u => u.PayOrderID, (payRes_jd.Data != null && !string.IsNullOrWhiteSpace(payRes_jd.Data.PayOrderId)) ? payRes_jd.Data.PayOrderId : "")
                                //.Set(u => u.PaymentPlatformTradeNo, payRes_wx.Data.TransactionId)
                                //.Set(u => u.PayOrderID, payRes_wx.Data.PayOrderId)
                                .Set(u => u.ExternCallStatus, ExternCallStatus.Success)
                                .Set(u => u.ParkOrderStatus, ParkOrderStatus.Success)//add by wulefu 2018-04-20
                                .Set(u => u.PayStatus, Enum.PayOrderStatus.Payed)//add by wulefu 2018-05-3
                                .Set(u => u.UpdateTime, DateTime.Now), writeConcern: WriteConcern.Acknowledged);
                            await parkFeeOrderLogRepo.InsertAsync(new ParkFeeOrderLog(order, $"{busi_prefix}无感停车代扣结果：成功"));
                            
                            // 如果绑车牌记录存在则更新记录中的代扣状态
                            if (bindCarInfo != null)
                                await bindCarInfoRepo.FindOneAndUpdateAsync(x => x.ID == bindCarInfo.ID, x => x.Set(m => m.AuthChannel, AuthChannel.JDPAY), writeConcern: WriteConcern.Acknowledged);
                        }
                        break;
                    case AuthChannel.NoChannel:
                        //该车牌没有开通免密，则失败
                        order = await parkFeeOrderRepo.FindOneAndUpdateAsync(x => x.ID == order.ID, x => x
                            .Set(u => u.PayChannel, 2)
                            .Set(u => u.PayType, PayType.NoSelect)
                            .Set(u => u.UpdateTime, DateTime.Now), writeConcern: WriteConcern.Acknowledged);

                        errorMsg = $"该车牌没有开通免密代扣{parking_id_Ali_err}{parking_id_WXPoint_err}";
                        await parkFeeOrderLogRepo.InsertAsync(new ParkFeeOrderLog(order, $"{busi_prefix}无感停车代扣结果：失败，原因：{errorMsg}"));

                        //失败以后生成一笔线下订单
                        await RenderNoSecOrder(park, enterInfo, order);
                        break;
                }

                if (order.OrderStatus != Enum.PayOrderStatus.Payed)//不判断免密支付失败是否回滚 edit by wulefu 2018-05-22
                {
                    // 创建退款单
                    await parkDeduService.CreateRefundOrder(order.OrderTradeNo, 0, $"{busi_prefix}交易失败，订单准备回滚，原因：{errorMsg}", "发起免密代扣失败", order);

                    #region 构建返回数据
                    result.Data = new Open.ContractModel.PayOrderOpenModel();
                    result.Data.OrderTradeNo = order.OrderTradeNo;
                    result.Data.PaymentTradeNo = order.PaymentPlatformTradeNo;
                    result.Data.ParkingFee = order.ParkingFee.ToString();
                    result.Data.PayMoney = order.OrderStatus == Enum.PayOrderStatus.WaitPay ? "0" : order.OrderPrice.ToString();
                    //result.Data.Deduction = order.FreeAmount.ToString();
                    result.Data.Deduction = order.TotalDiscount.ToString();//order.DeductionDetails?.Count > 0 ? order.DeductionDetails.Sum(x => x.Amount).ToString() : "0";
                    result.Data.RemainFee = order.OrderStatus == Enum.PayOrderStatus.WaitPay ? order.OrderPrice.ToString() : "0";
                    result.Data.IsFixed = order.OrderStatus == Enum.PayOrderStatus.Payed ? (int)OrderFixed.Fixed : (int)OrderFixed.UnFixed;
                    result.Data.PayType = (int)order.PayType;
                    result.Data.PayOrderID = order.PayOrderID;
                    #endregion
                }
                else
                {
                    #region 构建返回数据
                    result.Data = new Open.ContractModel.PayOrderOpenModel();
                    result.Data.OrderTradeNo = order.OrderTradeNo;
                    result.Data.PaymentTradeNo = order.PaymentPlatformTradeNo;
                    result.Data.ParkingFee = order.ParkingFee.ToString();
                    result.Data.PayMoney = order.OrderStatus == Enum.PayOrderStatus.WaitPay ? "0" : order.OrderPrice.ToString();
                    //result.Data.Deduction = order.FreeAmount.ToString();
                    result.Data.Deduction = order.TotalDiscount.ToString();//order.DeductionDetails?.Count > 0 ? order.DeductionDetails.Sum(x => x.Amount).ToString() : "0";
                    result.Data.RemainFee = order.OrderStatus == Enum.PayOrderStatus.WaitPay ? order.OrderPrice.ToString() : "0";
                    result.Data.IsFixed = order.OrderStatus == Enum.PayOrderStatus.Payed ? (int)OrderFixed.Fixed : (int)OrderFixed.UnFixed;
                    result.Data.PayType = (int)order.PayType;
                    result.Data.PayOrderID = order.PayOrderID;
                    #endregion
                }
            }
            #endregion

            #region 写入缓存，把处理结果写入缓存中 add by wulefu 2018-11-13
            string cacheKey_result = string.Format("ParkNoSec_{0}_{1}_result", order.MallID, order.PlateNo);
            int VehicleIsInPaySeconds = ConfigUtil.EnvironmentType == 2 ? 390 : 60; ;//5分钟过期---由5分钟改成6.5分钟，也就是390秒 edit by wulefu 2019-02-18
            var cacheObj = new CacheEntity.ParkPayCache_CE(order.MallID, cacheKey_result, order.ID);
            await Cache.ParkPayCache.Instance.SetAsync(cacheObj, DateTimeOffset.Now.AddSeconds(VehicleIsInPaySeconds));
            #endregion


            return new Tuple<Open.ContractModel.PayOrderOpenResponse, ParkFeeOrder>(result, order);
        }


        #region 无感停车加入流水号有效性判断

        public async Task<bool> CanUseOrder(EnterInfo enterInfo, AuthChannel item, VerifyStatus verifyStatus = VerifyStatus.NotVerify)
        {
            if (enterInfo == null || enterInfo.AuthDetail == null)
            {
                return false;
            }
            var authDetail = enterInfo.AuthDetail.FirstOrDefault(x => x.AuthChannel == item);
            if (verifyStatus == VerifyStatus.NotVerify)
            {
                return enterInfo.verifyStatus == verifyStatus && authDetail != null && !string.IsNullOrWhiteSpace(authDetail.ThirdID);
            }
            else
            {
                return authDetail != null && !string.IsNullOrWhiteSpace(authDetail.ThirdID);
            }
        }

        #endregion

        #endregion

        #region 请求封装
        /// <summary>
        /// 执行HTTP POST请求。
        /// </summary>
        /// <returns>HTTP响应</returns>
        public async Task<DiscountService.ContractModel.ResponseModel<ParkExternCall>> DoPost(string data, string url, long mallID)
        {
            //DiscountService.ContractModel.ResponseModel<string> res = new DiscountService.ContractModel.ResponseModel<string>();

            //var pec = new ParkExternCall();
            //pec.MallID = request.MallID;
            //pec.Method = url;
            //try
            //{
            //    string result = "";

            //    var request = WebRequest.Create(url);
            //    request.Method = "post";
            //    request.ContentType = "text/xml";
            //    request.Headers.Add("charset:utf-8");
            //    var encoding = Encoding.GetEncoding("utf-8");

            //    if (data != null)
            //    {
            //        byte[] buffer = encoding.GetBytes(data);
            //        request.ContentLength = buffer.Length;
            //        request.GetRequestStream().Write(buffer, 0, buffer.Length);

            //        using (HttpWebResponse wr = request.GetResponse() as HttpWebResponse)
            //        {
            //            using (StreamReader reader = new StreamReader(wr.GetResponseStream(), encoding))
            //            {
            //                result = reader.ReadToEnd();
            //            }
            //        }
            //    }
            //    else
            //    {
            //        //request.ContentLength = 0;
            //    }

            //    if (string.IsNullOrEmpty(result))
            //    {
            //        res.Code = 0;
            //        res.Message = "未接收数据";
            //    }
            //    else
            //    {
            //        res.Data = result;

            //    }
            //    // 构建返回对象
            //    pec.Url = url;
            //    pec.RequestType = "post";
            //    pec.InterfaceType = "车场";
            //    pec.Request = data;
            //    pec.Header = "";// string.IsNullOrWhiteSpace(httpItem.UserAgent) ? httpItem.Header.ToString() : string.Concat(httpItem.Header.ToString(), httpItem.UserAgent);
            //    pec.Response = result;
            //    pec.ResContentType = "";// response.Header == null ? "" : (string.IsNullOrEmpty(response.Header["Content-Type"]) ? "" : response.Header["Content-Type"]);
            //    pec.IsSuccess = System.Net.HttpStatusCode.OK;// response.StatusCode == System.Net.HttpStatusCode.OK;
            //    pec.Memo = "车场优惠查询";
            //    pec.Mills = sw.ElapsedMilliseconds;

            //}
            //catch(Exception ex)
            //{
            //    res.Code = 1100;
            //    res.Message = "错误信息为：" + ex.Message;
            //}
            //finally
            //{

            //}

            DiscountService.ContractModel.ResponseModel<ParkExternCall> res = new DiscountService.ContractModel.ResponseModel<ParkExternCall>();

            try
            {
                var method = url;
                if (url.Contains("http://park.discount-t.mallcoo.cn/"))
                    method = url.Replace("http://park.discount-t.mallcoo.cn/", "");
                else if (url.Contains("http://park.discount.mallcoo.cn/"))
                    method = url.Replace("http://park.discount.mallcoo.cn/", "");
                //var method = url.Substring(url.ToLower().IndexOf("mallcoo.cn/")+ "mallcoo.cn/".Length);
                res.Data = await ParkServiceProxy.Request(mallID, method, url, data, "application/json;charset=utf-8", "POST", "车场优惠查询", null);
            }
            catch (Exception e)
            {
                res.Message = e.Message;
                res.Data = new ParkExternCall();
                res.Data.Exceptions = Newtonsoft.Json.JsonConvert.SerializeObject(e);
                res.Data.ExCode = Code.CodeEnum.HttpExcuteError.GetValue();
                res.Data.ExMessage = e.Message;
                res.Data.IsSuccess = false;
            }
            finally
            {
                res.Code = res.Data.ExCode == 0 ? 1 : res.Data.ExCode;
            }

            return res;
        }

        #endregion

        #region 取特定字段的值，设定特定字段的值 利用反射实现
        /// <summary>
        /// 获取类中的属性值
        /// </summary>
        /// <param name="FieldName"></param>
        /// <param name="obj"></param>
        /// <returns></returns>
        public string GetModelValue(string FieldName, object obj)
        {
            try
            {
                Type Ts = obj.GetType();
                object o = Ts.GetProperty(FieldName).GetValue(obj, null);
                string Value = Convert.ToString(o);
                if (string.IsNullOrEmpty(Value)) return null;
                return Value;
            }
            catch
            {
                return null;
            }
        }

        /// <summary>
        /// 设置类中的属性值
        /// </summary>
        /// <param name="FieldName"></param>
        /// <param name="Value"></param>
        /// <param name="obj"></param>
        /// <returns></returns>
        public bool SetModelValue(string FieldName, string Value, object obj)
        {
            try
            {
                Type Ts = obj.GetType();
                object v = Convert.ChangeType(Value, Ts.GetProperty(FieldName).PropertyType);
                Ts.GetProperty(FieldName).SetValue(obj, v, null);
                return true;
            }
            catch
            {
                return false;
            }
        }
        #endregion
    }
}