using Microsoft.AspNetCore.Mvc;
using ShoppingMall.CMS.Business;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.Service.HostWeb.Filters;
using ShoppingMall.Entity.Store;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Http;
//using System.Web.Mvc;

namespace ShoppingMall.CMS.Service.HostWeb.Controllers
{
    /// <summary>
    /// 商户地址
    /// </summary>
    public class ShopAddressController : BaseApiController
    {
        /// <summary>
        /// 商户地址查询
        /// </summary>
        /// <param name="seacrh"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.ShopBaseConfigEdit)]
        [CheckUltraVires]
        public Result<ShopAddressDomain> Search(ShopAddressSearch seacrh)
        {
            return ShopAddressBusiness.GetInstance.Search(seacrh);
        }

        /// <summary>
        ///  查询
        /// </summary>
        /// <param name="ID"></param>
        /// <returns></returns>
        [HttpPost]
        [HttpGet]
        [CheckPermission(PermissionType.ShopBaseConfigEdit)]
        [CheckUltraVires]
        public Result<ShopAddress> Get([FromRouteAndQuery] long ID, [FromRouteAndQuery] long mallID)
        {
            return ShopAddressBusiness.GetInstance.Get(ID, mallID);
        }

        /// <summary>
        /// 保存或更新商户地址
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.ShopBaseConfigEdit)]
        [HttpPost]
        [CheckUltraVires]
        public Result<long> Save(ShopAddress entity)
        {
            var result = ShopAddressBusiness.GetInstance.Save(entity, this.ToUser());
            return result;
        }

        #region 集团层


        /// <summary>
        ///  查询
        /// </summary>
        /// <param name="ID"></param>
        /// <returns></returns>
        [HttpPost]
        [HttpGet]
        [CheckUltraViresGroup]
        [CheckPermissions(PermissionType.GroupProduct, PermissionType.GroupBaseConfig)]
        public Result<ShopAddress> GetForGroup([FromRouteAndQuery] long ID, [FromRouteAndQuery] long groupId)
        {
            return ShopAddressBusiness.GetInstance.GetByGroupID(ID, groupId);
        }

        /// <summary>
        /// 商户地址查询
        /// </summary>
        /// <param name="seacrh"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUltraViresGroup]
        [CheckPermissions(PermissionType.GroupProduct, PermissionType.GroupBaseConfig)]
        public Result<ShopAddressDomain> SearchForGroup(ShopAddressSearch seacrh)
        {
            return ShopAddressBusiness.GetInstance.Search(seacrh);
        }

        /// <summary>
        /// 保存或更新商户地址
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUltraViresGroup]
        [CheckPermission(PermissionType.GroupBaseConfig)]
        public Result<long> SaveForGroup(ShopAddress entity)
        {
            var result = ShopAddressBusiness.GetInstance.Save(entity, this.ToUser());
            return result;
        }

        #endregion
    }
}