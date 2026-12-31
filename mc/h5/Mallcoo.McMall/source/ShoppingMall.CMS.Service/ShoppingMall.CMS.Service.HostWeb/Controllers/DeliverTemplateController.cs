using ShoppingMall.CMS.Business;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.Service.HostWeb.Filters;
using ShoppingMall.Entity;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace ShoppingMall.CMS.Service.HostWeb.Controllers
{
    /// <summary>
    /// 运费模板
    /// </summary>
    public class DeliverTemplateController : BaseApiController
    {
        /// <summary>
        /// 添加更新
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.DeliverTemplateEdit)]
        public Result AddUpdate(DeliverTemplate entity)
        {
            entity.Updator = this.CurrentUName;
            entity.UpdatorID = this.CurrentUID;
            entity.UpdateTime = DateTime.Now;
            return DeliverTemplateBusiness.GetInstance.AddUpdate(entity);
        }

        /// <summary>
        ///  查询
        /// </summary>
        /// <param name="search"></param>
        /// <returns></returns>
        public Result Search(DeliverTemplateSearch search)
        {
            return DeliverTemplateBusiness.GetInstance.Search(search);
        }

        /// <summary>
        /// 根据shopID查询
        /// </summary>
        /// <param name="shopID"></param>
        /// <returns></returns>
        [HttpGet]
        public Result SearchByShopID(long shopID)
        {
            return DeliverTemplateBusiness.GetInstance.GetListByShopID(shopID);
        }

        /// <summary>
        ///  查询
        /// </summary>
        /// <param name="ID"></param>
        /// <returns></returns>
        public Result<DeliverTemplate> Get(int ID)
        {
            return DeliverTemplateBusiness.GetInstance.Get(ID);
        }

        #region 获取公共商品层创建的所有可用运费模板基本信息列表
        /// <summary>
        /// 获取公共商品层创建的所有可用运费模板基本信息列表
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public Result<List<DeliverTemplateByTierTypeModel>> GetListByTierType()
        {
            return DeliverTemplateBusiness.GetInstance.GetListByTierType();
        }
        #endregion
        
    }
}
