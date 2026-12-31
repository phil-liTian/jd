using Mc.Mall.Code;
using Mc.Park.DiscountService.ContractModel.DiscountCore;
using Mc.Park.DiscountService.WebApi.DiscountCore;
using Mc.Park.DiscountService.WebApi.Filter;
using Mc.Park.Entity;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.Park.DiscountService.WebApi.Controllers
{
    /// <summary>
    /// 优惠信息
    /// </summary>
    [ParameterCheck(false)]
    [CheckUserToken]
    public class DiscountController : BaseApiController
    {
        protected QualificationDicountFactory qualificationDicountFactory = RepositoryContainer.Resolve<QualificationDicountFactory>();

        /// <summary>
        /// 查询
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<QueryResponse> Query(QueryRequest request)
        {
            QueryResponse result = new QueryResponse();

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

            result = await qualificationDicountFactory.Query(request);

            return result;
        }

        /// <summary>
        /// 核销
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<DeductResponse> Deduct(DeductRequest request)
        {
            DeductResponse result = new DeductResponse();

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
            result = await qualificationDicountFactory.Deduct(request);

            return result;
        }

        /// <summary>
        /// 回滚
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<RollbackResponse> RollBack(RollbackRequest request)
        {
            RollbackResponse result = new RollbackResponse();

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

            result = await qualificationDicountFactory.RollBack(request);

            return result;
        }

        /// <summary>
        /// 设置优惠规则信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<BaseConfigInfoResponse> SetDiscountInfo(BaseConfigInfoRequest request)
        {
            BaseConfigInfoResponse result = new BaseConfigInfoResponse();
           
            if (request == null || string.IsNullOrWhiteSpace(request.BaseConfigInfoID) || string.IsNullOrWhiteSpace(request.BusinessID))
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            result = await qualificationDicountFactory.SetDiscountInfo(request);

            return result;
        }


    }
}
