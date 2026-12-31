using Mc.Mall.Code;
using Mc.Park.DiscountService.ContractModel;
using Microsoft.AspNetCore.Mvc;
using ShoppingMall.ClientApp.Service.HostWeb.Filters;
using ShoppingMall.ClientApp.ServiceModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;

namespace ShoppingMall.ClientApp.Service.HostWeb.Controllers
{
    /// <summary>
    /// 优惠抵扣
    /// </summary>
    [Route("[controller]/[action]")]
    public class PromotionController : BaseApiController
    {
        private PromotionService promotionService;

        public PromotionController()
        {
            promotionService = new PromotionService();
        }

        /// <summary>
        /// 获取券优惠列表
        /// </summary>
        /// <param name="mid"></param>
        /// <returns></returns>
        [HttpPost]
        public GetStandardRightsResponse GetFoldCouponList(GetStandardRightsRequest request)
        {
            if (request == null)
            {
                return new GetStandardRightsResponse() { Code = (int)Code.CodeEnum.ParameterError, Message = Code.CodeEnum.ParameterError.GetDesc() };
            }
            var res = promotionService.GetFoldCouponList(request.MallID, request.UID, request.OrderRecord, request.NeedPayAmount,request.DiscountName, request.ExtendFields);
            return res;
        }

        /// <summary>
        /// 获取券优惠列表
        /// </summary>
        /// <param name="mid"></param>
        /// <returns></returns>
        [HttpPost]
        public GetStandardRightsResponse GetNoFoldCouponList(GetStandardRightsRequest request)
        {
            if (request == null)
            {
                return new GetStandardRightsResponse() { Code = (int)Code.CodeEnum.ParameterError, Message = Code.CodeEnum.ParameterError.GetDesc() };
            }
            var res = promotionService.GetNoFoldCouponList(request.MallID, request.UID, request.OrderRecord, request.NeedPayAmount, request.DiscountName, request.ExtendFields);

            return res;
        }

        /// <summary>
        /// 券核销
        /// </summary>
        /// <param name="mid"></param>
        /// <returns></returns>
        [HttpPost]
        public DeductStandardRightsResponse DeduFoldCouponList(DeductStandardRightsRequest request)
        {
            if (request == null)
            {
                return new DeductStandardRightsResponse() { Code = (int)Code.CodeEnum.ParameterError, Message = Code.CodeEnum.ParameterError.GetDesc() };
            }
            var res = promotionService.DeduFoldCouponList(request.MallID, request.BusinessID, request.UID, request.OrderRecord, request.RightID, request.ExtendFields);

            return res;
        }

        /// <summary>
        /// 券核销
        /// </summary>
        /// <param name="mid"></param>
        /// <returns></returns>
        [HttpPost]
        public DeductStandardRightsResponse DeduNoFoldCouponList(DeductStandardRightsRequest request)
        {
            if (request == null)
            {
                return new DeductStandardRightsResponse() { Code = (int)Code.CodeEnum.ParameterError, Message = Code.CodeEnum.ParameterError.GetDesc() };
            }
            var res = promotionService.DeduNoFoldCouponList(request.MallID, request.BusinessID, request.UID, request.OrderRecord, request.RightID, request.ExtendFields);

            return res;
        }

        /// <summary>
        /// 券回滚
        /// </summary>
        /// <param name="mid"></param>
        /// <returns></returns>
        [HttpPost]
        public RollbackStandardRightsResponse RollbackFoldCouponList(RollbackStandardRightsRequest request)
        {
            if (request == null)
            {
                return new RollbackStandardRightsResponse() { Code = (int)Code.CodeEnum.ParameterError, Message = Code.CodeEnum.ParameterError.GetDesc() };
            }
            var res = promotionService.RollbackFoldCouponList(request.MallID, request.RightsID, request.UID, request.OrderRecord);

            return res;
        }

        /// <summary>
        /// 券回滚
        /// </summary>
        /// <param name="mid"></param>
        /// <returns></returns>
        [HttpPost]
        public RollbackStandardRightsResponse RollbackNoFoldCouponList(RollbackStandardRightsRequest request)
        {
            if (request == null)
            {
                return new RollbackStandardRightsResponse() { Code = (int)Code.CodeEnum.ParameterError, Message = Code.CodeEnum.ParameterError.GetDesc() };
            }
            var res = promotionService.RollbackNoFoldCouponList(request.MallID, request.RightsID, request.UID, request.OrderRecord);

            return res;
        }

        /// <summary>
        /// 用户领券
        /// </summary>
        /// <param name="id"></param>
        /// <param name="openId"></param>
        /// <returns></returns>
        [CheckUserToken]
        [HttpPost]
        public ShoppingMall.ClientApp.ServiceModel.ResponseModel UserGetCoupon(long id, string openId)
        {
            var result = new ShoppingMall.ClientApp.ServiceModel.ResponseModel();
            try
            {
                promotionService.UserReceiveCoupon(UID, MallID, id, 1, openId);
                result.Code = Code.CodeEnum.Success;
            }
            catch (Exception e)
            {
                result.Code = Code.CodeEnum.Error;
                result.Message = e.Message;
            }

            return result;
        }

        /// <summary>
        ///获取用户领券列表
        /// </summary>
        /// <param name="shopIds"></param>
        /// <returns></returns>
        [CheckUserToken]
        [HttpPost]
        public ShoppingMall.ClientApp.ServiceModel.ResponseModel<List<GetReceiveCouponResponse>> GetReceiveCouponList(ReceiveCouponRequest param)
        {
            return promotionService.GetReceiveCouponList(param.shopIds, param.productIds, MallID, UID);
        }

        /// <summary>
        /// 获取用户领券列表 新接口 由于前端的逻辑，暂时没有接
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [CheckUserToken]
        [HttpPost]
        public ShoppingMall.ClientApp.ServiceModel.ResponseModel<GetPromotionResponse> GetPromotionList(ReceiveCouponRequest param) {
            var result = new ShoppingMall.ClientApp.ServiceModel.ResponseModel<GetPromotionResponse>();
            try
            {
                result.Data= promotionService.GetPrmotionList(param, MallID, UID);
            }
            catch (Exception e)
            {

                result.Code = Code.CodeEnum.Error;
                result.Message = e.Message;
            }
            return result;
        }

        #region 满减 满件

        /// <summary>
        /// 获取满减优惠列表 满减
        /// </summary>
        /// <param name="mid"></param>
        /// <returns></returns>
        [HttpPost]
        public GetStandardRightsResponse GetMoneyOffDiscountList(GetStandardRightsRequest request)
        {
            if (request == null)
            {
                return new GetStandardRightsResponse() { Code = (int)Code.CodeEnum.ParameterError, Message = Code.CodeEnum.ParameterError.GetDesc() };
            }
            var res = promotionService.GetMoneyOffDiscountList(request.MallID, request.UID, request.OrderRecord, request.NeedPayAmount, request.DiscountName, request.ExtendFields);
            return res;
        }

        /// <summary>
        /// 获取满减优惠列表 满件
        /// </summary>
        /// <param name="mid"></param>
        /// <returns></returns>
        [HttpPost]
        public GetStandardRightsResponse GetQuantityOffDiscountList(GetStandardRightsRequest request)
        {
            if (request == null)
            {
                return new GetStandardRightsResponse() { Code = (int)Code.CodeEnum.ParameterError, Message = Code.CodeEnum.ParameterError.GetDesc() };
            }
            var res = promotionService.GetQuantityOffDiscountList(request.MallID, request.UID, request.OrderRecord, request.NeedPayAmount, request.DiscountName, request.ExtendFields);
            return res;
        }

        /// <summary>
        /// 核销 满减
        /// </summary>
        /// <param name="mid"></param>
        /// <returns></returns>
        [HttpPost]
        public DeductStandardRightsResponse DeduMoneyOffDiscountList(DeductStandardRightsRequest request)
        {
            if (request == null)
            {
                return new DeductStandardRightsResponse() { Code = (int)Code.CodeEnum.ParameterError, Message = Code.CodeEnum.ParameterError.GetDesc() };
            }
            var res = promotionService.DeduMoneyOffDiscountList(request.MallID, request.BusinessID, request.UID, request.OrderRecord, request.RightID, request.ExtendFields);

            return res;
        }

        /// <summary>
        /// 核销 满件
        /// </summary>
        /// <param name="mid"></param>
        /// <returns></returns>
        [HttpPost]
        public DeductStandardRightsResponse DeduQuantityOffDiscountList(DeductStandardRightsRequest request)
        {
            if (request == null)
            {
                return new DeductStandardRightsResponse() { Code = (int)Code.CodeEnum.ParameterError, Message = Code.CodeEnum.ParameterError.GetDesc() };
            }
            var res = promotionService.DeduQuantityOffDiscountList(request.MallID, request.BusinessID, request.UID, request.OrderRecord, request.RightID, request.ExtendFields);

            return res;
        }

        /// <summary>
        /// 回滚 满减
        /// </summary>
        /// <param name="mid"></param>
        /// <returns></returns>
        [HttpPost]
        public RollbackStandardRightsResponse RollbackMoneyOffDiscountList(RollbackStandardRightsRequest request)
        {
            if (request == null)
            {
                return new RollbackStandardRightsResponse() { Code = (int)Code.CodeEnum.ParameterError, Message = Code.CodeEnum.ParameterError.GetDesc() };
            }
            var res = promotionService.RollbackMoneyOffDiscountList(request.MallID, request.BusinessID, request.UID, request.OrderRecord);

            return res;
        }

        /// <summary>
        /// 回滚 满件
        /// </summary>
        /// <param name="mid"></param>
        /// <returns></returns>
        [HttpPost]
        public RollbackStandardRightsResponse RollbackQuantityOffDiscountList(RollbackStandardRightsRequest request)
        {
            if (request == null)
            {
                return new RollbackStandardRightsResponse() { Code = (int)Code.CodeEnum.ParameterError, Message = Code.CodeEnum.ParameterError.GetDesc() };
            }
            var res = promotionService.RollbackQuantityOffDiscountList(request.MallID, request.BusinessID, request.UID, request.OrderRecord);

            return res;
        }
        #endregion

        #region 动态积分抵扣

        /// <summary>
        /// 积分动态抵扣
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public GetStandardRightsResponse GetPointDeductionList(GetStandardRightsRequest request) {
            if (request == null)
            {
                return new GetStandardRightsResponse() { Code = (int)Code.CodeEnum.ParameterError, Message = Code.CodeEnum.ParameterError.GetDesc() };
            }
            var res = promotionService.GetPointDeductionList(request.MallID, (decimal)request.Bonus,request.OrderRecord, request.NeedPayAmount, request.DiscountName, request.ExtendFields);
            return res;
        }

        /// <summary>
        /// 核销 积分动态抵扣
        /// </summary>
        /// <param name="mid"></param>
        /// <returns></returns>
        [HttpPost]
        public DeductStandardRightsResponse DeduPointDeductionList(DeductStandardRightsRequest request)
        {
            if (request == null)
            {
                return new DeductStandardRightsResponse() { Code = (int)Code.CodeEnum.ParameterError, Message = Code.CodeEnum.ParameterError.GetDesc() };
            }
            var res = promotionService.DeduPointDeductionList(request.MallID, request.BusinessID, request.UID, request.OrderRecord, request.RightID, request.ExtendFields);

            return res;
        }

        /// <summary>
        /// 回滚 积分动态抵扣
        /// </summary>
        /// <param name="mid"></param>
        /// <returns></returns>
        [HttpPost]
        public RollbackStandardRightsResponse RollbackPointDeductionList(RollbackStandardRightsRequest request)
        {
            if (request == null)
            {
                return new RollbackStandardRightsResponse() { Code = (int)Code.CodeEnum.ParameterError, Message = Code.CodeEnum.ParameterError.GetDesc() };
            }
            var res = promotionService.RollbackPointDeductionList(request.MallID, request.BusinessID, request.UID, request.OrderRecord);

            return res;
        }
        #endregion


        #region 勋章优惠

        /// <summary>
        /// 勋章优惠查询
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<GetStandardRightsResponse> GetMedalList(GetStandardRightsRequest request) {
            if (request == null)
            {
                return new GetStandardRightsResponse() { Code = (int)Code.CodeEnum.ParameterError, Message = Code.CodeEnum.ParameterError.GetDesc() };
            }
            return await promotionService.GetMedalList(request);
        }

        /// <summary>
        /// 勋章优惠核销
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public DeductStandardRightsResponse DeduMedalList(DeductStandardRightsRequest request) {

            if (request == null)
            {
                return new DeductStandardRightsResponse() { Code = (int)Code.CodeEnum.ParameterError, Message = Code.CodeEnum.ParameterError.GetDesc() };
            }
            return  promotionService.DeduMedalList(request);
        }


        /// <summary>
        /// 勋章优惠回滚
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public RollbackStandardRightsResponse RollbackMedalList(RollbackStandardRightsRequest request) {
            if (request == null)
            {
                return new RollbackStandardRightsResponse() { Code = (int)Code.CodeEnum.ParameterError, Message = Code.CodeEnum.ParameterError.GetDesc() };
            }
            return promotionService.RollbackMedalList(request);
        }


        #endregion
    }
}