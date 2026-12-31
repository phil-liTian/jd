using Mc.Mall.MP.Repository;
using Mc.Mall.MP.WebSite.Areas.API.Filters;
using Mc.Mall.MP.WebSite.Controllers;
using Mc.Mall.ViewModel;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace Mc.Mall.MP.WebSite.Areas.API.Controllers
{
    [TracingLog]
    [EnableCors]
    public class PageCustomizedController : BaseController
    {

        #region 仓储
        private IndexPageDraftRepo indexPageDraftRepo
        {
            get
            {
                return RepositoryContainer.Resolve<IndexPageDraftRepo>();
            }
        }
        #endregion

        
        [HttpPost]
        public async Task<JsonResult> GetCustomPageList(GetCustomPageListRequest request)
        {       
            var customPageList = new List<GetCustomPageItem>();
            if (request == null || request.MallID < 1)
            {
                return Json(new {code = -1,mess = "参数错误" });
            }
            var pageTuple = await indexPageDraftRepo.GetCustomPageList(mallId: request.MallID, name: request.Name,pageType:request.PageType, pageIndex: request.PageIndex, pageSize: request.PageSize);
            var pageList = pageTuple.Item1;
            var totalCount = pageTuple.Item2;
            if (pageList != null && pageList.Count > 0)
            {
                foreach(var item in pageList)
                {
                    customPageList.Add(new GetCustomPageItem()
                    {
                        MallID = item.MallID,
                        DraftPgaeID = item.ID,
                        Name = item.PageSettingName,
                        CreateTime = item.CreateTime.ToString("yyyy-MM-dd HH:mm:ss"),
                        OperateName = item.Updator,
                        OperateTime = item.UpdateTime.ToString("yyyy-MM-dd HH:mm:ss")
                    });
                }
            }
            var model = new GetCustomPageResponse();
            model.TotalCount = totalCount;
            model.Items = customPageList;
            return Json(new { code = 1, data= model });
        }
    }
}