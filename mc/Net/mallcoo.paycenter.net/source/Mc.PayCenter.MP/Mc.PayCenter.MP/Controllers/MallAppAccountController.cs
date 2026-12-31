using Mc.PayCenter.Entity.App;
using Mc.PayCenter.Enum;
using Mc.PayCenter.MP.Filters;
using Mc.PayCenter.MP.Util;
using Mc.PayCenter.Repository;
using Mc.PayCenter.Service;
using Mc.PayCenter.Util;
using Microsoft.AspNetCore.Mvc;

namespace Mc.PayCenter.MP.Controllers
{
    [CheckPermission(PayCenterPermissionList.MallAppAccountEdit)]
    public class MallAppAccountController : BaseController
    {
        private MallAppAccountService _service = GlobalAppContext.ServiceProvider.GetRequiredService<MallAppAccountService>();
        private AppAccountService _appservice = AppAccountService.Instance;
        private MallAccountService _mallservice = MallAccountService.Instance;
        private AccountVersionService _accountVersionSer = GlobalAppContext.ServiceProvider.GetRequiredService<AccountVersionService>();

        public ActionResult List()
        {
            return View();
        }

        public async Task<ActionResult> ListView(long mallID, int appId, bool? enabled, bool? customPayAccount, string jsFunc, int pageIndex = 1, int pageSize = 10)
        {
            int skip = (pageIndex - 1) * pageSize;
            var responseResult = await _service.GetList(mallID, appId, enabled, customPayAccount, skip: skip, limit: pageSize);
            var pager = new Pager().GetJumperForAjax(pageIndex, pageSize, responseResult.Item2, jsFunc + "({0})");
            var list = responseResult.Item1;
            ViewBag.pager = pager;
            ViewBag.List = list;

            return View();
        }

        public async Task<ActionResult> MallAppAccountEdit(string id)
        {

            if (!string.IsNullOrEmpty(id))
            {
                ViewBag.MallAppAccountModel = await _service.GetById(id);
                ViewBag.Title = "编辑";
            }
            else
            {
                ViewBag.Title = "新增";
                ViewBag.AppAccount = await _appservice.GetAll();
                ViewBag.MallAccount = await _mallservice.GetAll();
            }
            return View();
        }

        [HttpPost]
        public async Task<JsonResult> Delete(string id)
        {
            long count = await _service.Delete(id, Identity.CMSUser.ID, Identity.CMSUser.Name);
            if (count > 0)
            {
                return Json(new { Code = Enum.Code.Success, Message = Enum.Code.Success.Description() });
            }
            else
            {
                return Json(new { Code = Enum.Code.Failure, Message = "删除失败" });
            }
        }

        /// <summary>
        /// 编辑商场应用账号
        /// </summary>
        /// <param name="MallAppAccount"></param>
        /// <param name="MpPay_Certificate"></param>
        /// <param name="OpenPay_Certificate"></param>
        /// <param name="isEdit"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<JsonResult> PostMallAppAccountEdit(MallAppAccount MallAppAccount, string MpPay_Certificate, string OpenPay_Certificate, bool allowAppAlipay, bool allowWapAlipay, bool allowAppWeixin, bool allowWapWeixin, bool isEdit)
        {
            if (!string.IsNullOrEmpty(MpPay_Certificate))
            {
                MallAppAccount.PayAccount.MpPay.Certificate = Convert.FromBase64String(MpPay_Certificate);
            }
            if (!string.IsNullOrEmpty(OpenPay_Certificate))
            {
                MallAppAccount.PayAccount.OpenPay.Certificate = Convert.FromBase64String(OpenPay_Certificate);
            }
            MallAppAccount.UpdateUserId = Identity.CMSUser.ID;
            MallAppAccount.UpdateUserName = Identity.CMSUser.Name;
            MallAppAccount.UpdateTime = DateTime.Now;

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
            MallAppAccount.PayAccount.AllowChannels = allowChannels.ToArray();

            //获取商场支付账号 MallAccount
            //通过MallID查询商场账号信息
            var mallacount = await _mallservice.GetById(MallAppAccount.MallId);
            if (mallacount != null)
            {
                MallAppAccount.MallAccount = mallacount.PayAccount;
            }
            if (isEdit)
            {
                ////编辑时增加历史记录
                //var getMallAppAccountEn=await _service.GetById(id: MallAppAccount.ID);
                //if(getMallAppAccountEn!=null)
                //{
                //}

                var modifyMAAEn = await _service.Edit(MallAppAccount);
                if (modifyMAAEn != null)
                {
                    await _accountVersionSer.Add(modifyMAAEn);
                }
            }
            else
            {
                MallAppAccount.ID = MallAppAccount.MallId + "-" + MallAppAccount.AppId;
                if (await _service.IsMallAppExists(MallAppAccount.ID))
                {
                    return Json(new { Code = Enum.Code.MallAppAccountRepeat, Message = Enum.Code.MallAppAccountRepeat.Description() });
                }
                await _service.Add(MallAppAccount);

                await _accountVersionSer.Add(MallAppAccount);//镜像
            }

            return Json(new { Code = Enum.Code.Success, Message = Enum.Code.Success.Description() });
        }
    }
}