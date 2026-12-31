using ShoppingMall.CMS.Business;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.Service.HostWeb.Filters;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Http;
using System.Web.Mvc;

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
        public Result<CommentDomain> CommentSearch(CommentSearch seacrh)
        {
            return CommentBusiness.GetInstance.Search(seacrh);
        }

        /// <summary>
        /// 评论删除
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.CommentDelete)]
        public Result CommentDelete(long id)
        {
            var result = CommentBusiness.GetInstance.Delete(id);
            return result;
        }

        /// <summary>
        /// 设置评论是否隐藏
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="isHideCommont"></param>
        /// <returns></returns>
        public Result SetCommontConfig(long mallId, bool isHideCommont)
        {
            return MallConfigBusiness.GetInstance.SetCommontConfig(mallId, isHideCommont, this.CurrentCMSUser);
        }
    
    }
}