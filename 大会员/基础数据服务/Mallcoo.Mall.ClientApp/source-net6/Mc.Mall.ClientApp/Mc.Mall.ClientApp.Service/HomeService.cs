using Mc.Mall.ClientApp.Repository;
using Mc.Mall.ClientApp.Service.ContractModel;
using Mc.Mall.Code;
using Mc.Mall.Entity;
using Mc.Mall.Enum;
using Mc.Mall.Enum.PageBuild;
using Mc.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace Mc.Mall.ClientApp.Service
{
    /// <summary>
    /// 首页模板相关
    /// </summary>
    public class HomeService
    {
        private readonly IndexPageRepo indexPageRepo;
        private readonly RowHtmlRepo rowHtmlRepo;
        private readonly CustomPageItemRepo customPageItemRepo;

        public HomeService(IndexPageRepo indexPageRepo, RowHtmlRepo rowHtmlRepo, CustomPageItemRepo customPageItemRepo)
        {
            this.indexPageRepo = indexPageRepo;
            this.rowHtmlRepo = rowHtmlRepo;
            this.customPageItemRepo = customPageItemRepo;
        }

        /// <summary>
        /// 获取首页模板需要的所有数据（url地址用占位符代替域名）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<HomeIndexAllResponse> GetIndexAll(HomeIndexRequest request)
        {
            HomeIndexAllResponse response = new HomeIndexAllResponse();
            response.Data = new HomeModel();
            IndexPage indexPage = await indexPageRepo.GetByMallID(request.MallID, request.PlatForm, request.PageType);
            response.Data.IndexPage = ModelConverter.ConvertObject<IndexPage, IndexPageModel>(indexPage);

            var customHtml = await GetCustomHtmls(indexPage);
            var rowHtml = await GetRowHtmls(indexPage);
            var bottomHtml = await GetBottomMenuHtmls(indexPage);
            response.Data.HtmlList = GetAllItemHtmlList(indexPage, rowHtml, customHtml, bottomHtml);

            return response;
        }

        /// <summary>
        /// 获取所有组件的Html
        /// </summary>
        /// <param name="page"></param>
        /// <param name="itemHtmlList"></param>
        /// <param name="cusHtmlDic"></param>
        /// <returns></returns>
        private List<string> GetAllItemHtmlList(IndexPage page, List<Entity.PageBuild.RowHtml> rowHtmlList, Dictionary<long, string> cusHtmlDic, List<string> bottomHtmlList)
        {
            var index = 0;
            var allHtmlList = new List<string>();
            if (page.PageItemList != null && page.PageItemList.Count > 0)
            {
                foreach (var pageItem in page.PageItemList)
                {
                    if (pageItem.PageAsse == PageAsse.Custom)
                    {
                        if (cusHtmlDic.ContainsKey(pageItem.PageAsseID))
                        {
                            allHtmlList.Add(cusHtmlDic[pageItem.PageAsseID]);
                        }
                    }
                    else
                    {
                        Entity.PageBuild.RowHtml rowHtml = rowHtmlList.FirstOrDefault(x => x.PageAsse == pageItem.PageAsse && x.PageAsseID == pageItem.PageAsseID);
                        if (rowHtml != null && !string.IsNullOrWhiteSpace(rowHtml.HtmlCode))
                        {
                            allHtmlList.Add(rowHtml.HtmlCode);
                        }
                    }
                }
            }

            if (bottomHtmlList != null && bottomHtmlList.Count > 0)
            {
                foreach (var bottom in bottomHtmlList)
                {
                    if (!string.IsNullOrWhiteSpace(bottom))
                    {
                        allHtmlList.Add(bottom);
                    }
                }
            }

            return allHtmlList;
        }

        /// <summary>
        /// 自定义组件 Html
        /// </summary>
        /// <param name="page"></param>
        /// <returns></returns>
        private async Task<Dictionary<long, string>> GetCustomHtmls(IndexPage page)
        {
            var idList = page.PageItemList.Where(t => t.PageAsse == PageAsse.Custom).Select(t => t.PageAsseID).ToList();
            var htmlList = await customPageItemRepo.GetListAsync(t => t.MallID == page.MallID && (t.UsedForType == 0 || t.UsedForType == (int)page.PageType) && idList.Contains(t.ID) && t.Status != Status.Deleted);
            var htmlDic = htmlList.ToDictionary(k => k.ID, v => v.Css + v.Html + v.Js);
            return htmlDic;
        }

        /// <summary>
        /// 根据mid 、平台ID（阿里、非阿里）、页面类型（首页、个人中心）查找 rowList
        /// </summary>
        /// <param name="page"></param>
        /// <returns></returns>
        private async Task<List<Entity.PageBuild.RowHtml>> GetRowHtmls(IndexPage page)
        {
            var rowList = await rowHtmlRepo.GetListAsync(t => t.MallID == page.MallID && t.PlatForm == page.PlatForm && t.PageType == page.PageType && t.Status != Status.Deleted);
            return rowList;
        }

        ///// <summary>
        ///// 除了自定义组件的其他 Html
        ///// </summary> 
        ///// <param name="page"></param>
        ///// <returns></returns>
        //private async Task<Dictionary<long, string>> GetRowHtmlsExceptBottomMenu(IndexPage page)
        //{
        //    var idList = page.PageItemList.Where(t => t.PageAsse != PageAsse.Custom && t.PageAsse != PageAsse.BottomMenu).Select(t => t.PageAsseID).ToList();
        //    var rowList = await rowHtmlRepo.GetListAsync(t => t.MallID == page.MallID && t.PlatForm==page.PlatForm && t.PageType == page.PageType && idList.Contains(t.PageAsseID) && t.Status != Status.Deleted);
        //    var htmlDic = rowList.ToDictionary(k => k.PageAsseID, x => x.HtmlCode);
        //    return htmlDic;
        //}

        /// <summary>
        /// 获取底部菜单的Html
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        //private async Task<List<string>> GetBottomMenuHtmls(long mallID, PlatForm platForm = PlatForm.WeiXin, PageType pt = PageType.IndexPage)
        private async Task<List<string>> GetBottomMenuHtmls(IndexPage page)
        {
            if (page.BottomMenu == null) {
                return new List<string>();
            }
            //var idList = page.PageItemList.Where(t => t.PageAsse == PageAsse.Custom).Select(t => t.PageAsseID).ToList();
            var rowList = await rowHtmlRepo.GetListAsync(t => t.MallID == page.MallID && t.PlatForm == page.PlatForm && t.PageType == page.PageType && t.PageAsse == PageAsse.BottomMenu && page.BottomMenu.PageAsseID == t.PageAsseID && t.Status == Status.Normal);
            var htmlList = rowList.Select(x => x.HtmlCode).ToList();
            return htmlList;
        }
    }
}