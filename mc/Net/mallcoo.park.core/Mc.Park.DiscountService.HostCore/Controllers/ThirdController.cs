using Mc.Mall.Code;
using Mc.Park.Discount.Service;
using Mc.Park.DiscountService.ContractModel;
using Mc.Park.DiscountService.HostCore.Filter;
using Mc.Park.DiscountService.HostCore.ThirdService;
using Mc.Park.DiscountService.HostCore.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.DiscountService.HostCore.Controllers
{
    public class ThirdController : BaseApiController
    {
        public async Task<GetStandardRightsResponse> Query(GetStandardRightsRequest request)
        {
            //long _mid = request._MappingMid <= 0 ? request.MallID : request._MappingMid;
            bool isRight = true;
            var service = ServiceFactory.CreateService<IDiscountService, GetStandardRightsRequest>(request._ServiceName, request.MallID, request, out isRight);
            if (!isRight)
            {
                return new GetStandardRightsResponse()
                {
                    Data = new RightsRuleModel() { IsShow = false }
                };
            }
            if (service == null)
                return Error<GetStandardRightsResponse, RightsRuleModel>("Query", request.MallID);
            var result = await service.GetDiscounts(request);
            return result;
        }

        public async Task<DeductStandardRightsResponse> Deduction(DeductStandardRightsRequest request)
        {
            //long _mid = request._MappingMid <= 0 ? request.MallID : request._MappingMid;
            bool isRight = true;
            var service = ServiceFactory.CreateService<IDiscountService, DeductStandardRightsRequest>(request._ServiceName, request.MallID, request, out isRight);
            if (!isRight)
            {
                return new DeductStandardRightsResponse()
                {
                    Code = Code.CodeEnum.PermissionDenied.GetValue(),
                    Message = Code.CodeEnum.PermissionDenied.GetDesc(),
                    Data = new DeductRightsModel() { }
                };
            }
            if (service == null)
                return Error<DeductStandardRightsResponse, DeductRightsModel>("Deduction", request.MallID);
            var result = await service.UseDiscounts(request);
            return result;
        }

        public async Task<RollbackStandardRightsResponse> Rollback(RollbackStandardRightsRequest request)
        {
            //long _mid = request._MappingMid <= 0 ? request.MallID : request._MappingMid;
            bool isRight = true;
            var service = ServiceFactory.CreateService<IDiscountService, RollbackStandardRightsRequest>(request._ServiceName, request.MallID, request, out isRight);
            if (!isRight)
            {
                return new RollbackStandardRightsResponse()
                {
                    Code = Code.CodeEnum.PermissionDenied.GetValue(),
                    Message = Code.CodeEnum.PermissionDenied.GetDesc(),
                    Data = new RollbackRightsModel() { }
                };
            }
            if (service == null)
                return Error<RollbackStandardRightsResponse, RollbackRightsModel>("Rollback", request.MallID);
            var result = await service.RollbackDiscounts(request);
            return result;
        }

        public async Task<GetStandardRightsResponse> Query1(GetStandardRightsRequest request)
        {
            //long _mid = request._MappingMid <= 0 ? request.MallID : request._MappingMid;
            bool isRight = true;
            var service = ServiceFactory.CreateService<IDiscountService1, GetStandardRightsRequest>(request._ServiceName, request.MallID, request, out isRight);
            if (!isRight)
            {
                return new GetStandardRightsResponse()
                {
                    Data = new RightsRuleModel() { IsShow = false }
                };

            }
            if (service == null)
                return Error<GetStandardRightsResponse, RightsRuleModel>("Query1", request.MallID);
            var result = await service.GetDiscounts1(request);
            return result;
        }

        public async Task<DeductStandardRightsResponse> Deduction1(DeductStandardRightsRequest request)
        {
            //long _mid = request._MappingMid <= 0 ? request.MallID : request._MappingMid;
            bool isRight = true;
            var service = ServiceFactory.CreateService<IDiscountService1, DeductStandardRightsRequest>(request._ServiceName, request.MallID, request, out isRight);
            if (!isRight)
            {
                return new DeductStandardRightsResponse()
                {
                    Code = Code.CodeEnum.PermissionDenied.GetValue(),
                    Message = Code.CodeEnum.PermissionDenied.GetDesc(),
                    Data = new DeductRightsModel() { }
                };
            }
            if (service == null)
                return Error<DeductStandardRightsResponse, DeductRightsModel>("Deduction1", request.MallID);
            var result = await service.UseDiscounts1(request);
            return result;
        }

        public async Task<RollbackStandardRightsResponse> Rollback1(RollbackStandardRightsRequest request)
        {
            //long _mid = request._MappingMid <= 0 ? request.MallID : request._MappingMid;
            bool isRight = true;
            var service = ServiceFactory.CreateService<IDiscountService1, RollbackStandardRightsRequest>(request._ServiceName, request.MallID, request, out isRight);
            if (!isRight)
            {
                return new RollbackStandardRightsResponse()
                {
                    Code = Code.CodeEnum.PermissionDenied.GetValue(),
                    Message = Code.CodeEnum.PermissionDenied.GetDesc(),
                    Data = new RollbackRightsModel() { }
                };
            }
            if (service == null)
                return Error<RollbackStandardRightsResponse, RollbackRightsModel>("Rollback1", request.MallID);
            var result = await service.RollbackDiscounts1(request);
            return result;
        }

        private TData Error<TData, Model>(string method,long mid) where TData : ResponseModel<Model>, new()
        {
            var t = new TData
            {
                Code = Mall.Code.CodeEnum.Error.GetValue(),
                Message = string.Format("暂不支持|{0}|{1}", method, mid)
            };
            return t;
        }
    }
}
