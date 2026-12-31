var Edit = function () {
    /* 
     加载角色信息
    */
    var InitRoleData = function () {
        var pageContent = $('#rolediv_List');
        if ($("#hidID").val() != "0") {
            pageContent = $('#form_AppType');
        }
        App.blockUI(pageContent, false);
        $.ajax({
            type: "Post",
            data: {},
            url: "/API/OpenRole/GetValidListByDevID?devId=" + $("#hidDevID").val(),
            success: function (res) {
                if (res.Code != 1) {
                    ShowError(res.Message);
                    App.unblockUI(pageContent);
                    return;
                }
                $("#rolediv_List").html("");
                $(res.Data).each(function (index, item) {
                    $("#rolediv_List").append(CreateRoleListHtml(item.ID, item.RoleName));
                });

                if ($("#hidID").val() != "" && $("#hidID").val() != "0") {
                    InitUpdateData($("#hidID").val());
                }

                Tools.handleUniform();

                App.unblockUI(pageContent);
            },
            error: function (a, b, c) {
                App.unblockUI(pageContent);
            }
        });
    }
    /* 
     初始修改应用类型数据
    */
    var InitUpdateData = function (id) {
        var pageContent = $('#rolediv_List');
        var PostData = {};
        PostData.Id = id;
        $.ajax({
            type: "Post",
            data: PostData,
            url: "/API/AppType/GetListById_Async?Id=" + id,
            success: function (res) {
                if (res.Code != 1) {
                    ShowError(res.Message);
                    App.unblockUI(pageContent);
                    return;
                }

                $("#txt_Name").val(res.Data.Name);

                $(res.Data.RoleIDList).each(function (index, item) {
                    Tools.doChecked("cb_role_id_" + item, true);
                });


                App.unblockUI(pageContent);
            },
            error: function (a, b, c) {
                App.unblockUI(pageContent);
            }
        });
    }

    /* 
     创建角色列表Html
    */
    var CreateRoleListHtml = function (acID, acName) {
        var html = $($("#appTypeRole_Temp").text()).clone();
        html.find('span:eq(0)').text(acName);
        html.find('input:eq(0)').attr("id", "cb_role_id_" + acID);
        html.find('input:eq(0)').attr("value", acID);
        return html;
    }

    //检查提交数据的正确性
    var CheckPostData = function () {
        if ($("#txt_Name").val().trim() == "") {
            ShowError("[类型名称]不能为空！");
            return false;
        }
        if ($("input[name='RoleIDList']:checked").length == 0) {
            ShowError("[现有角色]至少选择一个！");
            return false;
        }
        return true;
    }

    /* 
     保存数据
    */
    var DataSubmit = function () {
        if (CheckPostData()) {
            var pageContent = $('#form_AppType');
            App.blockUI(pageContent, false);
            if (pageContent.validate().form()) {
                var formJson = pageContent.serializeObject();
                formJson.RoleIDList = formJson.RoleIDList.split(',');
                formJson.DeveloperInfoID = Tools.GetParam("DevID") == null ? 0 : Tools.GetParam("DevID");

                var url = "/API/AppType/AddAppType/";
                if ($("#hidID").val() != "" && $("#hidID").val() != "0")
                {
                    url = "/API/AppType/UpdateAppType/";
                }
                $.ajax({
                    type: "Post",
                    data: formJson,
                    url: url,
                    success: function (res) {
                        ShowError(res.Message);
                        App.unblockUI(pageContent);
                        if (res.Code == 1) {
                            setTimeout(function () {
                                window.location.href = Menu.siteUrl+"AppType/List?DevID=" + (Tools.GetParam("DevID") == null ? 0 : Tools.GetParam("DevID"));
                            }, 2000);
                        }
                    },
                    error: function (a, b, c) {
                        App.unblockUI(pageContent);
                    }
                });
            }
        }
    }


    return {

        Init: function () {
            InitRoleData();

            $("#btn_Save").click(function () {
                DataSubmit();
            });

        }
    }
}();