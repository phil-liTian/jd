using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

using Mc.CouponCenter.Enum;
using Mc.Coupon.API.ClientCode;
using Mc.Coupon.API.ContractModel;
using Mc.Coupon.API.ContractModel.DTO.V1.OperatingCoupon;
using Mc.Coupon.API.ContractModel.DTO.V1.PutIn;
using Mc.Coupon.API.ContractModel.DTO.V1.QueryCoupon;
using Mc.Coupon.API.ContractModel.DTO.V1.QueryCVR;
using Mc.Tuan.Util;
using Raven.Rpc.IContractModel;
using Mc.Tuan.Code;

namespace Mc.Tuan.AllClientService
{
    public class CouponService
    {
        static Log _log = new Log("CouponService");
        //public static bool FreezeCoupon(bool isFreeze, long mallId, long userId, string orderItemId, long opId, string opName, bool fromSystem = false)
        //{
        //    try
        //    {
        //        CardVoucher.Enum.State state = CardVoucher.Enum.State.Normal;
        //        if (isFreeze)
        //            state = CardVoucher.Enum.State.Freezed;
        //        var response = Mc.CardVoucher.Service.Client.APIClient.GetInstance.UpdateCouponStateSync(new CardVoucher.ContractModel.UpdateCouponStateParam
        //        {
        //            MallID = mallId,
        //            UID = userId,
        //            BussinessID = orderItemId,
        //            State = state,
        //            ChangeChannel = CardVoucher.Enum.CouponChangeChannel.Groupbuy,
        //            ChangePeopleID = opId,
        //            ChangePeople = opName,
        //            ChangePlatform = fromSystem ? CardVoucher.Enum.CouponChangePlatform.System : CardVoucher.Enum.CouponChangePlatform.Lapp
        //        });
        //        if (response == null)
        //            throw new Exception("freeze coupon response empty");
        //        switch (response.Code)
        //        {
        //            case CardVoucher.Enum.Code.Failure:
        //                throw new Exception("failed to freeze coupon");
        //            case CardVoucher.Enum.Code.Success:
        //            case CardVoucher.Enum.Code.DataEmpty:
        //                return true;
        //            case CardVoucher.Enum.Code.NotCancelCoupon:
        //                return false;
        //            default:
        //                throw new Exception("invalid freeze coupon code " + response.Code);
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        _log.Error(ex);
        //        throw;
        //    }
        //}


        //public static async Task<bool> FreezeCouponAsync(bool isFreeze, long mallId, long userId, string orderItemId, long opId, string opName, bool fromSystem = false)
        //{
        //    try
        //    {
        //        CardVoucher.Enum.State state = CardVoucher.Enum.State.Normal;
        //        if (isFreeze)
        //            state = CardVoucher.Enum.State.Freezed;
        //        var response = await Mc.CardVoucher.Service.Client.APIClient.GetInstance.UpdateCouponState(new CardVoucher.ContractModel.UpdateCouponStateParam
        //        {
        //            MallID = mallId,
        //            UID = userId,
        //            BussinessID = orderItemId,
        //            State = state,
        //            ChangeChannel = CardVoucher.Enum.CouponChangeChannel.Groupbuy,
        //            ChangePeopleID = opId,
        //            ChangePeople = opName,
        //            ChangePlatform = fromSystem ? CardVoucher.Enum.CouponChangePlatform.System : CardVoucher.Enum.CouponChangePlatform.Lapp
        //        });
        //        if (response == null)
        //            throw new Exception("freeze coupon response empty");
        //        switch (response.Code)
        //        {
        //            case CardVoucher.Enum.Code.Failure:
        //                throw new Exception("failed to freeze coupon");
        //            case CardVoucher.Enum.Code.Success:
        //            case CardVoucher.Enum.Code.DataEmpty:
        //                return true;
        //            case CardVoucher.Enum.Code.NotCancelCoupon:
        //                return false;
        //            default:
        //                throw new Exception("invalid freeze coupon code " + response.Code);
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        _log.Error(ex);
        //        throw;
        //    }
        //}

        ///// <summary>
        ///// 删除券
        ///// </summary>
        ///// <param name="mallId"></param>
        ///// <param name="uid"></param>
        ///// <param name="businessId"></param>
        ///// <param name="changePeople"></param>
        ///// <param name="changePeopleId"></param>
        ///// <returns></returns>
        //public static async Task<bool> DeleteCouponAsync(long mallId, long uid, string businessId, string changePeople, long changePeopleId)
        //{
        //    var res = await Mc.CardVoucher.Service.Client.APIClient.GetInstance.CouponGetCancelByBussinessID(new CardVoucher.ContractModel.DTO.Lapp.CouponGetCancelByBussinessIDParam()
        //    {
        //        MallID = mallId,
        //        UID = uid,
        //        BussinessID = businessId,
        //        ChangeChannel = CardVoucher.Enum.CouponChangeChannel.Groupbuy,
        //        ChangePeopleID = changePeopleId,
        //        ChangePeople = changePeople,
        //        ChangePlatform = CardVoucher.Enum.CouponChangePlatform.System,
        //    });
        //    return res.Code == CardVoucher.Enum.Code.Success || res.Code == CardVoucher.Enum.Code.NotCancelCoupon;
        //}
        ///// <summary>
        ///// 判断卡券是否可退
        ///// </summary>
        ///// <param name="mallId"></param>
        ///// <param name="orderItemId"></param>
        ///// <remarks>
        ///// 此方法只做弱验证，只有卡券接口返回信息中有卡券被使用时返回不可退，其他情况均返回可退，后台退款审核时强验证
        ///// </remarks>
        ///// <returns></returns>
        //public async Task<ResponseModel<int>> CanReturnCouponAsync(long mallId, long userId, string orderItemId)
        //{
        //    try
        //    {
        //        var res = await Mc.CardVoucher.Service.Client.APIClient.GetInstance.CheckGroupbuyCancel(new CardVoucher.ContractModel.CheckGroupbuyCancelParam { MallID = mallId, UID = userId, BussinessID = orderItemId });
        //        if (res.Code == CardVoucher.Enum.Code.NotCancelCoupon || res.Code == CardVoucher.Enum.Code.HasExecpCoupon || res.Code == CardVoucher.Enum.Code.DataEmpty)
        //            return new ResponseModel<int> { Code = (int)res.Code, Message = res.Message };
        //        return ResponseBuilder.Create(APIResponseCode.Success);
        //    }
        //    catch (Exception ex)
        //    {
        //        _log.Error(ex);
        //        return ResponseBuilder.Create(APIResponseCode.Success);
        //    }
        //}
        /// <summary>
        /// 删除券
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="uid"></param>
        /// <param name="businessId"></param>
        /// <param name="changePeople"></param>
        /// <param name="changePeopleId"></param>
        /// <returns></returns>
        public static async Task<bool> DeleteCouponAsyncV2(long mallId, long uid, string businessId, string changePeople, long changePeopleId)
        {
            ////去除UID参数，支持券转赠
            var res = await Coupon.API.Client.V1.CouponAPIClient.GetInstance.CancelByBusinessID(new CancelByBusinessIDParam
            {
                MallID = mallId,
                //UID = uid,
                BussinessID = businessId,
                ChangeChannel = CouponChangeChannelV2.Groupbuy,
                ChangePeopleID = changePeopleId,
                ChangePeople = changePeople,
                ChangePlatform = CouponChangePlatformV2.Other,
            });
            return res.Code == APIClientCode.Success || res.Code == APIClientCode.NotCancelCoupon;
        }


        /// <summary>
        /// 同步接口券作废
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="uid"></param>
        /// <param name="businessId"></param>
        /// <param name="changePeople"></param>
        /// <param name="changePeopleId"></param>
        /// <returns></returns>
        public static bool DeleteCouponV2(long mallId, long uid, string businessId, string changePeople, long changePeopleId)
        {
            ////去除UID参数，支持券转赠
            var res = Coupon.API.Client.V1.CouponAPIClient.GetInstance.CancelByBusinessIDSync(new CancelByBusinessIDParam
            {
                MallID = mallId,
                //UID = uid,
                BussinessID = businessId,
                ChangeChannel = CouponChangeChannelV2.Groupbuy,
                ChangePeopleID = changePeopleId,
                ChangePeople = changePeople,
                ChangePlatform = CouponChangePlatformV2.Other,
            });
            return res.Code == APIClientCode.Success || res.Code == APIClientCode.NotCancelCoupon;
        }

        /// <summary>
        /// 冻结或解冻卡券 异步
        /// </summary>
        /// <param name="isFreeze"></param>
        /// <param name="mallId"></param>
        /// <param name="userId"></param>
        /// <param name="orderItemId"></param>
        /// <param name="opId"></param>
        /// <param name="opName"></param>
        /// <param name="fromSystem"></param>
        /// <returns></returns>
        public static async Task<bool> FreezeCouponAsyncV2(bool isFreeze, long mallId, long userId, string orderItemId, long opId, string opName, bool fromSystem = false)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(opName))
                {
                    opName = "user name is null ";
                }
                //去除UID参数，支持券转赠
                var response = await Coupon.API.Client.V1.CouponAPIClient.GetInstance.FreezeAndThawAsync(new FreezeAndThawParam
                {
                    MallID = mallId,
                    BussinessID = orderItemId,
                    ChangeChannel = CouponChangeChannelV2.Groupbuy,
                    ChangePeopleID = opId,
                    ChangePeople = opName,
                    ChangePlatform = fromSystem ? CouponChangePlatformV2.Other : CouponChangePlatformV2.Web,
                    IsFreeze = isFreeze,
                    //UserID = userId
                });
                if (response == null)
                    throw new Exception("freeze coupon response empty");
                switch (response.Code)
                {
                    case APIClientCode.Failure:
                        throw new Exception("failed to freeze coupon");
                    case APIClientCode.Success:
                    case APIClientCode.DataIsNull:
                        return true;
                    case APIClientCode.NotCancelCoupon:
                        return false;
                    default:
                        throw new Exception("invalid freeze coupon code " + response.Code);
                }
            }
            catch (Exception ex)
            {
                _log.Error(ex);
                throw;
            }
        }
        /// <summary>
        /// 冻结或解冻卡券 同步
        /// </summary>
        /// <param name="isFreeze"></param>
        /// <param name="mallId"></param>
        /// <param name="userId"></param>
        /// <param name="orderItemId"></param>
        /// <param name="opId"></param>
        /// <param name="opName"></param>
        /// <param name="fromSystem"></param>
        /// <returns></returns>
        public static bool FreezeCouponV2(bool isFreeze, long mallId, long userId, string orderItemId, long opId, string opName, bool fromSystem = false)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(opName))
                {
                    opName = "user name is null ";
                }
                //去除UID参数，支持券转赠
                var response = Coupon.API.Client.V1.CouponAPIClient.GetInstance.FreezeAndThaw(new FreezeAndThawParam
                {
                    MallID = mallId,
                    BussinessID = orderItemId,
                    ChangeChannel = CouponChangeChannelV2.Groupbuy,
                    ChangePeopleID = opId,
                    ChangePeople = opName,
                    ChangePlatform = fromSystem ? CouponChangePlatformV2.Other : CouponChangePlatformV2.Web,
                    IsFreeze = isFreeze,
                    CouponID = 0,
                    Header = null,
                    //UserID = userId,
                });
                if (response == null)
                    throw new Exception("freeze coupon response empty");
                switch (response.Code)
                {
                    case APIClientCode.Failure:
                        throw new Exception("failed to freeze coupon");
                    case APIClientCode.Success:
                    case APIClientCode.DataIsNull:
                    case APIClientCode.CouponIsFreezeAndThaw:
                        return true;
                    case APIClientCode.NotCancelCoupon:
                        return false;
                    default:
                        throw new Exception("invalid freeze coupon code " + response.Code);
                }
            }
            catch (Exception ex)
            {
                _log.Error(ex);
                throw;
            }
        }

        /// <summary>
        /// 判断卡券是否可退
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="userId"></param>
        /// <param name="orderItemId"></param>
        /// <remarks>
        /// 此方法只做弱验证，只有卡券接口返回信息中有卡券被使用时返回不可退，其他情况均返回可退，后台退款审核时强验证
        /// </remarks>
        /// <returns></returns>
        public static async Task<ResponseModel<int>> CanReturnCouponAsyncV2(long mallId, long userId, string orderItemId)
        {
            try
            {
                //去除UID,支持券转赠
                var res = await Coupon.API.Client.V1.CouponAPIClient.GetInstance.CheckCancelByBusinessIDAsync(new CheckCancelByBusinessIDParam() { MallID = mallId, BussinessID = orderItemId });
                if (res.Code == APIClientCode.NotCancelCoupon || res.Code == APIClientCode.HasExecpCoupon || res.Code == APIClientCode.DataIsNull)
                    return new ResponseModel<int> { Code = (int)res.Code, Message = res.Message };
                return ResponseBuilder.Create(APIResponseCode.Success);
            }
            catch (Exception ex)
            {
                _log.Error(ex);
                return new ResponseModel<int> { Code = -1, Message = ex.Message };
            }
        }
        /// <summary>
        /// 批量判断卡券是否可退
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="userId"></param>
        /// <param name="orderItemId"></param>
        /// <remarks>
        /// 此方法只做弱验证，只有卡券接口返回信息中有卡券被使用时返回不可退，其他情况均返回可退，后台退款审核时强验证
        /// </remarks>
        /// <returns></returns>
        public static async Task<List<Tuple<string, bool, string>>> BatchCanReturnCouponAsyncV2(long mallId, long userId, List<string> orderItemId)
        {
            //去除UID,支持券转赠
            var res = await Coupon.API.Client.V1.CouponAPIClient.GetInstance.CheckCancelByBusinessIDsAsync(new CheckCancelByBusinessIDsParam { MallID = mallId, BussinessIDs = orderItemId });
            if (res.Code != APIClientCode.Success)
                return null;
            List<Tuple<string, bool, string>> list = new List<Tuple<string, bool, string>>();
            res.Data.ForEach(c =>
            {
                list.Add(new Tuple<string, bool, string>(c.BussinessID, c.Code == APIClientCode.Success, c.CodeMsg));
            });
            return list;
        }
        /// <summary>
        /// 判断卡券是否可退
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="orderItemId"></param>
        /// <remarks>
        /// 此方法只做弱验证，只有卡券接口返回信息中有卡券被使用时返回不可退，其他情况均返回可退，后台退款审核时强验证
        /// </remarks>
        /// <returns></returns>
        public static async Task<ResponseModel<int>> CanReturnCouponAsync(long mallId, long userId, string orderItemId)
        {
            try
            {
                //2.0升级，//去除UID参数，支持券转赠
                var param = new CheckCancelByBusinessIDParam()
                {
                    MallID = mallId,
                    //UID = userId,
                    BussinessID = orderItemId
                };
                var res = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.CheckCancelByBusinessIDAsync(param);
                if (res.Code == APIClientCode.NotCancelCoupon || res.Code == APIClientCode.HasExecpCoupon ||
                    res.Code == APIClientCode.DataIsNull)
                {
                    return new ResponseModel<int> { Code = (int)res.Code, Message = res.Message };
                }
                return new ResponseModel<int> { Code = 1 };
                //var res = await Mc.CardVoucher.Service.Client.APIClient.GetInstance.CheckGroupbuyCancel(new CardVoucher.ContractModel.CheckGroupbuyCancelParam { MallID = mallId, UID = userId, BussinessID = orderItemId });
                //if (res.Code == CardVoucher.Enum.Code.NotCancelCoupon || res.Code == CardVoucher.Enum.Code.HasExecpCoupon || res.Code == CardVoucher.Enum.Code.DataEmpty)
                //    return new ResponseModel<int> { Code = (int)res.Code, Message = res.Message };
                //return ResponseBuilder.Create(APIResponseCode.Success);
            }
            catch (Exception ex)
            {
                _log.Error(ex);
                return new ResponseModel<int> { Code = -1, Message = ex.Message };
            }
        }

        /// <summary>
        /// 获取券包详情
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="userId"></param>
        /// <param name="orderItemId"></param>
        /// <returns></returns>
        public static async Task<List<GetCouponListByBusinessIDs_Out>> GetCouponList(long mallId, long userId, string orderItemId)
        {
            try
            {
                //2.0升级,去除UID,支持券转赠
                var param = new GetCouponListByBusinessIDsParam()
                {
                    BusinessIDList = new List<string>() { orderItemId },
                    MallID = mallId,
                    //UID = userId
                };
                var response = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.GetCouponListByBusinessIDsAsync(param);
                if (response.Code == APIClientCode.Success && response.Data?.GetCouponListByBusinessIDsDic != null && response.Data.GetCouponListByBusinessIDsDic.Count > 0)
                {
                    return response.Data.GetCouponListByBusinessIDsDic[orderItemId];
                }
                return null;
                //GetCouponListByBussinessID_LappParam param = new GetCouponListByBussinessID_LappParam() { MallID = mallId, BussinessID = orderItemId, UID = userId };
                //Response<List<CouponInfoBuyModel>> couponData = await Mc.CardVoucher.Service.Client.APIClient.GetInstance.GetCouponListByBussinessID(param);
                //return couponData.Data;
            }
            catch (Exception ex)
            {
                _log.Error(ex);
                return null;
            }
        }
        /// <summary>
        /// 获取券包详情
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="userId"></param>
        /// <param name="orderItemId"></param>
        /// <returns></returns>
        public static List<GetCouponListByBusinessIDs_Out> GetCouponListSync(long mallId, long userId, string orderItemId)
        {
            try
            {
                //2.0升级，去除UID,支持券转赠
                var param = new GetCouponListByBusinessIDsParam()
                {
                    BusinessIDList = new List<string>() { orderItemId },
                    MallID = mallId,
                    //UID = userId
                };
                var response = Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.GetCouponListByBusinessIDs(param);
                if (response.Code == APIClientCode.Success && response.Data?.GetCouponListByBusinessIDsDic != null && response.Data.GetCouponListByBusinessIDsDic.Count > 0)
                {
                    return response.Data.GetCouponListByBusinessIDsDic[orderItemId];
                }
                return null;
            }
            catch (Exception ex)
            {
                _log.Error(ex);
                return null;
            }
        }

        /// <summary>
        /// 获取券包详情
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="userId"></param>
        /// <param name="orderItemIds"></param>
        /// <returns></returns>
        public static Dictionary<string, List<GetCouponListByBusinessIDs_Out>> GetCouponListSync(long mallId, long userId, List<string> orderItemIds)
        {
            try
            {
                //2.0升级，//去除UID参数，支持券转赠
                var param = new GetCouponListByBusinessIDsParam()
                {
                    BusinessIDList = orderItemIds,
                    MallID = mallId,
                    //UID = userId
                };
                var response = Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.GetCouponListByBusinessIDs(param);
                if (response.Code == APIClientCode.Success && response.Data?.GetCouponListByBusinessIDsDic != null && response.Data.GetCouponListByBusinessIDsDic.Count > 0)
                {
                    return response.Data.GetCouponListByBusinessIDsDic;
                }
                return null;
            }
            catch (Exception ex)
            {
                _log.Error(ex);
                return null;
            }
        }

        public static async Task<Dictionary<string, List<GetCouponListByBusinessIDs_Out>>> GetCouponsByOrderIds(long mallId, long userId,
            IEnumerable<string> oids)
        {
            try
            {
                //去除UID参数，支持券转赠
                var res = await Coupon.API.Client.V1.CouponAPIClient.GetInstance.GetCouponListByBusinessIDsAsync(new GetCouponListByBusinessIDsParam
                {
                    //UID = userId,
                    MallID = mallId,
                    BusinessIDList = oids.ToList()
                });
                return res.Data?.GetCouponListByBusinessIDsDic;
            }
            catch (Exception)
            {
                return new Dictionary<string, List<GetCouponListByBusinessIDs_Out>>();
            }
        }

        /// <summary>
        /// 通过卡券id列表查询卡券信息
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="cvrId"></param>
        /// <returns></returns>
        public static async Task<List<CVRByMallIDAndIDs>> GetCVRByMallIDAndIDs(long mallId, List<long> cvrIds)
        {
            //2.0升级
            var param = new CVRByMallIDAndIDsParam()
            {
                CVRSearchList = new List<CVRSearch>()
            };
            foreach (var item in cvrIds)
            {
                param.CVRSearchList.Add(new CVRSearch()
                {
                    MallID = mallId,
                    CVRID = item
                });
            }

            var response = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.CVRByMallIDAndIDsAsync(param);
            if (response.Code == APIClientCode.Success && response.Data?.CVRModelList != null && response.Data.CVRModelList.Count > 0)
            {
                return response.Data.CVRModelList;
            }
            return null;
        }



        /// <summary>
        /// 通过卡券id查询卡券信息
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="cvrId"></param>
        /// <returns></returns>
        public static async Task<CVRByMallIDAndIDs> GetCVRByMallIDAndID(long mallId, long cvrId)
        {
            //2.0升级
            var param = new CVRByMallIDAndIDsParam()
            {
                CVRSearchList = new List<CVRSearch> { new CVRSearch { MallID = mallId, CVRID = cvrId } }
            };
            var response = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.CVRByMallIDAndIDsAsync(param);
            if (response.Code == APIClientCode.Success && response.Data?.CVRModelList != null && response.Data.CVRModelList.Count > 0)
            {
                return response.Data.CVRModelList.First();
            }
            return null;
        }

        public static async Task<List<CVRByMallIDAndIDs>> GetBatchCVRByMallIDAndID(long mallId, IEnumerable<long> cvrIdList)
        {
            //2.0升级
            var param = new CVRByMallIDAndIDsParam()
            {
                CVRSearchList = cvrIdList.Select(cvrId => new CVRSearch() { MallID = mallId, CVRID = cvrId }).ToList()
            };
            var response = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.CVRByMallIDAndIDsAsync(param);
            if (response.Code == APIClientCode.Success && response.Data?.CVRModelList != null)
            {
                return response.Data.CVRModelList;
            }
            return null;

        }

        public static async Task<CVRByMallIDAndIDs> GetCVRByMallIDAndIDV2(long mallId, long cvrId)
        {
            //2.0升级
            var param = new CVRByMallIDAndIDsParam()
            {
                CVRSearchList = new List<CVRSearch> { new CVRSearch { MallID = mallId, CVRID = cvrId } }
            };
            var response = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.CVRByMallIDAndIDsAsync(param);
            if (response.Code == APIClientCode.Success && response.Data?.CVRModelList != null && response.Data.CVRModelList.Count > 0)
            {
                return response.Data.CVRModelList.First();
            }
            return null;
        }

        /// <summary>
        /// 2.0升级
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public static async Task<List<GetCouponRuleList_Out>> GetCouponRuleList(GetCouponRuleListParam param)
        {
            var response = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.GetCouponRuleListAsync(param);
            if (response.Code == APIClientCode.Success && response.Data?.GetCouponRuleOutList != null && response.Data.GetCouponRuleOutList.Count > 0)
            {
                return response.Data.GetCouponRuleOutList;
            }
            return null;
        }


        /// <summary>
        /// 2.0升级
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public static async Task<Dictionary<string, PutInEntity>> InitPutInV2(PutInCouponsParam param)
        {
            return await PutInCouponBatchAddOrUpdateAsync(param);
        }

        /// <summary>
        /// 2.0升级
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        private static async Task<Dictionary<string, PutInEntity>> PutInCouponBatchAddOrUpdateAsync(PutInCouponsParam param)
        {
            var response = await PutInCouponBatchAsync(param);
            if (response.Code == APIClientCode.Success && response.Data?.ItemResult != null &&
                response.Data.ItemResult.Count > 0)
            {
                return response.Data.ItemResult;
            }
            return null;
        }

        /// <summary>
        /// 2.0升级
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        private static async Task<APIResponse<PutInCouponBatchModel>> PutInCouponBatchAsync(PutInCouponsParam param)
        {
            var response = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.PutInCouponBatch(param);
            return response;
        }

        /// <summary>
        /// 2.0升级
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public static async Task<Dictionary<string, PutInEntity>> OperatingPutInStoreCount(PutInCouponsParam param)
        {
            return await PutInCouponBatchAddOrUpdateAsync(param);
        }

        /// <summary>
        /// 2.0升级
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public static async Task<APIResponse<PutInCouponBatchModel>> ResettingPutInStock(PutInCouponsParam param)
        {
            return await PutInCouponBatchAsync(param);
        }

        /// <summary>
        /// 通过投放Id获取券规则
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="pIdList"></param>
        /// <returns></returns>
        public static async Task<List<Coupon.API.ContractModel.DTO.V1.Rule.GetRuleByPutIDsModel>> GetRuleByMallIDAndPutIDs(long mallId, IEnumerable<long> putIdList)
        {
            var param = new Coupon.API.ContractModel.DTO.V1.Rule.GetRuleByPutIDsParam()
            {
                MallID=mallId,
                PICMIDList= putIdList.ToList()
            };
            var response = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.GetRuleByPutIDsAsync(param);
            if (response.Code == APIClientCode.Success && response.Data!= null && response.Data.Count>0)
            {
                return response.Data;
            }
            return null;

        }


    }
}
