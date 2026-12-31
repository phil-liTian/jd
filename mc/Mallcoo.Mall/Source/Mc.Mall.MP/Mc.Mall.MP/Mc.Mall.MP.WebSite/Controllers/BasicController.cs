using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Mc.Mall.MP.Repository;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Mc.Mall.Entity;
using Mallcoo.Lib.Entity;
using System.Text.RegularExpressions;
using Mc.Mall.MP.WebSite.Filters;
using Mc.Mall.MP.WebSite.Util;

namespace Mc.Mall.MP.WebSite.Controllers
{
    public class BasicController : BaseController
    {
        private static BasicDataRepo basicDataRepo = new BasicDataRepo();
        // GET: Basic
        public ActionResult BasicDataList()
        {
            return View();
        }

        /// <summary>
        /// 根据parentId获取Code最大值
        /// </summary>
        /// <param name="parentId">父级ID</param>
        /// <param name="pageIndex">页数</param>
        /// <param name="pageSize">数量</param>
        /// <returns></returns>
        [CheckPermission(PermissionList.BasicList)]
        public async Task<ActionResult> BasicGetMaxCode(long?  parentId,  int pageIndex = 1, int pageSize = int.MaxValue)
        {
            var result = await basicDataRepo.GetList(parentId, pageIndex, pageSize, false);

            return Json(result.Item2+1);
        }

        /// <summary>
        /// 获取字典列表
        /// </summary>
        /// <param name="id">ID</param>
        /// <param name="parentId">父级ID</param>
        /// <param name="pageIndex">页数</param>
        /// <param name="pageSize">数量</param>
        /// <param name="isNormal">是否取状态为Normal数据</param>
        /// <returns></returns>
        [CheckPermission(PermissionList.BasicList)]
        public async Task<ActionResult> BasicDataListView(long? parentId, string jsFunc = "", int pageIndex = 1, int pageSize = int.MaxValue)
        {
            var result = await basicDataRepo.GetList(parentId, pageIndex, pageSize);
            var page = new Util.Pager().GetJumperForAjax(pageIndex, pageSize, (int)result.Item2, jsFunc + "({0})");
            ViewBag.BasicDictList = result.Item1;
            ViewBag.pager = page;

            return View(result);
        }

        /// <summary>
        /// 字典数据新增/编辑-保存
        /// </summary>
        /// <param name="postData"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.BasicEdit)]
        public async Task<ActionResult> BasicDataSortSave(string postData)
        {
            var flag = false;

            try
            {
                //判断是否数据为空
                if (!string.IsNullOrEmpty(postData))
                {
                    //将前台数据转化为对应的分类实体
                    var modellist = JsonConvert.DeserializeObject<List<BasicData>>(postData, settings);
                    //保存当前分类信息顺序
                    flag = await basicDataRepo.UpdateSort(modellist);
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = flag, err = ex.Message });
            }

            return Json(new { success = flag });
        }

        /// <summary>
        /// 加载字典数据tree
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.BasicList)]
        public async Task<JsonResult> GetBasicDataTree()
        {
            var result = await basicDataRepo.GetList();
            var list = result.Where(o => o.ParentID == 0).Select(o => new TreeData
            {
                id = o.ID,
                pareId = o.ParentID,
                name = o.Name,
                open = false,
                isParent = true,
                Code=o.Code
            }).ToList<TreeData>();

            var listChild = result.Where(o => o.ParentID != 0).Select(o => new TreeData
            {
                id = o.ID,
                pareId = o.ParentID,
                name = o.Name,
                open = false,
                Code = o.Code
            }).ToList<TreeData>();

            list.AddRange(listChild);

            var treedata = new TreeData { id = 0, pareId = -1, name = "数据字典", open = true, isParent = true };
            list.Add(treedata);

            return Json(list);
        }

        /// <summary>
        /// 字典数据新增/编辑-保存
        /// </summary>
        /// <param name="postData"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.BasicEdit)]
        [HttpPost]
        public async Task<JsonResult> BasicDataDoEdit(string postData, string similarCode, string similarName)
        {
            var flag = false;
            var updateID = Identity.CMSUser.ID;
            var updateName = Identity.CMSUser.Name;
            BasicData backBasicDict = null;

            try
            {
                if (!string.IsNullOrEmpty(postData))
                {
                    var model = JsonConvert.DeserializeObject<BasicData>(postData, settings);                  
                    if (model.ID > 0)//编辑
                    {
                        if (similarCode == "false")
                        {
                            var isExistsCode = await basicDataRepo.IsExistsCode(model.ParentID, model.Code);
                            if (isExistsCode)
                            {
                                return Json(new { success = flag, err = "保存失败,通知编号重复" });
                            }
                        }
                        if (similarName == "false")
                        {
                            var isExistsName = await basicDataRepo.IsExistsName(model.ParentID, model.Name);
                            if (isExistsName)
                            {
                                return Json(new { success = flag, err = "保存失败,通知名称重复" });
                            }
                        }
                        model.UpdatorID = updateID;
                        model.Updator = updateName;
                        model.UpdateTime = DateTime.Now;
                        var result = await basicDataRepo.ModifyBasicData(model);
                        backBasicDict = model;
                        flag = true;
                    }
                    else//新增
                    {
                        const string pattern = "^[0-9]*$";
                        Regex rx = new Regex(pattern);
                        if (!rx.IsMatch(model.Code)) {
                            return Json(new { success = flag, err = "code 请输入数字" });
                        };

                        var isExistsCode = await basicDataRepo.IsExistsCode(model.ParentID, model.Code);
                        if (isExistsCode)
                        {
                            return Json(new { success = flag, err = "Code已存在，请重新填写" });
                        }

                        var isExistsName = await basicDataRepo.IsExistsName(model.ParentID, model.Name);
                        if (isExistsName)
                        {
                            return Json(new { success = flag, err = "该分类名称已存在，请重新填写" });
                        }

                        long sortNum = 1;
                        var resultList = await basicDataRepo.GetList(model.ParentID);
                        var count = resultList.Item2;
                        if (count>0) {
                           sortNum = count + 1;
                        }

                        model.SortNum = sortNum;
                        model.CreatorID = updateID;
                        model.Creator = updateName;
                        model.CreateTime = DateTime.Now;
                        var result = await basicDataRepo.InsertBasicData(model);
                        flag = true;
                        backBasicDict = model;
                    }
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = flag, err = ex.Message });
            }

            return Json(new { success = flag, backBasicDict = backBasicDict });
        }

        /// <summary>
        /// 逻辑删除，修改状态为-1
        /// </summary>
        /// <param name="id">唯一号ID</param>
        /// <returns></returns>
        [CheckPermission(PermissionList.BasicEdit)]
        public async Task<JsonResult> UpdateStatus(long id)
        {
            var updateID = Identity.CMSUser.ID;
            var updateName = Identity.CMSUser.Name;
            var result = await basicDataRepo.UpdateStatus(id, updateID, updateName);
            return Json(result);

        }


        /// <summary>
        /// 判断Name是否存在
        /// </summary>
        /// <param name="parentID">父级ID</param>
        /// <param name="name">名称</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<JsonResult> IsExistsName(long? parentID, string name)
        {
            var result = await basicDataRepo.IsExistsName(parentID, name);
            return Json(result);

        }

    }
}