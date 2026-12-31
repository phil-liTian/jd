using Microsoft.AspNetCore.Mvc;
using ShoppingMall.CMS.Business;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.BusinessModel.GroupConfig;

namespace ShoppingMall.CMS.Service.HostWeb.Controllers
{
    /// <summary>
    /// 集团相关
    /// </summary>
    public class GroupConfigController : BaseApiController
    {

        /// <summary>
        /// 获取集团名称
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [HttpPost]
        public Result<GroupConfigModel> GetGroupName(long groupId)
        {
            var data = new GroupConfigModel();
            var config = ShopBaseConfigBusiness.GetInstance.Get(0, 0, groupId);
            data.GroupName = this.Identity.GroupName ?? "";
            data.GroupShopID = config?.ShopID??0;
            data.GroupShopName = config?.ShopName??"";
            return Result<GroupConfigModel>.Success(data);
        }

    }
}
