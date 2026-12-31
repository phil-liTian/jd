using Mc.Mall.Code;
using Mc.Park.DiscountService.ContractModel;
using Mc.Park.DiscountService.WebApi.Filter;
using Mc.Park.DiscountService.WebApi.StandardService;
using Mc.Park.Entity;
using Mc.Park.Service;
using Mc.Park.Service.ContractModel;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.Park.DiscountService.WebApi.Controllers
{
    public class StandardRollbackController : BaseApiController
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
        /// 
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [ParameterCheck]
        public async Task<RollbackStandardRightsResponse> MallAllowance(RollbackStandardRightsRequest request)
        {
            RollbackStandardRightsResponse result = new RollbackStandardRightsResponse();

            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            result = await mallAllowanceFactory.RollbackMallAllowance(request);

            return result;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [ParameterCheck]
        public async Task<RollbackStandardRightsResponse> MemberRights(RollbackStandardRightsRequest request)
        {
            RollbackStandardRightsResponse result = new RollbackStandardRightsResponse();

            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            result = await memberRightsFactory.RollbackMemberRights(request);

            return result;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [ParameterCheck]
        public async Task<RollbackStandardRightsResponse> ParkCoupon(RollbackStandardRightsRequest request)
        {
            RollbackStandardRightsResponse result = new RollbackStandardRightsResponse();

            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            result = await parkCouponFactory.RollbackParkCoupon(request);

            return result;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [ParameterCheck]
        public async Task<RollbackStandardRightsResponse> BonusRights(RollbackStandardRightsRequest request)
        {
            RollbackStandardRightsResponse result = new RollbackStandardRightsResponse();

            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            result = await bonusRightsFactory.RollbackBonusRights(request);

            return result;
        }

        /// <summary>
        /// 回滚付费会员权益
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [ParameterCheck]
        public async Task<RollbackStandardRightsResponse> PaidMember(RollbackStandardRightsRequest request)
        {
            RollbackStandardRightsResponse result = new RollbackStandardRightsResponse();

            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            result = await paidMemberFactory.RollbackPaidMember(request);

            return result;
        }

        /// <summary>
        /// 回滚立减权益
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<RollbackStandardRightsResponse> Reduction(RollbackStandardRightsRequest request)
        {
            RollbackStandardRightsResponse result = new RollbackStandardRightsResponse();

            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            result = await reductionFactory.RollbackReduction(request);

            return result;
        }

        /// <summary>
        /// 回滚停车费减免
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<RollbackStandardRightsResponse> ShopReduction(RollbackStandardRightsRequest request)
        {
            RollbackStandardRightsResponse result = new RollbackStandardRightsResponse();

            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            result = await shopReductionFactory.RollbackReduction(request);

            return result;
        }

        /// <summary>
        /// 新能源
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<RollbackStandardRightsResponse> NewEnergy(RollbackStandardRightsRequest request)
        {
            RollbackStandardRightsResponse result = new RollbackStandardRightsResponse();

            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            result = await newEnergyFactory.RollbackNewEnergy(request);

            return result;
        }

        /// <summary>
        /// 积分Pro
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<RollbackStandardRightsResponse> BonusPro(RollbackStandardRightsRequest request)
        {
            RollbackStandardRightsResponse result = new RollbackStandardRightsResponse();

            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            result = await bonusProFactory.RollbackBonusPro(request);


            return result;
        }
        /// <summary>
        /// 会员权益Pro
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<RollbackStandardRightsResponse> MemberPro(RollbackStandardRightsRequest request)
        {
            RollbackStandardRightsResponse result = new RollbackStandardRightsResponse();

            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            result = await memberProFactory.RollbackMemberRights(request);


            return result;
        }
    }
}
