using ShoppingMall.CMS.Business;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.Service.HostWeb.Filters;
using ShoppingMall.Entity;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ShoppingMall.CMS.Service.HostWeb.Controllers
{
    /// <summary>
    /// 
    /// </summary>
    public class StandardTemplateController : BaseApiController
    {
        /// <summary>
        /// 基础模板查看
        /// </summary>
        /// <param name="search"></param>
        /// <returns></returns>
        public Result Search(StandardTemplateSearch search)
        {
            var result = StandardTemplateBusiness.GetInstance.Search(search);
            return result;
        }


        /// <summary>
        /// 基础模板编辑
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.StandardTemplateEdit)]
        public Result AddUpdate(StandardTemplate entity)
        {
            var result = StandardTemplateBusiness.GetInstance.AddUpdate(entity, this.CurrentCMSUser);
            return result;
        }

        /// <summary>
        /// 基础模板查看
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public Result Get(long id)
        {
            return StandardTemplateBusiness.GetInstance.Get(id);
        }
    }
}