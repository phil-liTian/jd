using ShoppingMall.ContractModel;
using ShoppingMall.ContractModel.Request;
using ShoppingMall.ContractModel.Response;
using ShoppingMallService.Business.Other;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Service.Other
{
    /// <summary>
    /// 省市区相关
    /// </summary>
    public class RegionService
    {
        #region GetInstance
        private static Lazy<RegionService> _lazy = new Lazy<RegionService>(() => { return new RegionService(); });
        public static RegionService GetInstance
        {
            get { return _lazy.Value; }
        }
        private RegionService() { }


        #endregion

        /// <summary>
        /// 获取省市区数据
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ResponseModel<GetRegionDTO> GetRegions(GetRegionRequest request)
        {
            return RegionBusiness.GetInstance.GetRegions(request);
        }
    }
}
