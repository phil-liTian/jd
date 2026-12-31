using System;
using Mc.Mall.Code;
using Mc.Park.DiscountService.ContractModel;
using Mc.Park.DiscountService.WebApi.Filter;
using Mc.Park.DiscountService.WebApi.StandardService;
using Mc.Park.Service;
using Mc.Park.Service.ContractModel;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;
using Mc.Park.Entity;
using Microsoft.AspNetCore.Mvc;

namespace Mc.Park.DiscountService.WebApi.Controllers
{
    public class StandardDeductionController : BaseApiController
    {
        protected MallAllowanceFactory mallAllowanceFactory = new MallAllowanceFactory();
        protected MemberRightsFactory memberRightsFactory = new MemberRightsFactory();
        protected ParkCouponFactory parkCouponFactory = new ParkCouponFactory();
        protected BonusRightsFactory bonusRightsFactory = new BonusRightsFactory();
        protected PaidMemberFactory paidMemberFactory = new PaidMemberFactory();
        protected ReductionFactory reductionFactory = RepositoryContainer.Resolve<ReductionFactory>();
        protected ShopReductionFactory shopReductionFactory = RepositoryContainer.Resolve<ShopReductionFactory>();
        protected NewEnergyFactory newEnergyFactory = RepositoryContainer.Resolve<NewEnergyFactory>();
        protected BonusProFactory bonusProFactory = RepositoryContainer.Resolve<BonusProFactory>();
        protected MemberProFactory memberProFactory = RepositoryContainer.Resolve<MemberProFactory>();

        /// <summary>
        /// 核销会员权益
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [ParameterCheck]
        public async Task<DeductStandardRightsResponse> MallAllowance(DeductStandardRightsRequest request)
        {
            DeductStandardRightsResponse result = new DeductStandardRightsResponse();

            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            result = await mallAllowanceFactory.DeductMallAllowance(request);

            return result;
        }

        /// <summary>
        /// 核销会员权益
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [ParameterCheck]
        public async Task<DeductStandardRightsResponse> MemberRights(DeductStandardRightsRequest request)
        {
            DeductStandardRightsResponse result = new DeductStandardRightsResponse();

            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            result = await memberRightsFactory.DeductMemberRights(request);

            return result;
        }

        /// <summary>
        /// 核销会员权益
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [ParameterCheck]
        public async Task<DeductStandardRightsResponse> ParkCoupon(DeductStandardRightsRequest request)
        {
            DeductStandardRightsResponse result = new DeductStandardRightsResponse();

            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            result = await parkCouponFactory.DeductParkCoupon(request);

            return result;
        }

        /// <summary>
        /// 核销会员权益
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [ParameterCheck]
        public async Task<DeductStandardRightsResponse> BonusRights(DeductStandardRightsRequest request)
        {
            DeductStandardRightsResponse result = new DeductStandardRightsResponse();

            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            result = await bonusRightsFactory.DeductBonusRights(request);

            return result;
        }

        /// <summary>
        /// 核销付费会员权益
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [ParameterCheck]
        public async Task<DeductStandardRightsResponse> PaidMember(DeductStandardRightsRequest request)
        {
            DeductStandardRightsResponse result = new DeductStandardRightsResponse();

            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            result = await paidMemberFactory.DeductPaidMember(request);

            return result;
        }

        /// <summary>
        /// 核销立减权益
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<DeductStandardRightsResponse> Reduction(DeductStandardRightsRequest request)
        {
            DeductStandardRightsResponse result = new DeductStandardRightsResponse();

            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            result = await reductionFactory.DeductReduction(request);

            return result;
        }

        /// <summary>
        /// 停车费减免
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<DeductStandardRightsResponse> ShopReduction(DeductStandardRightsRequest request)
        {
            DeductStandardRightsResponse result = new DeductStandardRightsResponse();

            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            result = await shopReductionFactory.DeductReduction(request);

            return result;
        }

        /// <summary>
        /// 新能源
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<DeductStandardRightsResponse> NewEnergy(DeductStandardRightsRequest request)
        {
            DeductStandardRightsResponse result = new DeductStandardRightsResponse();

            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            result = await newEnergyFactory.DeductNewEnergy(request);

            return result;
        } 
        
        /// <summary>
        /// 会员权益Pro
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<DeductStandardRightsResponse> MemberPro(DeductStandardRightsRequest request)
        {
            DeductStandardRightsResponse result = new DeductStandardRightsResponse();

            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            result = await memberProFactory.DeductMemberRights(request);

            return result;
        }

        /// <summary>
        /// 积分pro
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<DeductStandardRightsResponse> BonusPro(DeductStandardRightsRequest request)
        {
            DeductStandardRightsResponse result = new DeductStandardRightsResponse();

            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            result = await bonusProFactory.DeductBonusPro(request);

            return result;
        }
    }
}
