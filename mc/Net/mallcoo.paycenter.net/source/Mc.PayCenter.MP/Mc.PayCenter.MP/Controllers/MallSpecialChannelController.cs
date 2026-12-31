using Mc.MPUserIdentity.Enum;
using Mc.PayCenter.Entity.Pay;
using Mc.PayCenter.MP.Util;
using Mc.PayCenter.Service;
using Mc.PayCenter.Service.PayAccountConfig;
using Mc.PayCenter.Util;
using Microsoft.AspNetCore.Mvc;

namespace Mc.PayCenter.MP.Controllers
{
    public class MallSpecialChannelController : BaseController
    {
        static SPMallService _mallService = GlobalAppContext.ServiceProvider.GetRequiredService<SPMallService>();
        static readonly MallSpecialChannelService _service=new MallSpecialChannelService();
        public  ActionResult List()
        {
            if (Identity.CMSUser.IdentityType == CMSUserType.InnerUser)
                ViewBag.MallList = _mallService.GetAll();
            else
                ViewBag.MallList = _mallService.GetMallListByIDList(Identity.CMSUser.MallIDList);
            return View();
        }
        /// <summary>
        /// 数据
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="jsFunc">方法</param>
        /// <param name="pageIndex">第几页</param>
        /// <param name="pageSize">每页数据多少</param>
        /// <returns></returns>
        public async Task<ActionResult> ListView(string jsFunc, long mallId=0, int pageIndex = 1, int pageSize = 10)
        {
            List<long> mallList = null;
            if (Identity.CMSUser.IdentityType != CMSUserType.InnerUser)
                mallList = Identity.CMSUser.MallIDList;
            var tupleItem = await _service.GetPage(mallList,mallId,pageIndex, pageSize);
            var list = tupleItem.Item1;
            ViewBag.list = list;
            ViewBag.pager = new Pager().GetJumperForAjax(pageIndex, pageSize, tupleItem.Item2, jsFunc + "({0})");
            return View();
        }
        public async Task<ActionResult> Add(long id = 0)
        {
            MallSpecialPayChannel model = null;
            if(id>0)
             model = await _service.GetById(id);
            model = model ?? new MallSpecialPayChannel();
            if (Identity.CMSUser.IdentityType == CMSUserType.InnerUser)
                ViewBag.MallList = _mallService.GetAll();
            else
                ViewBag.MallList = _mallService.GetMallListByIDList(Identity.CMSUser.MallIDList);
            return View(model);
        }
        [HttpPost]
        public async Task<ActionResult> Add(MallSpecialPayChannel model)
        {
            try
            {
                model.UpdateTime = DateTime.Now;
                model.UpdatorId = Identity.CMSUser.ID;
                model.UpdatorName = Identity.CMSUser.NickName;
                await _service.Save(model);
                return Json(new { Code = 1, Message = "Ok" });
            }
            catch (Exception ex)
            {
                return Json(new { Code = -1, Message = ex.Message });
            }
        }
        [HttpPost]
        public async Task<ActionResult> Remove(long id)
        {
            try
            {
                await _service.Remove(id);
                return Json(new { Code = 1, Message = "Ok" });
            }
            catch (Exception ex)
            {
                return Json(new { Code = -1, Message = ex.Message });

            }
        }
    }
}