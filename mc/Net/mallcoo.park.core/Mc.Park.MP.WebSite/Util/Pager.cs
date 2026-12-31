using Mc.Park.Entity;
using Mc.Park.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web;

namespace Mc.Park.MP.WebSite.Util
{
    /// <summary>
    /// Modified by G. 2012/8/20
    /// </summary>
    public class Pager
    {
        private const string URLSPLIT = "_";

        public Pager()
        {
            GetPageNumber();
        }
        public Pager(int pgSize, int rdCount)
        {
            GetJumper(pgSize, rdCount);
        }
        public Pager(int pgNumber, int pgSize, int rdCount)
        {
            GetJumper(pgNumber, pgSize, rdCount);
        }


        public int PageSize { get; set; }
        public int PageIndex { get; set; }
        public int RecordCount { get; set; }
        public long RecordCountL { get; set; }
        public int PageCount = -1;
        public string UidPrefix = string.Empty;

        public string GetJumper()
        {
            if (PageCount == -1 || RecordCount == -1) { return "请您先设置好相关数据。"; }
            if (RecordCount <= 0)
            {
                return string.Empty;
            }
            if (PageCount <= 1)
            {
                ComputePageNumber();
                if (PageCount <= 1)
                {
                    return string.Empty;
                }

            }
            var httpContent = RepositoryContainer.Resolve<IHttpContextAccessor>().HttpContext;
            string url = httpContent.Request.Path;
            StringBuilder printer = new StringBuilder("<div class=\"Pager_Normal\">");
            int iFirst = PageIndex - 5;
            int iLast = PageIndex + 5;
            if (iFirst < 1) { iFirst = 1; }
            if (PageIndex < 7) { iLast = 10; }
            if (iLast > PageCount) { iLast = PageCount; }

            url += "?";
            string _flag = "";
            foreach (var  _str in httpContent.Request.Query)
            {
                if (_str.Key == "pn") { continue; }
                url += _flag + _str + "=" +_str.Value;
                if (_flag == "") { _flag = "&"; }
            }

            url += _flag;

            if (PageIndex > 1)
            {
                printer.Append("<a href=\"" + url + "pn=1\">&lt;&lt;</a><a href=\"" + url + "pn=" + (PageIndex - 1).ToString() + "\">&lt;</a>");
            }

            for (int i = iFirst; i <= iLast; i++)
            {
                if (i == PageIndex) { printer.Append("<span class=\"current\">" + PageIndex.ToString() + "</span>"); }
                else printer.Append("<a href=\"" + url + "pn=" + i.ToString() + "\">" + i.ToString() + "</a>");
            }

            if (PageIndex < PageCount)
            {
                printer.Append("<a href=\"" + url + "pn=" + (PageIndex + 1).ToString() + "\">&gt;</a><a href=\"" + url + "pn=" + PageCount.ToString() + "\">&gt;&gt;</a>");
            }



            printer.Append("</div>");
            return printer.ToString();
        }


        /// <summary>
        /// 根据ajax参数方法等输出pager代码
        /// </summary>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <param name="recordCount"></param>
        /// <param name="ajaxProviderFormat"></param>
        /// <returns></returns>
        public string GetJumperForAjax(int pageIndex, int pageSize, int recordCount, string ajaxProviderFormat, string className = "pagination", string code = "")
        {
            PageIndex = pageIndex;
            PageSize = pageSize;
            RecordCount = recordCount;
            ComputePageNumber();

            if (PageCount == -1 || RecordCount == -1) { return "请您先设置好相关数据。"; }
            if (RecordCount <= 0)
            {
                return string.Empty;
            }

            StringBuilder printer = new StringBuilder();
            int iFirst = PageIndex - 5;
            int iLast = PageIndex + 5;
            if (iFirst < 1) { iFirst = 1; }
            if (PageIndex < 7) { iLast = 10; }
            if (iLast > PageCount) { iLast = PageCount; }
            printer.AppendFormat("<div><ul class=\"{0} fl\">", className);

            bool isFirst = PageIndex <= 1;
            bool isLast = PageIndex >= PageCount;
            printer.AppendFormat("<li {0}><a {1}>首页</a></li>", isFirst ? "class=\"disabled\" ":"", isFirst ? "" : string.Format("title=\"转到首页\" href=\"javascript:void(0);\" onclick=\"{0}\"", string.Format(ajaxProviderFormat, 1)));
            printer.AppendFormat("<li {0}><a {1}>« </a></li>",isFirst ? "class=\"disabled\" ":"",isFirst ? "" : string.Format("title=\"转到上一页\" href=\"javascript:void(0);\" onclick=\"{0}\"", string.Format(ajaxProviderFormat, PageIndex - 1)));

            for (int i = iFirst; i <= iLast; i++)
            {
                if (i == PageIndex)
                {
                    printer.AppendFormat("<li class=\"active\" title=\"第{0}页\"><a href=\"####\">{0}</a></li>", i);
                }
                else
                {
                    printer.AppendFormat("<li><a title=\"转到第{0}页\" href=\"javascript:void(0);\" onclick=\"{1}\">{0}</a></li>", i, string.Format(ajaxProviderFormat, i));
                }
            }
            printer.AppendFormat("<li {0}><a {1}>»</a></li>", isLast ? "class=\"disabled\" " : "", isLast ? "" : string.Format("title=\"转到下一页\" href=\"javascript:void(0);\" onclick=\"{0}\"", string.Format(ajaxProviderFormat, PageIndex + 1)));
            printer.AppendFormat("<li {0}><a {1}>尾页</a></li>", isLast ? "class=\"disabled\" " : "", isLast ? "" : string.Format("title=\"转到尾页\" href=\"javascript:void(0);\" onclick=\"{0}\"", string.Format(ajaxProviderFormat, PageCount)));            
            //<span class=\"goto\">到第<input type=\"text\" value=\"{1}\" size=\"3\" id=\"txtGoPage" + code + "\" />页</span><a href=\"javascript:void(0);\" title=\"跳转页面\" onclick=\"{2}\">GO</a>", RecordCount, pageIndex, string.Format(ajaxProviderFormat, "0"));
            printer.Append("</ul>");
            
            printer.Append("</div>");
            printer.AppendFormat("<span class=\"record-count\">共{0}条数据, 共{1}页</span>", RecordCount, PageCount);
            //printer.AppendFormat("<div class=\"Sum\">共{0}条数据,每页显示{1}条,共{2}页</div>", RecordCount, PageSize, PageCount);

            return printer.ToString();
        }

        /// <summary>
        /// 输出页码
        /// </summary>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <param name="recordCount"></param>
        /// <param name="houseID"></param>
        /// <returns></returns>
        public string GetPagerHtml(int pageIndex, int pageSize, int recordCount, int houseID)
        {

            PageIndex = pageIndex;
            PageSize = pageSize;
            RecordCount = recordCount;
            ComputePageNumber();
            if (PageCount < 2)
                return string.Empty;
            //pageCount 从零开始 
            StringBuilder pagerHtml = new StringBuilder();

            //页码开始  显示5个页码 只能是 0 5 10 15……
            int pageNumFrom = (pageIndex / 5) * 5;


            if (pageIndex >= PageCount || pageIndex < 0)
            {
                return string.Empty;
            }

            if (pageNumFrom == 0)
            {
                pagerHtml.Append("<a href=\"javascript:void(0);\" class=\"pre\" title=\"上一页\"></a>");
               // pagerHtml.AppendFormat("<a>{0}</a><br/>", 0);
            }
            else
            {
                pagerHtml.AppendFormat("<a href=\"/Office/House/?id={0}&pid={1}\" class=\"pre\" title=\"上一页\"></a>", houseID, pageNumFrom - 1);
                //pagerHtml.AppendFormat("<a>{0}</a><br/>", pageNumFrom - 1);
            }

            for (int i = pageNumFrom; i < pageNumFrom + 5; i++)
            {
                if (pageIndex == i)
                {
                    pagerHtml.AppendFormat("<span class=\"item\">{1}</span>", i,i+1);
                   // pagerHtml.AppendFormat("<span>{0}</span>", i);
                }
                else
                {
                    if (i < PageCount)
                        pagerHtml.AppendFormat("<a class=\"item\" title=\"{0}\" href=\"/Office/House/?id={0}&pid={1}\">{2}</a>", houseID, i,i+1);
                        //pagerHtml.AppendFormat("<a>{0}</a>", i);
                }
            }
            if (pageIndex + 1 == PageCount)//最后一页
            {
                pagerHtml.Append("<a href=\"javascript:void(0);\" class=\"next\" title=\"没有了\"></a>");
               // pagerHtml.AppendFormat("<a>{0}</a>", pageIndex);
            }
            else if (PageCount - (pageNumFrom + 1) > 5)
            {
                pagerHtml.AppendFormat("<a href=\"/Office/House/?id={0}&pid={1}\" class=\"next\" title=\"下一页\"></a>", houseID, pageNumFrom + 5);
            }
            else if (PageCount - (pageNumFrom + 1) <= 5)
            {
                pagerHtml.AppendFormat("<a href=\"/Office/House/?id={0}&pid={1}\" class=\"next\" title=\"下一页\"></a>", houseID, pageNumFrom);
                // pagerHtml.AppendFormat("<a>{0}</a>", pageNumFrom + 5);
            }

            return pagerHtml.ToString();
        }

        public string GetJumper(int pgNumber, int pgSize, int rdCount)
        {
            PageIndex = pgNumber;
            PageSize = pgSize;
            RecordCount = rdCount;
            return GetJumper();
        }

        public string GetJumper(int pgSize, int rdCount)
        {
            GetPageNumber();
            PageSize = pgSize;
            RecordCount = rdCount;
            return GetJumper();
        }
        private void GetPageNumber()
        {
            var httpContent = RepositoryContainer.Resolve<IHttpContextAccessor>().HttpContext;
            int pn = 0;
            int.TryParse(httpContent.Request.Query["pn"], out pn);
            if (pn > 0) { PageIndex = pn; }
            else PageIndex = 1;
        }

        private void ComputePageNumber()
        {
            if (RecordCount <= 0 || PageSize <= 0)
            {
                PageCount = 0;
                return;
            }
            PageCount = RecordCount / PageSize;
            if (PageCount * PageSize < RecordCount) PageCount++;
            if (PageIndex < 1) { PageIndex = 1; }
            else if (PageIndex > PageCount) { PageIndex = PageCount; }
        }

        private void ComputePageNumberL()
        {
            if (RecordCountL <= 0 || PageSize <= 0)
            {
                PageCount = 0;
                return;
            }
            PageCount = Convert.ToInt32(RecordCountL / PageSize);
            if (PageCount * PageSize < RecordCountL) PageCount++;
            if (PageIndex < 1) { PageIndex = 1; }
            else if (PageIndex > PageCount) { PageIndex = PageCount; }
        }

        /// <summary>
        /// 根据ajax参数方法等输出pager代码 - 大数据使用
        /// update by gelian 2022/1/6
        /// </summary>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <param name="recordCount"></param>
        /// <param name="prevPageID"></param>
        /// <param name="nextPageID"></param>
        /// <param name="ajaxProviderFormat"></param>
        /// <returns></returns>
        public string GetJumperForAjaxNoNumber(int pageIndex, int pageSize, long recordCount
            , string prevPageID, string nextPageID, string ajaxProviderFormat)
        {
            PageIndex = pageIndex;
            PageSize = pageSize;
            RecordCountL = recordCount;
            ComputePageNumberL();

            if (PageCount == -1 || RecordCountL == -1) { return "请您先设置好相关数据。"; }
            if (RecordCountL <= 0)
            {
                return string.Empty;
            }

            StringBuilder printer = new StringBuilder();

            printer.AppendFormat("<div><ul class=\"pagination fl\">");

            bool isFirst = PageIndex <= 1;
            bool isLast = PageIndex >= PageCount;
            printer.AppendFormat("<li {0}><a {1}>首页</a></li>", GetClassDisabled(isFirst), GetClick(isFirst, "转到首页", ajaxProviderFormat, 1, "0", PageType.HomePage));
            printer.AppendFormat("<li {0}><a {1}>上一页</a></li>", GetClassDisabled(isFirst), GetClick(isFirst, "转到上一页", ajaxProviderFormat, pageIndex - 1, prevPageID, PageType.PrevPage));
            printer.AppendFormat("<li {0}><a {1}>下一页</a></li>", GetClassDisabled(isLast), GetClick(isLast, "转到下一页", ajaxProviderFormat, pageIndex + 1, nextPageID, PageType.NextPage));
            printer.AppendFormat("<li {0}><a {1}>尾页</a></li>", GetClassDisabled(isLast), GetClick(isLast, "转到尾页", ajaxProviderFormat, PageCount, "0", PageType.EndPage));
            printer.Append("</ul>");

            printer.Append("</div>");
            printer.AppendFormat("<span class=\"new-record-count\">共{0}条数据, 共{1}页</span>", RecordCountL, PageCount);

            //拼接每页条数选择
            AppendPageSizeSelect(printer, ajaxProviderFormat);

            return printer.ToString();
        }

        /// <summary>
        /// 拼接每页条数选择
        /// </summary>
        /// <param name="printer"></param>
        /// <param name="ajaxProviderFormat"></param>
        private void AppendPageSizeSelect(StringBuilder printer, string ajaxProviderFormat)
        {
            printer.Append("<span class='page-select' style='width:display:inline-block;112px; margin-top:10px; margin-left:15px;float:left;'>");
            printer.AppendFormat("<select class='form-control' id='pageSize_wrap' name='select-page-size' onchange='{0}'>", GetAjaxProvider(ajaxProviderFormat, 1, "0", PageType.HomePage));
            printer.AppendFormat("<option value='10' {0}>10条/每页</option>", GetPageSizeSelect(10));
            printer.AppendFormat("<option value='20' {0}>20条/每页</option>", GetPageSizeSelect(20));
            printer.AppendFormat("<option value='30' {0}>30条/每页</option>", GetPageSizeSelect(30));
            printer.AppendFormat("<option value='40' {0}>40条/每页</option>", GetPageSizeSelect(40));
            printer.AppendFormat("<option value='50' {0}>50条/每页</option>", GetPageSizeSelect(50));
            printer.Append("</select>");
            printer.Append("</span>");
        }

        /// <summary>
        /// 组装ajax分页方法
        /// </summary>
        /// <param name="ajaxProviderFormat"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageID"></param>
        /// <param name="pageType"></param>
        /// <returns></returns>
        private string GetAjaxProvider(string ajaxProviderFormat, int pageIndex, string pageID, PageType pageType)
        {
            return string.Format(ajaxProviderFormat, pageIndex, pageID, (int)pageType);
        }

        /// <summary>
        /// 选中对应的每页条数
        /// </summary>
        /// <param name="val"></param>
        /// <returns></returns>
        private string GetPageSizeSelect(int val)
        {
            if (PageSize == val)
            {
                return "selected";
            }

            return "";
        }


        /// <summary>
        /// 获取分页按钮启用禁用
        /// </summary>
        /// <param name="isDisabled"></param>
        /// <returns></returns>
        private string GetClassDisabled(bool isDisabled)
        {
            return isDisabled ? "class=\"disabled\" " : "";
        }

        /// <summary>
        /// 获取分页按钮的点击事件
        /// </summary>
        /// <param name="isNotClick"></param>
        /// <param name="title"></param>
        /// <param name="ajaxProviderFormat"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageID"></param>
        /// <param name="pageType"></param>
        /// <returns></returns>
        private string GetClick(bool isNotClick, string title, string ajaxProviderFormat, int pageIndex, string pageID, PageType pageType)
        {
            if (isNotClick)
            {
                return "";
            }

            return string.Format("title=\"{0}\" href=\"javascript:void(0);\" onclick=\"{1}\"", title, GetAjaxProvider(ajaxProviderFormat, pageIndex, pageID, pageType));
        }

    }
}
