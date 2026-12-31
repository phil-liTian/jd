var Index = {
    //页数
    PageIndex: 1,
    //数量
    PageSize: 10,
    //分页数据
    PageData: [],
    //是否有编辑权限
    PermissionEdit: true,
    //应用密钥重置后过期时间(分钟)
    APPKeyExpireTime: 0,
    //初始化
    Init: function () {
        //初始日期
        $('.date-picker').datepicker({
            orientation: "right",
            autoclose: true,
            language: 'cn',
            clearBtn: true,
            format: 'yyyy-mm-dd'
        });
        Index.LoadData();

        $("#btnSearch").click(function () {
            Index.PageSelect(Index.PageIndex);
        });
    },

    /**
     * 分页查询
     * @param pageIndex 页数
     */
    PageSelect: function (pageIndex) {
        var pageContent = $('#list');
        App.blockUI(pageContent, false);
        var postData = {};
        //Index.PageIndex = pageIndex;
        postData.PageIndex = pageIndex; //Index.PageIndex;
        postData.PageSize = Index.PageSize;
        postData.MallID = Index.GetQueryString("mallID");
        // 使用 McShopID，避免 ShopID 被鉴权 Filter 判定冻结/删除商户
        postData.McShopID = $("#ddl_Shop").val();
        postData.IsInline = $("#ThirdParty").val();

        if ($("#ThirdParty").val() == "1") {
            postData.DevID = $("#CodeType").val();
        }

        if ($("#ThirdParty").val() == "2") {
            postData.TPSTID = $("#CodeType").val();
        }

        postData.ThirdPartyCode = $("#TPSTID").val();

        $.ajax({
            type: "Post",
            data: postData,
            url: "/API/ThirdParty/GetThirdPartyShopCodePageList_MP/",
            success: function (res) {
                App.unblockUI(pageContent);
                if (res.Code == 1) {
                    Index.PageData = res;
                    Index.LoadData();
                } else {
                    ShowError(res.Message);
                }
            },
            error: function (a, b, c) {
                App.unblockUI(pageContent);
            }
        });
    },

    //加载数据
    LoadData: function () {
        $("#tbody_Data").html("");
        if (Index.PageData.Data.length == 0) {
            $("#tbody_Data").append("<tr><td colspan=\"999\" style=\"text-align: center;\">暂无数据</td></tr>");
        }
        //加载分页
        $("#div_Page").html(Index.PageData.Page);
        //循环加载列表
        $(Index.PageData.Data).each(function (index, item) {
            var html = $($("#template_Web").text()).clone();
            html.find('td:eq(0)').html(item.ShopID);
            html.find('td:eq(1)').html(item.ShopName);
            html.find('td:eq(2)').html(item.IsInline ? "开发者" : "平台");
            html.find('td:eq(3)').html(item.IsInline ? item.DevID : item.TPSTID);
            html.find('td:eq(4)').html(item.IsInline ? item.DevName : item.TPSTName);
            html.find('td:eq(5)').html((item.ThirdPartyCode));
            html.find('td:eq(6)').html((moment(item.UpdateTime).format("YYYY-MM-DD HH:mm:ss")) + "," + item.UpdateName);

            //编辑
            html.find('td:eq(7) a:eq(0)').click(function () {

                $("#codeTypeUpdate option").remove();
                $("#codeTypeUpdate").append('<option value="">请选择</option>');

                if (item.IsInline)
                    Index.GetDeveloperInfos(3, item.IsInline ? item.DevID : item.TPSTID);
                else
                    Index.GetThirdPartySysTypes(3, item.IsInline ? item.DevID : item.TPSTID);

                $("#ddl_ShopUpdate").select2('val', item.ShopID);
                $("#thirdPartyUpdate").val(item.IsInline ? "1" : "2");
                //$("#codeTypeUpdate").val(item.IsInline ? item.DevID : item.TPSTID);
                $("#TPSTIDUpdate").val(item.ThirdPartyCode);

                Index.Update(item.ID, item.ThirdPartyCode);
            });
            //删除
            html.find('td:eq(7) a:eq(1)').click(function () {
                var thCode = item.IsInline ? item.DevName + "(" + item.DevID + ")" : item.TPSTName + "(" + item.TPSTID + ")"
                var msg = "确认要删除 " + item.ShopName + "(" + item.ShopID + ")" + " 与 " + thCode + " 的外部ID " + item.ThirdPartyCode + " 的关联吗?";
                ShowDeleteConfirm(msg, function () {
                    var PostData = {};
                    PostData.Id = item.ID;
                    PostData.MallID = Index.GetQueryString("mallID");
                    $.ajax({
                        type: "Post",
                        data: PostData,
                        url: "/API/ThirdParty/DeleteThirdPartyShopCode/",
                        success: function (res) {
                            ShowError(res.Message);
                            if (res.Code == 1) {
                                setTimeout(function () {
                                    //window.location.reload();
                                    Index.PageSelect(Index.PageIndex);
                                    $('#div_Delete_Confirm').modal('hide'); 
                                }, 2000);
                            }
                        },
                        error: function (a, b, c) {
                            App.unblockUI(pageContent);
                        }
                    });
                });
            });

            if ($("#isEdit").val() != "1") {
                html.find('td:eq(7)').hide();
                $("#oper").hide();
            }

            $("#tbody_Data").append(html);
        });
    },

    //获取开发者
    GetDeveloperInfos: function (flag, id) {
        var postData = {};
        postData.MallID = Index.GetQueryString("mallID");
        $.ajax({
            type: "Post",
            data: postData,
            url: "/API/ThirdParty/GetDeveloperInfoList/",
            success: function (res) {
                if (res.Code == 1) {
                    var html = "";
                    $(res.Data).each(function (index, item) {
                        html += "<option value='" + item.ID + "'>" + item.Name + " (" + item.ID + ")" + "</option>";
                    });
                    if (flag == 1) {
                        $("#CodeType").append(html)
                    }
                    if (flag == 2) {
                        $("#codeTypeAdd").append(html)
                    }
                    if (flag == 3) {
                        $("#codeTypeUpdate").append(html)
                        $("#codeTypeUpdate").val(id);
                    }
                } else {
                    ShowError(res.Message);
                }
            },
            error: function (a, b, c) {
                App.unblockUI(pageContent);
            },
        });
    },

    //获取第三方系统类型
    GetThirdPartySysTypes: function (flag, id) {
        $.ajax({
            type: "Post",
            url: "/API/ThirdParty/GetThirdPartySysType/",
            success: function (res) {
                if (res.Code == 1) {
                    var html = "";
                    $(res.Data).each(function (index, item) {
                        html += "<option value='" + item.ID + "'>" + item.Name + " (" + item.ID + ")" + "</option>";
                    });
                    if (flag == 1) {
                        $("#CodeType").append(html);
                    }
                    if (flag == 2) {
                        $("#codeTypeAdd").append(html);
                    }
                    if (flag == 3) {
                        $("#codeTypeUpdate").append(html);
                        $("#codeTypeUpdate").val(id);
                    }
                } else {
                    ShowError(res.Message);
                }
            },
            error: function (a, b, c) {
                App.unblockUI(pageContent);
            },
        });
    },

    ConditionShow: function () {
        var thirdParty = $("#ThirdParty").val();
        if (thirdParty == "") {
            $("#CodeType").hide();
            $("#external").hide();
        } else {
            $("#CodeType").show();
            $("#CodeType option").remove();
            $("#CodeType").append('<option value="">请选择</option>');
            if (thirdParty == 1) {
                Index.GetDeveloperInfos(1);
                if ($("#CodeType").val() == "")
                    $("#external").hide();
                else
                    $("#external").show();
            } if (thirdParty == 2) {
                Index.GetThirdPartySysTypes(1);
                if ($("#CodeType").val() == "")
                    $("#external").hide();
                else
                    $("#external").show();
            }
        }
    },

    ExternalShow: function () {
        var thirdParty = $("#CodeType").val();
        if (thirdParty == "") {
            $("#external").hide();
        } else {
            $("#external").show();
        }
    },

    Add: function () {

        var submit = false;

        //检查提交数据的正确性
        if (Index.CheckAddPostData()) {
            return;
        }
        var PostData = {};
        PostData.MallID = Index.GetQueryString("mallID");
        PostData.ShopID = $("#ddl_ShopAdd").val();

        if ($("#thirdPartyAdd").val() == 1) {
            PostData.IsInline = "1";
            PostData.DevID = $("#codeTypeAdd").val();
        }
        if ($("#thirdPartyAdd").val() == 2) {
            PostData.IsInline = "2";
            PostData.TPSTID = $("#codeTypeAdd").val();
        }

        PostData.ThirdPartyCode = $("#TPSTIDAdd").val();

        if (submit)
            return;

        $.ajax({
            type: "Post",
            data: { ThirdPartyCode: PostData.ThirdPartyCode, MallID: PostData.MallID, IsInline: PostData.IsInline, DevID: PostData.DevID, TPSTID: PostData.TPSTID },
            url: "/API/ThirdParty/GetListExist/",
            success: function (res) {
                submit = true;
                if (res.Data.length > 0) {
                    ShowError2($("#codeTypeAdd option:selected").text() + " 已与 " + res.Data[0].ShopName + "(" + res.Data[0].ShopID + ")" + " 关联，无法再次关联到别的商户，如要更改关联商户，请先删除原关联！");

                } else {
                    $.ajax({
                        type: "Post",
                        data: PostData,
                        asyn: false,
                        url: "/API/ThirdParty/AddThirdPartyShopCode/",
                        success: function (res) {

                            ShowError(res.Message);

                            if (res.Code == 1) {
                                setTimeout(function () {
                                    //window.location.reload();
                                    Index.PageSelect(Index.PageIndex);
                                    $('#divAddThirdParty').modal('hide');
                                }, 2000);
                            }
                        },
                        error: function (a, b, c) {
                            App.unblockUI(pageContent);
                        }
                    });
                }
            },
        });
    },

    GetListExist: function (postData) {
        $.ajax({
            type: "Post",
            data: postData,
            url: "/API/ThirdParty/GetListExist/",
            success: function (res) {
                return res.Data.length > 0;
            },
        });
    },

    DeleteAllThirdPartyShopCode: function () {

        var postData = {};
        postData.MallID = Index.GetQueryString("mallID");
        // 列表预查询用 McShopID，避免 ShopID 被鉴权 Filter 拦截
        postData.McShopID = $("#ddl_Shop").val();
        postData.IsInline = $("#ThirdParty").val();

        if ($("#ThirdParty").val() == "1") {
            postData.DevID = $("#CodeType").val();
        }
        if ($("#ThirdParty").val() == "2") {
            postData.TPSTID = $("#CodeType").val();
        }

        postData.ThirdPartyCode = $("#TPSTID").val();

        $.ajax({
            type: "Post",
            data: postData,
            url: "/API/ThirdParty/GetThirdPartyShopCodePageList_MP/",
            success: function (res) {
                if (res.Code == 1) {
                    ShowDeleteConfirm("确认要批量删除查询到的 " + res.Count + " 条记录对应的关联吗?删除后无法恢复，请谨慎操作！", function () {
                        // 删除接口仍按条件字段删除；ShopID 会触发 Filter，故同样传 McShopID 并在服务端映射
                        var deleteData = $.extend({}, postData);
                        $.ajax({
                            type: "Post",
                            data: deleteData,
                            url: "/API/ThirdParty/DeleteAllThirdPartyShopCode/",
                            success: function (res) {
                                ShowError(res.Message);
                                if (res.Code == 1) {
                                    setTimeout(function () {
                                        window.location.reload();
                                    }, 2000);
                                }
                            },
                            error: function (a, b, c) {
                                App.unblockUI(pageContent);
                            }
                        });
                    });
                } else {
                    ShowError(res.Message);
                }
            },
        });
    },

    Update: function (id, thId) {

        $("#divUpdateThirdParty").modal();

        // 必须先 off：每次点「编辑」都会进入本方法；若重复 bind，保存时会按历史闭包里的多个 ID 连续更新多条
        $("#btnUpdate").off("click.updateShopCode").on("click.updateShopCode", function () {

            //检查提交数据的正确性
            if (Index.CheckUpdatePostData()) {
                return;
            }

            var PostData = {};
            PostData.MallID = Index.GetQueryString("mallID");
            PostData.ID = id;
            PostData.ShopID = $("#ddl_ShopUpdate").val();

            if ($("#thirdPartyUpdate").val() == 1) {
                PostData.IsInline = "1";
                PostData.DevID = $("#codeTypeUpdate").val();
            }
            if ($("#thirdPartyUpdate").val() == 2) {
                PostData.IsInline = "2";
                PostData.TPSTID = $("#codeTypeUpdate").val();
            }

            PostData.ThirdPartyCode = $("#TPSTIDUpdate").val().trim();

            $.ajax({
                type: "Post",
                data: { ThirdPartyCode: PostData.ThirdPartyCode, MallID: PostData.MallID, IsInline: PostData.IsInline, DevID: PostData.DevID, TPSTID: PostData.TPSTID },
                url: "/API/ThirdParty/GetListExist/",
                success: function (res) {
                    var newCode = $("#TPSTIDUpdate").val().trim();
                    // 判重时排除当前正在编辑的记录，避免未改外部ID时误报「已关联」
                    var conflictList = (res.Data || []).filter(function (x) { return x.ID != id; });

                    if (thId == newCode) {
                        $.ajax({
                            type: "Post",
                            data: PostData,
                            url: "/API/ThirdParty/UpdateThirdPartyShopCode/",
                            success: function (res) {

                                ShowError(res.Message);

                                if (res.Code == 1) {
                                    setTimeout(function () {
                                        //window.location.reload();
                                        Index.PageSelect(Index.PageIndex);
                                        $('#divUpdateThirdParty').modal('hide');
                                    }, 2000);
                                }
                            },
                            error: function (a, b, c) {
                                App.unblockUI(pageContent);
                            }
                        });
                    } else if (conflictList.length > 0) {
                        ShowError2($("#codeTypeUpdate option:selected").text() + " 已与 " + conflictList[0].ShopName + "(" + conflictList[0].ShopID + ")" + " 关联，无法再次关联到别的商户，如要更改关联商户，请先删除原关联！");
                    } else {
                        ShowDeleteConfirm($("#ddl_ShopUpdate option:selected").text() + " 与 " + $("#codeTypeUpdate option:selected").text() + " 已关联外部ID " + thId + " 确认要修改为 " + $("#TPSTIDUpdate").val() + " 吗?", function () {
                            $.ajax({
                                type: "Post",
                                data: PostData,
                                url: "/API/ThirdParty/UpdateThirdPartyShopCode/",
                                success: function (res) {

                                    ShowError(res.Message);

                                    if (res.Code == 1) {
                                        setTimeout(function () {
                                            //window.location.reload();
                                            Index.PageSelect(Index.PageIndex);
                                            $('#divUpdateThirdParty').modal('hide'); 
                                            $('#div_Delete_Confirm').modal('hide'); 
                                        }, 2000);
                                    }
                                },
                                error: function (a, b, c) {
                                    App.unblockUI(pageContent);
                                }
                            });
                        });
                    }
                },
            });
        });
    },

    CheckAddPostData: function () {
        //var ddl_Shop = $("#ddl_ShopAdd").find('option:selected').text();;
        //var thirdParty = $("#thirdPartyAdd").find('option:selected').text();;
        //var codeTypeAdd = $("#codeTypeAdd").find('option:selected').text();;

        var ddl_Shop = $("#ddl_ShopAdd").val();
        var thirdParty = $("#thirdPartyAdd").val();
        var codeTypeAdd = $("#codeTypeAdd").val();
        var tPSTIDAdd = $("#TPSTIDAdd").val();

        if (ddl_Shop == "") {
            ShowError("请选择【商户】");
            return true;
        }
        if (thirdParty == "") {
            ShowError("请选择【第三方类型】");
            return true;
        }
        if (codeTypeAdd == "") {
            ShowError("请选择【第三方名称】");
            return true;
        }
        if (tPSTIDAdd.trim() == "") {
            ShowError("请选择【外部ID】");
            return true;
        }
        return false;
    },

    CheckUpdatePostData: function () {
        //var ddl_Shop = $("#ddl_ShopAdd").find('option:selected').text();;
        //var thirdParty = $("#thirdPartyAdd").find('option:selected').text();;
        //var codeTypeAdd = $("#codeTypeAdd").find('option:selected').text();;

        var ddl_Shop = $("#ddl_ShopUpdate").val();
        var thirdParty = $("#thirdPartyUpdate").val();
        var codeTypeAdd = $("#codeTypeUpdate").val();
        var tPSTIDUpdate = $("#TPSTIDUpdate").val();

        if (ddl_Shop == "") {
            ShowError("请选择【商户】");
            return true;
        }
        if (thirdParty == "") {
            ShowError("请选择【第三方类型】");
            return true;
        }
        if (codeTypeAdd == "") {
            ShowError("请选择【第三方名称】");
            return true;
        }
        if (tPSTIDUpdate.trim() == "") {
            ShowError("请填写【外部ID】");
            return true;
        }
        return false;
    },

    GetQueryString: function (name) {
        var reg = new RegExp("(^|&)" + name + "=([^&]*)(&|$)");
        var r = window.location.search.substr(1).match(reg);
        if (r != null) return unescape(r[2]); return null;
    },

    SearchData: function () {
        window.location.reload();
    },
};