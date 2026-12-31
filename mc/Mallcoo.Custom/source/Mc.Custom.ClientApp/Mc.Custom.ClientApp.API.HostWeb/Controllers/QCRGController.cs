using Mc.Custom.ClientApp.API.HostCore.Controllers;
using Mc.Custom.ClientApp.Service;
using Mc.Custom.ClientApp.Service.ContractModel;
using Mc.Custom.ClientApp.Service.ContractModel.QCRG;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.Custom.ClientApp.API.HostWeb.Controllers
{
    /// <summary>
    /// 全城热逛
    /// </summary>
    public class QCRGController : BaseController<QCRGService>
    {
        /// <summary>
        /// 根据经纬度获取 省市区信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel<LocatModel>> GetGISLocat(ShoppingMall.ContractModel.GIS.GetLocatRequest request)
        {
            return await baseBusiness.GetGISLocat(request);
        }
        /// <summary>
        /// 根据省市区
        /// 商场名称获取多个商场的团购列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel<List<MallTuanModel>>> GetMallTuan(MallTuanRequest request)
        {
            return await baseBusiness.GetMallTuan(request);
        }
        /// <summary>
        /// 获取省市区
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel<List<ProvinceModel>>> GetRegion(BaseRequest request)
        {
            return await baseBusiness.GetRegion(request);
        }

    }
}
