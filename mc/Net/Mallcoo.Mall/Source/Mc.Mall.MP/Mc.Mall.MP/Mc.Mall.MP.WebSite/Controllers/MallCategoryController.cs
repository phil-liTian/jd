using Mc.Mall.Entity;
using Mc.Mall.Enum;
using Mc.Mall.MP.Business;
using Mc.Mall.MP.Repository;
using Mc.Mall.MP.WebSite.Filters;
using Mc.Mall.MP.WebSite.Util;
using MongoDB.Repository;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using MongoDB.Bson;

namespace Mc.Mall.MP.WebSite.Controllers
{
    /// <summary>
    /// 商户业态
    /// </summary>
    public class MallCategoryController : BaseController
    {
        private MallRepo mallRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallRepo>();
            }
        }
        private MallCategoryRepo cateRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallCategoryRepo>();
            }
        }
        private ShopRepo shopRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ShopRepo>();
            }
        }
        private AutoIncrementedRepo autoIncrementedRepo
        {
            get
            {
                return RepositoryContainer.Resolve<AutoIncrementedRepo>();
            }
        }

        #region 列表
        /// <summary>
        /// 业态列表
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.MallCategoryList)]
        public async Task<ActionResult> List(long mallID)
        {
            ViewBag.ParentMallCategoryList = await cateRepo.GetListAsync(t => t.MallID == mallID && t.ParentID == 0 && t.Status == Status.Normal);
            return View();
        }

        [CheckPermission(PermissionList.MallCategoryList)]
        public async Task<ActionResult> ListView(long mallId, int? status, string name, long? id1, string sf, string sd, string jsFunc, int? level, int pageIndex = 1, int pageSize = 10)
        {
            //long count = 0;
            var mallCategoryList = await cateRepo.GetList(mallId, name, id1, level, status, pageIndex, pageSize);
            int count = await cateRepo.GetCount(mallId, name, id1, level, status);
            var pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)count, jsFunc + "({0})");

            ViewBag.MallCategoryList = mallCategoryList;

            ViewBag.MallCategoryAllList = await cateRepo.GetListAsync(x => x.MallID == mallId && x.Status != Status.Deleted);
            ViewBag.pager = pager;

            return View();
        }
        #endregion

        #region 新增、编辑
        /// <summary>
        /// 新增、编辑页面
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="id"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.MallCategoryEdit)]
        public async Task<ActionResult> Edit(long mallID, long? id)
        {
            //权限判断(当前用户是否有权操作该商场)
            //if (!CheckMallPermission(mallID))
            //{
            //    Util.CommonBLL.GotoError(1);
            //    return null;
            //}
            //else
            //{
            if (!id.HasValue)//新增
            {
            }
            else//编辑
            {
                var MallCategory = await cateRepo.GetAsync(id.Value);

                ViewBag.MallCategory = MallCategory;
            }
            ViewBag.ParentMallCategoryList = await cateRepo.GetListAsync(t => t.MallID == mallID && t.ParentID == 0 && t.Status == Status.Normal);
            return View();
            //}
        }

        #region 业态新增/编辑-保存
        /// <summary>
        /// 业态新增/编辑-保存
        /// </summary>
        /// <param name="formData"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.MallCategoryEdit)]
        [HttpPost]
        public async Task<ActionResult> DoEdit(string formData)
        {
            var flag = false;

            try
            {
                if (!string.IsNullOrEmpty(formData))
                {
                    var model = Newtonsoft.Json.JsonConvert.DeserializeObject<MallCategory>(formData);
                    //JsonConvert.DeserializeObject<MallCategory>(formData, settings);

                    //权限判断(当前用户是否有权操作该商场)
                    //if (CheckMallPermission(model.MallID))
                    //{

                    long def = 0;
                    var maxCate = await cateRepo.GetAsync(t => t.MallID == model.MallID && t.Status != Enum.Status.Deleted, sortExp: t => t.Code, sortType: MongoDB.Repository.SortType.Descending, readPreference: MongoDB.Driver.ReadPreference.Primary);
                    if (maxCate != null)
                    {
                        def = maxCate.Code + (model.ParentID == 0 ? 20 : 1);
                    }
                    else
                    {
                        def = model.ParentID == 0 ? 100 : 10001;
                    }

                    if (model.ID > 0)//编辑
                    {
                        var mallCategory = await cateRepo.GetAsync(model.ID);
                        if (mallCategory == null)
                        {
                            return Json(new { success = flag, err = "业态不存在" });
                        }

                        if (model.ParentID > 0 && !mallCategory.Name.Equals(model.Name))
                        {
                            var catmodel = await cateRepo.GetAsync(x => x.MallID == model.MallID && x.ParentID == model.ParentID && x.Name == model.Name && x.Status != Status.Deleted);
                            if (catmodel != null)
                            {
                                return Json(new { success = flag, err = "业态名称已存在" });
                            }
                        }
                        else if (model.ParentID == 0 && !mallCategory.Name.Equals(model.Name))
                        {
                            var catmodel = await cateRepo.GetAsync(x => x.MallID == model.MallID && x.Name == model.Name && x.Level == 1 && x.Status != Status.Deleted);
                            if (catmodel != null)
                            {
                                return Json(new { success = flag, err = "业态名称已存在" });
                            }
                        }

                        if (await cateRepo.GetExists(model.ParentID, model.ID, model.Code, model.MallID) != null)
                        {
                            return Json(new { success = flag, err = "代码已经存在" });
                        }
                        var oldomcc = model.ToBsonDocument();

                        mallCategory.Code = model.Code;
                        mallCategory.Name = model.Name;
                        mallCategory.Order = model.Order;

                        mallCategory.Color = model.Color;
                        mallCategory.Icon = model.Icon;
                        mallCategory.UpdateTime = DateTime.Now;
                        mallCategory.UpdatorID = Identity.CMSUser.ID;
                        mallCategory.Updator = Identity.CMSUser.Name;
                        mallCategory.CategoryType = model.CategoryType.HasValue ? model.CategoryType : 0;

                        await cateRepo.UpdateAsync(t => t.ID == model.ID, mallCategory, oldomcc);


                        // 更新Shop表中的业态名称
                        await shopRepo.UpdateShopCategoryNames(model.MallID, model.Code, model.Name, model.ParentID == 0);

                        flag = true;
                    }
                    else//新增
                    {
                        long maxcode = 0;
                        if (model.ParentID > 0)
                        {
                            var catmodel = await cateRepo.GetAsync(x => x.MallID == model.MallID && x.ParentID == model.ParentID && x.Name == model.Name && x.Status != Status.Deleted);
                            if (catmodel != null)
                            {
                                return Json(new { success = flag, err = "业态名称已存在" });
                            }

                            maxcode = await autoIncrementedRepo.GetIncValue(model.MallID, "MallCategory", "ChildCode", 1, def);
                        }
                        else
                        {
                            var catmodel = await cateRepo.GetAsync(x => x.MallID == model.MallID && x.Name == model.Name && x.Level==1 && x.Status != Status.Deleted);
                            if (catmodel != null)
                            {
                                return Json(new { success = flag, err = "业态名称已存在" });
                            }

                            maxcode = await autoIncrementedRepo.GetIncValue(model.MallID, "MallCategory", "ParentCode", 20, def);
                        }
                        model.Code = Convert.ToInt32(maxcode);

                        if (await cateRepo.GetExists(model.ParentID, 0, model.Code, model.MallID) != null)
                        {
                            return Json(new { success = flag, err = "代码已经存在" });
                        }
                        model.UpdateTime = model.CreateTime = DateTime.Now;
                        model.UpdatorID = model.CreatorID = Identity.CMSUser.ID;
                        model.Updator = model.Creator = Identity.CMSUser.Name;
                        model.CategoryType = model.CategoryType.HasValue ? model.CategoryType : 0;

                        if (model.ParentID > 0)
                        {
                            var parentMallCategory = await cateRepo.Get(model.MallID, model.ParentID);
                            if (parentMallCategory != null)
                            {
                                model.Level = parentMallCategory.Level + 1;
                            }
                        }

                        await cateRepo.InsertAsync(model);
                        flag = true;
                    }
                    //}
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = flag, err = ex.Message });
            }

            return Json(new { success = flag });
        }
        #endregion

        #region 获取最大子级编号
        /// <summary>
        /// 获取最大子级编号
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public async Task<JsonResult> GetMaxSubCode(long mallID, int pcode, long id)
        {
            try
            {
                if (id > 0)
                {
                    return Json(new { success = 0 });
                }
                //权限判断(当前用户是否有权操作该商场)
                //if (CheckMallPermission(mallID))
                //{
                var maxCate = await cateRepo.GetAsync(t => t.MallID == mallID && t.Status != Enum.Status.Deleted, sortExp: t => t.Code, sortType: MongoDB.Repository.SortType.Descending);//   .GetList(mallID, parentId: pcode);
                int maxcode = 0;
                if (maxCate != null)
                {
                    maxcode = maxCate.Code + (pcode == 0 ? CodeSpacing : SubCodeSpacing);
                }
                else
                {
                    maxcode = pcode == 0 ? 100 : int.Parse(string.Format("{0}01", pcode));
                }
                return Json(new { success = 1, maxCode = maxcode });
                //}
            }
            catch (Exception ex)
            {
                return Json(new { success = 0, err = ex.Message });
            }

            //return Json(new { success = 1 });
        }

        /// <summary>
        /// 父编号间距
        /// </summary>
        public const int CodeSpacing = 20;
        /// <summary>
        /// 子编号间距
        /// </summary>
        public const int SubCodeSpacing = 1;
        #endregion
        #endregion

        #region 修改状态（正常，删除）
        /// <summary>
        /// 修改状态（正常，删除）
        /// </summary>
        /// <param name="id"></param>
        /// <param name="score"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.MallCategoryEdit)]
        public async Task<ActionResult> ChangeStatus(long id, Mc.Mall.Enum.Status status)
        {
            var flag = false;

            try
            {
                //权限判断(当前用户是否有权操作该商场)
                //if (CheckMallPermission(mallID))
                //{
                var mallCategory = await cateRepo.GetAsync(id);
                var oldomcc = mallCategory.ToBsonDocument();

                if (mallCategory != null)
                {
                    mallCategory.Status = status;
                    mallCategory.UpdateTime = DateTime.Now;
                    mallCategory.UpdatorID = Identity.CMSUser.ID;
                    mallCategory.Updator = Identity.CMSUser.Name;

                    await cateRepo.UpdateAsync(x => x.ID == mallCategory.ID, mallCategory, oldomcc);
                    flag = true;
                }
                //}
            }
            catch (Exception ex)
            {
                return Json(new { success = flag, err = ex.Message });
            }

            return Json(new { success = flag });
        }
        #endregion

        #region 检查商场是否有业态
        /// <summary>
        /// 检查商场是否有业态
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public async Task<JsonResult> Check(long mallID)
        {
            try
            {
                ////权限判断(当前用户是否有权操作该商场)
                //if (CheckMallPermission(mallID))
                //{
                var list = await cateRepo.GetList(mallID: mallID);

                if (list != null && list.Count > 0)
                {
                    return Json(new { success = -1, });
                }
                //}
            }
            catch (Exception ex)
            {
                return Json(new { success = 0, err = ex.Message });
            }

            return Json(new { success = 1 });
        }
        #endregion

        #region 配置【全部】业态图标
        [HttpPost]
        public async Task<JsonResult> EditAllIcon(long mallID)
        {

            MallCategory theAllCategory = null;
            string iconUrl = "";
            ////权限判断(当前用户是否有权操作该商场)
            //if (!CheckMallPermission(mallID))
            //{
            //    Util.CommonBLL.GotoError(1);
            //}
            //else
            //{
            //获取【全部】业态的配置
            theAllCategory = await cateRepo.GetTheAll(mallID);
            if (theAllCategory == null)
            {
                theAllCategory = new MallCategory();
            }
            if (theAllCategory.Icon != null)
            {
                iconUrl = Mc.Web.Util.ImageUtility.GetPhotoByUrl(theAllCategory.Icon, 80, 1, Mc.Web.Util.PhotoResizeTypeEnum.WidthBase);
            }
            //}
            return Json(new { iconUrl = iconUrl, theAllCategory = theAllCategory });
        }


        /// <summary>
        /// 业态新增/编辑-保存
        /// </summary>
        /// <param name="formData"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.MallCategoryEdit)]
        [HttpPost]
        public async Task<ActionResult> DoEditAllIcon(string formData)
        {
            var flag = false;

            try
            {
                if (!string.IsNullOrEmpty(formData))
                {
                    var model = Newtonsoft.Json.JsonConvert.DeserializeObject<MallCategory>(formData);
                    //var model = JsonConvert.DeserializeObject<MallCategory>(formData, settings);

                    //权限判断(当前用户是否有权操作该商场)
                    //if (CheckMallPermission(model.MallID))
                    //{
                    if (model.ID > 0)//编辑
                    {
                        var mallCategory = await cateRepo.GetAsync(model.ID);
                        mallCategory.Name = model.Name;
                        mallCategory.Icon = model.Icon;
                        mallCategory.UpdateTime = DateTime.Now;
                        mallCategory.UpdatorID = Identity.CMSUser.ID;
                        mallCategory.Updator = Identity.CMSUser.Name;

                        await cateRepo.UpdateOneAsync(x => x.ID == model.ID, mallCategory);
                        flag = true;
                    }
                    else//新增
                    {
                        //设置默认值 start
                        model.ParentID = -1;
                        model.Color = "";
                        var mall = await mallRepo.GetAsync(model.MallID);
                        if (mall != null)
                        {
                            model.MallName = mall.Name;
                        }
                        //设置默认值 end
                        model.CreateTime = DateTime.Now;
                        model.CreatorID = Identity.CMSUser.ID;
                        model.Creator = Identity.CMSUser.Name;

                        await cateRepo.InsertAsync(model);
                        flag = true;
                    }
                }
                //}
            }
            catch (Exception ex)
            {
                return Json(new { success = flag, err = ex.Message });
            }

            return Json(new { success = flag });
        }
        #endregion

        #region 获取二级业态
        /// <summary>
        /// 获取二级业态
        /// </summary>
        /// <param name="commercialTypeId"></param>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public async Task<ActionResult> GetSubCategoryList(int code = 0, long mallId = 0)
        {
            //var mallcategorylist = await cateRepo.GetListAsync(t => t.MallID == mallId && t.ParentID == code && t.Level == 2 && t.Status == Status.Normal);
            var mallcategorylist = await cateRepo.GetListAsync(t => t.MallID == mallId && t.ParentID == code && t.Status == Status.Normal && t.Code > 0);

            List<object> list = new List<object>();
            string content = "请选择";
            list.Add(new { txt = content, val = "" });
            if (mallcategorylist != null && mallcategorylist.Count > 0)
            {
                foreach (var mcl in mallcategorylist)
                {
                    list.Add(new { txt = mcl.Name, val = mcl.Code });
                }
            }
            return Json(new { SubCategoryList = list });
        }
        #endregion

        #region 活动启用
        /// <summary>
        /// 修改为启用状态
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.MallCategoryEdit)]
        [HttpPost]
        public async Task<ActionResult> ChangeEnabledStatus(long id)
        {
            var flag = false;

            try
            {
                if (id > 0)
                {
                    var model = await cateRepo.GetAsync(id);
                    var oldomcc = model.ToBsonDocument();
                    model.Status = Mc.Mall.Enum.Status.Normal;
                    model.UpdateTime = DateTime.Now;
                    model.UpdatorID = Identity.CMSUser.ID;
                    model.Updator = Identity.CMSUser.Name;

                    await cateRepo.UpdateAsync(t => t.ID == model.ID, model, oldomcc);
                    flag = true;
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = flag, err = ex.Message });
            }

            return Json(new { success = flag });
        }
        #endregion

        #region 活动禁用
        /// <summary>
        /// 修改为禁用状态
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.MallCategoryEdit)]
        [HttpPost]
        public async Task<ActionResult> ChangeDisabledStatus(long id)
        {
            var flag = false;

            try
            {
                if (id > 0)
                {
                    var model = await cateRepo.GetAsync(id);
                    var oldomcc = model.ToBsonDocument();
                    model.Status = Mc.Mall.Enum.Status.Freezed;
                    model.UpdateTime = DateTime.Now;
                    model.UpdatorID = Identity.CMSUser.ID;
                    model.Updator = Identity.CMSUser.Name;

                    await cateRepo.UpdateAsync(t => t.ID == model.ID, model, oldomcc);
                    flag = true;
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = flag, err = ex.Message });
            }

            return Json(new { success = flag });
        }
        #endregion

        #region 删除
        /// <summary>
        /// 执行删除操作删除
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.MallCategoryEdit)]
        [HttpPost]
        public async Task<ActionResult> DeleteMallCategory(long id)
        {
            var flag = false;

            try
            {
                if (id > 0)
                {
                    //业态是否无引用检查
                    var model = await cateRepo.GetAsync(id);
                    if (model != null)
                    {
                        if (model.Level == 1)
                        {
                            var subcate = await cateRepo.GetAsync(t =>t.MallID==model.MallID && t.ParentID == model.Code && t.Status != Status.Deleted);
                            if (subcate != null)
                            {
                                return Json(new { success = flag, err = model.Name + "下已创建二级业态，无法删除" });
                            }
                        }
                        else if (model.Level == 2)
                        {
                            var shop = await shopRepo.GetAsync(t => t.MallID == model.MallID && t.SubCommercialTypeID == model.Code && t.Status != Status.Deleted);
                            if (shop != null)
                            {
                                return Json(new { success = flag, err = model.Name + "下已创建商户，无法删除" });
                            }
                        }
                    }

                    var oldomcc = model.ToBsonDocument();

                    model.Status = Mc.Mall.Enum.Status.Deleted;
                    model.UpdateTime = DateTime.Now;
                    model.UpdatorID = Identity.CMSUser.ID;
                    model.Updator = Identity.CMSUser.Name;

                    await cateRepo.UpdateAsync(t => t.ID == model.ID, model, oldomcc);
                    flag = true;

                }
            }
            catch (Exception ex)
            {
                return Json(new { success = flag, err = ex.Message });
            }

            return Json(new { success = flag });
        }
        #endregion

        #region 业态列表导出
        /// <summary>
        /// 导出业态列表(按条件导出)
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.ExportMallCategoryList)]
        public async Task ExportMallCategoryList(long mallId, int? status, string name, long? id1,int? level)
        {
            int pageIndex = 1;
            int pageSize = 99999;
            var list = await cateRepo.GetList(mallId, name, id1, level, status, pageIndex, pageSize);


            if (list != null && list.Count() > 0)
            {
                var title = "业态列表";
                //导出Excel文件
                string fileName = string.Format("{0}({1}).xls", title, DateTime.Now.ToString("yyyy_MM_dd_HH_mm_ss"));
                System.Data.DataTable dt = await GetMallCategoryListDataTable(list, mallId);
                //ExcelUtil.ExportDownload(dt, fileName);
                NpoiHelper.RenderToBrowser(dt, System.Web.HttpContext.Current, fileName);
            }
            else
            {
                Response.Write("<script>alert('没有可以导出的数据')</script>");
                Response.End();
            }

        }

        /// <summary>
        /// 转换数据
        /// </summary>
        /// <returns></returns>
        private async Task<System.Data.DataTable> GetMallCategoryListDataTable(IEnumerable<MallCategory> list,long mallId)
        {
            var table = new System.Data.DataTable();
            table.Columns.Add("父业态ID", typeof(string));
            table.Columns.Add("父业态名称", typeof(string));
            table.Columns.Add("业态ID", typeof(string));
            table.Columns.Add("业态名称", typeof(string));
            table.Columns.Add("创建时间", typeof(string));
            table.Columns.Add("最后修改", typeof(string));
            table.Columns.Add("状态", typeof(string));
            var MallCategoryAllList = await  cateRepo.GetListAsync(x => x.MallID == mallId && x.Status != Status.Deleted);
            foreach (var model in list)
            {
                System.Data.DataRow row = table.NewRow();
                row["父业态ID"] = model.ParentID;
                row["父业态名称"] = model.ParentID > 0 ?  MallCategoryAllList.Where(x => x.MallID == model.MallID && x.Code == model.ParentID && x.Level == 1 && x.Status != Status.Deleted).Select(x => x.Name).FirstOrDefault() : "--";
                row["业态ID"] = model.Code;
                row["业态名称"] = model.Name;
                row["创建时间"] = model.CreateTime.ToLocalTime().ToString("yyyy-MM-dd HH:mm:ss");
                row["最后修改"] = model.UpdateTime.ToLocalTime().ToString("yyyy-MM-dd HH:mm:ss")+","+ (string.IsNullOrEmpty(model.Updator) ? model.Creator : model.Updator);
                row["状态"] = (Mc.Mall.MP.Business.DataDict.StatusDict[model.Status]);
                table.Rows.Add(row);
            }
            return table;
        }
        #endregion

        /// <summary>
        /// 修改权重
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.MallCategoryEdit)]
        [HttpPost]
        public async Task<ActionResult> ChangeRank(long id, int rank)
        {
            var flag = false;

            try
            {
                var mallcategory = await cateRepo.GetAsync(t => t.ID == id);

                if (mallcategory != null)
                {
                    var oldomcc = mallcategory.ToBsonDocument();
                    mallcategory.Order = rank;
                    mallcategory.UpdateTime = DateTime.Now;
                    mallcategory.Updator = Identity.CMSUser.Name;
                    mallcategory.UpdatorID = Identity.CMSUser.ID;
                    await cateRepo.UpdateAsync(x => x.ID == id, mallcategory, oldomcc);

                    flag = true;

                }
            }
            catch (Exception ex)
            {
                return Json(new { success = flag, err = ex.Message });
            }

            return Json(new { success = flag });
        }

        /// <summary>
        /// 导入业态信息
        /// </summary>
        /// <param name="id"></param>
        /// <param name="score"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.MallCategoryEdit)]
        public ActionResult Excel(long mallid)
        {
            var user = CheckLoginUtil.GetLoginUser();
            ViewBag.MallID = mallid;
            ViewBag.UserID = user.ID;

            return View();
        }
    }
}