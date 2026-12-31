var List = function () {
    var form = $('#formInfo');

    //搜索
    var searchData = function (pageIndex) {
        pageIndex = pageIndex || 1;

        var rqData = "mallId=" + $('#MallID').val();
        rqData += "&userID=" + $("#UserID").val();
        rqData += "&userAgreementID=" + $("#UserAgreementID").val();
        rqData += "&pageIndex=" + pageIndex;
        rqData += "&pageSize=" + 20;
        rqData += "&jsfunc=searchData";

        var pageContent = $('#list').closest('.portlet');
        App.blockUI(pageContent, false);

        $.ajax({
            type: "GET",
            data: rqData,
            url: "/api/mp/Agreement/AgreementConfirmListView?groupID=" + App.getQueryStringByName('groupID'),
            success: function (res) {
                App.unblockUI(pageContent);

                if (res != null && res != "") {
                    // 判断返回数据格式，支持JSON和HTML两种格式
                    if (typeof res === 'object' && res.m === 1 && res.d && res.d.data) {
                        // JSON格式数据，使用Nunjucks模板渲染
                        var template = $('#AgreementConfirmListTemplate').html();
                        var strHtml = nunjucks.renderString(template, res.d);
                        $('#list').html(strHtml);
                        
                        // 初始化分页控件
                        $("#pageContainer").mcPager({
                            pageIndex: pageIndex,
                            pageSize: 20,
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
        $('#btnSearch').click(function () {
            searchData();
        });
    }

    //授权协议明细
    var selCustomAgreementDetail = function (id) {

        var pageContent = $('#list').closest('.portlet');
        App.blockUI(pageContent, false);
        var rqData = {
            userAgreementCID: id
        };
        $.ajax({
            type: "GET",
            data: rqData,
            url: "/api/mp/Agreement/CustomAgreementConfirmDetail",
            success: function (res) {
                App.unblockUI(pageContent);
                $("#divShowCustomAgreementDetail").modal('show');
                if (res != null && res != "") {
                    // 判断返回数据格式，支持JSON和HTML两种格式
                    if (typeof res === 'object' && res.m === 1 && res.d) {
                        // JSON格式数据，使用Nunjucks模板渲染
                        var template = $('#CustomAgreementDetailTemplate').html();
                        
                        var strHtml = nunjucks.renderString(template, res.d);
                        $('#CustomAgreementList').html(strHtml);
                    } else if (typeof res === 'string') {
                        // HTML格式数据，直接显示（兼容旧格式）
                        $('#CustomAgreementList').html(res);
                    }
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);
                App.showTips('操作失败，请重试!');
            }
        });
    }

    return {
        init: function () {
            handleForm();
            searchData();
            window.searchData = searchData;
            window.selCustomAgreementDetail = selCustomAgreementDetail;
        },

        selCustomAgreementDetail: selCustomAgreementDetail
    };
}();