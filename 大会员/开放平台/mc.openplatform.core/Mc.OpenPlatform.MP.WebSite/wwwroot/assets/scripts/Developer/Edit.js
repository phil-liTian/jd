/// <reference path="../../plugins/jquery-2.2.4.min.js" />
/// <reference path="../app.js" />
/// <reference path="../_Layout.js" />
/// <reference path="../../plugins/Jquery.json.js" />
/// <reference path="../DataDict.js" />

var Edit = {
    //权限分类DIV，ID名称
    divIDName_AC: "div_AC_",
    //权限DIV集合，ID名称
    divIDName_AC_List: "div_AC_List_",
    //权限DIV，ID名称
    divIDName_A: "div_A_",
    //权限多选框，ID名称
    checkedIDName: "cb_A_",
    //是否为修改页面
    IsUpdate: false,
    //初始化
    Init: function () {
        if (Tools.GetParam("DevID") == null) {
            $("#btn_Save").click(function () {
                Edit.Add();
            });
        } else {
            Edit.IsUpdate = true;
            $("#btn_Save").click(function () {
                Edit.Update();
            });
        }
        Edit.InitRoleData();
        Edit.InitCheckSensitive(Tools.GetParam("DevID"));
        //Edit.InitAuthorityData();
    },
    ///创建角色列表Html
    CreateRoleListHtml: function (acID, acName, RoleDesc) {
        var html = $($("#template_Role").text()).clone();
        html.find('span:eq(0)').text(acName);
        html.find('input:eq(0)').attr("id", "cb_role_id_" + acID);

        html.find('span:eq(0)').attr("title", RoleDesc);
        html.find('input:eq(0)').attr("value", acID);
        return html;
    },
    //查询角色列表
    InitRoleData: function () {
        var pageContent = $('#div_AuthorityList');
        if (Edit.IsUpdate) {
            pageContent = $('#form_Developer');
        }
        App.blockUI(pageContent, false);
        $.ajax({
            type: "Post",
            data: {},
            url: "/API/OpenRole/GetValidList/",
            success: function (res) {
                if (res.Code != 1) {
                    ShowError(res.Message);
                    App.unblockUI(pageContent);
                    return;
                }
                $("#rolediv_List").html("");
                var html = "";
                $(res.Data).each(function (index, item) {
                    $("#rolediv_List").append(Edit.CreateRoleListHtml(item.ID, item.RoleName,item.RoleDesc));
                });
                if (Edit.IsUpdate) {
                    Edit.InitUpdateData();
                }

                Tools.handleUniform();

                App.unblockUI(pageContent);
            },
            error: function (a, b, c) {
                App.unblockUI(pageContent);
            }
        });
    },
    //初始化权限数据
    InitAuthorityData: function () {
        var pageContent = $('#div_AuthorityList');
        if (Edit.IsUpdate) {
            pageContent = $('#form_Developer');
        }
        App.blockUI(pageContent, false);
        $.ajax({
            type: "Post",
            data: {},
            url: "/API/Authority/GetAuthorityClassifyAndAuthority/",
            success: function (res) {
                if (res.Code != 1) {
                    ShowError(res.Message);
                    App.unblockUI(pageContent);
                    return;
                }
                //循环加载权限分类数据
                $(res.Data).each(function (index, item) {
                    var html_AC = Edit.CreateAuthorityClassifyHtml(item.ACID, item.ACName);
                    //循环加载权限数据
                    $(item.AuthorityList).each(function (index1, item1) {
                        var html_Authority = Edit.CreateAuthorityHmtl(item1.AuthID, item1.AuthName, item1.APIName, item.ACID);
                        html_AC.find('div:eq(4)').append(html_Authority);
                    });
                    $("#div_AuthorityList").append(html_AC);
                });
                Tools.handleUniform();
                if (Edit.IsUpdate) {
                    Edit.InitUpdateData();
                } else {
                    App.unblockUI(pageContent);
                }
            },
            error: function (a, b, c) {
                App.unblockUI(pageContent);
            }
        });
    },
    /**
     * 创建权限分类html
     * @param acID 权限分类ID
     * @param acName 权限分类名称
     */
    CreateAuthorityClassifyHtml: function (acID, acName) {
        var html = $($("#template_AuthorityClassify").text()).clone();
        html.attr("id", Edit.divIDName_AC + acID);
        html.find('span:eq(0)').text(acName);
        html.find('div:eq(3)').attr("id", Edit.divIDName_AC_List + acID);
        return html;
    },
    /**
     * 创建权限html
     * @param authID 权限ID
     * @param authName 权限名称
     * @param apiName 接口名称
     * @param acID 权限分类ID
     */
    CreateAuthorityHmtl: function (authID, authName, apiName, acID) {
        var html = $($("#template_Authority").text()).clone();
        html.attr("id", Edit.divIDName_A + authID);
        html.find('input:eq(0)').attr("id", Edit.checkedIDName + authID);
        html.find('input:eq(0)').attr("value", authID);
        html.find('span:eq(0)').text(authName);
        html.find('span:eq(1)').text(apiName);
        html.find('div:eq(3)').attr("id", Edit.divIDName_A + authID);
        return html;
    },
    //检查提交数据的正确性
    CheckPostData: function () {
        if ($("#txt_Name").val().trim() == "") {
            ShowError("[第三方名称]不能为空！");
            return false;
        }
        if ($("#txt_Desc").val().trim() == "") {
            ShowError("[第三方简介]不能为空！");
            return false;
        }
        //if ($("input[name='AuthIDList']:checked").length == 0) {
        //    ShowError("[授权接口]至少选择一个！");
        //    return false;
        //}
        if ($("input[name='RoleIDList']:checked").length == 0) {
            ShowError("[选择角色]至少选择一个！");
            return false;
        }
        return true;
    },
    //提取提交数据
    ExtractPostData: function () {
        var PostData = jQuery.toObj("#form_Developer :input");
        if (Edit.IsUpdate) {
            PostData.DevID = Tools.GetParam("DevID");
        }
        PostData.AuthIDList = [];
        $($("input[name='AuthIDList']:checked")).each(function (index, item) {
            PostData.AuthIDList.push($(this).val());
        });

        PostData.RoleIDList = [];
        $($("input[name='RoleIDList']:checked")).each(function (index, item) {
            PostData.RoleIDList.push($(this).val());
        });


        //获取是否开启敏感数据
        PostData.IsCheckSensitiveInfo = $("#cb_IsCheckSensitiveInfo").is(":checked");

        if (PostData.IsCheckSensitiveInfo) {

            //输出手机号码
            PostData.DisableOutputMobile = $("#cb_DisableOutputMobile").is(":checked");
            //输出地址号码
            PostData.DisableOutputAddress = $("#cb_DisableOutputAddress").is(":checked");
            //输出邮箱
            PostData.DisableOutputEmail = $("#cb_DisableOutputEmail").is(":checked");
            //输出微信号
            PostData.DisableOutputWXID = $("#cb_DisableOutputWXID").is(":checked");
            //输出QQ号码
            PostData.DisableOutputQQ = $("#cb_DisableOutputQQ").is(":checked");
            //输出车牌号码
            PostData.DisableOutputPlateNumber = $("#cb_DisableOutputPlateNumber").is(":checked");
        } else {
            PostData.DisableOutputMobile = false;
            PostData.DisableOutputAddress = false;
            PostData.DisableOutputEmail = false;
            PostData.DisableOutputWXID = false;
            PostData.DisableOutputQQ = false;
            PostData.DisableOutputPlateNumber = false;
        }

        return PostData;
    },
    //新增开发者
    Add: function () {
        if (!Edit.CheckPostData()) {
            return;
        }
        var pageContent = $('#form_Developer');
        App.blockUI(pageContent, false);
        $.ajax({
            type: "Post",
            data: Edit.ExtractPostData(),
            url: "/API/Developer/AddDeveloper/",
            success: function (res) {
                ShowError(res.Message);
                App.unblockUI(pageContent);
                if (res.Code == 1) {
                    setTimeout(function () {
                        window.location.href = Menu.siteUrl + "Developer/Index";
                    }, 2000);
                }
            },
            error: function (a, b, c) {
                App.unblockUI(pageContent);
            }
        });
    },
    //修改开发者信息
    Update: function () {
        if (!Edit.CheckPostData()) {
            return;
        }
        var pageContent = $('#form_Developer');
        App.blockUI(pageContent, false);
        $.ajax({
            type: "Post",
            data: Edit.ExtractPostData(),
            url: "/API/Developer/UpdateDeveloper/",
            success: function (res) {
                ShowError(res.Message);
                App.unblockUI(pageContent);
                if (res.Code == 1) {
                    setTimeout(function () {
                        window.location.href = Menu.siteUrl + "Developer/Index";
                    }, 2000);
                }
            },
            error: function (a, b, c) {
                App.unblockUI(pageContent);
            }
        });
    },

    InitThirdData: function (name, desc, email, rname, phnumber, checkSensitiveInfo, disableOutputMobile, disableOutputAddress, disableOutputEmail, disableOutputWXID, disableOutputQQ, disableOutputPlateNumber) {
        $("#txt_Name").val(name);
        $("#txt_Desc").val(desc);
        $("#txt_Email").val(email);
        $("#txt_RealName").val(rname);
        $("#txt_PhoneNumber").val(phnumber);
        if (checkSensitiveInfo) {
            Tools.doChecked("cb_IsCheckSensitiveInfo", checkSensitiveInfo);
            $(".checksensitive-list").show();
        }
        Tools.doChecked("cb_DisableOutputMobile", disableOutputMobile ? true : false);
        Tools.doChecked("cb_DisableOutputAddress", disableOutputAddress ? true : false);
        Tools.doChecked("cb_DisableOutputEmail", disableOutputEmail ? true : false);
        Tools.doChecked("cb_DisableOutputWXID", disableOutputWXID ? true : false);
        Tools.doChecked("cb_DisableOutputQQ", disableOutputQQ ? true : false);
        Tools.doChecked("cb_DisableOutputPlateNumber", disableOutputPlateNumber ? true : false);
    },

    //初始化是否开启敏感数据的开关
    InitCheckSensitive: function (DevID) {
        if (DevID == null) {
            Tools.doChecked("cb_IsCheckSensitiveInfo", true);
            $(".checksensitive-list").show();
            Tools.doChecked("cb_DisableOutputMobile", true);
            Tools.doChecked("cb_DisableOutputAddress", true);
            Tools.doChecked("cb_DisableOutputEmail", true);
            Tools.doChecked("cb_DisableOutputWXID", true);
            Tools.doChecked("cb_DisableOutputQQ", true);
            Tools.doChecked("cb_DisableOutputPlateNumber", true);
        }
        $('#cb_IsCheckSensitiveInfo').change(function () {
            if ($("#cb_IsCheckSensitiveInfo").is(":checked")) {
                $(".checksensitive-list").show();
            } else {
                $(".checksensitive-list").hide();
            }
        });
    },
    //初始化修改数据
    InitUpdateData: function () {
        var pageContent = $('#form_Developer');
        //App.blockUI(pageContent, false);
        var PostData = {};
        PostData.DevID = Tools.GetParam("DevID");
        $.ajax({
            type: "Post",
            data: PostData,
            url: "/API/Developer/GetDeveloperInfoByDevID/",
            success: function (res) {
                if (res.Code != 1) {
                    ShowError(res.Message);
                    App.unblockUI(pageContent);
                    return;
                }
                Edit.InitThirdData(res.Data.Name, res.Data.Desc, res.Data.Email, res.Data.RealName, res.Data.PhoneNumber, res.Data.IsCheckSensitiveInfo, res.Data.DisableOutputMobile, res.Data.DisableOutputAddress, res.Data.DisableOutputEmail, res.Data.DisableOutputWXID, res.Data.DisableOutputQQ, res.Data.DisableOutputPlateNumber);

                //$('#form_Developer').form('load', res.Data);
                //$(res.Data.AuthIDList).each(function (index, item) {
                //    Tools.doChecked(Edit.checkedIDName + item, true);
                //});
                $(res.Data.RoleIDList).each(function (index, item) {
                    Tools.doChecked("cb_role_id_" + item, true);
                });

                App.unblockUI(pageContent);
            },
            error: function (a, b, c) {
                App.unblockUI(pageContent);
            }
        });
    },
};