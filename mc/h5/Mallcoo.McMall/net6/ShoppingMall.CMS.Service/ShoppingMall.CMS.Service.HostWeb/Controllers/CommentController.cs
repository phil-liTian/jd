using Microsoft.AspNetCore.Mvc;
using ShoppingMall.CMS.Business;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.Service.HostWeb.Filters;
using ShoppingMall.Enum;

namespace ShoppingMall.CMS.Service.HostWeb.Controllers
{
    /// <summary>
    /// 评论
    /// </summary>
    public class CommentController : BaseApiController
    {

        /// <summary>
        /// 评论查询
        /// </summary>
        /// <param name="seacrh"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.CommentList)]
        [CheckUltraVires]
        public Result<CommentDomain> CommentSearch(CommentSearch seacrh)
        {
            return CommentBusiness.GetInstance.Search(seacrh,this.CurrentCMSUser);
        }

        /// <summary>
        /// 评论删除
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.CommentDelete)]
        [HttpPost]
        [HttpGet]
        [CheckUltraVires]
        public Result CommentDelete([FromRouteAndQuery] long id, [FromRouteAndQuery]long mallId)
        {
            var result = CommentBusiness.GetInstance.Delete(id, mallId);
            return result;
        }

        /// <summary>
        /// 设置评论是否隐藏
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="isHideCommont"></param>
        /// <returns></returns>
        [HttpPost]
        [HttpGet]
        [CheckPermission(PermissionType.CommentList)]
        [CheckUltraVires]
        public Result SetCommontConfig(long mallId, bool isHideCommont)
        {
            return MallConfigBusiness.GetInstance.SetCommontConfig(mallId, isHideCommont, this.CurrentCMSUser);
        }
    
    }
}