using ShoppingMall.CMS.Business;
using ShoppingMall.CMS.BusinessModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Http;
using System.Web.Mvc;

namespace ShoppingMall.CMS.Service.HostWeb.Controllers
{
    /// <summary>
    ///  MallcooBrand接口
    /// </summary>
    public class MallcooBrandController : ApiController
    {
        /// <summary>
        /// 条件查询
        /// </summary>
        /// <param name="search"></param>
        /// <returns></returns>
        public Result Search(MallcooBrandSearch search)
        {
            return MallcooBrandBusiness.GetInstance.GetSuggests(search);
        }


        /// <summary>
        /// 根据ID查询
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public Result Get(long id)
        {
            return MallcooBrandBusiness.GetInstance.Get(id);
        }
    }
}