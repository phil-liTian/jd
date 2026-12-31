using Microsoft.AspNetCore.Mvc;
using ShoppingMall.CMS.Business;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.BusinessModel.Request;
using ShoppingMall.CMS.Service.HostWeb.Filters;

namespace ShoppingMall.CMS.Service.HostWeb.Controllers
{
    /// <summary>
    /// 商场数据字典
    /// </summary>
    public class MallDataDictController : BaseApiController
    {
        /// <summary>
        /// 获取商场字典相关数据
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermissions]
        [CheckUltraVires]
        public PageResult<List<GetMallDataDictModel>> GetList(GetMallDataDictRequest request)
        {
            return MallDataDictBusiness.GetInstance.GetList(request);
        }

        /// <summary>
        /// 保存数据
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermissions]
        [CheckUltraVires]
        public Result SaveData(SaveMallDataDictRequest request) {
            return MallDataDictBusiness.GetInstance.SaveData(request, this.CurrentCMSUser);
        }

        /// <summary>
        /// 更新数据状态
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermissions]
        [CheckUltraVires]
        public Result UpdateDate(UpdMallDataDictRequest request) {
            return MallDataDictBusiness.GetInstance.UpdateDate(request, this.CurrentCMSUser);
        }

        /// <summary>
        /// 获取下拉选择数据
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermissions]
        [CheckUltraVires]
        public Result<List<GetSelectDataModel>> GetSelectData(GetSelectDataRequest request) {
            return MallDataDictBusiness.GetInstance.GetSelectData(request);
        }
    }
}
