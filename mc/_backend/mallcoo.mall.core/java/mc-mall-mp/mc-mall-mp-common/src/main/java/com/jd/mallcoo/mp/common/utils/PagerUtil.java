package com.jd.mallcoo.mp.common.utils;

/**
 * 分页工具类（前后端分离版本）
 * Converted from C# Pager.cs
 * @author mallcoo
 */
public class PagerUtil {

    /**
     * 获取分页HTML（带基础URL）
     * @param baseUrl 基础URL
     * @param queryString 查询参数字符串（不含?）
     * @param pageIndex 当前页码
     * @param pageSize 每页记录数
     * @param recordCount 总记录数
     * @return 分页HTML字符串
     */
    public static String getJumper(String baseUrl, String queryString, int pageIndex, int pageSize, int recordCount) {
        return getJumper(baseUrl, queryString, pageIndex, pageSize, recordCount, "Pager_Normal");
    }

    /**
     * 获取分页HTML（带基础URL和样式）
     * @param baseUrl 基础URL
     * @param queryString 查询参数字符串（不含?）
     * @param pageIndex 当前页码
     * @param pageSize 每页记录数
     * @param recordCount 总记录数
     * @param className 样式类名
     * @return 分页HTML字符串
     */
    public static String getJumper(String baseUrl, String queryString, int pageIndex, int pageSize, int recordCount, String className) {
        int pageCount = computePageCount(recordCount, pageSize);

        if (pageCount == -1 || recordCount == -1) {
            return "请您先设置好相关数据。";
        }
        if (recordCount <= 0) {
            return "";
        }
        if (pageCount <= 1) {
            return "";
        }

        StringBuilder printer = new StringBuilder("<div class=\"" + className + "\">");
        int iFirst = pageIndex - 5;
        int iLast = pageIndex + 5;
        if (iFirst < 1) {
            iFirst = 1;
        }
        if (pageIndex < 7) {
            iLast = 10;
        }
        if (iLast > pageCount) {
            iLast = pageCount;
        }

        String url = buildUrl(baseUrl, queryString);

        if (pageIndex > 1) {
            printer.append("<a href=\"").append(url).append("pn=1\"><<</a>")
                   .append("<a href=\"").append(url).append("pn=").append(pageIndex - 1).append("\"><</a>");
        }

        for (int i = iFirst; i <= iLast; i++) {
            if (i == pageIndex) {
                printer.append("<span class=\"current\">").append(pageIndex).append("</span>");
            } else {
                printer.append("<a href=\"").append(url).append("pn=").append(i).append("\">").append(i).append("</a>");
            }
        }

        if (pageIndex < pageCount) {
            printer.append("<a href=\"").append(url).append("pn=").append(pageIndex + 1).append("\">></a>")
                   .append("<a href=\"").append(url).append("pn=").append(pageCount).append("\">>></a>");
        }

        printer.append("</div>");
        return printer.toString();
    }

    /**
     * 获取分页HTML（ul/li结构样式，带基础URL）
     * @param baseUrl 基础URL
     * @param queryString 查询参数字符串（不含?）
     * @param pageIndex 当前页码
     * @param pageSize 每页记录数
     * @param recordCount 总记录数
     * @return 分页HTML字符串
     */
    public static String getJumperWithUl(String baseUrl, String queryString, int pageIndex, int pageSize, int recordCount) {
        return getJumperWithUl(baseUrl, queryString, pageIndex, pageSize, recordCount, "pagination");
    }

    /**
     * 获取分页HTML（ul/li结构样式，带基础URL和样式）
     * @param baseUrl 基础URL
     * @param queryString 查询参数字符串（不含?）
     * @param pageIndex 当前页码
     * @param pageSize 每页记录数
     * @param recordCount 总记录数
     * @param className 样式类名
     * @return 分页HTML字符串
     */
    public static String getJumperWithUl(String baseUrl, String queryString, int pageIndex, int pageSize, int recordCount, String className) {
        int pageCount = computePageCount(recordCount, pageSize);

        if (pageCount == -1 || recordCount == -1) {
            return "请您先设置好相关数据。";
        }
        if (recordCount <= 0) {
            return "";
        }

        StringBuilder printer = new StringBuilder();
        int iFirst = pageIndex - 2;
        int iLast = pageIndex + 2;
        if (iFirst < 1) {
            iFirst = 1;
        }
        if (pageIndex < 3) {
            iLast = 5;
        }
        if (iLast > pageCount) {
            iLast = pageCount;
        }

        printer.append("<div><ul class=\"").append(className).append(" fl\">");

        boolean isFirst = pageIndex <= 1;
        boolean isLast = pageIndex >= pageCount;

        String url = buildUrl(baseUrl, queryString);

        String firstLiClass = isFirst ? "class=\"disabled\" " : "";
        String firstAHref = isFirst ? "" : String.format("title=\"转到首页\" href=\"%spn=1\"", url);
        printer.append("<li ").append(firstLiClass).append("><a ").append(firstAHref).append(">首页</a></li>");

        String prevLiClass = isFirst ? "class=\"disabled\" " : "";
        String prevAHref = isFirst ? "" : String.format("title=\"转到上一页\" href=\"%spn=%d\"", url, pageIndex - 1);
        printer.append("<li ").append(prevLiClass).append("><a ").append(prevAHref).append(">« </a></li>");

        for (int i = iFirst; i <= iLast; i++) {
            if (i == pageIndex) {
                printer.append(String.format("<li class=\"active\" title=\"第%d页\"><a href=\"####\">%d</a></li>", i, i));
            } else {
                printer.append(String.format("<li><a title=\"转到第%d页\" href=\"%spn=%d\">%d</a></li>", i, url, i, i));
            }
        }

        String nextLiClass = isLast ? "class=\"disabled\" " : "";
        String nextAHref = isLast ? "" : String.format("title=\"转到下一页\" href=\"%spn=%d\"", url, pageIndex + 1);
        printer.append("<li ").append(nextLiClass).append("><a ").append(nextAHref).append(">»</a></li>");

        String lastLiClass = isLast ? "class=\"disabled\" " : "";
        String lastAHref = isLast ? "" : String.format("title=\"转到尾页\" href=\"%spn=%d\"", url, pageCount);
        printer.append("<li ").append(lastLiClass).append("><a ").append(lastAHref).append(">尾页</a></li>");

        printer.append("</ul></div>");
        printer.append(String.format("<span class=\"record-count\">共%d条数据</span>", recordCount));

        return printer.toString();
    }

    /**
     * 获取Ajax分页HTML
     * @param pageIndex 当前页码
     * @param pageSize 每页记录数
     * @param recordCount 总记录数
     * @param ajaxProviderFormat Ajax调用格式字符串，如 "loadData(%d)"
     * @return 分页HTML字符串
     */
    public static String getJumperForAjax(int pageIndex, int pageSize, int recordCount, String ajaxProviderFormat) {
        return getJumperForAjax(pageIndex, pageSize, recordCount, ajaxProviderFormat, "pagination");
    }

    /**
     * 获取Ajax分页HTML
     * @param pageIndex 当前页码
     * @param pageSize 每页记录数
     * @param recordCount 总记录数
     * @param ajaxProviderFormat Ajax调用格式字符串，如 "loadData(%d)"
     * @param className 样式类名
     * @return 分页HTML字符串
     */
    public static String getJumperForAjax(int pageIndex, int pageSize, int recordCount, String ajaxProviderFormat, String className) {
        return getJumperForAjax(pageIndex, pageSize, recordCount, ajaxProviderFormat, className, "");
    }

    /**
     * 获取Ajax分页HTML
     * @param pageIndex 当前页码
     * @param pageSize 每页记录数
     * @param recordCount 总记录数
     * @param ajaxProviderFormat Ajax调用格式字符串，如 "loadData(%d)"
     * @param className 样式类名
     * @param code 附加代码
     * @return 分页HTML字符串
     */
    public static String getJumperForAjax(int pageIndex, int pageSize, int recordCount, String ajaxProviderFormat, String className, String code) {
        int pageCount = computePageCount(recordCount, pageSize);

        if (pageCount == -1 || recordCount == -1) {
            return "请您先设置好相关数据。";
        }
        if (recordCount <= 0) {
            return "";
        }

        StringBuilder printer = new StringBuilder();
        int iFirst = pageIndex - 5;
        int iLast = pageIndex + 5;
        if (iFirst < 1) {
            iFirst = 1;
        }
        if (pageIndex < 7) {
            iLast = 10;
        }
        if (iLast > pageCount) {
            iLast = pageCount;
        }

        printer.append("<div><ul class=\"").append(className).append(" fl\">");

        boolean isFirst = pageIndex <= 1;
        boolean isLast = pageIndex >= pageCount;

        String firstOnClick = String.format(ajaxProviderFormat, 1);
        String firstLiClass = isFirst ? "class=\"disabled\" " : "";
        String firstAHref = isFirst ? "" : String.format("title=\"转到首页\" href=\"javascript:void(0);\" onclick=\"%s\"", firstOnClick);
        printer.append("<li ").append(firstLiClass).append("><a ").append(firstAHref).append(">首页</a></li>");

        String prevOnClick = String.format(ajaxProviderFormat, pageIndex - 1);
        String prevLiClass = isFirst ? "class=\"disabled\" " : "";
        String prevAHref = isFirst ? "" : String.format("title=\"转到上一页\" href=\"javascript:void(0);\" onclick=\"%s\"", prevOnClick);
        printer.append("<li ").append(prevLiClass).append("><a ").append(prevAHref).append(">« </a></li>");

        for (int i = iFirst; i <= iLast; i++) {
            if (i == pageIndex) {
                printer.append(String.format("<li class=\"active\" title=\"第%d页\"><a href=\"####\">%d</a></li>", i, i));
            } else {
                String onClick = String.format(ajaxProviderFormat, i);
                printer.append(String.format("<li><a title=\"转到第%d页\" href=\"javascript:void(0);\" onclick=\"%s\">%d</a></li>", i, onClick, i));
            }
        }

        String nextOnClick = String.format(ajaxProviderFormat, pageIndex + 1);
        String nextLiClass = isLast ? "class=\"disabled\" " : "";
        String nextAHref = isLast ? "" : String.format("title=\"转到下一页\" href=\"javascript:void(0);\" onclick=\"%s\"", nextOnClick);
        printer.append("<li ").append(nextLiClass).append("><a ").append(nextAHref).append(">»</a></li>");

        String lastOnClick = String.format(ajaxProviderFormat, pageCount);
        String lastLiClass = isLast ? "class=\"disabled\" " : "";
        String lastAHref = isLast ? "" : String.format("title=\"转到尾页\" href=\"javascript:void(0);\" onclick=\"%s\"", lastOnClick);
        printer.append("<li ").append(lastLiClass).append("><a ").append(lastAHref).append(">尾页</a></li>");

        printer.append("</ul></div>");
        printer.append(String.format("<span class=\"record-count\">共%d条数据, 共%d页</span>", recordCount, pageCount));

        return printer.toString();
    }

    /**
     * 获取简单分页HTML（用于特定场景）
     * @param pageIndex 当前页码
     * @param pageSize 每页记录数
     * @param recordCount 总记录数
     * @param houseId 房屋ID
     * @return 分页HTML字符串
     */
    public static String getPagerHtml(int pageIndex, int pageSize, int recordCount, int houseId) {
        int pageCount = computePageCount(recordCount, pageSize);

        if (pageCount < 2) {
            return "";
        }

        StringBuilder pagerHtml = new StringBuilder();
        int pageNumFrom = (pageIndex / 5) * 5;

        if (pageIndex >= pageCount || pageIndex < 0) {
            return "";
        }

        if (pageNumFrom == 0) {
            pagerHtml.append("<a href=\"javascript:void(0);\" class=\"pre\" title=\"上一页\"></a>");
        } else {
            pagerHtml.append(String.format("<a href=\"/Office/House/?id=%d&pid=%d\" class=\"pre\" title=\"上一页\"></a>", houseId, pageNumFrom - 1));
        }

        for (int i = pageNumFrom; i < pageNumFrom + 5; i++) {
            if (pageIndex == i) {
                pagerHtml.append(String.format("<span class=\"item\">%d</span>", i + 1));
            } else {
                if (i < pageCount) {
                    pagerHtml.append(String.format("<a class=\"item\" title=\"%d\" href=\"/Office/House/?id=%d&pid=%d\">%d</a>", houseId, houseId, i, i + 1));
                }
            }
        }

        if (pageIndex + 1 == pageCount) {
            pagerHtml.append("<a href=\"javascript:void(0);\" class=\"next\" title=\"没有了\"></a>");
        } else if (pageCount - (pageNumFrom + 1) > 5) {
            pagerHtml.append(String.format("<a href=\"/Office/House/?id=%d&pid=%d\" class=\"next\" title=\"下一页\"></a>", houseId, pageNumFrom + 5));
        } else if (pageCount - (pageNumFrom + 1) <= 5) {
            pagerHtml.append(String.format("<a href=\"/Office/House/?id=%d&pid=%d\" class=\"next\" title=\"下一页\"></a>", houseId, pageNumFrom));
        }

        return pagerHtml.toString();
    }

    /**
     * 计算总页数
     * @param recordCount 总记录数
     * @param pageSize 每页记录数
     * @return 总页数
     */
    public static int computePageCount(int recordCount, int pageSize) {
        if (recordCount <= 0 || pageSize <= 0) {
            return 0;
        }
        int pageCount = recordCount / pageSize;
        if (pageCount * pageSize < recordCount) {
            pageCount++;
        }
        return pageCount;
    }

    /**
     * 校验并修正页码
     * @param pageIndex 页码
     * @param pageCount 总页数
     * @return 修正后的页码
     */
    public static int validatePageIndex(int pageIndex, int pageCount) {
        if (pageIndex < 1) {
            return 1;
        } else if (pageIndex > pageCount) {
            return pageCount;
        }
        return pageIndex;
    }

    /**
     * 构建完整URL
     */
    private static String buildUrl(String baseUrl, String queryString) {
        if (baseUrl == null) {
            baseUrl = "";
        }
        if (queryString == null || queryString.isEmpty()) {
            return baseUrl + "?";
        }
        String separator = baseUrl.contains("?") ? "&" : "?";
        return baseUrl + separator + queryString;
    }
}