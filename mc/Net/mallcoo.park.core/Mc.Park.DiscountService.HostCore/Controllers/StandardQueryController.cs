using Mc.Mall.Code;
using Mc.Park.DiscountService.ContractModel;
using Mc.Park.DiscountService.HostCore.Filter;
using Mc.Park.DiscountService.HostCore.StandardService;
using Mc.Park.Service;
using Mc.Park.Service.ContractModel;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.Park.DiscountService.HostCore.Controllers
{
    public class StandardQueryController : BaseApiController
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
        /// 查询商场补贴
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [ParameterCheck]
        public async Task<GetStandardRightsResponse> MallAllowance(GetStandardRightsRequest request)
        {
            GetStandardRightsResponse result = new GetStandardRightsResponse();

            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            result = await mallAllowanceFactory.GetMallAllowance(request);

            return result;
        }

        /// <summary>
        /// 查询会员权益
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [ParameterCheck]
        public async Task<GetStandardRightsResponse> MemberRights(GetStandardRightsRequest request)
        {
            GetStandardRightsResponse result = new GetStandardRightsResponse();

            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            result = await memberRightsFactory.GetMemberRights(request);

            return result;
        }

        /// <summary>
        /// 查询停车券
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [ParameterCheck]
        public async Task<GetStandardRightsResponse> ParkCoupon(GetStandardRightsRequest request)
        {
            GetStandardRightsResponse result = new GetStandardRightsResponse();
            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            result = await parkCouponFactory.GetParkCoupon(request);

            return result;
        }

        /// <summary>
        /// 查询积分权益
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [ParameterCheck]
        public async Task<GetStandardRightsResponse> BonusRights(GetStandardRightsRequest request)
        {
            GetStandardRightsResponse result = new GetStandardRightsResponse();

            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            result = await bonusRightsFactory.GetMemberBonusRights(request);

            return result;
        }
        /// <summary>
        /// 查询付费会员权益
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [ParameterCheck]
        public async Task<GetStandardRightsResponse> PaidMember(GetStandardRightsRequest request)
        {
            GetStandardRightsResponse result = new GetStandardRightsResponse();

            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            result = await paidMemberFactory.GetPaidMember(request);

            return result;
        }
        /// <summary>
        /// 查询立减权益
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<GetStandardRightsResponse> Reduction(GetStandardRightsRequest request)
        {
            GetStandardRightsResponse result = new GetStandardRightsResponse();

            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            result = await reductionFactory.GetReduction(request);

            return result;
        }

        /// <summary>
        /// 停车费减免
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<GetStandardRightsResponse> ShopReduction(GetStandardRightsRequest request)
        {
            GetStandardRightsResponse result = new GetStandardRightsResponse();

            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            result = await shopReductionFactory.GetReduction(request);

            return result;
        }


        /// <summary>
        /// 新能源
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<GetStandardRightsResponse> NewEnergy(GetStandardRightsRequest request)
        {
            GetStandardRightsResponse result = new GetStandardRightsResponse();

            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            result = await newEnergyFactory.GetNewEnergy(request);

            return result;
        }

        /// <summary>
        /// 积分Pro
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<GetStandardRightsResponse> BonusPro(GetStandardRightsRequest request)
        {
            GetStandardRightsResponse result = new GetStandardRightsResponse();

            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }


            result = await bonusProFactory.GetBonusPro(request);

            return result;
        }
        /// 会员权益Pro
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<GetStandardRightsResponse> MemberPro(GetStandardRightsRequest request)
        {
            GetStandardRightsResponse result = new GetStandardRightsResponse();

            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            result = await memberProFactory.GetMemberRights(request);
            

            return result;
        }
    }
}
