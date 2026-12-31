using Mc.Custom.Entity.CommonModel;
using Mc.Custom.Entity.FYZHLS;
using Mc.Custom.MP.Business.FYZHLS;
using Mc.Custom.MP.WebSite.Models.Member;
using Mc.Custom.MP.WebSite.Util;
using Mc.MallCardHelper;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace Mc.Custom.MP.WebSite.Controllers
{
    public class FYZHLSController : BaseController<FYZHLSBusiness>
    {
        //首页
        public ActionResult GetMedals(long mallID)
        {
            ViewBag.MallID = mallID;
            return View();
        }

        public async Task<ActionResult> GetMedalTableListView(long mallID, string Title, string jsFunc, int pageIndex = 1, int pageSize = 10)
        {
            var res = await baseBusiness.GetMedalList(mallID, Title, pageIndex, pageSize);
            var pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)res.Item2, jsFunc + "({0})");
            ViewBag.pager = pager;
            return View(res.Item1);
        }

        public async Task<ActionResult> SelectMemberTagView(long mallID)
        {
            ViewBag.MallID = mallID;
            return View();
        }
        public async Task<ActionResult> MedalEdit(long mallID, long aID)
        {
            //var taglist = await interestTag.GetTagByMallID(mallID);
            //if (taglist == null)
            //{
            //    ViewBag.TagList = new List<TagModel>();
            //}
            //else
            //{
            //    ViewBag.TagList = taglist.TagList;
            //}

            ViewBag.MallID = mallID;
            var tags = new List<MedalTag>();
            var result = new FYZHLSMedal();
            if (aID > 0)
            {
                result = await baseBusiness.GetMedalByID(aID);
                tags.Add(result.Tag);
                ViewBag.TagList = tags;
            }
            else
            {
                ViewBag.TagList = tags;
            }
            return View(result);
        }
        public async Task<JsonResult> UpdateMedalStatus(long aID = 0)
        {
            try
            {
                var medal = await baseBusiness.GetMedalByID(aID);
                medal.Status = Enum.Common.Status.Delete;
                medal.UpdateTime = DateTime.Now;
                medal.Updator = Identity.CMSUser.Name;
                medal.UpdatorID = Identity.CMSUser.ID;
                await baseBusiness.UpdateMedalStatus(medal);
                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, err = ex.Message });
            }
        }

        [HttpPost]
        public async Task<JsonResult> GetMallTags(long mallID, bool isShowGroup = false)
        {
            List<MedalTag> medalTags = null;
            List<TypeModel> typeModels = null;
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
                    if (projectTags.CustomTags != null && projectTags.CustomTags.Count > 0)
                    {
                        medalTags = projectTags.CustomTags.Select(e =>
                        {
                            return new MedalTag
                            {
                                ID = "",
                                Name = e.Name,
                                TypeID = 3
                            };
                        }).ToList();
                        typeModels = new List<TypeModel>
                        {
                            new TypeModel(){ID = 3,Name = "自定义标签"}
                        };
                    }

                }
            }
            return Json(new { success = false, data = new { data = medalTags, data2 = typeModels } });
        }

        [HttpPost]
        public async Task<JsonResult> SaveMedal(FYZHLSMedal submitModel)
        {
            try
            {
                var list = await baseBusiness.GetMedalList(submitModel.MallID);
                if (list.Exists(d => d.ID!= submitModel.ID&&d.Tag.Name==submitModel.Tag.Name))
                    return Json(new { success = false, err = "标签名已存在" });
                if (submitModel.ID > 0)
                {
                    submitModel.UpdateTime = DateTime.Now;
                    submitModel.Updator = Identity.CMSUser.Name;
                    submitModel.UpdatorID = Identity.CMSUser.ID;
                }
                else
                {
                    if (list.Count >= 5)
                        return Json(new { success = false, err = "标签数量超过5个" });
                    submitModel.Creator = Identity.CMSUser.Name;
                    submitModel.CreatorID = Identity.CMSUser.ID;
                    submitModel.CreateTime = DateTime.Now;
                }
                await baseBusiness.EditMedal(submitModel);
                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, err = ex.Message });
            }
        }


        // 首页定制组件配置
        public async Task<ActionResult> ComponentsConfig(long mallid = 10232)
        {
            ViewBag.MallID = mallid;
            var entity = await baseBusiness.GetComponentsConfig(mallid);
            return View(entity);
        }

        #region 保存组件内容
        [ValidateInput(false)]
        [HttpPost]
        public async Task<JsonResult> SaveComponentConfig(List<ComponentsConfig> sumbited)
        {
            var result = await baseBusiness.SaveComponentConfig(sumbited);
            return Json(new { success = result.Item1, err = result.Item2 });
        }
        #endregion

    }
}