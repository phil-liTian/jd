using ShoppingMall.ThirdParty.Service.Impl.ShoppingDistribute.Request;
using ShoppingMall.ThirdParty.Service.Impl.ShoppingDistribute.Response;
using System;
using System.Collections.Generic;

namespace ShoppingMall.ThirdParty.Service.Impl.ShoppingDistribute.Service
{
    /// <summary>
    /// 员工代下单-查询定制sku信息和定制数量
    /// </summary>
    public class GetStaffCustomDetailService : DistributeService<List<GetStaffCustomDetailModel>, GetStaffCustomDetailRequest>
    {
        #region GetInstance

        private static Lazy<GetStaffCustomDetailService> _instance = new Lazy<GetStaffCustomDetailService>(() => new GetStaffCustomDetailService());
        public static GetStaffCustomDetailService GetInstance => _instance.Value;
        private GetStaffCustomDetailService()
        { }
        #endregion

        public override string ActionUrl { get => "/staffhelp/getCustomDetail"; set => throw new NotImplementedException(); }
        public override string ApiName { get => "员工代下单-查询定制sku信息和定制数量"; set => throw new NotImplementedException(); }
    }
}
