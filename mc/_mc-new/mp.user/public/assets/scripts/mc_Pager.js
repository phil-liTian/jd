/**
 * Create by liulei on 2019-11-15 
 * mallcoo mp pager
 *
 */

; (function () {
    var pager = {
        firstPage: "首页",
        gotoFirst: "转到首页",
        gotoBefore: "转到上一页",
        nPage: "第{0}页",
        gotoNPage: "转到第{0}页",
        gotoNextPage: "转到下一页",
        lastPage: "尾页",
        gotoLastPage: "转到尾页",
        recordCount: "共{0}条数据，共{1}页",
        next: "»",
        before: "«",

    };

    var generatePager = function (pageIndex, pageSize, totalCount, ajaxProviderFormat, className) {
        //计算分页结构
        var firstIndex = 1;
        var totalPageCount = 1;
        var lastIndex = 1;

        var totalPageCount = parseInt((totalCount - 1) / pageSize) + 1;
        if (pageIndex <= 5) {
            firstIndex = 1;
            lastIndex = Math.min(10, totalPageCount);
        } else {
            firstIndex = pageIndex - 5;
            lastIndex = Math.min(pageIndex + 5, totalPageCount);
        }

        //整理分页代码
        var isFirstPage = pageIndex <= 1;
        var isLastPage = pageIndex >= totalPageCount;

        //前面
        var _html = format("<div><ul class=\"{0} fl\">", className);
        _html += format("<li {0}><a {1}>首页</a></li>", isFirstPage ? "class=\"disabled\" " : "", isFirstPage ? "" : format("title=\"转到首页\" href=\"javascript:void(0);\" onclick=\"{0}\"", format(ajaxProviderFormat, 1)));
        _html += format("<li {0}><a {1}>« </a></li>", isFirstPage ? "class=\"disabled\" " : "", isFirstPage ? "" : format("title=\"转到上一页\" href=\"javascript:void(0);\" onclick=\"{0}\"", format(ajaxProviderFormat, pageIndex - 1)));

        //中间
        for (var i = firstIndex; i <= lastIndex; i++) {
            if (i == pageIndex) {
                _html += format("<li class=\"active\" title=\"第{0}页\"><a href=\"####\">{0}</a></li>", i);
            } else {
                _html += format("<li><a title=\"转到第{0}页\" href=\"javascript:void(0);\" onclick=\"{1}\">{0}</a></li>", i, format(ajaxProviderFormat, i));
            }
        }

        _html += format("<li {0}><a {1}>»</a></li>", isLastPage ? "class=\"disabled\" " : "", isLastPage ? "" : format("title=\"转到下一页\" href=\"javascript:void(0);\" onclick=\"{0}\"", format(ajaxProviderFormat, pageIndex + 1)));
        _html += format("<li {0}><a {1}>尾页</a></li>", isLastPage ? "class=\"disabled\" " : "", isLastPage ? "" : format("title=\"转到尾页\" href=\"javascript:void(0);\" onclick=\"{0}\"", format(ajaxProviderFormat, totalPageCount)));

        _html += format("</ul></div><span class=\"record-count\">共{0}条数据, 共{1}页</span>", totalCount, totalPageCount);

        return _html;
    }

    //字符串格式化
    var format = function () {
        if (arguments.length == 0)
            return null;
        var str = arguments[0];
        for (var i = 1; i < arguments.length; i++) {
            var re = new RegExp('\\{' + (i - 1) + '\\}', 'gm');
            str = str.replace(re, arguments[i]);
        }
        return str;
    }

    $.fn.mcPager = function (_options) {
        var _that = this;//this is a jquery dom对象
        var options = $.extend({
            pageIndex: 1,
            pageSize: 10,
            totalPageCount: 1,
            className: "pagination",
            ajaxProviderFormat: "List.getList({0})",
            total: 0,
            onPageChange: null
        }, _options);

        // 如果传入了 total 参数，计算总页数
        var totalCount = options.total || options.totalPageCount;
        var html = generatePager(options.pageIndex, options.pageSize, totalCount, options.ajaxProviderFormat, options.className);
        _that.html(html);

        // 绑定 onPageChange 回调
        if (options.onPageChange) {
            _that.off('click', 'a').on('click', 'a', function(e) {
                var onclick = $(this).attr('onclick');
                if (onclick && onclick.indexOf('onclick="') === 0) {
                    // 提取函数调用参数
                    var match = onclick.match(/onclick="[^"]+\((\d+)\)/);
                    if (match) {
                        var pageIndex = parseInt(match[1], 10);
                        if (!isNaN(pageIndex) && pageIndex > 0) {
                            e.preventDefault();
                            options.onPageChange(pageIndex);
                        }
                    }
                }
            });
        }
    }
})();