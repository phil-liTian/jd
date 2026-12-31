var settle = function () {
    // 资金平台映射表（由API返回数据构建）
    var cashPlatMap = {};

    var renderList = function (pageResult) {
        var template = document.getElementById('b-template').innerHTML;
        var renderData = {
            list: pageResult.list || [],
            cashPlatMap: cashPlatMap
        };
        var html = nunjucks.renderString(template, renderData);
        $("#divList").html(html);

        // 渲染分页
        var totalCount = pageResult.total || 0;
        var pageIndex = pageResult.pageIndex || 1;
        var pageSize = pageResult.pageSize || 20;
        $("#pager").mcPager({
            pageIndex: pageIndex,
            pageSize: pageSize,
            totalPageCount: totalCount,
            className: "pagination",
            ajaxProviderFormat: "getPageList({0})"
        });
    };

    // 渲染资金平台下拉
    var renderCashPlatformOptions = function (cashPlatforms) {
        cashPlatMap = {};
        var $select = $("#txtCashPlatformID");
        // 保留第一个“请选择”
        $select.find("option:not(:first)").remove();
        $.each(cashPlatforms || [], function (i, item) {
            cashPlatMap[item.id] = item.name;
            $select.append('<option value="' + item.id + '">' + item.name + '</option>');
        });
    };

    var getPageList = function (pageIndex) {
        pageIndex = pageIndex || 1;
        var rqData = {
            no: $("#txtNo").val(),
            approveNo: $("#txtApproveNo").val(),
            mallID: $("#txtMallID").val(),
            operationType: $("#txtOperationType").val(),
            agreementNo: $("#txtAgreementNo").val(),
            cashPlatformID: $("#txtCashPlatformID").val(),
            mallCashNo: $("#txtMallCashNo").val(),
            pageIndex: pageIndex,
            pageSize: 20
        };
        $.ajax({
            type: "POST",
            url: "/api/settlement/Settlement/ListView",
            dataType: "json",
            data: JSON.stringify(rqData),
            contentType: "application/json",
            success: function (res) {
                App.unblockUI(20);
                if (res && res.code === 200 && res.data) {
                    // 首次加载或资金平台尚未渲染时，初始化下拉
                    renderCashPlatformOptions(res.data.cashPlatforms);
                    renderList(res.data.pageResult || {});
                } else {
                    $('#modal_tip_body').html((res && res.msg) || '搜索失败，请重试!');
                    $('#modal_tip').modal('show');
                    setTimeout(function () { $('#modal_tip').modal('hide'); }, 2000);
                }
            },
            error: function (res) {
                $('#modal_tip_body').html('搜索失败，请重试!');
                $('#modal_tip').modal('show');
                setTimeout(function () {
                    $('#modal_tip').modal('hide');
                }, 2000);
            }
        });
    };
    return {
        init: function () {
            window.getPageList = getPageList;
            getPageList(1);
        }
    };
}();