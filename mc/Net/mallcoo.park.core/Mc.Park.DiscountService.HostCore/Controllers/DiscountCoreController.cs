using Mc.Mall.Code;
using Mc.Park.DiscountService.ContractModel;
using Mc.Park.DiscountService.HostCore.DiscountCore;
using Mc.Park.DiscountService.HostCore.Filter;
using Mc.Park.DiscountService.HostCore.StandardService;
using Mc.Park.Service;
using Mc.Park.Service.ContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.Park.DiscountService.HostCore.Controllers
{
    [ParameterCheck(false)]
    [CheckUserToken]
    public class DiscountCoreController : BaseApiController
    {
        protected DicountFactory dicountFactory = new DicountFactory();
        protected DiscountUtil discountUtil = new DiscountUtil();

        /// <summary>
        /// 查询
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<GetDiscountInitResponse> Query(GetDiscountRequest request)
        {
            GetDiscountInitResponse result = new GetDiscountInitResponse();

            if (request == null || request.MallID <= 0)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            if (request.UID == 0)
            {
                request.UID = UID;
            }
            result = await dicountFactory.Query(request);

            return result;
        }

        /// <summary>
        /// 核销
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<DeductDiscountResponse> Deduct(DeductDiscountRequest request)
        {
            DeductDiscountResponse result = new DeductDiscountResponse();

            if (request == null || request.MallID <= 0)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            if(request.UID == 0)
            {
                request.UID = UID;
            }
            result = await dicountFactory.Deduct(request);

            return result;
        }

        /// <summary>
        /// 获取核销信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<DeductDiscountResponse> GetDeductInfo(DeductDiscountRequest request)
        {
            DeductDiscountResponse result = new DeductDiscountResponse();

            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            if (request.UID == 0)
            {
                request.UID = UID;
            }
            result = await dicountFactory.GetDeductInfo(request);

            return result;
        }

        /// <summary>
        /// 回滚
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<RollBackDiscountResponse> RollBack(RollBackDiscountRequest request)
        {
            RollBackDiscountResponse result = new RollBackDiscountResponse();

            if (request == null || request.MallID <= 0)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            if (request.UID == 0)
            {
                request.UID = UID;
            }
            result = await dicountFactory.RollBack(request);

            return result;
        }

        /// <summary>
        /// 优惠核心配置信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<GetDiscountSettingListResponse> GetDiscountSettingList(GetDiscountSettingListRequest request)
        {
            GetDiscountSettingListResponse result = new GetDiscountSettingListResponse();

            if (request == null || request.MallID <= 0)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            result = await dicountFactory.GetDiscountSettingList(request);

            return result;
        }

        /// <summary>
        /// 优惠可用列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<GetDiscountSettingListResponse> GetMallRightsDiscountList(GetDiscountSettingListRequest request)
        {
            GetDiscountSettingListResponse result = new GetDiscountSettingListResponse();

            if (request == null || request.MallID <= 0)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            result = await dicountFactory.GetMallRightsDiscountList(request);

            return result;
        }

        /// <summary>
        /// 设置标准优惠规则
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<DiscountDicResponse> SetDiscountDic(SetDiscountDicRequest request)
        {
            DiscountDicResponse result = new DiscountDicResponse();

            if (request == null || request.MallID <= 0)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            result = await discountUtil.SetDiscountDic(request);

            return result;
        }

        /// <summary>
        /// 设置标准优惠规则互斥(为电商提供，所有标准优惠规则进入互斥)
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<DiscountDicResponse> SetDiscountDicMulti(SetDiscountDicRequest request)
        {
            DiscountDicResponse result = new DiscountDicResponse();

            if (request == null || request.MallID <= 0)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            result = await discountUtil.SetDiscountDicMulti(request);

            return result;
        }

        /// <summary>
        /// 获取配置按钮信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<GetDSInfoResponse> GetDSInfo(GetDiscountSettingListRequest request)
        {
            GetDSInfoResponse result = new GetDSInfoResponse();

            if (request == null || request.MallID <= 0)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            result = await discountUtil.GetDSInfo(request);

            return result;
        }

        /// <summary>
        /// 设置配置按钮信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<SetDSInfoResponse> SetDSInfo(SetDSInfoRequest request)
        {
            SetDSInfoResponse result = new SetDSInfoResponse();

            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            result = await discountUtil.SetDSInfo(request);

            return result;
        }

        /// <summary>
        /// 获取核销回滚信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<DiscountUseResponse> GetDiscountUseInfo(DeductDiscountRequest request)
        {
            DiscountUseResponse result = new DiscountUseResponse();

            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            if (request.UID == 0)
            {
                request.UID = UID;
            }
            result = await dicountFactory.GetDiscountUseInfo(request);

            return result;
        }
    }
}
