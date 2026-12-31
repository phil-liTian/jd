using ShoppingMall.ClientApp.ServiceModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.IService
{
    public interface IRegionService
    {
        /// <summary>
        /// 获取列表
        /// </summary>
        /// <param name="getProvince"></param>
        /// <param name="provinceId"></param>
        /// <param name="cityId"></param>
        /// <returns></returns>
        ResponseModel<RegionResponse> GetList(bool getProvince = false, int? provinceId = null, int? cityId = null);
    }
}
