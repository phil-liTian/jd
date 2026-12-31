using Mc.CardVoucher.Entity;
using Mc.CardVoucher.MP.Service;
using Mc.CardVoucher.MP.WebSite.Core;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace Mc.CardVoucher.MP.WebSite.Controllers
{
    public class PaperTempController : BaseController
    {
        /// <summary>
        /// 纸张
        /// </summary>
        private static PaperTemplateService paperTSer = new PaperTemplateService();

        private static PaperTicketTemplateService paperTicketTSer = new PaperTicketTemplateService();

        #region 新增、编辑

        // GET: PaperTemp
        public async Task<ActionResult> Edit(long mallID, long? id)
        {
            if(id.HasValue && id.Value>0)
            {
                ViewBag.PaperEntity = await paperTSer.GetByID(id: id.Value);
            }
            ViewBag.mallID = mallID;
            return View();
        }

        /// <summary>
        /// 数据提交
        /// </summary>
        /// <param name="strform"></param>
        /// <returns></returns>
        public async Task<JsonResult> FormCommit(string strform)
        {
            bool success = false;
            string mess = string.Empty;
            PaperTemplate entity = JsonConvert.DeserializeObject<PaperTemplate>(strform);
            entity.Name = entity.TicketWidth + "*" + entity.TicketHeight + "mm";
            if (entity.ID>0)
            {
                bool isexist = await paperTSer.IsExists(entity: entity,isAdd:false);
                if (isexist)
                {
                    mess = "存在相同数据";
                    return Json(new { IsSuccess = success, mess = mess });
                }
                //修改
                success = await paperTSer.PaperModify(entity: entity);
            }
            else
            {
                //新增
                bool isexist= await paperTSer.IsExists(entity: entity);
                if(isexist)
                {
                    mess = "存在相同数据";
                    return Json(new { IsSuccess = success, mess= mess });
                }
                success = await paperTSer.Insert(entity: entity);
            }
            if(!success)
            {
                mess = "编辑失败!";
            }

            return Json(new { IsSuccess=success });
        }

        #endregion

        #region 列表

        public ActionResult List(long mallID)
        {
            ViewBag.mallID = mallID;
            return View();
        }

        /// <summary>
        /// 查询列表
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="keyword"></param>
        /// <param name="jsFunc"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<ActionResult> ListView(long mid,string keyword,string jsFunc, int pageIndex=1,int pageSize=10)
        {
            PaperTemplate paperModel = new PaperTemplate();
            paperModel.Name = keyword;
            paperModel.MallID = mid;
            int skip = (pageIndex - 1) * pageSize;
            var turpList= await paperTSer.GetPaperList(entity: paperModel, skip: skip, limit: pageSize);
            ViewBag.List = turpList.Item1;
            ViewBag.pager = new Pager().GetJumperForAjax(pageIndex, pageSize, turpList.Item2, jsFunc + "({0})");
            return View();
        }

        #endregion

        #region PaperTicketTempEdit
        /// <summary>
        /// 新增或编辑
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<ActionResult> PaperTicketTempEdit(long? id)
        {
            if(id.HasValue && id.Value>0)
            {
                ViewBag.PaperEntity = await paperTicketTSer.GetByID(id: id.Value);
            }

            return View();
        }

        public async Task<JsonResult> TempEditPost(string strform)
        {
            bool success = false;
            string mess = string.Empty;
            PaperTicketTemplate entity = JsonConvert.DeserializeObject<PaperTicketTemplate>(strform);
            entity.LastUpdateTime = DateTime.Now;
            entity.Updator = Identity.CMSUser.Updator;
            entity.UpdatorID = Identity.CMSUser.UpdatorID;
            if(entity.ID>0)
            {
                success = await paperTicketTSer.UpdateTemplate(entity: entity);
            }
            else
            {
                success = await paperTicketTSer.PaperTicketTInsert(entity: entity);
            }

            return Json(new { IsSuccess = success });

        }

        #endregion 

    }
}
