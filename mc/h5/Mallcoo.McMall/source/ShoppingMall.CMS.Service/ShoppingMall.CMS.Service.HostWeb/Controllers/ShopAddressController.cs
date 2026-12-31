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
        public Result<ShopAddressDomain> Search(ShopAddressSearch seacrh)
        {
            return ShopAddressBusiness.GetInstance.Search(seacrh);
        }

        /// <summary>
        ///  查询
        /// </summary>
        /// <param name="ID"></param>
        /// <returns></returns>
        public Result<ShopAddress> Get(long ID)
        {
            return ShopAddressBusiness.GetInstance.Get(ID);
        }

        /// <summary>
        /// 保存或更新商户地址
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.ShopBaseConfigEdit)]
        [HttpPost]
        public Result<long> Save(ShopAddress entity)
        {
            var result = ShopAddressBusiness.GetInstance.Save(entity, this.ToUser());
            return result;
        }
    }
}