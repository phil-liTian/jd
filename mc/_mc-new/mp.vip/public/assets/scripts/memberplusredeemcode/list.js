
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
        const mallID = $("#MallID").val();

        var rqData = "mallID=" + mallID;
        rqData += "&keyword=" + $('#Keyword').val();
        rqData += "&startenableTime=" + $('#StartEnableTime').val();
        rqData += "&endenableTime=" + $('#EndEnableTime').val();
        rqData += "&cardLevelID=" + autoSelect.selectCardLevelID;
        rqData += "&skuID=" + $('#SkuID').val();
        rqData += "&autoSkuID=" + autoSelect.selectSkuID;
        rqData += "&pageIndex=" + pageIndex;
        rqData += "&pageSize=" + 20;
        rqData += "&jsfunc=searchData";

        var pageContent = $('#divList').closest('.portlet');
        App.blockUI(pageContent, false);

        $.ajax({
            type: "POST",
            data: rqData,
            url: "/api/vip/MemberPlusRedeemCode/ListView",
            success: function (res) {
                App.unblockUI(pageContent);
                if (res != null && res != "") {
                    // 使用新的渲染函数处理响应数据
                    if (typeof res === 'object' && res.Data && res.Data.list) {
                        var template = $('#MemberPlusRedeemCodeListTemplate').html();
                        var strHtml = nunjucks.renderString(template, Object.assign({ mallID }, res.Data));
                        $('#divList').html(strHtml);
                        
                        // 初始化分页控件
                        $("#pageContainer").mcPager({
                            pageIndex: pageIndex,
                            pageSize: 20,
                            className: "pagination",
                            totalPageCount: res.Data.totalCount,
                            ajaxProviderFormat: "searchData({0})"
                        });
                    } else if (typeof res === 'string') {
                        // 兼容旧格式，直接显示HTML
                        $('#divList').html(res);
                    }
                } else {
                    $('#divList').html('<div class="tableinner fixed_table"><table class="table table-bordered table-hover"><tbody><tr><td style="text-align: center">暂无数据....</td></tr></tbody></table></div>');
                }
                fixedTableColumn("", "", 1);
            },
            error: function (res) {
                App.unblockUI(pageContent);
                App.showTips('操作失败，请重试！');
            }
        });

        return false;
    }

    //处理表单
    var handleForm = function () {
        initDatePicker($("#EnableTime"), { startTime: $("#StartEnableTime"), endTime: $("#EndEnableTime") });

        $("#btnSearch").click(function () {
            searchData();
        });

        initAutoCompleteForPage();
    }

    //生成兑换码
    var GenerateRedeemCode = function (id) {
        $('#divGenerateRedeemCode').modal('show');
        $("#btnGenerateRedeemCode").unbind("click");
        $("#btnGenerateRedeemCode").one("click", (function () {
            var rqData = {
                mallID: _MallID,
                ID: id,
            };
            $.ajax({
                type: "POST",
                data: JSON.stringify(rqData),
                contentType: "application/json;charset=UTF-8",
                url: "/api/vip/MemberPlusRedeemCode/GenerateRedeemCode",
                success: function (res) {
                    App.showTips(res.Code === 1 ? "生成兑换码成功" : res.Message);
                    searchData();
                },
                error: function (res) {
                    App.showTips("生成兑换码失败，请重试!");
                }
            });
        }));
    }

    //导出兑换码
    var Export = function (id) {

        if (handling) {
            App.showTips("操作处理中，请稍等！");
            return false;
        }

        $('#divExport').modal('show');
        $("#btnExport").unbind("click");
        $("#btnExport").one("click", (function () {

            var pageContent = $('#divList').closest('.portlet');
            App.blockUI(pageContent, false);

            handling = true;

            var rqData = {
                mallID: _MallID,
                redeemCodeID: id
            };
            $.ajax({
                type: "POST",
                data: rqData,
                timeout: 2000,
                url: "/api/vip/MemberPlusRedeemCode/Export",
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
        }));
    }

    //为当前页面初始化自动补全事件
    function initAutoCompleteForPage() {
        //卡级名称
        autoComplete.initAutoComplete({
            input: $("#txt_CardLevelName"),
            url: "/api/vip/Api/Service/AutoCardLevelDDl",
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
            url: "/api/vip/Api/Service/AutoSkuDDl",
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
        Export: Export,
        GenerateRedeemCode: GenerateRedeemCode,

    };
}();