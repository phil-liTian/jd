var List = function () {
    var sortField = "";
    var sortDir = "";
    var pageContent = $('#divList');

    var getList = function (pageIndex) {
        
        // 校验
        var keyWord = $("#Name").val() || "";
        var regex = /^[\d|A-z|\u4E00-\u9FFF]+$/i;
        //if (keyWord!==""&&!regex.test(keyWord)) {
        //    App.showTips("应用名称不可以输入特殊字符");
        //    return false;
        //}

        var postData = {
            pageIndex: pageIndex || 1,
            pageSize: 20,
            jsFunc: "List.getList",
            name: $("#Name").val() || "",
            status: $("#Status").val(),
            pluginTypeID: $("#PluginTypeID").val(),
            twoPluginTypeID:$("#TwoPluginTypeID").val(),
            sortBy: sortField,
            sortDir: sortDir
        };

        App.blockUI(pageContent.closest('.portlet'), false);

        $.ajax({
            type: "POST",
            data: postData,
            async: false,
            url: "/PlugIn/ListView",
            success: function (res) {
                App.unblockUI(pageContent.closest('.portlet'));

                if (res != null && res != "") {
                    $("#divList").html(res);
                    // 排序样式
                    if (sortField !== "" && sortDir !== "") {
                        $("th[data-field='" + sortField + "']").removeClass("sorting").addClass("sorting_" + sortDir);
                    }
                }
                //fixedTableColumn();
            },
            error: function (res) {
                App.unblockUI(pageContent.closest('.portlet'));
                App.showTips('操作失败，请重试！');
            }
        });
    };

    var handleForm = function () {

        $('#Name').keypress(function (e) {
            if (e.which == 13) {
                getList();
            }
        });

        $("#btnSearch").click(function () {
            getList();
        });

        $("#btnUpdateConfirm").click(function () {
            postUpdateRank();
        });

        $("#PluginTypeID").on("change", function () {
            twoPluginTypeData($(this).val());
        });

        $("#chkAll").click(function () {
            var chk = $("#divList  .chkId");
            if ($(this).is(':checked')) {
                $(chk).prop('checked', true);
            }
            else {
                $(chk).prop('checked', false);
            }
        })


    }

    var updateRank = function(id,rank)
    {
        $("#rid").val(id);
        $("#Rank").val(rank);
        $('#divModal').modal('show');
    }

    var AdjustStatus = function (status) {
        var sta = "";
        if (status == 1) {
            sta = "启用";
        } else if (status == -2) {
            sta = "下架";
        }
        var arrData = [];
        $("#divList  .chkId").each(function (k, v) {
            if ($(v).is(':checked')) {
                arrData.push($(v).val());
            }
        });
        if (arrData.length <= 0) {
            App.showTips("请勾选应用项。");
        }
        else {
            if (confirm("确认是否批量" + sta + "应用?")) {
                $.ajax({
                    type: "POST",
                    data: { status: status, ids: arrData },
                    url: "/Plugin/BatchUpdateStatus",
                    success: function (res) {
                        if (res != null && res != "" && res.success) {
                            App.showTips("状态变更成功！");
                            getList();
                        }
                        else {
                            App.showTips(res.err);
                        }
                    },
                    error: function (res) {
                        App.showTips("禁用失败，请重试!");
                    }
                });

            }
        }
    };

    var updatePlugInStatus = function(id,status)
    {
        $("#commOperDiv").show();
        $("#delOperDiv").hide();
        $("#rid").val(id);
        
        $("input[name='PlugInStatusRadio']").attr("checked", '').parent().removeClass("checked");
        $("input[name='PlugInStatusRadio'][value='" + status + "']").attr("checked", 'checked').parent().addClass("checked");
        if (status === -1)
        {
            return;
        }
        $('#divModal').modal('show');
    }
    var delPlugin = function (id, status)
    {
        $("#rid").val(id);
        $("input[name='PlugInStatusRadio'][value='" + status + "']").attr("checked", 'checked').parent().addClass("checked");
        $("#commOperDiv").hide();
        $("#delOperDiv").show();
        $('#divModal').modal('show');
    }


    var postUpdateRank = function () {
        App.blockUI(pageContent, false);
        if ($("#Rank").val() == "" || $("#Rank").val()==null)
        {
            App.unblockUI(pageContent);
            App.showTips("请输入权重");
            return false;
        }
        else if (parseInt($("#Rank").val()) < 0 || !/^-?\d+$/.test($("#Rank").val()))
        {
            App.unblockUI(pageContent);
            App.showTips("排序权重必须是大于等于0的正整数");
            return false;
        }
        $.ajax({
            type: "POST",
            data: { "id": $("#rid").val(), "rank": $("#Rank").val() },
            async: false,
            url: "/PlugIn/UpdateRank",
            success: function (res) {
                App.unblockUI(pageContent);
                $('#divModal').modal('hide');
                if (res != null && res.success) {
                    getList();
                }
                else
                {
                    App.showTips(res.message);
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);
                App.showTips('操作失败，请重试！');
            }
        });
    }

    var plugInStatusUpdate = function () {

        var currOperStatus = $("input[name='PlugInStatusRadio']:checked").val();
        var id = $("#rid").val();
        if (currOperStatus == -1)
        {
            // 校验
            var removeRemark = $("#RemoveRemark").val() || "";
            var regex = /^[\d|A-z|\u4E00-\u9FFF]+$/i;
            if (removeRemark !== "" && !regex.test(removeRemark)) {
                App.showTips("应用名称不可以输入特殊字符");
                return false;
            }
            if (removeRemark.length > 200)
            {
                App.showTips("最多可输入200个字符");
                return false;
            }
        }
        if (confirm("是否确定修改应用状态?"))
        {

            App.blockUI(pageContent, false);

            $.ajax({
                type: "POST",
                data: { "id": id, "status": currOperStatus, "remark": $("#RemoveRemark").val() },
                async: false,
                url: "/PlugIn/UpdateStatus",
                success: function (res) {
                    App.unblockUI(pageContent);
                    $('#divModal').modal('hide');
                    if (res != null && res.success) {
                        App.showTips(status == -1?"删除成功":"操作成功", 1000, function () {
                            setTimeout(function () { getList(); }, 200);
                        });
                    }
                    else {
                        App.showTips(res.message);
                    }
                },
                error: function (res) {
                    App.unblockUI(pageContent);
                    App.showTips('操作失败，请重试！');
                }
            });
        }
    }

    var sortBy = function (target,field)
    {
        sortField = field;
        // 当前排序
        sortDir = $(target).hasClass("sorting_desc") ? "asc" : "desc";
        getList();
    }


    var twoPluginTypeData = function (id) {
        $("#TwoPluginTypeID").html("");
        $.ajax({
            type: "POST",
            data: { Id: id },
            async: false,
            url: "/PlugIn/TwoPluginTypeList",
            success: function (res) {
                App.unblockUI(pageContent);
                if (res.code == 1) {
                    var html = " <option value=''>全部</option>";
                    for (var i = 0; i < res.data.length; i++) {
                        html += " <option value= '" + res.data[i].ID + "'  >" + res.data[i].Name + "</option>";
                    }

                    $("#TwoPluginTypeID").append(html);
                }
                else {
                    App.showTips(res.msg);
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);
                App.showTips('二级分类信息获取失败');
            }
        });

    }

    var downLoadImg = function (pluginID,pluginName,url) {

        window.location.href = "/PlugIn/DownLoadImg?pluginID=" + pluginID + "&pluginName=" + pluginName + "&url=" + url;
    }



    return {
        init: function () {
            getList();
            handleForm();
        },
        getList: getList,
        plugInStatusUpdate: plugInStatusUpdate,
        updateRank: updateRank,
        sortBy: sortBy,
        updatePlugInStatus: updatePlugInStatus,
        delPlugin: delPlugin,
        downLoadImg: downLoadImg,
        AdjustStatus: AdjustStatus
    };
}();