using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using Microsoft.AspNetCore.Mvc;
using Mc.Mall.Enum;
using Mc.PayCenter.Entity.TaskModel;
using Mc.PayCenter.Enum;
using Mc.PayCenter.MP.Filters;
using Mc.PayCenter.MP.Util;
using Mc.PayCenter.Repository;
using Mc.PayCenter.Service;

namespace Mc.PayCenter.MP.Controllers
{
    [CheckPermission(PayCenterPermissionList.MallAppAccountEdit)]
    public class ImportPayDataController:BaseController
    {
        static ImportDataTaskRepository _repository=ImportDataTaskRepository.Instance;
        static AppAccountService _appService=AppAccountService.Instance;
        public async Task<ActionResult> List()
        {
            ViewBag.AppList =await _appService.GetAll();
            return View();
        }

        public async Task<ActionResult> ListView(string jsFunc, int pageIndex = 1, int pageSize = 10)
        {
            var data =await _repository.GetPage(pageSize, pageIndex);
            var list = data.Item1;
            ViewBag.list = list;
            ViewBag.pager = new Pager().GetJumperForAjax(pageIndex, pageSize, data.Item2, jsFunc + "({0})");
            return View();
        }
        [HttpPost]
        public async Task<JsonResult> CreateTask(int appid,Mc.Mall.GeneralEntity.Pay.PayTarget payTarget)
        {
            var user = Identity.CMSUser;
            var task = new ImportPayDataTask
            {
                AppId = appid,
                CreateTime = DateTime.Now,
                PayTarget = payTarget,
                State = ImportDataState.PreProcess,
                UserName = user.NickName,
                UserId = user.ID,
            };
            await _repository.InsertAsync(task);
            return Json(new {Code=1,Message="Ok"});
        }
    }
}