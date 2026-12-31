using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web;

namespace Mc.Settlement.MP.WebSite.Util
{
    public class PageHelper
    {
        public int PageSize { get; set; }
        public int PageIndex { get; set; }
        public int RecordCount { get; set; }
        public int PageCount = -1;
        public string UidPrefix = string.Empty;
        /// <summary>
        /// 根据ajax参数方法等输出pager代码
        /// </summary>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <param name="recordCount"></param>
        /// <param name="ajaxProviderFormat"></param>
        /// <returns></returns>
        public string GetJumperForAjax(int pageIndex, int pageSize, int recordCount, string ajaxProviderFormat, string className = "pagination", string code = "", string recharge = "", string cash = "")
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
            printer.AppendFormat("<li {0}><a {1}>首页</a></li>", isFirst ? "class=\"disabled\" " : "", isFirst ? "" : string.Format("title=\"转到首页\" href=\"javascript:void(0);\" onclick=\"{0}\"", string.Format(ajaxProviderFormat, 1)));
            printer.AppendFormat("<li {0}><a {1}>« </a></li>", isFirst ? "class=\"disabled\" " : "", isFirst ? "" : string.Format("title=\"转到上一页\" href=\"javascript:void(0);\" onclick=\"{0}\"", string.Format(ajaxProviderFormat, PageIndex - 1)));

            for (int i = iFirst; i <= iLast; i++)
            {
                if (i == PageIndex)
                {
                    printer.AppendFormat("<li class=\"active\" title=\"第{0}页\"><a href=\"javascript:void(0);\">{0}</a></li>", i);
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
            if (string.IsNullOrWhiteSpace(recharge) || string.IsNullOrWhiteSpace(cash))
            {
                printer.AppendFormat("<span class=\"record-count\">共{0}条数据, 共{1}页  </span> ", RecordCount, PageCount);
            }
            else
            {
                printer.AppendFormat("<span class=\"record-count\">共{0}条数据, 共{1}页 合计充值:{2}元 合计提现:{3}元 </span> ", RecordCount, PageCount, recharge, cash);
            }
            //printer.AppendFormat("<div class=\"Sum\">共{0}条数据,每页显示{1}条,共{2}页</div>", RecordCount, PageSize, PageCount);

            return printer.ToString();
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
    }
}