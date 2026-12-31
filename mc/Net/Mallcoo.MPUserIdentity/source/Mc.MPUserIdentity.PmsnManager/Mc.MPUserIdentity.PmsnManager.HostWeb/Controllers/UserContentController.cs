using Mc.MPUserIdentity.Business;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Mc.MPUserIdentity.PmsnManager.HostWeb.Controllers
{
    /// <summary>
    /// 获取用户内容信息
    /// </summary>
    public class UserContentController : BaseController
    {
        /// <summary>
        /// 查询SPMall库
        /// </summary>
        SPMallBiz spMallBiz = new SPMallBiz();

        /* 获取当前用户能管理的商场 */
        /// <summary>
        /// 获取当前用户能管理的商场
        /// </summary>
        /// <param name="mallName">商场名称</param>
        /// <param name="limit"></param>
        /// <returns></returns>
        [HttpPost]
        public JsonResult GetCurrentUserMallList(string mallName, int limit=10)
        {
            List<object> dataList = new List<object>();
            if (currentUser.IdentityType != Enum.CMSUserType.InnerUser)
            {
                var mallIdList = currentUser.MallIDList;
                var mallList = spMallBiz.GetListByNameAIDList(idList: mallIdList,name:mallName,limit:limit);
                if (mallList != null)
                {
                    foreach (var mall in mallList)
                    {
                        dataList.Add(new
                        {
                            id = mall.ID,
                            Name = mall.Name,
                            FullName =  string.Format("[{0}]|{1}", mall.ID, mall.Name),
                            Logo = mall.Logo ?? "",
                        });
                    }
                }
            }
            dataList.Insert(0, new { id = -1, Name = mallName, FullName = "" });//加默认值，默认值是ID=-1
            return Json(new { data= dataList });
        }


    }
}