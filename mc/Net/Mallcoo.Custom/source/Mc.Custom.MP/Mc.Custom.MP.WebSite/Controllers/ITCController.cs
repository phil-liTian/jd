using Mc.Custom.Entity.ITC;
using Mc.Custom.Enum.ITC;
using Mc.Custom.MP.Business.ITC;
using Mc.Custom.MP.WebSite.Filters;
using Mc.Custom.MP.WebSite.Util;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace Mc.Custom.MP.WebSite.Controllers
{
    /// <summary>
    /// ITC
    /// </summary>
    public class ITCController : BaseController<ITCBusiness>
    {
        /// <summary>
        /// 列表
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.ITCChangeUserInfo)]
        public ActionResult MemberList(long mallid)
        {
            return View();
        }
        /// <summary>
        /// 列表视图
        /// </summary>
        /// <returns></returns>
        public async Task<ActionResult> MemberListView(string jsFunc, long mallid, string cardno, string mobile, AuditStatus? status, long? uid = 0, int pageIndex = 1, int pageSize = 10)
        {
            var listRet = await baseBusiness.GetUserList(mallid, uid.Value, cardno, mobile, status, pageIndex, pageSize);
            var pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)listRet.Item2, jsFunc + "({0})");
            ViewBag.List = listRet.Item1;
            ViewBag.pager = pager;
            ViewBag.mallCardSetting = await baseBusiness.GetMallCardSetting(mallid);
            ViewBag.status = status;
            return View();
        }
        /// <summary>
        /// 审核
        /// </summary>
        /// <returns></returns>
        public async Task<ActionResult> AuditMember(long mallid, long id)
        {
            ViewBag.cardConfig = await baseBusiness.GetMemberCardConfig(mallid);
            ViewBag.mallCardSetting = await baseBusiness.GetMallCardSetting(mallid);
            var user = await baseBusiness.GetUser(mallid, id);
            return View(user);
        }
        /// <summary>
        /// 确认审核
        /// </summary>
        /// <param name="mallid"></param>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionList.ITCAuditUserInfo)]
        public async Task<ActionResult> DoAuditMember(AuditStatus status, long mallid, long id, long memberCardConfigID)
        {
            var auditRes = await baseBusiness.AuditMember(status, mallid, id, memberCardConfigID);
            return Json(new { success = auditRes.Item1, err = auditRes.Item2 });
        }

        [CheckPermission(PermissionList.ITCShopConsumeVoucher)]
        public ActionResult ShopConsumeVoucherList(long mallID)
        {
            ViewBag.mallID = mallID;
            return View();
        }

        public async Task<ActionResult> ShopConsumeVoucherListView(long mallID, string shopid, string shopname, string jsFunc, int pageindex, int pagesize)
        {
            var listRet = await ITCShopConsumeVoucherBusiness.GetITCShopConsumeVoucherList(mallID, shopid, shopname, pageindex, pagesize);
            var pager = new Pager().GetJumperForAjax(pageindex, pagesize, (int)listRet.Item2, jsFunc + "({0})");
            ViewBag.pager = pager;
            return View(listRet.Item1);
        }

        [CheckPermission(PermissionList.ITCAddShopConsumeVoucher)]
        public ActionResult AddShopConsumeVoucher(long mallID)
        {
            ViewBag.mallID = mallID;
            return View();
        }

        [HttpPost]
        public async Task<JsonResult> AddShopConsumeVoucher(ITCShopConsumeVoucher iTCShopConsume)
        {
            iTCShopConsume.Creator = Identity.CMSUser.Name;
            iTCShopConsume.CreatorID = Identity.CMSUser.ID;
            iTCShopConsume.Updator = Identity.CMSUser.Name;
            iTCShopConsume.UpdatorID = Identity.CMSUser.ID;
            iTCShopConsume.MallName = Identity.MallName;
            var result = await ITCShopConsumeVoucherBusiness.AddITCShopConsumeVoucher(iTCShopConsume);
            return Json(new { m = result.Code, e = result.Message });
        }

        [CheckPermission(PermissionList.ITCUpdateShopConsumeVoucher)]
        public async Task<ActionResult> UpdateShopConsumeVoucher(long mallID, long id)
        {
            ViewBag.mallID = mallID;
            var iTCShopConsume = await ITCShopConsumeVoucherBusiness.GetITCShopConsumeVoucherByID(id);
            return View(iTCShopConsume);
        }

        [HttpPost]
        public async Task<JsonResult> UpdateShopConsumeVoucher(ITCShopConsumeVoucher iTCShopConsume)
        {
            iTCShopConsume.Updator = Identity.CMSUser.Name;
            iTCShopConsume.UpdatorID = Identity.CMSUser.ID;
            var result = await ITCShopConsumeVoucherBusiness.UpdateITCShopConsumeVoucher(iTCShopConsume.ID, iTCShopConsume);
            return Json(new { m = result.Code, e = result.Message });
        }

        [HttpPost]
        public async Task<JsonResult> DelShopConsumeVoucher(ITCShopConsumeVoucher iTCShopConsume)
        {
            iTCShopConsume.Updator = Identity.CMSUser.Name;
            iTCShopConsume.UpdatorID = Identity.CMSUser.ID;
            iTCShopConsume.IsDel = true;
            var result = await ITCShopConsumeVoucherBusiness.DelITCShopConsumeVoucher(iTCShopConsume.ID);
            return Json(new { m = result.Code, e = result.Message });
        }
    }
}