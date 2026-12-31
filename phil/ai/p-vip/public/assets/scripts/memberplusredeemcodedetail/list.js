
var List = function () {
    var handling = false; //当前是否有操作正在处理中

    var _MallID = $("#MallID").val();

    var autoSelect = {
        selectCardLevelID: 0,
        selectSkuID: 0
    }

    //搜索
    var searchData = function (pageIndex) {
        pageIndex = pageIndex || 1;

        var rqData = getRqData(pageIndex);

        var pageContent = $('#divList').closest('.portlet');
        App.blockUI(pageContent, false);

        $.ajax({
            type: "POST",
            data: rqData,
            url: "/MemberPlusRedeemCodeDetail/ListView",
            success: function (res) {
                App.unblockUI(pageContent);
                if (res) {
                    $('#divList').html(res);
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);
                App.showTips('操作失败，请重试！');
            }
        });

        return false;
    }

    var getRqData = function (pageIndex) {
        var rqData = "mallID=" + $('#MallID').val();
        rqData += "&cardNo=" + $('#CardNo').val();
        rqData += "&mobile=" + $('#Mobile').val();
        rqData += "&redeemCodeStatu=" + $('#RedeemCodeStatu').val();
        rqData += "&redeemCodeID=" + $('#RedeemCodeID').val();
        rqData += "&startexpireTime=" + $('#StartExpireTime').val();
        rqData += "&endexpireTime=" + $('#EndExpireTime').val();
        rqData += "&startenableTime=" + $('#StartEnableTime').val();
        rqData += "&endenableTime=" + $('#EndEnableTime').val();
        rqData += "&startredeemTime=" + $('#StartRedeemTime').val();
        rqData += "&endredeemTime=" + $('#EndRedeemTime').val();
        rqData += "&cardLevelID=" + autoSelect.selectCardLevelID;
        rqData += "&redeemCode=" + $('#RedeemCode').val();
        rqData += "&autoSkuID=" + autoSelect.selectSkuID;
        rqData += "&pageIndex=" + pageIndex;
        rqData += "&pageSize=" + 20;
        rqData += "&jsfunc=searchData";

        return rqData;
    }

    //excel导出订单
    var excelExport = function () {
        if (handling) {
            App.showTips("操作处理中，请稍等！");
            return false;
        }
        //获取搜索条件
        var rqData = getRqData(1);

        var pageContent = $('#divList').closest('.portlet');
        App.blockUI(pageContent, false);

        handling = true;
        $.ajax({
            type: "POST",
            timeout: 2000,
            data: rqData,
            url: "/MemberPlusRedeemCodeDetail/Export",
            success: function (res) {

            },
            error: function (res) {
                App.showTips("操作失败");
            },
            complete: function (xhr, ts) {
                handling = false;
                App.unblockUI(pageContent);

                App.showTips("任务已创建，请稍后前往" + downLoadHtml + "进行下载");
            }
        });

        return false;
    }

    //为当前页面初始化自动补全事件
    function initAutoCompleteForPage() {
        //卡级名称
        autoComplete.initAutoComplete({
            input: $("#txt_CardLevelName"),
            url: "/Api/Service/AutoCardLevelDDl",
            data: function (params) {
                var autoParams = {
                    MallID: _MallID,
                    Keyword: params
                };
                return autoParams;
            },
            formatResult: function (repo) {
                return autoComplete.pubFormatResult(repo);
            },
            formatSelection: function (repo) {
                $("#txt_CardLevelName").val(repo.name);
                autoSelect.selectCardLevelID = repo.name == "" ? 0 : repo.id;
                return repo.name;
            }
        });

        //规格名称
        autoComplete.initAutoComplete({
            input: $("#txt_SkuName"),
            url: "/Api/Service/AutoSkuDDl",
            data: function (params) {
                var autoParams = {
                    MallID: _MallID,
                    Keyword: params
                };
                return autoParams;
            },
            formatResult: function (repo) {
                return autoComplete.pubFormatResult(repo);
            },
            formatSelection: function (repo) {
                $("#txt_SkuName").val(repo.name);
                autoSelect.selectSkuID = repo.name == "" ? 0 : repo.id;
                return repo.name;
            }
        });
    };

    //处理表单
    var handleForm = function () {
        initDatePicker($("#EnableTime"), { startTime: $("#StartEnableTime"), endTime: $("#EndEnableTime") });
        initDatePicker($("#ExpireTime"), { startTime: $("#StartExpireTime"), endTime: $("#EndExpireTime") });
        initDatePicker($("#RedeemTime"), { startTime: $("#StartRedeemTime"), endTime: $("#EndRedeemTime") });

        $("#btnSearch").click(function () {
            searchData();
        });

        //Excel导出按钮点击事件
        $("#a_excelExport").click(excelExport);

        initAutoCompleteForPage();
    }
    var initDatePicker = function (d, options) {
        $(d).daterangepicker({
            "timePicker": true,
            "timePicker24Hour": true,
            "timePickerSeconds": true,
            "autoUpdateInput": false,
            "locale": {
                "direction": "ltr timeBtnRight",
                "customRangeLabel": "自定义",
                "separator": "~",
                "applyLabel": "确认",
                "cancelLabel": "删除",
                "format": "YYYY-MM-DD HH:mm:ss"
            },
            "startDate": new Date(),// '2018-02-20 00:00:00',
            "endDate": new Date()//"2017-02-21 00:00:00"
        });
        $(d).on('apply.daterangepicker', function (ev, picker) {
            $(this).val(picker.startDate.format('YYYY-MM-DD HH:mm:ss') + ' ~ ' + picker.endDate.format('YYYY-MM-DD HH:mm:ss'));
            if (options) {
                $(options.startTime).val(picker.startDate.format('YYYY-MM-DD HH:mm:ss'));
                $(options.endTime).val(picker.endDate.format('YYYY-MM-DD HH:mm:ss'));
            }
        });
        $(d).on('cancel.daterangepicker', function (ev, picker) {
            $(this).val('');
            if (options) {
                $(options.startTime).val('');
                $(options.endTime).val('');
            }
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