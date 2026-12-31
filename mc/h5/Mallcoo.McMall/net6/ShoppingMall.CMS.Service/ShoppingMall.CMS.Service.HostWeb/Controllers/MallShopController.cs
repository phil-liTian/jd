using Mall.Entity;
using Mc.Mall.Service.ContractModel;
using Microsoft.AspNetCore.Mvc;
using ShoppingMall.CMS.Business;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.BusinessModel.Request;
using ShoppingMall.CMS.Service.HostWeb.Filters;

namespace ShoppingMall.CMS.Service.HostWeb.Controllers
{
    /// <summary>
    /// 商场和商户信息
    /// </summary>
    public class MallShopController : BaseApiController
    {
        /// <summary>
        /// 获取商场下的商家
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        [HttpPost]
        [HttpGet]
        [CheckPermissions]
        [CheckUltraVires]
        public Result<List<Shop>> GetShops(long mallID)
        {
            return MallShopBusiness.GetInstance.GetShops(mallID);
        }

        /// <summary>
        /// 获取电商商场下的商家
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        [HttpPost]
        [HttpGet]
        [CheckPermissions]
        [CheckUltraVires]
        public Result<List<ShopInfoModel>> GetECShops(long mallID)
        {
            var result = new Result<List<ShopInfoModel>>();
            result.Data = MallShopBusiness.GetInstance.GetShopByMallID(mallID);
            return result;
        }

        /// <summary>
        /// 获取商户信息 校验用户权限时使用
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="shopID">商户ID</param>
        /// <returns></returns>
        [HttpPost]
        [HttpGet]
        [CheckPermissions]
        public Result<ShopCompact> GetShopCompact(long shopID)
        {
            return MallShopBusiness.GetInstance.GetShopCompact(0,shopID);
        }

        /// <summary>
        /// 获取商场信息
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        [HttpPost]
        [HttpGet]
        [CheckPermissions]
        [CheckUltraVires]
        public Result<MallCompact> GetMallCompact(long mallID)
        {
            return MallShopBusiness.GetInstance.GetMallCompact(mallID);
        }

        #region 获取商场商户下得账号
        /// <summary>
        /// 获取商场商户下得账号
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="shopID"></param>
        /// <returns></returns>
        [HttpPost]
        [HttpGet]
        [CheckPermissions]
        [CheckUltraVires]
        public Result<IEnumerable<ShopCMSUserModel>> GetShopAccount(long mallID, long shopID) {
            var result = new Result<IEnumerable<ShopCMSUserModel>>();
            result.Data= MallShopBusiness.GetInstance.GetShopAccount(mallID, shopID);
            return result;
        }
        #endregion


        /// <summary>
        /// 商场商户入驻
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [CheckPermissions]
        [CheckUltraVires]
        public Result ShopSettleIn(ShopSettleInRequest request) {
            return MallShopBusiness.GetInstance.ShopSettleIn(request, CurrentCMSUser);
        }


        /// <summary>
        /// 根据商户ID集合获取商户信息
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [CheckPermissions]
        [CheckUltraVires]
        public Result<List<ShopCompact>> GetShopByIds(GetShopByIdsRequest request) {
            return MallShopBusiness.GetInstance.GetShopByIds(request);
        }
    }
}
