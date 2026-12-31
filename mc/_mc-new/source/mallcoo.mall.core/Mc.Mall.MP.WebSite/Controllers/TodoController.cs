using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Mc.Mall.Entity;
using Mallcoo.Lib.Entity;
using System.Text.RegularExpressions;
using Mc.Mall.MP.WebSite.Filters;
using Mc.Mall.MP.WebSite.Util;
using Mc.Mall.MP.Repository.Index;
using Mc.Mall.MP.Business;
using Mc.Mall.Enum;

namespace Mc.Mall.MP.WebSite.Controllers
{
    public class TodoController : BaseController
    {
        private static TodoRepo todoRepo = new TodoRepo();
        private static TodoStatisticsRepo todoStatisticsRepo = new TodoStatisticsRepo();
        // GET: Todo
        [CheckPermission(PermissionList.TodoList)]
        public async Task<ActionResult> List()
        {
            var result = await BasicDataDict.GetBasicDictOptions(((int)BasicDataType.Todo).ToString());
            ViewBag.TodoList = result;
            return View();
        }

        /// <summary>
        /// 获取待处理事项列表
        /// </summary>
        /// <param name="jsFunc">回调方法</param>
        /// <param name="pageIndex">页数</param>
        /// <param name="pageSize">数量</param>
        /// <returns></returns>
        [CheckPermission(PermissionList.TodoList)]
        public async Task<ActionResult> ListView ( string jsFunc = "", int pageIndex = 1, int pageSize = 20)
        {
            var result = await todoRepo.GetList(pageIndex);
            var page = new Util.Pager().GetJumperForAjax(pageIndex, pageSize, (int)result.Item2, jsFunc + "({0})");
            ViewBag.TodoList = result.Item1;
            ViewBag.pager = page;

            return View(result);
        }

        /// <summary>
        /// 待处理事项新增/编辑-保存
        /// </summary>
        /// <param name="postData"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionList.TodoEdit)]
        public async Task<JsonResult> TodoDoEdit(string postData,string similarCode,string similarName)
        {
            var flag = false;
            var updateID = Identity.CMSUser.ID;
            var updateName = Identity.CMSUser.Name;
            Todo todoDict = null;

            try
            {
                if (!string.IsNullOrEmpty(postData))
                {
                    var model = JsonConvert.DeserializeObject<Todo>(postData, settings);
                    if (model.ID > 0)//编辑
                    {
                        if (similarCode=="false") {
                            var isExistsCode = await todoRepo.IsExistsCode(model.Code);
                            if (isExistsCode)
                            {
                                return Json(new { success = flag, err = "保存失败,所属类型重复" });
                            }
                        }
                        if (similarName=="false") {
                            var isExistsName = await todoRepo.IsExistsName(model.Name);
                            if (isExistsName)
                            {
                                return Json(new { success = flag, err = "保存失败,名称重复" });
                            }
                        }

                        model.UpdatorID = updateID;
                        model.Updator = updateName;
                        model.UpdateTime = DateTime.Now;
                        var result = await todoRepo.ModifyTodo(model);
                        todoDict = model;
                        flag = true;
                    }
                    else//新增
                    {
                        const string pattern = "^[0-9a-z]*$";
                        Regex rx = new Regex(pattern);
                        if (!rx.IsMatch(model.Code))
                        {
                            return Json(new { success = flag, err = "code 请输入数字或者字母" });
                        };

                        var isExistsCode = await todoRepo.IsExistsCode(model.Code);
                        if (isExistsCode)
                        {
                            return Json(new { success = flag, err = "保存失败,所属类型重复" });
                        }

                        var isExistsName = await todoRepo.IsExistsName( model.Name);
                        if (isExistsName)
                        {
                            return Json(new { success = flag, err = "保存失败,名称重复" });
                        }
                       
                        model.CreaterID = updateID;
                        model.Creater = updateName;
                        model.CreateTime = DateTime.Now;
                        var result = await todoRepo.InsertTodo(model);
                        flag = true;
                        todoDict = model;
                    }
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = flag, err = ex.Message });
            }

            return Json(new { success = flag, todoDict = todoDict });
        }

        /// <summary>
        /// 逻辑删除，修改状态为-1
        /// </summary>
        /// <param name="id">唯一号ID</param>
        /// <returns></returns>
        [CheckPermission(PermissionList.TodoEdit)]
        public async Task<JsonResult> UpdateStatus(long id)
        {
            var updateID = Identity.CMSUser.ID;
            var updateName = Identity.CMSUser.Name;
            var result = await todoRepo.UpdateStatus(id, updateID, updateName);
            if (result) {
                await todoStatisticsRepo.UpdateStatus(id);
            }
            
            return Json(result);

        }

    }
}