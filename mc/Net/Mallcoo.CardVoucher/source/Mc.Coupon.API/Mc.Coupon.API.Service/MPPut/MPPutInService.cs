using Mc.CardVoucher.Entity;
using Mc.Coupon.API.ClientCode;
using Mc.Coupon.API.ContractModel;
using Mc.Coupon.API.ContractModel.DTO.V1;
using Mc.Coupon.API.ContractModel.DTO.V1.MPPut;
using Mc.Coupon.API.Repository.MPPut;
using Mc.Util;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Coupon.API.Service.MPPut
{
    ///// <summary>
    ///// 后台发券Service
    ///// </summary>
    //public class MPPutInService
    //{
    //    #region GetInstance
    //    private static readonly Lazy<MPPutInService> _lazy = new Lazy<MPPutInService>(() => { return new MPPutInService(); });
    //    public static MPPutInService GetInstance
    //    {
    //        get
    //        {
    //            return _lazy.Value;
    //        }
    //    }
    //    private MPPutInService() { }
    //    #endregion

    //    #region 仓储初始化
    //    /// <summary>
    //    /// 后台发券模板表-异步仓储
    //    /// </summary>
    //    private MPPutInCouponRuleRepositoryAsync mpicrRepAsync => RepositoryContainer.Resolve<MPPutInCouponRuleRepositoryAsync>();
    //    #endregion

    //    #region 根据ID获取后台发券任务信息
    //    /// <summary>
    //    /// 根据ID获取后台发券任务信息
    //    /// </summary>
    //    /// <param name="request"></param>
    //    /// <returns></returns>
    //    public async Task<APIResponse<GetmppicrByIDModel>> GetmppicrByID(GetmppicrByIDParam request)
    //    {
    //        APIResponse<GetmppicrByIDModel> response = new APIResponse<GetmppicrByIDModel>();

    //        #region 基础传入参数验证
    //        if (request == null || request.MPPICRID <= 0)
    //        {
    //            response.Code = ClientCode.APIClientCode.ParamError;
    //            response.Message = response.Code.GetDesc();
    //            return response;
    //        }
    //        #endregion

    //        var result = await mpicrRepAsync.GetByID(request.MPPICRID);
    //        if (result == null || result.ID <= 0)
    //        {
    //            response.Code = APIClientCode.DataIsNull;
    //            response.Message = response.Code.GetDesc();
    //            return response;
    //        }

    //        #region 拼接结果集
    //        response.Data = ModelConverter.ConvertObject<MPPutInCouponRule, GetmppicrByIDModel>(result);
    //        #endregion

    //        return response;
    //    }
    //    #endregion
    //}
}
