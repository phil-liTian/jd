
// 渲染列表表格函数
function renderMemberPlusTable(response) {
    
    // 处理不同格式的响应数据
    if (typeof response === 'string') {
        $('#divList').html(response);
        return;
    }

    // 如果返回的是JSON数据，使用Nunjucks模板渲染
    if (response && response.Code === 1) {
        var template = $('#MemberPlusListTemplate').html();
        const groupID = Tools.GetParam('groupID') || 0;
        var strHtml = nunjucks.renderString(template, {list:response.Data.list || [],mallID:$("#MallID").val(),groupID:groupID, ...(response.Data || {})});
        
        $('#tbMemberPlusList').html(strHtml);  // 只渲染tbody内容

        // 初始化分页控件
        $("#pageContainer").mcPager({
            pageIndex: response.Data.pageIndex,
            pageSize: response.Data.pageSize,
            className: "pagination",
            totalPageCount: response.Data.totalCount,
            ajaxProviderFormat: "searchData({0})"
        });
        return;
    }

    $('#tbMemberPlusList').html('<tr class="tableinner"><td colspan="14" style="text-align:center;">暂无数据</td></tr>');
}

var List = function () {
    var handling = false; //当前是否有操作正在处理中

    var _MallID = $("#MallID").val();

    var cardLevelSelect = {
        selectID: 0,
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
            url: "/api/vip/MemberPlus/ListView",
            success: function (res) {
                App.unblockUI(pageContent);
                if (res != null && res != "") {
                    // 使用新的渲染函数处理响应数据
                    if (typeof renderMemberPlusTable === 'function') {
                        renderMemberPlusTable(res);
                    } else {
                        // 兼容旧格式，直接显示HTML
                        $('#divList').html(res);
                    }
                    fixedTableColumn();
                } else {
                    $('#divList').html("暂无数据");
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
        rqData += "&userID=" + $('#UserID').val();
        rqData += "&keyword=" + $('#Keyword').val();
        rqData += "&startExpireTime=" + $('#StartExpireTime').val();
        rqData += "&endExpireTime=" + $('#EndExpireTime').val();
        rqData += "&startFirstBuyTime=" + $('#StartFirstBuyTime').val();
        rqData += "&endFirstBuyTime=" + $('#EndFirstBuyTime').val();
        rqData += "&extStatus=" + $("#ExtStatus").val();
        rqData += "&startEnableTime=" + $('#StartEnableTime').val();
        rqData += "&endEnableTime=" + $('#EndEnableTime').val();
        rqData += "&cardLevelID=" + cardLevelSelect.selectID;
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
            url: "/api/vip/MemberPlus/Export",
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

    //处理表单
    var handleForm = function () {
        initDatePicker($("#ExpireTime"), { startTime: $("#StartExpireTime"), endTime: $("#EndExpireTime") });
        initDatePicker($("#FirstBuyTime"), { startTime: $("#StartFirstBuyTime"), endTime: $("#EndFirstBuyTime") });
        initDatePicker($("#EnableTime"), { startTime: $("#StartEnableTime"), endTime: $("#EndEnableTime") });

        $("#btnSearch").click(function () {
            searchData();
        });

        //Excel导出按钮点击事件
        $("#a_excelExport").click(excelExport);
    }

    //启用
    var changeEnabledStatus = function (id) {
        $('#divEnabled').modal('show');
        $("#btnEnabled").unbind("click");
        $("#btnEnabled").one("click", (function () {
            changeStatus(id, 1, $("#EnabledDesc").val());
        }));
    }

    //禁用
    var changeDisabledStatus = function (id) {
        $('#divDisabled').modal('show');
        $("#btnDisabled").unbind("click");
        $("#btnDisabled").one("click", (function () {
            changeStatus(id, 0, $("#DisabledDesc").val());
        }));
    }

    var changeStatus = function (id, status, desc) {
        var action;
        if (status == -1) {
            action = "删除";
        }
        else if (status == 1) {
            action = "启用";
        }
        else if (status == 0) {
            action = "禁用";
        }
        else {
            return;
        }
        var successMsg = action + "成功！";
        var errorMsg = action + "失败，请重试!";


        var rqData = {
            mallID: _MallID,
            id: id,
            status: status,
            desc: desc
        };
        $.ajax({
            type: "POST",
            data: rqData,
            url: "/api/vip/MemberPlus/ChangeStatus",
            success: function (res) {
                App.showTips(res.Code === 1 ? successMsg : res.err);
                searchData();
            },
            error: function (res) {
                App.showTips(errorMsg);
            }
        });
    }

    //管理实名认证
    var manageIDCard = function (id) {
        $('#divManageIDCard').modal('show');
        $("#btnManageIDCardOK").unbind("click");
        $("#btnManageIDCardOK").one("click", (function () {
            var manageType = $("input[name='idcard_ManageType']:checked").val();
            //修改实名认证信息
            if (manageType == 1) {
                updateIdCard(id);
            }
            else if (manageType == 2) { //删除实名认证信息
                delIdCard(id);
            }
        }));
    }

    //修改实名认证信息
    var updateIdCard = function (id) {
        var realName = $("#ManageRealName").val();
        var idNumber = $("#ManageIDNumber").val();
        if (util.isNullOrEmpty(realName)) {
            App.showTips("请输入姓名");
            return;
        }
        if (util.isNullOrEmpty(idNumber)) {
            App.showTips("请输入身份证号");
            return;
        }
        var rqData = {
            mallID: _MallID,
            id: id,
            realName: realName,
            idNumber: idNumber
        };
        $.ajax({
            type: "POST",
            data: rqData,
            url: "/api/vip/MemberPlus/UpdateIdCard",
            success: function (res) {
                if (res.Code === 1) {
                    searchData();
                }
                App.showTips(res.Message || '接口异常');
            },
            error: function (res) {
                App.showTips("操作失败，请重试");
            }
        });
    }

    //删除实名认证信息
    var delIdCard = function (id) {
        var rqData = {
            mallID: _MallID,
            id: id
        };

        $.ajax({
            type: "POST",
            data: rqData,
            url: "/api/vip/MemberPlus/DelIdCard",
            success: function (res) {
                if (res.success) {
                    searchData();
                }
                App.showTips(res.err);
            },
            error: function (res) {
                App.showTips("操作失败，请重试");
            }
        });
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
                cardLevelSelect.selectID = repo.name == "" ? 0 : repo.id;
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

            initAutoCompleteForPage();

            // 处理权限控制
            $('[data-permission-cell]').each(function() {
                var $cell = $(this);
                var permission = $cell.data('permission');
                if (permission) {
                    checkPermission([permission], $cell[0]);
                }
            });

            //实名认证信息操作类型变更事件
            $('input[type="radio"][name="idcard_ManageType"]').change(function () {
                var manageType = $(this).val();
                //修改实名认证信息
                if (manageType == 1) {
                    $("#div_IdCardInfo").show();
                }
                else if (manageType == 2) { //删除实名认证信息
                    $("#div_IdCardInfo").hide();
                }
            });
        },
        changeEnabledStatus: changeEnabledStatus,
        changeDisabledStatus: changeDisabledStatus,
        manageIDCard: manageIDCard
    };
}();