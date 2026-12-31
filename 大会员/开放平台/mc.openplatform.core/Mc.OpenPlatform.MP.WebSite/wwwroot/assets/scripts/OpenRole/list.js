var List = function () {
    var form = $('#formRank');
    var getList = function (pageIndex) {
        var pageContent = $('#tbody_List');
        App.blockUI(pageContent, false);
        var postData = {
            //param: {                
            //}
            RoleName: $("#txt_RoleName").val(),
            JsFunc: "List.getList",
            PageSize: App.PageSize,
            PageIndex: pageIndex == null ? 1 : pageIndex
        }
        $.ajax({
            type: "post",
            data: postData,
            url: "/API/OpenRole/GetRoleList/",
            success: function (res) {
                if (res.Code != 1) {
                    ShowError(res.Message);
                    App.unblockUI(pageContent);
                } else {
                    App.unblockUI(pageContent);
                    if (res.Code == 1 && res.Data.length >= 0) {
                        var template = $("#roleListTemp").html();//roleItemStr();//
                        var html = new EJS({ text: template }).render({ tempList: res.Data });
                        $("#tbody_List").html(html);
                        $("#page_List").html(res.Page);
                    } else {
                        var str = '<tr><td colspan="999" style="text-align: center;">暂无数据</td></tr>';
                        $("#tbody_List").html(str);
                    }
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);
                //alert("获取列表失败");
            }
        });
    }

    //编辑保存排序权重
    var postData = function () {
        var re = /^[0-9]+.?[0-9]*$/;
        if ($("#Rank").val() == "" || !re.test($("#Rank").val())) {
            App.showTips('请输入数字排序权重!', 2500);
            return;
        }
        var pageContent = $('form');
        App.blockUI(pageContent, false);

        $.ajax({
            type: "post",
            async: false,
            data: {},
            url: "/API/OpenRole/UpdateRank?id=" + $("#ID").val() + "&rank=" + $("#Rank").val(),
            success: function (res) {
                App.unblockUI(pageContent);
                if (res != null && res != "") {
                    if (res.Code==1) {
                        $('#divShowRank').modal('hide');
                        App.showTips("保存成功！", 1500, function () {
                            //加载列表
                            getList();
                        });
                    }
                    else {
                        App.showTips(res.Message, 2500);
                    }
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);

                App.showTips('保存失败，请重试!');
            }
        });
    }
    //
    var updateRole = function (id) {
        location.href = Menu.siteUrl + "OpenRole/Edit?id=" + id;
    }
    var queryRole = function (id) {
        location.href = Menu.siteUrl + "OpenRole/Query?id=" + id;
    }
    var updateRank = function (id, rank) {
        $("#ID").val(id);
        $("#Rank").val(rank);
        $('#divShowRank').modal('show');
    }

    //dfd
    var roleItemStr = function () {
        var str = '<%if(tempList.length>0){for( var i = 0 ;i < tempList.length ; i++){var roleItem=tempList[i];%><tr><td style="text-align:center;width:66px;"><%=roleItem.ID %></td><td style="text-align:center;"><%=roleItem.RoleName %></td><td><%=roleItem.RoleDesc %></td><td style="text-align:center;"><%=roleItem.CreateName %></td><td style="text-align:center;"><%=roleItem.CreateTime %></td><td style="text-align:center;"><%=roleItem.LastUpdator %></td><td style="text-align:center;"><%=roleItem.LastUpdateTime %></td><td style="text-align:center;"><%=roleItem.StatusDesc %></td><td style="text-align:center;"><%if(roleItem.Status==1){%><a class="btn default btn-xs purple" href="javascript:;" onclick="List.updateRole(<%=roleItem.ID %>)"><i class="icon-edit"></i>编辑 </a><a class="btn default btn-xs black" href="javascript:;" onclick="List.FreezeRole(<%=roleItem.ID %>)"><i class="icon-trash"></i>冻结 </a><%}else{ %><a class="btn default btn-xs black" href="javascript:;" onclick="List.RecoverRole(<%=roleItem.ID %>)"><i class="icon-trash"></i>启用 </a> <%} %> </td></tr><%}}else{%><tr> <td colspan="999" style="text-align: center;">暂无数据</td></tr><%}%>';
        return str;
    }


    ///冻结
    var FreezeRole = function (id) {
        if (confirm("确定要冻结该角色吗")) {
            var pageContent = $('#tbody_List');
            App.blockUI(pageContent, false);
            $.ajax({
                type: "post",
                data: {},
                url: "/API/OpenRole/FreezeById?id=" + id,
                success: function (res) {
                    if (res.Code != 1) {
                        ShowError(res.Message);
                        App.unblockUI(pageContent);
                    } else {
                        ShowError(res.Message);
                        App.unblockUI(pageContent);
                        location.href = Menu.siteUrl + "OpenRole/List";
                    }
                },
                error: function (res) {
                    App.unblockUI(pageContent);
                    //alert("获取列表失败");
                }
            });

        }
    }

    //启用
    var RecoverRole = function (id) {
        if (confirm("确定要启用该角色吗")) {
            var pageContent = $('#tbody_List');
            App.blockUI(pageContent, false);
            $.ajax({
                type: "post",
                data: {},
                url: "/API/OpenRole/RecoverById?id=" + id,
                success: function (res) {
                    if (res.Code != 1) {
                        ShowError(res.Message);
                        App.unblockUI(pageContent);
                    } else {
                        ShowError(res.Message);
                        App.unblockUI(pageContent);
                        location.href = Menu.siteUrl + "OpenRole/List";
                    }
                },
                error: function (res) {
                    App.unblockUI(pageContent);
                    //alert("获取列表失败");
                }
            });

        }
    }


    var handForm = function () {
        getList();

        $("#btnSearch").click(function () {
            getList(1);
        })
        $('#btnConfirm').click(function () {
            postData();
        });
    }

    return {
        Init: function () {
            handForm();
        },
        getList: getList,
        FreezeRole: FreezeRole,
        updateRole: updateRole,
        queryRole: queryRole,
        RecoverRole: RecoverRole,
        updateRank: updateRank
    }
}();
