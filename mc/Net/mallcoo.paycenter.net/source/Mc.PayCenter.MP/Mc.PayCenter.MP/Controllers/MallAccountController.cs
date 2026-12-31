using Mc.PayCenter.Entity.App;
using Mc.PayCenter.Enum;
using Mc.PayCenter.MP.Filters;
using Mc.PayCenter.MP.Util;
using Mc.PayCenter.Service;
using Mc.PayCenter.Util;
using Microsoft.AspNetCore.Mvc;

namespace Mc.PayCenter.MP.Controllers
{
    [CheckPermission(PayCenterPermissionList.MallAccountEdit)]
    public class MallAccountController : BaseController
    {
        private MallAccountService _service = MallAccountService.Instance;
        /// <summary>
        /// 商场应用账号
        /// </summary>
        private MallAppAccountService mallAppAccountSer = GlobalAppContext.ServiceProvider.GetRequiredService<MallAppAccountService>();
        /// <summary>
        /// 历史记录
        /// </summary>
        private AccountVersionService _accountVersionSer = GlobalAppContext.ServiceProvider.GetRequiredService<AccountVersionService>();

        public ActionResult List()
        {
            return View();
        }

        public async Task<ActionResult> ListView(long id, string jsFunc, int pageIndex = 1, int pageSize = 10)
        {
            int skip = (pageIndex - 1) * pageSize;
            var responseResult = await _service.GetList(id, skip: skip, limit: pageSize);
            var pager = new Pager().GetJumperForAjax(pageIndex, pageSize, responseResult.Item2, jsFunc + "({0})");
            var list = responseResult.Item1;
            ViewBag.pager = pager;
            ViewBag.List = list;

            return View();
        }

        public async Task<ActionResult> MallAccountEdit(long id)
        {
            ViewBag.Title = "新增";

            if (id > 0)
            {
                ViewBag.MallAccountModel = await _service.GetById(id);
                ViewBag.Title = "编辑";
            }
            return View();
        }

        [HttpPost]
        public async Task<JsonResult> Delete(long id)
        {
            long count = await _service.Delete(id,Identity.CMSUser.ID,Identity.CMSUser.Name);
            if (count > 0)
            {
                return Json(new { Code = Enum.Code.Success, Message = Enum.Code.Success.Description() });
            }
            else
            {
                return Json(new { Code = Enum.Code.Failure, Message = "删除失败" });
            }
        }

        [HttpPost]
        public async Task<JsonResult> PostMallAccountEdit(MallAccount MallAccount, string MpPay_Certificate, string OpenPay_Certificate, bool allowAppAlipay, bool allowWapAlipay, bool allowAppWeixin, bool allowWapWeixin, bool isEdit)
        {
            if (!string.IsNullOrEmpty(MpPay_Certificate))
            {
                MallAccount.PayAccount.MpPay.Certificate = Convert.FromBase64String(MpPay_Certificate);
            }
            if (!string.IsNullOrEmpty(OpenPay_Certificate))
            {
                MallAccount.PayAccount.OpenPay.Certificate = Convert.FromBase64String(OpenPay_Certificate);
            }

            MallAccount.UpdateUserId = Identity.CMSUser.ID;
            MallAccount.UpdateUserName = Identity.CMSUser.Name;
            MallAccount.UpdateTime = DateTime.Now;
            List<int> allowChannels = new List<int>();
            if (allowAppAlipay)
            {
                allowChannels.Add((int)PayChannel.AliAppPay);
                allowChannels.Add((int)PayChannel.AliAppPayV1);
            }
            if (allowWapAlipay)
            {
                allowChannels.Add((int)PayChannel.AliWapPay);
                allowChannels.Add((int)PayChannel.AliWapPayV1);
            }
            if (allowAppWeixin)
            {
                allowChannels.Add((int)PayChannel.WxOpenPay);
            }
            if (allowWapWeixin)
            {
                allowChannels.Add((int)PayChannel.WxMpPay);
            }
            MallAccount.PayAccount.AllowChannels = allowChannels.ToArray();
            if (isEdit)
            {
                await _service.Edit(MallAccount);
                //修改商场应用账号
                var mallAppAccountList = await mallAppAccountSer.GetbyMallID(mallId: MallAccount.ID);
                if(mallAppAccountList!=null && mallAppAccountList.Count>0)
                {
                    foreach(var item in mallAppAccountList)
                    {
                        //查询
                        var mallAppAccountItem = await mallAppAccountSer.GetById(item.ID);
                        if (mallAppAccountItem != null && !string.IsNullOrEmpty(mallAppAccountItem.ID))
                        {
                            //修改商场支付账号字段
                            item.MallAccount = MallAccount.PayAccount;
                            //修改商场应用账号中的记录
                            var afterModifyEn = await mallAppAccountSer.Edit(entity: item);
                            //保存历史
                            await _accountVersionSer.Add(afterModifyEn);
                        }
                    }
                }
            }
            else
            {
                if (await _service.IsMallExists(MallAccount.ID))
                {
                    return Json(new { Code = Enum.Code.MallAccountRepeat, Message = Enum.Code.MallAccountRepeat.Description() });
                }
                await _service.Add(MallAccount);
            }

            return Json(new { Code = Enum.Code.Success, Message = Enum.Code.Success.Description() });
        }
    }
}