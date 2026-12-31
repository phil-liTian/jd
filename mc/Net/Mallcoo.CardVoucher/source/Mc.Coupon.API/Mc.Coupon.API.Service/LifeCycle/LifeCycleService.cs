using Mc.CardVoucher.Entity;
using Mc.Coupon.API.ClientCode;
using Mc.Coupon.API.ContractModel;
using Mc.Coupon.API.ContractModel.DTO.V1.LifeCycle;
using Mc.Coupon.API.Repository;
using Mc.Util;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Coupon.API.Service.LifeCycle
{
    /// <summary>
    /// 券生命周期Service
    /// </summary>
    public class LifeCycleService
    {
        ///// <summary>
        ///// 从web.config中读取配置，在 es 和 mongodb 中自如切换
        ///// </summary>
        //private static bool OpenEs => bool.Parse(System.Configuration.ConfigurationManager.AppSettings["OpenEs"]);

        //#region GetInstance
        //private static readonly Lazy<LifeCycleService> _lazy = new Lazy<LifeCycleService>(() => { return new LifeCycleService(); });
        //public static LifeCycleService GetInstance
        //{
        //    get
        //    {
        //        return _lazy.Value;
        //    }
        //}
        //private LifeCycleService() { }
        //#endregion

        //#region 初始化
        ///// <summary>
        ///// 卡券仓储
        ///// </summary>
        //private static CardVoucherInfoRepositoryAsync cviRepAsync = RepositoryContainer.Resolve<CardVoucherInfoRepositoryAsync>();

        ///// <summary>
        ///// 券生命周期仓储
        ///// </summary>
        //private static CouponLifeCycleRepositoryAsync clcRepAsync = RepositoryContainer.Resolve<CouponLifeCycleRepositoryAsync>();

        ///// <summary>
        ///// 券生命周期仓储 ES
        ///// </summary>
        //private static CouponLifeCycleRepositoryAsync_ES clcRepAsync_ES = RepositoryContainer.Resolve<CouponLifeCycleRepositoryAsync_ES>();

        ///// <summary>
        ///// 商户信息-异步仓储
        ///// </summary>
        //private static ShopRepositoryReaderAsync shopRepAsync = RepositoryContainer.Resolve<ShopRepositoryReaderAsync>();
        
        //#endregion

        //#region 根据券ID或VCode获取其对应的所有生命周期的列表
        ///// <summary>
        ///// 根据券ID或VCode获取其对应的所有生命周期的列表
        ///// </summary>
        ///// <param name="request"></param>
        ///// <returns></returns>
        //public async Task<APIResponse<GetListByIDOrVCodeModel>> GetListByIDOrVCode(GetListByIDOrVCodeParam request)
        //{
        //    APIResponse<GetListByIDOrVCodeModel> response = new APIResponse<GetListByIDOrVCodeModel>();

        //    #region 基础参数校验
        //    if (request == null || request.MallID <= 0 || (request.CVIID <= 0 && string.IsNullOrWhiteSpace(request.VCode)))
        //    {
        //        response.Code = ClientCode.APIClientCode.ParamError;
        //        response.Message = response.Code.GetDesc();
        //        return response;
        //    }
        //    #endregion

        //    #region 根据vCode获取券ID
        //    if (request.CVIID <= 0 && !string.IsNullOrWhiteSpace(request.VCode))
        //    {
        //        request.CVIID = await cviRepAsync.GetIDByVCode(request.MallID, request.VCode);
        //    }
        //    if (request.CVIID <= 0)
        //    {
        //        response.Code = ClientCode.APIClientCode.ParamError;
        //        response.Message = response.Code.GetDesc();
        //        return response;
        //    }
        //    #endregion

        //    List<CouponLifeCycle> cclList = null;
        //    if (OpenEs)
        //    {
        //        cclList = await clcRepAsync_ES.GetListByCVIID(request.MallID, request.CVIID);
        //    }
        //    else
        //    {
        //        cclList = await clcRepAsync.GetListByCVIID(request.MallID, request.CVIID);
        //    }
        //    if (cclList == null || cclList.Count == 0)
        //    {
        //        response.Code = APIClientCode.DataIsNull;
        //        response.Message = response.Code.GetDesc();
        //        return response;
        //    }

        //    #region 拼接结果集
        //    response.Data = new GetListByIDOrVCodeModel();
        //    response.Data.GetListByIDOrVCodeList = cclList.Select(x => ModelConverter.ConvertObject<CouponLifeCycle, GetListByIDOrVCode_Out>(x)).ToList();

        //    #region 查询shopname
        //    var shopids = response.Data.GetListByIDOrVCodeList.Select(l => l.ShopID).Where(l => l > 0).Distinct().ToList();
        //    var shops = await shopRepAsync.GetShopNamesByIDs(shopids);
        //    response.Data.GetListByIDOrVCodeList.ForEach(l=> 
        //    {
        //        if (shops.ContainsKey(l.ShopID))
        //        {
        //            l.ShopName = shops[l.ShopID];
        //        }
        //    });
        //    #endregion
            
        //    #endregion

        //    return response;
        //}
        //#endregion 根据券ID或VCode获取其对应的所有生命周期的列表
    }
}
