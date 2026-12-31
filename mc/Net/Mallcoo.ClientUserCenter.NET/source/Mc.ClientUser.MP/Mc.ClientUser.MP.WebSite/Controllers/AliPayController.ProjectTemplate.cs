using Mallcoo.PMS.Client;
using Mc.ClientUser.MP.Business.AliPay;
using Mc.ClientUser.Enum;
using Mc.ClientUser.MP.WebSite.Filters;
using Mc.ClientUser.MP.WebSite.Util;
using Mc.ClientUser.Repository.AliPay;
using Microsoft.AspNetCore.Mvc;

namespace Mc.ClientUser.MP.WebSite.Controllers
{
    public partial class AliPayController
    {
        [HttpPost]
        [CheckPermission(PermissionList.AliPayMemberCardConfigEdit)]
        [ValidateAntiForgeryToken]
        public async Task<JsonResult> DoEditAlipayProjectTemplateID(AliPayProjectTemplateEditRequest request)
        {
            if (!ModelState.IsValid || request == null || request.MallID <= 0)
                return Json(new { success = false, err = "参数错误" });
            if (!CheckLoginUtil.CheckCurrentUserHasMallPermission(request.MallID, Identity.CMSUser))
                return Json(new { success = false, err = "没有权限" });
            try
            {
                var error = await new AliPayProjectTemplateEditBusiness(new AliPayProjectTemplateEditStore())
                    .SaveAsync(request, Identity.CMSUser.ID, Identity.CMSUser.Name);
                return Json(new { success = error == null, err = error });
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError("支付宝3.1模板ID保存失败。MallID=" + request.MallID + " " + ex);
                return Json(new { success = false, err = "模板ID保存失败，请刷新后重试" });
            }
        }
    }
}
