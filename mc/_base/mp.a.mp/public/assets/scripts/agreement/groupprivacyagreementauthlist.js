var List = function () {
    var form = $('#formInfo');

    //与C#页面保持一致：授权时间统一显示为 yyyy-MM-dd HH:mm:ss
    var formatDateTime = function (value) {
        if (value == null || value === '') {
            return '';
        }
        var text = String(value).replace('T', ' ');
        return text.length > 19 ? text.substring(0, 19) : text;
    }

    //搜索
    var searchData = function (pageIndex) {
        pageIndex = pageIndex || 1;

        var rqData = "mgroupId=" + $('#GroupID').val();
        rqData += "&userId=" + $("#UserID").val();
        rqData += "&userAgreementId=" + $("#UserAgreementID").val();
        rqData += "&lightUserId=" + $("#LightUserID").val();
        rqData += "&authTimeStart=" + $("#AuthTimeStart").val();
        rqData += "&authTimeEnd=" + $("#AuthTimeEnd").val();
        rqData += "&authDataSource=" + $("#DataSource").val();
        rqData += "&pageIndex=" + pageIndex;
        rqData += "&pageSize=" + 20;
        rqData += "&jsFunc=searchData";

        var pageContent = $('#list').closest('.portlet');
        App.blockUI(pageContent, false);

        $.ajax({
            type: "GET",
            data: rqData,
            url: "/api/mp/GroupAgreement/GroupPrivacyAgreementAuthListView",
            success: function (res) {
                App.unblockUI(pageContent);

                if (res != null && res != "") {
                    if (typeof res === 'object' && res.m === 1 && res.d) {
                        // JSON格式数据，使用Nunjucks模板渲染
                        var template = $('#GroupPrivacyAgreementAuthListTemplate').html();
                        var listData = (res.d.data || []).map(function (item) {
                            return $.extend({}, item, { createTime: formatDateTime(item.createTime) });
                        });
                        var strHtml = nunjucks.renderString(template, { data: listData });
                        $('#list').html(strHtml);
                        
                        // 初始化分页控件
                        $("#pageContainer").mcPager({
                            pageIndex: res.d.pageIndex,
                            pageSize: res.d.pageSize,
                            className: "pagination",
                            totalPageCount: res.d.totalCount,
                            ajaxProviderFormat: "searchData({0})"
                        });
                    } else if (typeof res === 'string') {
                        // HTML格式数据，直接显示（兼容旧格式）
                        $('#list').html(res);
                    }
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);
                App.showTips('操作失败，请重试!');
            }
        });

        return false;
    }

    //处理表单
    var handleForm = function () {
        $(".date-picker").datepicker({
            autoclose: true,
            format: 'yyyy-mm-dd',
            pickerPosition: 'bottom-left',
            //todayBtn: true,
            //minuteStep: 1,
            clearBtn: true,
            language: 'cn'
        });

        $('#btnSearch').click(function () {
            searchData();
        });
    }

    return {
        init: function () {
            handleForm();
            searchData();
            window.searchData = searchData;
        },
    };
}();
