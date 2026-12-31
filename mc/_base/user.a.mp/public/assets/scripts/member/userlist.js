var List = function () {
    var form = $('#formInfo');

    //搜索
    var searchData = function (pageIndex) {
        pageIndex = pageIndex || 1;

        if (App.getQueryStringByName('uid') != "") {
            $("#userid").val(App.getQueryStringByName('uid'));
        }
        if (App.getQueryStringByName('mobile') != "") {
            $("#Mobile").val(App.getQueryStringByName('mobile'));
        }
        var rqData = "nickName=" + $('#formInfo #NickName').val().trim();
        rqData += "&status=" + $('#status').val();
        rqData += "&mobile=" + encodeURIComponent($('#Mobile').val().trim());
        rqData += "&applytimestart=" + $('#ApplyTimeStart').val();
        rqData += "&applytimeend=" + $('#ApplyTimeEnd').val();
        rqData += "&mallid=" + $('#Mall_ID').val();
        rqData += "&pageIndex=" + pageIndex;
        rqData += "&pageSize=" + 20;
        rqData += "&userid=" + $("#userid").val().trim();
        rqData += "&sourceMallID=" + $('#SourceMallID').val();
        rqData += "&jsfunc=searchData";

        var pageContent = $('#list').closest('.portlet');
        App.blockUI(pageContent, false);

        $.ajax({
            type: "POST",
            data: rqData,
            url: mpGlobalUtils.createRequestPath("/Member/UserListView?groupID=" + App.getQueryStringByName('groupID')),
            success: function (res) {
                App.unblockUI(pageContent);
                if (res != null && res != "") {
                    // $('#list').html(res);
                        const { List, MallList, CmsUser, Count, PageIndex, PageSize, Usersnsinfolist } = res.Data;
                        const mockData = {
                            list: List,
                            mallList: MallList,
                            usersnsinfolist: Usersnsinfolist,
                            cmsUser: CmsUser,
                            totalCount: Count,
                            pageIndex :PageIndex,
                            pageSize: PageSize,
                            mallID,
                            groupID,
                            // 权限相关
                            isSNickName: false,
                            isSMobile: false,
                            isUserModifyState: true,
                            isHasCMEdit: true,
                            isHasCMList: true,
                            isUserInfoDetailt: true
                        }

                        // 渲染搜索表单区域
                        mpGlobalUtils.renderNjkTemplate({
                            containerId: 'list',
                            templateId: 'b-template',
                            data: mockData
                        });

                        // 初始化分页组件
                        $("#pager").mcPager({
                            pageIndex: pageIndex || mockData.pageIndex,
                            pageSize: mockData.pageSize || 10,
                            totalPageCount:mockData.totalCount || 0,
                            className: "pagination",
                            ajaxProviderFormat: "List.searchData({0})"
                        });
                }
                fixedTableColumn();
            },
            error: function (res) {
                App.unblockUI(pageContent);

                App.showTips('操作失败，请重试!');
            }
        });

        return false;
    }

    //导出
    var showExport = function () {
        var rqData = "nickName=" + $('#formInfo #NickName').val().trim();
        rqData += "&status=" + $('#status').val();
        rqData += "&mobile=" + encodeURIComponent($('#Mobile').val().trim());
        rqData += "&applytimestart=" + $('#ApplyTimeStart').val();
        rqData += "&applytimeend=" + $('#ApplyTimeEnd').val();
        rqData += "&mallid=" + $('#Mall_ID').val();
        rqData += "&userid=" + $("#userid").val().trim();
        rqData += "&sourceMallID=" + $('#SourceMallID').val();
        rqData += "&exportCount=" + $(":radio[name='exportCount']:checked").val();

        var pageContent = $('#list').closest('.portlet');
        App.blockUI(pageContent, false);

        $.ajax({
            type: "GET",
            //data: rqData,
            url: mpGlobalUtils.createRequestPath("/Member/ExportUserByCondition?" + rqData),
            timeout: 2000,
            success: function (res) {
                App.unblockUI(pageContent);
                $("#divMsg").html(res.mess || res.Message);
                $("#divTipsForm").modal('show');
            },
            complete: function (XMLHttpRequest, status) { //请求完成后最终执行参数
                if (status == 'timeout') {//超时,status还有success,error等值的情况
                    App.unblockUI(pageContent);
                    $("#divMsg").html("请等待一段时间后去下载中心下载");
                    $("#divTipsForm").modal('show');
                }
            },
            error: function (res) {
                //alert("发生错误，导出失败！");
            }
        });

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

        $("#BonusStart").inputmask("decimal", { digits: 0, allowMinus: false });
        $("#BonusEnd").inputmask("decimal", { digits: 0, allowMinus: false });

        $('#exportexcel').click(function () {
            $("#divExportTipsForm").modal('show');
        });
        $('#btnExportOK').click(function () {
            showExport();
        });
        $('#btnExportCancel').click(function () {
            $("#divExportTipsForm").modal("hide");
        });
    }

    //执行启用操作
    var changeEnabledStatus = function (id) {
        $('#divEnabled').modal('show');
        $("#UpdateUserStatusRemark1").val('');
        $("#btnEnabled").unbind().bind("click", (function () {
            var rqData = {
                id: id,
                mallID: $("#Mall_ID").val(),
                remark: escape($("#UpdateUserStatusRemark1").val())
            };

            $.ajax({
                type: "POST",
                data: rqData,
                url: mpGlobalUtils.createRequestPath("/Member/ChangeEnabledStatus_User"),
                success: function (res) {
                    App.showTips(res.success ? "恢复成功！" : res.Message);
                    searchData();
                },
                error: function (res) {
                    App.showTips('恢复失败，请重试!');
                }
            });
        }));
        $("#btnEnabledAll").unbind().bind("click", (function () {
            var rqData = {
                id: id,
                remark: escape($("#UpdateUserStatusRemark1").val())
            };

            $.ajax({
                type: "POST",
                data: rqData,
                url: mpGlobalUtils.createRequestPath("/Member/ChangeEnabledStatus_All?mallId=" + $("#Mall_ID").val()),
                success: function (res) {
                    App.showTips(res.success ? "恢复成功！" : res.Message);
                    searchData();
                },
                error: function (res) {
                    App.showTips('恢复失败，请重试!');
                }
            });
        }));
    }

    //执行禁用操作
    var changeDisabledStatus = function (id) {
        $('#divDisabled').modal('show');
        $("#UpdateUserStatusRemark").val('');
        $("#btnDisabled").unbind().bind("click", (function () {
            var rqData = {
                id: id,
                mallID: $("#Mall_ID").val(),
                remark: escape($("#UpdateUserStatusRemark").val())
            };

            $.ajax({
                type: "POST",
                data: rqData,
                url: mpGlobalUtils.createRequestPath("/Member/ChangeDisabledStatus_User"),
                success: function (res) {
                    App.showTips(res.success ? "冻结成功！" : res.Message);
                    searchData();
                },
                error: function (res) {
                    App.showTips('冻结失败，请重试!');
                }
            });
        }));
        $("#btnDisabledAll").unbind().bind("click", (function () {
            var rqData = {
                id: id,
                remark: escape($("#UpdateUserStatusRemark").val())
            };

            $.ajax({
                type: "POST",
                data: rqData,
                url: mpGlobalUtils.createRequestPath("/Member/ChangeDisabledStatus_All?mallId=" + $("#Mall_ID").val()),
                success: function (res) {
                    App.showTips(res.success ? "冻结成功！" : res.Message);
                    searchData();
                },
                error: function (res) {
                    App.showTips('冻结失败，请重试!');
                }
            });
        }));
    }


    return {
        init: function () {
            handleForm();
            searchData();
            // window.searchData = searchData;
            // window.changeDisabledStatus = changeDisabledStatus;
            // window.changeEnabledStatus = changeEnabledStatus;
            //window.showExport = showExport;
        },
        searchData: searchData,
        changeDisabledStatus: changeDisabledStatus,
        changeEnabledStatus: changeEnabledStatus
    };
}();