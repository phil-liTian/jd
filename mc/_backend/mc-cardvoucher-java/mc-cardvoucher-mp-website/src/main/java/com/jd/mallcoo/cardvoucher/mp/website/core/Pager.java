package com.jd.mallcoo.cardvoucher.mp.website.core;

import lombok.Data;

import javax.servlet.http.HttpServletRequest;

/**
 * 分页组件
 * 用于生成分页HTML代码
 */
@Data
public class Pager {

    private static final String URL_SPLIT = "_";

    private int pageSize;
    private int pageIndex;
    private long recordCount;
    private int pageCount = -1;
    private String uidPrefix = "";

    public Pager() {
        getPageNumber();
    }

    public Pager(int pgSize, int rdCount) {
        getJumper(pgSize, rdCount);
    }

    public Pager(int pgNumber, int pgSize, int rdCount) {
        getJumper(pgNumber, pgSize, rdCount);
    }

    /**
     * 获取分页跳转HTML（默认样式）
     *
     * @return 分页HTML
     */
    public String getJumper() {
        if (pageCount == -1 || recordCount == -1) {
            return "请您先设置好相关数据。";
        }
        if (recordCount <= 0) {
            return "";
        }
        if (pageCount <= 1) {
            computePageNumber();
            if (pageCount <= 1) {
                return "";
            }
        }

        // 这里简化实现，实际应该从请求中获取URL
        String url = "?";

        StringBuilder printer = new StringBuilder("<div class=\"Pager_Normal\">");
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

        if (pageIndex > 1) {
            printer.append("<a href=\"").append(url).append("pn=1\">&lt;&lt;</a>");
            printer.append("<a href=\"").append(url).append("pn=").append(pageIndex - 1).append("\">&lt;</a>");
        }

        for (int i = iFirst; i <= iLast; i++) {
            if (i == pageIndex) {
                printer.append("<span class=\"current\">").append(pageIndex).append("</span>");
            } else {
                printer.append("<a href=\"").append(url).append("pn=").append(i).append("\">").append(i).append("</a>");
            }
        }

        if (pageIndex < pageCount) {
            printer.append("<a href=\"").append(url).append("pn=").append(pageIndex + 1).append("\">&gt;</a>");
            printer.append("<a href=\"").append(url).append("pn=").append(pageCount).append("\">&gt;&gt;</a>");
        }

        printer.append("</div>");
        return printer.toString();
    }

    /**
     * 根据参数输出pager代码
     *
     * @param pageIndex 当前页码
     * @param pageSize  每页大小
     * @param recordCount 总记录数
     * @param className CSS类名
     * @return 分页HTML
     */
    public String getJumper(int pageIndex, int pageSize, int recordCount, String className) {
        this.pageIndex = pageIndex;
        this.pageSize = pageSize;
        this.recordCount = recordCount;
        computePageNumber();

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

        printer.append(String.format("<div><ul class=\"%s fl\">", className));

        boolean isFirst = pageIndex <= 1;
        boolean isLast = pageIndex >= pageCount;

        // 首页
        printer.append(String.format("<li %s><a %s>首页</a></li>",
                isFirst ? "class=\"disabled\" " : "",
                isFirst ? "" : String.format("title=\"转到首页\" href=\"%spn=1\"", "?")));

        // 上一页
        printer.append(String.format("<li %s><a %s>« </a></li>",
                isFirst ? "class=\"disabled\" " : "",
                isFirst ? "" : String.format("title=\"转到上一页\" href=\"%spn=%s\"", "?", pageIndex - 1)));

        for (int i = iFirst; i <= iLast; i++) {
            if (i == pageIndex) {
                printer.append(String.format("<li class=\"active\" title=\"第%s页\"><a href=\"####\">%s</a></li>", i, i));
            } else {
                printer.append(String.format("<li><a title=\"转到第%s页\" href=\"%spn=%s\">%s</a></li>",
                        i, "?", i, i));
            }
        }

        // 下一页
        printer.append(String.format("<li %s><a %s>»</a></li>",
                isLast ? "class=\"disabled\" " : "",
                isLast ? "" : String.format("title=\"转到下一页\" href=\"%spn=%s\"", "?", pageIndex + 1)));

        // 尾页
        printer.append(String.format("<li %s><a %s>尾页</a></li>",
                isLast ? "class=\"disabled\" " : "",
                isLast ? "" : String.format("title=\"转到尾页\" href=\"%spn=%s\"", "?", pageCount)));

        printer.append("</ul>");
        printer.append("</div>");
        printer.append(String.format("<span class=\"record-count\">共%s条数据</span>", recordCount));

        return printer.toString();
    }

    /**
     * 根据ajax参数输出pager代码
     *
     * @param pageIndex          当前页码
     * @param pageSize           每页大小
     * @param recordCount        总记录数
     * @param ajaxProviderFormat AJAX方法格式
     * @param className          CSS类名
     * @return 分页HTML
     */
    public String getJumperForAjax(int pageIndex, int pageSize, long recordCount, 
                                    String ajaxProviderFormat, String className) {
        this.pageIndex = pageIndex;
        this.pageSize = pageSize;
        this.recordCount = recordCount;
        computePageNumber();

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

        printer.append(String.format("<div><ul class=\"%s fl\">", className));

        boolean isFirst = pageIndex <= 1;
        boolean isLast = pageIndex >= pageCount;

        // 首页
        printer.append(String.format("<li %s><a %s>首页</a></li>",
                isFirst ? "class=\"disabled\" " : "",
                isFirst ? "" : String.format("title=\"转到首页\" href=\"javascript:void(0);\" onclick=\"%s\"",
                        String.format(ajaxProviderFormat, 1))));

        // 上一页
        printer.append(String.format("<li %s><a %s>« </a></li>",
                isFirst ? "class=\"disabled\" " : "",
                isFirst ? "" : String.format("title=\"转到上一页\" href=\"javascript:void(0);\" onclick=\"%s\"",
                        String.format(ajaxProviderFormat, pageIndex - 1))));

        for (int i = iFirst; i <= iLast; i++) {
            if (i == pageIndex) {
                printer.append(String.format("<li class=\"active\" title=\"第%s页\"><a href=\"####\">%s</a></li>", i, i));
            } else {
                printer.append(String.format("<li><a title=\"转到第%s页\" href=\"javascript:void(0);\" onclick=\"%s\">%s</a></li>",
                        i, String.format(ajaxProviderFormat, i), i));
            }
        }

        // 下一页
        printer.append(String.format("<li %s><a %s>»</a></li>",
                isLast ? "class=\"disabled\" " : "",
                isLast ? "" : String.format("title=\"转到下一页\" href=\"javascript:void(0);\" onclick=\"%s\"",
                        String.format(ajaxProviderFormat, pageIndex + 1))));

        // 尾页
        printer.append(String.format("<li %s><a %s>尾页</a></li>",
                isLast ? "class=\"disabled\" " : "",
                isLast ? "" : String.format("title=\"转到尾页\" href=\"javascript:void(0);\" onclick=\"%s\"",
                        String.format(ajaxProviderFormat, pageCount))));

        printer.append("</ul>");
        printer.append("</div>");
        printer.append(String.format("<span class=\"record-count\">共%s条数据, 共%s页</span>", recordCount, pageCount));

        return printer.toString();
    }

    /**
     * 根据ajax参数输出pager代码 - 大数据使用（简化版，无页码）
     *
     * @param pageIndex          当前页码
     * @param pageSize           每页大小
     * @param recordCount        总记录数
     * @param prevPageID         上一页ID
     * @param nextPageID         下一页ID
     * @param ajaxProviderFormat AJAX方法格式
     * @return 分页HTML
     */
    public String getJumperForAjaxNoNumber(int pageIndex, int pageSize, long recordCount,
                                            String prevPageID, String nextPageID, String ajaxProviderFormat) {
        this.pageIndex = pageIndex;
        this.pageSize = pageSize;
        this.recordCount = recordCount;
        computePageNumber();

        if (pageCount == -1 || recordCount == -1) {
            return "请您先设置好相关数据。";
        }
        if (recordCount <= 0) {
            return "";
        }

        StringBuilder printer = new StringBuilder();
        printer.append("<div><ul class=\"pagination fl\">");

        boolean isFirst = pageIndex <= 1;
        boolean isLast = pageIndex >= pageCount;

        // 首页
        printer.append(String.format("<li %s><a %s>首页</a></li>",
                getClassDisabled(isFirst),
                getClick(isFirst, "转到首页", ajaxProviderFormat, 1, "0", PageType.HOME_PAGE)));

        // 上一页
        printer.append(String.format("<li %s><a %s>上一页</a></li>",
                getClassDisabled(isFirst),
                getClick(isFirst, "转到上一页", ajaxProviderFormat, pageIndex - 1, prevPageID, PageType.PREV_PAGE)));

        // 下一页
        printer.append(String.format("<li %s><a %s>下一页</a></li>",
                getClassDisabled(isLast),
                getClick(isLast, "转到下一页", ajaxProviderFormat, pageIndex + 1, nextPageID, PageType.NEXT_PAGE)));

        // 尾页
        printer.append(String.format("<li %s><a %s>尾页</a></li>",
                getClassDisabled(isLast),
                getClick(isLast, "转到尾页", ajaxProviderFormat, pageCount, "0", PageType.END_PAGE)));

        printer.append("</ul>");
        printer.append("</div>");
        printer.append(String.format("<span class=\"new-record-count\">共%s条数据, 共%s页</span>", recordCount, pageCount));

        // 拼接每页条数选择
        appendPageSizeSelect(printer, ajaxProviderFormat);

        return printer.toString();
    }

    /**
     * 拼接每页条数选择
     */
    private void appendPageSizeSelect(StringBuilder printer, String ajaxProviderFormat) {
        printer.append("<span class='page-select'>");
        printer.append(String.format("<select class='form-control' name='select-page-size' onchange='%s'>",
                getAjaxProvider(ajaxProviderFormat, 1, "0", PageType.HOME_PAGE)));
        printer.append(String.format("<option value='10' %s>10条/每页</option>", getPageSizeSelect(10)));
        printer.append(String.format("<option value='20' %s>20条/每页</option>", getPageSizeSelect(20)));
        printer.append(String.format("<option value='30' %s>30条/每页</option>", getPageSizeSelect(30)));
        printer.append(String.format("<option value='40' %s>40条/每页</option>", getPageSizeSelect(40)));
        printer.append(String.format("<option value='50' %s>50条/每页</option>", getPageSizeSelect(50)));
        printer.append("</select>");
        printer.append("</span>");
    }

    /**
     * 选中对应的每页条数
     */
    private String getPageSizeSelect(int val) {
        if (pageSize == val) {
            return "selected";
        }
        return "";
    }

    /**
     * 获取分页按钮启用禁用类
     */
    private String getClassDisabled(boolean isDisabled) {
        return isDisabled ? "class=\"disabled\" " : "";
    }

    /**
     * 获取分页按钮的点击事件
     */
    private String getClick(boolean isNotClick, String title, String ajaxProviderFormat, 
                            int pageIndex, String pageID, PageType pageType) {
        if (isNotClick) {
            return "";
        }
        return String.format("title=\"%s\" href=\"javascript:void(0);\" onclick=\"%s\"",
                title, getAjaxProvider(ajaxProviderFormat, pageIndex, pageID, pageType));
    }

    /**
     * 组装ajax分页方法
     */
    private String getAjaxProvider(String ajaxProviderFormat, int pageIndex, String pageID, PageType pageType) {
        return String.format(ajaxProviderFormat, pageIndex, pageID, pageType.getValue());
    }

    /**
     * 输出页码（特定用途的分页）
     */
    public String getPagerHtml(int pageIndex, int pageSize, int recordCount, int houseID) {
        this.pageIndex = pageIndex;
        this.pageSize = pageSize;
        this.recordCount = recordCount;
        computePageNumber();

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
            pagerHtml.append(String.format("<a href=\"/Office/House/?id=%s&pid=%s\" class=\"pre\" title=\"上一页\"></a>",
                    houseID, pageNumFrom - 1));
        }

        for (int i = pageNumFrom; i < pageNumFrom + 5; i++) {
            if (pageIndex == i) {
                pagerHtml.append(String.format("<span class=\"item\">%s</span>", i + 1));
            } else {
                if (i < pageCount) {
                    pagerHtml.append(String.format("<a class=\"item\" title=\"%s\" href=\"/Office/House/?id=%s&pid=%s\">%s</a>",
                            houseID, houseID, i, i + 1));
                }
            }
        }

        if (pageIndex + 1 == pageCount) {
            pagerHtml.append("<a href=\"javascript:void(0);\" class=\"next\" title=\"没有了\"></a>");
        } else if (pageCount - (pageNumFrom + 1) > 5) {
            pagerHtml.append(String.format("<a href=\"/Office/House/?id=%s&pid=%s\" class=\"next\" title=\"下一页\"></a>",
                    houseID, pageNumFrom + 5));
        } else if (pageCount - (pageNumFrom + 1) <= 5) {
            pagerHtml.append(String.format("<a href=\"/Office/House/?id=%s&pid=%s\" class=\"next\" title=\"下一页\"></a>",
                    houseID, pageNumFrom));
        }

        return pagerHtml.toString();
    }

    /**
     * 根据参数获取分页HTML
     */
    public String getJumper(int pgNumber, int pgSize, int rdCount) {
        pageIndex = pgNumber;
        pageSize = pgSize;
        recordCount = rdCount;
        return getJumper();
    }

    /**
     * 根据参数获取分页HTML
     */
    public String getJumper(int pgSize, int rdCount) {
        getPageNumber();
        pageSize = pgSize;
        recordCount = rdCount;
        return getJumper();
    }

    /**
     * 从请求参数中获取页码
     */
    private void getPageNumber() {
        // 这里简化实现，实际应从请求参数中解析
        pageIndex = 1;
    }

    /**
     * 计算总页数
     */
    private void computePageNumber() {
        if (recordCount <= 0 || pageSize <= 0) {
            pageCount = 0;
            return;
        }
        pageCount = (int) (recordCount / pageSize);
        if (pageCount * pageSize < recordCount) {
            pageCount++;
        }
        if (pageIndex < 1) {
            pageIndex = 1;
        } else if (pageIndex > pageCount) {
            pageIndex = pageCount;
        }
    }

    /**
     * 页面类型枚举
     */
    public enum PageType {
        HOME_PAGE(0),
        PREV_PAGE(1),
        NEXT_PAGE(2),
        END_PAGE(3);

        private final int value;

        PageType(int value) {
            this.value = value;
        }

        public int getValue() {
            return value;
        }
    }
}
