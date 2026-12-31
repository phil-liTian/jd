using Microsoft.AspNetCore.Mvc;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.Service.HostWeb.Filters;

namespace ShoppingMall.CMS.Service.HostWeb.Controllers
{
    /// <summary>
    /// 区域
    /// </summary>
    public class RegionController : BaseApiController
    {

        /// <summary>
        /// 根据类型ID查询属性
        /// </summary>
        /// <param name="depth">depth: -1 所有数据 1 省 2市 3区</param>
        /// <param name="parentID">parentId 大于0过滤</param>
        /// <returns></returns>
        [HttpPost]
        [HttpGet]
        [CheckPermissions]
        public Result Get(int depth,int parentID)
        {
            return Business.RegionBusiness.GetInstance.Get(depth,parentID);
        }


        /// <summary>
        /// 根据Ids模糊查询
        /// </summary>>
        /// <returns></returns>
        [HttpPost]
        [HttpGet]
        [CheckPermissions]
        public Result GetByIDs(string ids)
        {
            return Business.RegionBusiness.GetInstance.GetByIDs(ids);
        }

        /// <summary>
        /// 用于运费模板
        /// </summary>
        /// <param name="ids"></param>
        /// <returns></returns>
        [HttpPost]
        [HttpGet]
        [CheckPermissions]
        public Result GetBySelectForDT(string ids)
        {
            return Business.RegionBusiness.GetInstance.GetBySelectForDT(ids);
        }
    }
}