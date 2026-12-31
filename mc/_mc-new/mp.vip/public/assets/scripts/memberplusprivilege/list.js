// 渲染列表表格函数
var extStatusDict = {}

function renderMemberPlusPrivilegeTable(response) {
    console.log('response', response);
    
    // 处理不同格式的响应数据
    if (typeof response === 'string') {
        $('#divList').html(response);
        return;
    }

    // 如果返回的是JSON数据，使用Nunjucks模板渲染
    if (response && response.Code === 1) {
        var template = $('#MemberPlusPrivilegeListTemplate').html();
        let PrivilegeTypeMap = {
            1: '只展示',
            2: '第三方权益',
            3: '智能营销(自动发放类权益)',
            4: '主动领取',
            5: '参与资格类权益',
        }
        response.Data.list.forEach(i=>{
            i.PrivilegeTypeCN = PrivilegeTypeMap[i.PrivilegeType]
        })
        var templateData = {
            data: response.Data.list || [],
            extStatusDict: response.Data.extStatusDict || {},
            hasEdit: response.Data.hasEdit !== undefined ? response.Data.hasEdit : true,
            mallID: response.Data.mallID || $('#MallID').val() || 10296,
            memberRightSiteUrl: Menu.$memberRightSiteUrl
        };
        var strHtml = nunjucks.renderString(template, templateData);
        extStatusDict = response.Data.extStatusDict
        $('#divList').html(strHtml);  // 渲染整个表格结构

        // 初始化分页控件
        if (response.Data.totalCount) {
            $("#pageContainer").mcPager({
                pageIndex: response.Data.page,
                pageSize: response.Data.pageSize,
                className: "pagination",
                totalPageCount: response.Data.totalCount,
                ajaxProviderFormat: "searchData({0})"
            });
        }
        return;
    }

    $('#divList').html('<div class="tableinner fixed_table"><table class="table table-bordered table-hover"><tbody><tr><td style="text-align:center;">暂无数据</td></tr></tbody></table></div>');
}

var List = function () {
    var _MallID = $('#MallID').val();
    //搜索
    var searchData = function (pageIndex) {
        pageIndex = pageIndex || 1;

        var rqData = "mallID=" + _MallID;
        rqData += "&status=" + 1;
        rqData += "&pageIndex=" + pageIndex;
        rqData += "&pageSize=" + 20;
        rqData += "&jsfunc=searchData";

        var pageContent = $('#divList').closest('.portlet');
        App.blockUI(pageContent, false);

        $.ajax({
            type: "POST",
            data: rqData,
            url: "/api/vip/memberPlusPrivilege/listView",
            success: function (res) {
                App.unblockUI(pageContent);
                if (res) {
                    // 使用新的渲染函数处理响应数据
                    if (typeof renderMemberPlusPrivilegeTable === 'function') {
                        renderMemberPlusPrivilegeTable(res);
                    } else {
                        // 兼容旧格式，直接显示HTML
                        $('#divList').html(res);
                    }
                }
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
        $("#btnSearch").click(function () {
            searchData();
        });
    }

    var beginChangeStatus = function (id, status) {
        if (status) {
            changeEnabledStatus(id);
        }
        else {
            changeDisabledStatus(id);
        }
    }

    //启用
    var changeEnabledStatus = function (id) {
        $('#divEnabled').modal('show');
        $("#btnEnabled").unbind("click");
        $("#btnEnabled").one("click", (function () {
            changeStatus(_MallID, id, 1);
        }));
    }

    //禁用
    var changeDisabledStatus = function (id) {
        $('#divDisabled').modal('show');
        $("#btnDisabled").unbind("click");
        $("#btnDisabled").one("click", (function () {
            changeStatus(_MallID, id, 0);
        }));
    }

    //删除
    var beginDelete = function (id) {
        $('#divConfirm').modal('show');
        $("#btnConfirm").unbind("click");
        $("#btnConfirm").one("click", (function () {
            changeStatus(_MallID, id, -1);
        }));
    }

    var changeStatus = function (mallID, id, status) {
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
            mallID : mallID,
            id: id,
            status: status
        };
        $.ajax({
            type: "POST",
            data: JSON.stringify(rqData),
            contentType: 'application/json;charset=UTF-8',
            url: "/api/vip/api/memberPlusPrivilegeAPI/changeStatus",
            success: function (res) {
                App.showTips(res.m === 1 ? successMsg : res.err, 1500);
                searchData();
            },
            error: function (res) {
                App.showTips(errorMsg);
            }
        });
    }

    return {
        init: function () {
            handleForm();
            searchData();

            window.searchData = searchData;
        },
        changeEnabledStatus: changeEnabledStatus,
        changeDisabledStatus: changeDisabledStatus,
        beginChangeStatus: beginChangeStatus,
        beginDelete: beginDelete,
    };
}();