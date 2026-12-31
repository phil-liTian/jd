var AccountList = function () {

    /* 加载列表数据 */
    var getList = function (pageIndex) {
        var pageContent = $('#list');
        App.blockUI(pageContent, false);
        var postData = {
            MallID: $("#selMallID").val(),
            TransferAccountName: $("#txtTransferAccountName").val(),
            ChannelOrg: $("#selChannelOrg").val(),
            TransferChannelType: $("#selTransferChannelType").val(),
            AccountStatus: $("#selAccountStatus").val(),
            JsFunc: "AccountList.getList",
            PageIndex: (pageIndex == null) ? 1 : pageIndex,
            PageSize: App.PageSize
        };
        $.ajax({
            type: "POST",
            data: JSON.stringify(postData),
            contentType: "application/json",
            url: mpGlobalUtils.createRequestPath("/Account/ListView"),
            success: function (res) {
                App.unblockUI(pageContent);
                if (res && res.m === 1) {
                    // 表格数据
                    var data = {
                        dataList: res.d.data,
                        AccountStatus: {
                            Draft: 2,
                            Normal: 1,
                            Frozen: 4,
                            Delete: 8,
                            DraftDesc: '草稿',
                            NormalDesc: '正常',
                            FrozenDesc: '已冻结',
                            DeleteDesc: '已删除',
                        },
                        channelOrgDesc: {
                            1: '微信',
                            2: '云账户',
                        },
                        transferChannelTypeDesc: {
                            1: '微信企业付款到零钱',
                            2: '微信商家转账到零钱',
                            3: '云账户支付'
                        },
                        statusDesc: {
                            2: '草稿',
                            1: '正常',
                            4: '已冻结',
                            8: '已删除',
                        }
                    };

                    // 表格模板
                    mpGlobalUtils.renderNjkTemplate({
                        containerId: 'list',
                        templateId: 'list-template',
                        data: data,
                    });

                    // 表格分页
                    $("#pager").mcPager({
                        pageIndex: pageIndex,
                        pageSize: App.PageSize,
                        totalPageCount: res.d.totalCount,
                        className: "pagination",
                        ajaxProviderFormat: "AccountList.getList({0})"
                    });

                    fixedTableColumn('', '', 2);
                } else {
                    $('#list').html("暂无数据");
                }
            },
            error: function (res) {

            }
        });
    }

    /* 更改账号状态弹框 */
    var changeStatusDesc = function (id, status) {
        $("#hidTransferId").val(id);
        $("#hidStatus").val(status);
        var statusDesc = "";
        switch (status) {
            case 1:
                statusDesc = "正常";
                break;
            case 2:
                statusDesc = "草稿";
                break;
            case 4:
                statusDesc = "已冻结";
                break;
            case 8:
                statusDesc = "已删除";
                break;
        }
        statusDesc = "确认切换为" + statusDesc + "吗？";

        $("#div_Modify_Message").html(statusDesc);
        $("#div_Modify_Msg").modal('show');
    }
    /* 更改状态 */
    var changeStatus = function () {
        var postData = {
            id: $("#hidTransferId").val(),
            status: $("#hidStatus").val()
        }
        $.ajax({
            type: "POST",
            data: postData,
            url: mpGlobalUtils.createRequestPath("/Account/ModifyStatus"),
            success: function (res) {
                if (res && res.m === 1) {
                    $("#div_Modify_Msg").modal('hide');
                    getList(1);
                } else {
                    $("#div_Message").html("状态更改失败,请重试！");
                    $("#div_Msg").modal('show');
                }
            },
            error: function (res) {

            }
        });
    }

    /* 初始化数据 */
    var handForm = function () {

        /* 查询 */
        $("#btnSearch").click(function () {
            getList(1);
        });
        // 确认更改状态
        $("#btnModifyState").click(function () {
            changeStatus();
        })

        getList(1);
    }

    return {
        init: function () {
            handForm();
        },
        getList: getList,
        changeStatusDesc: changeStatusDesc
    };
}();