using Mc.CardVoucher.Enum;
using Microsoft.AspNetCore.Mvc;

namespace Mc.CardVoucher.MP.WebSite.Controllers
{
    public class MPSendCouponController : BaseController
    {
        /// <summary>
        /// 后台发券模板详情页面
        /// </summary>
        /// <param name="mppicrID">后台发券模板ID</param>
        /// <param name="code">第三方关联ID</param>
        /// <param name="name">后台发券任务的Name</param>
        /// <param name="type">发券类型</param>
        /// <returns></returns>
        public ActionResult Edit(string code, MpPutInCouponType type = MpPutInCouponType.MP, long mppicrID = 0, string name = "")
        {
            if (mppicrID > 0)
            {
                ViewBag.Title = "编辑后台发券";
            }
            else
            {
                ViewBag.Title = "新增后台发券";

                #region 新增发券

                #region 判断数据完整性

                #endregion


                #endregion
            }
            return View();
        }


    }
}