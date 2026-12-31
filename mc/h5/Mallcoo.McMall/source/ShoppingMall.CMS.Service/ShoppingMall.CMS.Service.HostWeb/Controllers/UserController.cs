using ShoppingMall.CMS.Business;
using ShoppingMall.CMS.BusinessModel;
using System.Web.Http;

namespace ShoppingMall.CMS.Service.HostWeb.Controllers
{
    /// <summary>
    /// 用户
    /// </summary>
    public class UserController : BaseApiController
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public Result Search(UserSearchModel model)
        {
            return UserBusiness.GetInstance.GetByIDs(model.UserIDs);
        }
	}
}