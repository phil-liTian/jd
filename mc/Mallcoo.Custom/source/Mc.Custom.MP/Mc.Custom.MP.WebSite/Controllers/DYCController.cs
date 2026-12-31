using Gma.QrCodeNet.Encoding;
using Mc.Custom.Entity.DYC;
using Mc.Custom.Enum.DYC;
using Mc.Custom.MP.Business;
using Mc.Custom.MP.Repository.DYC;
using Mc.Custom.MP.WebSite.Filters;
using Mc.Custom.MP.WebSite.Models.Member;
using Mc.Custom.MP.WebSite.Util;
using Mc.MallCardHelper;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace Mc.Custom.MP.WebSite.Controllers
{
    public class DYCController : BaseController
    {
        #region 初始化
        private static InterestTagRepository interestTag => MongoDB.Repository.RepositoryContainer.Resolve<InterestTagRepository>();

        private static ModuleConfigRepository moduleConfigRepository =>
                  MongoDB.Repository.RepositoryContainer.Resolve<ModuleConfigRepository>();

        private static ModuleContentRepository moduleContentRepository =>
             MongoDB.Repository.RepositoryContainer.Resolve<ModuleContentRepository>();
        #endregion

        #region 兴趣标签维护
        /// <summary> 
        /// 兴趣标签维护
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.CustomDYCInterestTag)]
        public async Task<ActionResult> InterestTag(long mallID = 10232)
        {
            //var mallShop = await Mc.Mall.Client.APIClient.GetInstance.GetShopListAsync(new Mall.Service.ContractModel.GetShopListRequest
            //{
            //    MallID = mallID,
            //});
            var mallTags = await ClientUser.Service.Client.APIClient.GetInstance.GetMemberTagListAsync(new ClientUser.Service.ContractModel.GetMemberTagListRequest
            {
                MallID = mallID,
            });

            if (mallTags.Code == 1)
            {
                ViewBag.MallShopList = mallTags.Data.ToDictionary(o => o.ID, p => p.TagName);
            }

            var taglist = await interestTag.GetTagByMallID(mallID);
            if (taglist == null)
            {
                taglist = new Entity.DYC.InterestTag();
            }

            ViewBag.MallID = mallID;
            return View(taglist);
        }

        [HttpPost]
        [CheckPermission(PermissionList.CustomDYCInterestTag)]
        public async Task<JsonResult> SaveInterestTag(string fromdata)
        {
            if (string.IsNullOrWhiteSpace(fromdata))
                return Json(new { success = false, err = "提交的数据为空" });
            try
            {
                var submitModel = JsonConvert.DeserializeObject<InterestTag>(fromdata);

                if (submitModel.ID > 0)
                {
                    submitModel.UpdateTime = DateTime.Now;
                    submitModel.UpdatorID = Identity.CMSUser.ID;
                    submitModel.Updator = Identity.CMSUser.Name;
                    await interestTag.UpdateInterestTag(submitModel);

                    return Json(new { success = true });

                }

                submitModel.Creator = Identity.CMSUser.Name;
                submitModel.CreatorID = Identity.CMSUser.ID;
                submitModel.CreateTime = DateTime.Now;

                await interestTag.InsertInterestTag(submitModel);

                return Json(new { success = true });

            }
            catch (Exception ex)
            {
                return Json(new { success = false, err = ex.Message });
            }
        }

        #endregion

        #region 分类配置 
        /// <summary> 
        /// 分类配置
        /// </summary>
        /// <returns></returns>
        //[CheckPermission(PermissionList.CustomDYCCategoryList)]
        public ActionResult CategoryList(long mallID = 10232)
        {
            ViewBag.MallID = mallID;
            return View();
        }
        //[CheckPermission(PermissionList.CustomDYCCategoryList)]
        public async Task<ActionResult> CategoryListView(long mallID, string jsFunc, int pageIndex = 1, int pageSize = 10)
        {
            var config = await moduleConfigRepository.GetModuleConfigByDisplayMode(DisplayMode.one, mallID);
            if (config == null)
            {
                return Json(new { success = false, err = "请先配置模块" });
            }
            var res = await moduleContentRepository.GetModuleContentList(mallID, pageIndex, pageSize, "", config.ID);
            var pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)res.Item2, jsFunc + "({0})");
            ViewBag.pager = pager;
            return View(res.Item1);
        }

        //[CheckPermission(PermissionList.CustomDYCCategoryEdit)]
        public async Task<ActionResult> CategoryEdit(long mallID = 10232, long cID = 0)
        {
            ViewBag.MallID = mallID;
            var model = new ModuleContent();
            if (cID > 0)
            {
                model = await moduleContentRepository.GetModuleContentByID(cID);
            }
            return View(model);
        }

        [HttpPost]
        //[CheckPermission(PermissionList.CustomDYCCategoryEdit)]
        public async Task<JsonResult> SaveCategory(string fromdata)
        {
            if (string.IsNullOrWhiteSpace(fromdata))
                return Json(new { success = false, err = "提交的数据为空" });
            try
            {
                var submitModel = JsonConvert.DeserializeObject<ModuleContent>(fromdata);

                if (submitModel.ID > 0)
                {
                    var model = await moduleContentRepository.GetModuleContentByID(submitModel.ID);
                    if (model == null)
                    {
                        return Json(new { success = false, err = "编辑失败" });
                    }
                    model.Rank = submitModel.Rank;
                    model.Picture = submitModel.Picture;
                    model.Title = submitModel.Title;
                    model.Url = submitModel.Url;
                    model.UpdateTime = DateTime.Now;
                    model.UpdatorID = Identity.CMSUser.ID;
                    model.Updator = Identity.CMSUser.Name;
                    await moduleContentRepository.UpdateContent(model);
                    return Json(new { success = true });

                }
                var config = await moduleConfigRepository.GetModuleConfigByDisplayMode(DisplayMode.one, submitModel.MallID);
                if (config == null)
                {
                    return Json(new { success = false, err = "请先配置模块" });
                }
                submitModel.CID = config.ID;
                submitModel.UpdateTime = DateTime.Now;
                submitModel.UpdatorID = Identity.CMSUser.ID;
                submitModel.Updator = Identity.CMSUser.Name;
                submitModel.Creator = Identity.CMSUser.Name;
                submitModel.CreatorID = Identity.CMSUser.ID;
                submitModel.CreateTime = DateTime.Now;
                submitModel.Status = Status.Normal;
                await moduleContentRepository.InsertContent(submitModel);
                return Json(new { success = true });

            }
            catch (Exception ex)
            {
                return Json(new { success = false, err = ex.Message });
            }
        }
        [HttpPost]
        //[CheckPermission(PermissionList.CustomDYCCategoryEdit)]
        public async Task<JsonResult> DeleteCategory(long cID)
        {

            var categoryModel = new ModuleContent();
            categoryModel.ID = cID;
            categoryModel.Status = Status.Delete;
            categoryModel.UpdateTime = DateTime.Now;
            categoryModel.Updator = Identity.CMSUser.Name;
            categoryModel.UpdatorID = Identity.CMSUser.ID;
            //var categoryModel = await category.GetCategoryByID(cID);

            await moduleContentRepository.updateStatus(categoryModel);
            return Json(new { success = true, aid = cID });
        }
        #endregion

        #region 热门活动维护
        /// <summary> 
        /// 热门活动维护
        /// </summary>
        /// <returns></returns>
        //[CheckPermission(PermissionList.CustomDYCHotEvents)]
        public ActionResult HotEvents(long mallID = 10232)
        {
            ViewBag.MallID = mallID;
            return View();
        }
        //[CheckPermission(PermissionList.CustomDYCHotEvents)]
        public async Task<ActionResult> HotEventsView(long mallID, string Title, string jsFunc, int pageIndex = 1, int pageSize = 10)
        {
            var config = await moduleConfigRepository.GetModuleConfigByDisplayMode(DisplayMode.two, mallID);
            if (config == null)
            {
                return Json(new { success = false, err = "请先配置模块" });
            }
            var res = await moduleContentRepository.GetModuleContentList(mallID, pageIndex, pageSize, Title, config.ID);
            var pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)res.Item2, jsFunc + "({0})");
            ViewBag.pager = pager;
            return View(res.Item1);
        }
        //[CheckPermission(PermissionList.CustomDYCHotEventEdit)]
        public async Task<ActionResult> HotEventEdit(long mallID = 10232, long aID = 0)
        {
            var taglist = await interestTag.GetTagByMallID(mallID);
            if (taglist == null)
            {
                ViewBag.TagList = new List<TagModel>();
            }
            else
            {
                ViewBag.TagList = taglist.TagList;
            }

            ViewBag.MallID = mallID;
            var ModuleContent = new ModuleContent();
            if (aID > 0)
            {
                ModuleContent = await moduleContentRepository.GetModuleContentByID(aID);
            }
            return View(ModuleContent);

        }


        /// <summary>
        ///保存
        /// </summary>
        /// <param name="fromdata"></param>
        /// <returns></returns>
        [HttpPost]
        //[CheckPermission(PermissionList.CustomDYCHotEventEdit)]
        public async Task<JsonResult> SaveActivity(string fromdata)
        {
            if (string.IsNullOrWhiteSpace(fromdata))
                return Json(new { success = false, err = "提交的数据为空" });
            try
            {
                var submitModel = JsonConvert.DeserializeObject<ModuleContent>(fromdata);

                if (submitModel.ID > 0)
                {
                    var model = await moduleContentRepository.GetModuleContentByID(submitModel.ID);
                    if (model == null)
                    {
                        return Json(new { success = false, err = "编辑失败" });
                    }
                    model.TagList = submitModel.TagList;
                    model.Title = submitModel.Title;
                    model.Picture = submitModel.Picture;
                    model.Url = submitModel.Url;
                    model.Time = submitModel.Time;
                    model.Rank = submitModel.Rank;
                    model.UpdateTime = DateTime.Now;
                    model.UpdatorID = Identity.CMSUser.ID;
                    model.Updator = Identity.CMSUser.Name;
                    await moduleContentRepository.UpdateContent(model);
                    return Json(new { success = true });
                }
                var config = await moduleConfigRepository.GetModuleConfigByDisplayMode(DisplayMode.two, submitModel.MallID);
                if (config == null)
                {
                    return Json(new { success = false, err = "请先配置模块" });
                }
                submitModel.CID = config.ID;
                submitModel.Creator = Identity.CMSUser.Name;
                submitModel.CreatorID = Identity.CMSUser.ID;
                submitModel.CreateTime = DateTime.Now;
                submitModel.Status = Status.Normal;
                submitModel.UpdateTime = DateTime.Now;
                submitModel.UpdatorID = Identity.CMSUser.ID;
                submitModel.Updator = Identity.CMSUser.Name;
                await moduleContentRepository.InsertContent(submitModel);

                return Json(new { success = true });

            }
            catch (Exception ex)
            {
                return Json(new { success = false, err = ex.Message });
            }
        }
        [HttpPost]
        //[CheckPermission(PermissionList.CustomDYCHotEventEdit)]
        public async Task<JsonResult> UpdateActivityStatus(int? Status, long aID = 0)
        {
            try
            {
                var gift = await moduleContentRepository.GetModuleContentByID(aID);
                if (gift == null)
                {
                    return Json(new { success = false, err = "操作失败" });
                }
                gift.Status = (Status)Status;
                gift.UpdateTime = DateTime.Now;
                gift.UpdatorID = Identity.CMSUser.ID;
                gift.Updator = Identity.CMSUser.Name;
                await moduleContentRepository.updateStatus(gift);

                return Json(new { success = true });
            }
            catch (Exception ex)
            {

                return Json(new { success = false, err = ex.Message });
            }

        }



        #endregion

        #region 课程维护
        /// <summary> 
        /// 课程维护
        /// </summary>
        /// <returns></returns>
        //[CheckPermission(PermissionList.CustomDYCCourseList)]
        public ActionResult CourseList(long mallID = 10232)
        {
            ViewBag.MallID = mallID;
            return View();
        }
        /// <summary>
        /// 编辑
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="cID"></param>
        /// <returns></returns>
        //[CheckPermission(PermissionList.CustomDYCCourseEdit)]
        public async Task<ActionResult> CourseEdit(long mallID = 10232, long cID = 0)
        {
            var taglist = await interestTag.GetTagByMallID(mallID);
            if (taglist == null)
            {
                ViewBag.TagList = new List<TagModel>();
            }
            else
            {
                ViewBag.TagList = taglist.TagList;
            }

            ViewBag.MallID = mallID;
            var ModuleContent = new ModuleContent();
            if (cID > 0)
            {
                ModuleContent = await moduleContentRepository.GetModuleContentByID(cID);
            }
            return View(ModuleContent);
        }
        /// <summary>
        /// 分页获取数据
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="jsFunc"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        //[CheckPermission(PermissionList.CustomDYCCourseList)]
        public async Task<ActionResult> CourseListView(long mallID, string jsFunc, string Title, int pageIndex = 1, int pageSize = 10)
        {

            var config = await moduleConfigRepository.GetModuleConfigByDisplayMode(DisplayMode.three, mallID);
            if (config == null)
            {
                return Json(new { success = false, err = "请先配置模块" });
            }
            var res = await moduleContentRepository.GetModuleContentList(mallID, pageIndex, pageSize, Title, config.ID);
            var pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)res.Item2, jsFunc + "({0})");
            ViewBag.pager = pager;
            return View(res.Item1);
        }
        /// <summary>
        ///保存
        /// </summary>
        /// <param name="fromdata"></param>
        /// <returns></returns>
        [HttpPost]
        //[CheckPermission(PermissionList.CustomDYCCourseEdit)]
        public async Task<JsonResult> SaveCustomCourse(string fromdata)
        {
            if (string.IsNullOrWhiteSpace(fromdata))
                return Json(new { success = false, err = "提交的数据为空" });
            try
            {
                var submitModel = JsonConvert.DeserializeObject<ModuleContent>(fromdata);

                if (submitModel.ID > 0)
                {
                    var model = await moduleContentRepository.GetModuleContentByID(submitModel.ID);
                    if (model == null)
                    {
                        return Json(new { success = false, err = "编辑失败" });
                    }
                    model.Title = submitModel.Title;
                    model.SubTitle = submitModel.SubTitle;
                    model.TagList = submitModel.TagList;
                    model.Picture = submitModel.Picture;
                    model.Url = submitModel.Url;
                    model.Time = submitModel.Time;
                    model.Price = submitModel.Price;
                    model.Rank = submitModel.Rank;
                    model.UpdateTime = DateTime.Now;
                    model.UpdatorID = Identity.CMSUser.ID;
                    model.Updator = Identity.CMSUser.Name;
                    await moduleContentRepository.UpdateContent(model);
                    return Json(new { success = true });
                }
                var config = await moduleConfigRepository.GetModuleConfigByDisplayMode(DisplayMode.three, submitModel.MallID);
                if (config == null)
                {
                    return Json(new { success = false, err = "请先配置模块" });
                }
                submitModel.CID = config.ID;
                submitModel.Creator = Identity.CMSUser.Name;
                submitModel.CreatorID = Identity.CMSUser.ID;
                submitModel.CreateTime = DateTime.Now;
                submitModel.Status = Status.Normal;
                submitModel.UpdateTime = DateTime.Now;
                submitModel.UpdatorID = Identity.CMSUser.ID;
                submitModel.Updator = Identity.CMSUser.Name;
                await moduleContentRepository.InsertContent(submitModel);

                return Json(new { success = true });

            }
            catch (Exception ex)
            {
                return Json(new { success = false, err = ex.Message });
            }
        }

        [HttpPost]
        //[CheckPermission(PermissionList.CustomDYCCourseEdit)]
        public async Task<JsonResult> UpdateCourseStatus(int? Status, long cID = 0)
        {
            try
            {
                var course = await moduleContentRepository.GetModuleContentByID(cID);
                if (course == null)
                {
                    return Json(new { success = false, err = "操作失败" });
                }
                course.Status = (Status)Status;
                course.UpdateTime = DateTime.Now;
                course.UpdatorID = Identity.CMSUser.ID;
                course.Updator = Identity.CMSUser.Name;
                await moduleContentRepository.updateStatus(course);

                return Json(new { success = true });
            }
            catch (Exception ex)
            {

                return Json(new { success = false, err = ex.Message });
            }

        }
        #endregion

        #region 专属换礼
        /// <summary> 
        /// 专属换礼
        /// </summary>
        /// <returns></returns>
        //[CheckPermission(PermissionList.CustomDYCPrivilegeGifts)]
        public ActionResult PrivilegeGifts(long mallID = 10232)
        {
            ViewBag.MallID = mallID;
            return View();
        }
        /// <summary>
        /// 编辑
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="gID"></param>
        /// <returns></returns>
        //[CheckPermission(PermissionList.CustomDYCPrivilegeGiftEdit)]
        public async Task<ActionResult> PrivilegeGiftEdit(long mallID = 10232, long gID = 0)
        {
            var taglist = await interestTag.GetTagByMallID(mallID);
            if (taglist == null)
            {
                ViewBag.TagList = new List<TagModel>();
            }
            else
            {
                ViewBag.TagList = taglist.TagList;
            }

            ViewBag.MallID = mallID;
            var ModuleContent = new ModuleContent();
            if (gID > 0)
            {
                ModuleContent = await moduleContentRepository.GetModuleContentByID(gID);
            }
            return View(ModuleContent);
        }
        /// <summary>
        /// 分页获取数据
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="jsFunc"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        //[CheckPermission(PermissionList.CustomDYCPrivilegeGifts)]
        public async Task<ActionResult> PrivilegeGiftsView(long mallID, string jsFunc, string Title, int pageIndex = 1, int pageSize = 10)
        {

            var config = await moduleConfigRepository.GetModuleConfigByDisplayMode(DisplayMode.four, mallID);
            if (config == null)
            {
                return Json(new { success = false, err = "请先配置模块" });
            }
            var res = await moduleContentRepository.GetModuleContentList(mallID, pageIndex, pageSize, Title, config.ID);
            var pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)res.Item2, jsFunc + "({0})");
            ViewBag.pager = pager;
            return View(res.Item1);
        }
        /// <summary>
        ///保存
        /// </summary>
        /// <param name="fromdata"></param>
        /// <returns></returns>
        [HttpPost]
        //[CheckPermission(PermissionList.CustomDYCPrivilegeGiftEdit)]
        public async Task<JsonResult> SaveCustomGift(string fromdata)
        {
            if (string.IsNullOrWhiteSpace(fromdata))
                return Json(new { success = false, err = "提交的数据为空" });
            try
            {
                var submitModel = JsonConvert.DeserializeObject<ModuleContent>(fromdata);

                if (submitModel.ID > 0)
                {
                    var model = await moduleContentRepository.GetModuleContentByID(submitModel.ID);
                    if (model == null)
                    {
                        return Json(new { success = false, err = "编辑失败" });
                    }
                    model.Title = submitModel.Title;
                    model.TagList = submitModel.TagList;
                    model.Picture = submitModel.Picture;
                    model.Url = submitModel.Url;
                    model.Integral = submitModel.Integral;
                    model.Rank = submitModel.Rank;
                    model.UpdateTime = DateTime.Now;
                    model.UpdatorID = Identity.CMSUser.ID;
                    model.Updator = Identity.CMSUser.Name;
                    await moduleContentRepository.UpdateContent(model);
                    return Json(new { success = true });
                }
                var config = await moduleConfigRepository.GetModuleConfigByDisplayMode(DisplayMode.four, submitModel.MallID);
                if (config == null)
                {
                    return Json(new { success = false, err = "请先配置模块" });
                }
                submitModel.CID = config.ID;
                submitModel.Creator = Identity.CMSUser.Name;
                submitModel.CreatorID = Identity.CMSUser.ID;
                submitModel.CreateTime = DateTime.Now;
                submitModel.Status = Status.Normal;
                submitModel.UpdateTime = DateTime.Now;
                submitModel.UpdatorID = Identity.CMSUser.ID;
                submitModel.Updator = Identity.CMSUser.Name;
                await moduleContentRepository.InsertContent(submitModel);

                return Json(new { success = true });

            }
            catch (Exception ex)
            {
                return Json(new { success = false, err = ex.Message });
            }
        }

        [HttpPost]
        //[CheckPermission(PermissionList.CustomDYCPrivilegeGiftEdit)]
        public async Task<JsonResult> UpdateGiftStatus(int? Status, long gID = 0)
        {
            try
            {
                var gift = await moduleContentRepository.GetModuleContentByID(gID);
                if (gift == null)
                {
                    return Json(new { success = false, err = "操作失败" });
                }
                gift.Status = (Status)Status;
                gift.UpdateTime = DateTime.Now;
                gift.UpdatorID = Identity.CMSUser.ID;
                gift.Updator = Identity.CMSUser.Name;
                await moduleContentRepository.updateStatus(gift);

                return Json(new { success = true });
            }
            catch (Exception ex)
            {

                return Json(new { success = false, err = ex.Message });
            }

        }
        #endregion

        #region 配置
        /// <summary>
        /// 配置list
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.CustomDYCModuleConfigList)]
        public async Task<ActionResult> ModuleConfigList(long mallID = 10232)
        {
            var count = await moduleConfigRepository.GetModuleConfigCount(mallID);
            ViewBag.IsAdd = count < System.Enum.GetValues(typeof(DisplayMode)).Length;//是否出现添加按钮
            ViewBag.MallID = mallID;
            return View();
        }
        /// <summary>
        /// 分页获取数据
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="jsFunc"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.CustomDYCModuleConfigList)]
        public async Task<ActionResult> ModuleConfigListView(long mallID, string jsFunc, int pageIndex = 1, int pageSize = 10)
        {
            var res = await moduleConfigRepository.GetModuleConfigList(mallID, pageIndex, pageSize);
            var pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)res.Item2, jsFunc + "({0})");
            ViewBag.pager = pager;
            return View(res.Item1);
        }
        /// <summary> 
        /// 编辑配置
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.CustomDYCModuleConfigEdit)]
        public async Task<ActionResult> ModuleConfigEdit(long mID = 0, long mallID = 10232)
        {
            var model = new ModuleConfig();
            if (mID > 0)
            {
                model = await moduleConfigRepository.GetModuleConfigByID(mID);
            }
            ViewBag.DisplayModeList = await moduleConfigRepository.GetDisplayModeList(mallID, mID);
            ViewBag.MallID = mallID;
            return View(model);
        }
        /// <summary>
        ///保存配置
        /// </summary>
        /// <param name="Status"></param>
        /// <param name="gID"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.CustomDYCModuleConfigEdit)]
        public async Task<JsonResult> SaveModuleConfig(string fromdata)
        {
            if (string.IsNullOrWhiteSpace(fromdata))
                return Json(new { success = false, err = "提交的数据为空" });
            try
            {
                var submitModel = JsonConvert.DeserializeObject<ModuleConfig>(fromdata);

                if (submitModel.ID > 0)
                {
                    submitModel.UpdateTime = DateTime.Now;
                    submitModel.UpdatorID = Identity.CMSUser.ID;
                    submitModel.Updator = Identity.CMSUser.Name;
                    await moduleConfigRepository.UpdateModuleConfig(submitModel);

                    return Json(new { success = true });

                }

                submitModel.Creator = Identity.CMSUser.Name;
                submitModel.CreatorID = Identity.CMSUser.ID;
                submitModel.CreateTime = DateTime.Now;
                submitModel.UpdateTime = DateTime.Now;
                submitModel.UpdatorID = Identity.CMSUser.ID;
                submitModel.Updator = Identity.CMSUser.Name;
                submitModel.Status = Status.Normal;
                await moduleConfigRepository.InsertModuleConfig(submitModel);

                return Json(new { success = true });

            }
            catch (Exception ex)
            {
                return Json(new { success = false, err = ex.Message });
            }
        }
        [HttpPost]
        public async Task<JsonResult> DeleteModuleConfig(long mID)
        {

            var model = await moduleConfigRepository.GetModuleConfigByID(mID);
            if (model == null)
            {
                return Json(new { success = false, err = "操作失败" });
            }
            model.ID = mID;
            model.Status = Status.Delete;
            model.UpdateTime = DateTime.Now;
            model.Updator = Identity.CMSUser.Name;
            model.UpdatorID = Identity.CMSUser.ID;
            //var categoryModel = await category.GetCategoryByID(cID);

            await moduleConfigRepository.updateStatus(model);
            await moduleContentRepository.BatchUpdateStatus(model.MallID, mID, Status.Delete, Identity.CMSUser.ID, Identity.CMSUser.Name);
            return Json(new { success = true });
        }

        #endregion

        #region 获取标签

        public ActionResult SelectMemberTagView(long mallID)
        {
            ViewBag.MallID = mallID;
            return View();
        }

        [HttpPost]
        public async Task<JsonResult> GetMallTags(long mallID, bool isShowGroup = false)
        {
            var response = new MallMemberTagModel();
            var taglist = await interestTag.GetTagByMallID(mallID);

            var mallMemberTags = await ClientUser.Service.Client.APIClient.GetInstance.GetMemberTagListAsync(new ClientUser.Service.ContractModel.GetMemberTagListRequest
            {
                MallID = mallID,
            });

            if (mallMemberTags.Code == 1)
            {
                List<CTag> tagList = mallMemberTags.Data.Select(e =>
                {
                    return new CTag
                    {
                        ID = e.ID.ToString(),
                        Name = e.TagName,
                        TypeID = 1
                    };
                }).ToList();
                response.data.AddRange(tagList);

                response.data2.Add(new TypeModel()
                {
                    ID = 1,
                    Name = "会员标签",
                });

            }

            var mallTags = await Task.Factory.StartNew(() => MallCardOutSideHelper.Any(new Mc.MVip.Contract.Param.AnyParam
            {
                MallID = 1,
                Method = "GetMallTags",
                Args = new List<string> { mallID.ToString(), isShowGroup.ToString() }
            })).ConfigureAwait(false);


            if (mallTags.Code == 1 && mallTags.Data != null && mallTags.Data.IsSuccess == true)
            {
                var bindResObj = Newtonsoft.Json.JsonConvert.DeserializeObject<BIProjectTags>(mallTags.Data.Response);
                if (bindResObj != null && bindResObj.code == 1 && bindResObj.tags != null && bindResObj.tags.Count > 0)
                {
                    var projectTags = bindResObj.tags[0];//单一商场 
                    if (projectTags.DefaultTags != null && projectTags.DefaultTags.Count > 0)
                    {
                        List<CTag> tagList = projectTags.DefaultTags.Select(e =>
                        {
                            return new CTag
                            {
                                ID = "",
                                Name = e.Name,
                                TypeID = 2
                            };
                        }).ToList();
                        response.data.AddRange(tagList);
                        response.data2.Add(new TypeModel()
                        {
                            ID = 2,
                            Name = "预设标签",
                        });
                    }
                    if (projectTags.CustomTags != null && projectTags.CustomTags.Count > 0)
                    {
                        List<CTag> tagList = projectTags.CustomTags.Select(e =>
                        {
                            return new CTag
                            {
                                ID = "",
                                Name = e.Name,
                                TypeID = 3
                            };
                        }).ToList();
                        response.data.AddRange(tagList);

                        response.data2.Add(new TypeModel()
                        {
                            ID = 3,
                            Name = "自定义标签",
                        });
                    }
                    if (projectTags.ThirdPartyTags != null && projectTags.ThirdPartyTags.Count > 0)
                    {
                        List<CTag> tagList = projectTags.ThirdPartyTags.Select(e =>
                        {
                            return new CTag
                            {
                                ID = "",
                                Name = e.Name,
                                TypeID = 4
                            };
                        }).ToList();
                        response.data.AddRange(tagList);

                        response.data2.Add(new TypeModel()
                        {
                            ID = 4,
                            Name = "第三方标签",
                        });
                    }

                }
            }

            return Json(new { success = false, data = response });
        }

        #endregion

        #region 微信模板消息

        [CheckPermission(PermissionList.CustomDYCSendWeChatTemplateMessage)]
        public async Task<ActionResult> BonusChangeSendWeChatTemplateMessage(long mallId)
        {
            string module = "BonusChange";
            var entity = await WeiXinBusiness.GetTemplateMessageConfig(mallId, module);
            if (entity == null)
            {
                entity = new Entity.WeiXin.TemplateMessageConfig() { ContentParams = new List<Entity.WeiXin.TemplateMessageContentItemModel>() };
            }
            if (entity.ContentParams == null)
            {
                entity.ContentParams = new List<Entity.WeiXin.TemplateMessageContentItemModel>();
            }
            ViewBag.ContentParamsKey = GetContentParamsKey();
            return View(entity);
        }

        [HttpPost]
        [CheckPermission(PermissionList.CustomDYCSendWeChatTemplateMessage)]
        public async Task<ActionResult> BonusChangeSendWeChatTemplateMessage(Entity.WeiXin.TemplateMessageConfig entity)
        {
            var result = new Models.ResponseModel() { Code = 1 };
            entity.Module = "BonusChange";
            try
            {
                if (entity.ContentParams != null)
                {
                    foreach (var item in entity.ContentParams)
                    {
                        if (string.IsNullOrEmpty(item.Value))
                        {
                            item.Value = "";
                        }
                    }
                }
                await WeiXinBusiness.SaveTemplateMessageConfig(entity);
            }
            catch (Exception ex)
            {
                result.Code = 0;
                result.Message = ex.Message;
            }
            return Json(result);
        }

        private List<KeyValuePair<string, string>> GetContentParamsKey()
        {
            return new List<KeyValuePair<string, string>>()
            {
                new KeyValuePair<string, string>( "会员卡面号","AAA12345"),
                new KeyValuePair<string, string>( "业务类型","消费"),
                new KeyValuePair<string, string>( "销售店铺号","A01"),
                new KeyValuePair<string, string>( "销售店铺名称","商户A"),
                new KeyValuePair<string, string>( "积分变动值","39"),
                new KeyValuePair<string, string>( "最新余额","831"),
                new KeyValuePair<string, string>( "变动时间","2020-07-08 13:00:00"),
                new KeyValuePair<string, string>( "商场名称","xx商场"),
                new KeyValuePair<string, string>( "客服电话","400-0000-0000"),
            };
        }
        #endregion
    }
}