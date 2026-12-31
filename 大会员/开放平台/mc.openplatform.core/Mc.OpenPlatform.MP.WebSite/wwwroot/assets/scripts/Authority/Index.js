/// <reference path="../../plugins/jquery-2.2.4.min.js" />
/// <reference path="../app.js" />
/// <reference path="../_Layout.js" />
/// <reference path="../../plugins/Jquery.json.js" />

var Index = {
    //初始化
    Init: function () {
        Index.initEventBinding();
        Index.initLoad();
        Index.initLoadAuthorityClassifyAll(true);
    },
    //权限分类DIV，ID名称
    divIDName_AC: "div_AC_",
    //权限DIV集合，ID名称
    divIDName_AC_List: "div_AC_List_",
    //权限DIV，ID名称
    divIDName_A: "div_A_",
    //是否有更新权限分类
    isAddOrUpdate_AC: true,
    //初始化事件绑定
    initEventBinding: function () {
        //保存权限分类按钮事件绑定
        $("#btn_Modal_AddAuthorityClassify").unbind().click(function () {
            Index.AddAuthorityClassify();
        });
        //打开新增权限弹出层
        $("#a_ShowAddAuthority").unbind().click(function () {
            $("#ddl_AuthorityClassify").val("").removeAttr("disabled");
            $("#txt_AuthName").val("");
            $("#txt_APIName").val("");
            $("#txt_APIDesc").val("");
            $("#ckb_IsRedirect").removeAttr("checked").closest("span").removeClass("checked");
            $('#div_Modal_AddAuthority').modal('show');
            if (Index.isAddOrUpdate_AC) {
                Index.initLoadAuthorityClassifyAll(true);
            }
            Index.initEventBinding();
        });
        //保存权限按钮事件绑定
        $("#btn_Modal_AddAuthority").unbind().click(function () {
            Index.AddAuthority();
        });
    },
    //初始化加载数据
    initLoad: function () {
        var pageContent = $('#div_AuthorityClassifyList');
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
                    var html_AC = Index.CreateAuthorityClassifyHtml(item.ACID, item.ACName);
                    //循环加载权限数据
                    $(item.AuthorityList).each(function (index1, item1) {
                        var html_Authority = Index.CreateAuthorityHmtl(item1.AuthID, item1.AuthName, item1.APIName, item.ACID, item1.APIDesc, item1.IsRedirect);
                        html_AC.find('div:eq(4)').append(html_Authority);
                    });
                    $("#div_AuthorityClassifyList").append(html_AC);
                });
                App.unblockUI(pageContent);
            },
            error: function (a, b, c) {
                App.unblockUI(pageContent);
            }
        });
    },
    //新增权限分类
    AddAuthorityClassify: function () {
        var pageContent = $('#div_Modal_AddAuthorityClassify');
        App.blockUI(pageContent, false);
        var postData = jQuery.toObj("#form_Modal_AddAuthorityClassify :input");
        if (postData.ACName == null || $.trim(postData.ACName) == "") {
            ShowError("请输入权限分类名称");
            return;
        }
        $.ajax({
            type: "Post",
            data: postData,
            url: "/API/Authority/AddAuthorityClassify/",
            success: function (res) {
                if (res.Code == 1) {
                    var html = Index.CreateAuthorityClassifyHtml(res.Data, postData.ACName);
                    $("#div_AuthorityClassifyList").append(html);
                    $("#txt_ACName").val("");
                    Index.isAddOrUpdate_AC = true;
                }
                App.unblockUI(pageContent);
                ShowError(res.Message);
                //关闭弹出层
                $('#div_Modal_AddAuthorityClassify').modal('toggle');
            },
            error: function (a, b, c) {
                App.unblockUI(pageContent);
            }
        });
    },
    /**
     * 打开修改权限分类的Model
     * @param ACID 权限分类ID
     */
    ShowUpdateAuthorityClassifyModel: function (ACID) {
        //打开修改权限分类的弹出层
        $('#div_Modal_AddAuthorityClassify').modal('show');
        //保存权限分类按钮事件绑定
        $("#btn_Modal_AddAuthorityClassify").unbind().click(function () {
            Index.UpdateAuthorityClassify(ACID);
        });
        $("#txt_ACName").val($("#" + Index.divIDName_AC + ACID).find('span:eq(0)').text());
    },
    /**
     * 打开删除权限分类的Model
     * @param ACID 权限分类ID
     */
    ShowDeleteAuthorityClassifyModel: function (ACID) {
        ShowDeleteConfirm("权限分类删除后不可回复，你确定要删除吗？", Index.DeleteAuthorityClassify, ACID);
    },
    /**
     * 打开修改权限的Model
     * @param AuthID 权限ID
     * @param ACID 权限分类ID
     */
    ShowUpdateAuthorityModel: function (AuthID, ACID, Desc, isRedirect) {
        //打开修改权限的弹出层
        $('#div_Modal_AddAuthority').modal('show');        
        //修改保存权限按钮事件绑定
        $("#btn_Modal_AddAuthority").unbind().click(function () {
            Index.UpdateAuthority(AuthID);
        });
        $("#txt_AuthName").val($("#" + Index.divIDName_A + AuthID).find('span:eq(0)').text());
        $("#txt_APIName").val($("#" + Index.divIDName_A + AuthID).find('span:eq(1)').text());
        $("#txt_APIDesc").val(Desc);
        //判断是否需要初始化权限分类下拉列表的数据
        if (Index.isAddOrUpdate_AC) {
            Index.initLoadAuthorityClassifyAll(false);
        }
        $("#ddl_AuthorityClassify").val(ACID);
        if (isRedirect == true) {
            $("#ckb_IsRedirect").attr("checked", true).closest("span").addClass("checked");
        } else {
            $("#ckb_IsRedirect").removeAttr("checked").closest("span").removeClass("checked");
        }
        

    },
    /**
     * 打开删除权限的Model
     * @param AuthID 权限ID
     */
    ShowDeleteAuthorityModel: function (AuthID) {
        ShowDeleteConfirm("权限删除后不可回复，你确定要删除吗？", Index.DeleteAuthority, AuthID);
    },
    /**
     * 修改权限分类
     * @param ACID 权限分类ID
     */
    UpdateAuthorityClassify: function (ACID) {
        var pageContent = $('#div_Modal_AddAuthorityClassify');
        App.blockUI(pageContent, false);
        var postData = jQuery.toObj("#form_Modal_AddAuthorityClassify :input");
        postData.ACID = ACID;
        if (postData.ACName == null || $.trim(postData.ACName) == "") {
            ShowError("请输入权限分类名称");
            return;
        }
        $.ajax({
            type: "Post",
            data: postData,
            url: "/API/Authority/UpdateAuthorityClassify/",
            success: function (res) {
                if (res.Code == 1) {
                    $("#" + Index.divIDName_AC + ACID).find('span:eq(0)').text(postData.ACName);
                    $("#txt_ACName").val("");
                }
                App.unblockUI(pageContent);
                ShowError(res.Message);
                //关闭弹出层
                $('#div_Modal_AddAuthorityClassify').modal('toggle');
                //重新初始化按钮点击事件
                Index.initEventBinding();
                Index.isAddOrUpdate_AC = true;
            },
            error: function (a, b, c) {
                App.unblockUI(pageContent);
                //关闭弹出层
                $('#div_Modal_AddAuthorityClassify').modal('toggle');
            }
        });
    },
    /**
     * 删除权限分类
     * @param ACID 权限分类ID
     */
    DeleteAuthorityClassify: function (ACID) {
        var pageContent = $('#div_Delete_Confirm');
        App.blockUI(pageContent, false);
        var postData = {};
        postData.ACID = ACID;
        $.ajax({
            type: "Post",
            data: postData,
            url: "/API/Authority/DeleteAuthorityClassify/",
            success: function (res) {
                if (res.Code == 1) {
                    $("#" + Index.divIDName_AC + ACID).remove();
                }
                App.unblockUI(pageContent);
                ShowError(res.Message);
                HideDeleteConfirm();
                Index.isAddOrUpdate_AC = true;
            },
            error: function (a, b, c) {
                App.unblockUI(pageContent);
                HideDeleteConfirm();
            }
        });
        HideDeleteConfirm();
    },
    /**
     * 初始化权限分类下拉列表的数据
     * @param isASync 是否异步调用
     */
    initLoadAuthorityClassifyAll: function (isASync) {
        isASync = ((isASync == undefined) ? true : isASync);
        $.ajax({
            type: "Post",
            data: {},
            async: isASync,
            url: "/API/Authority/GetAuthorityClassifyAll/",
            success: function (res) {
                if (res.Code != 1) {
                    ShowError(res.Message);
                    //App.unblockUI(pageContent);
                    return;
                }
                var html = "<option value=\"\">请选择权限分类</option>";
                //循环加载权限分类数据
                $(res.Data).each(function (index, item) {
                    var template = "<option value=\"{0}\">{1}</option>";
                    html = html + template.format(item.ACID, item.ACName);
                });
                $("#ddl_AuthorityClassify").html(html);
                Index.isAddOrUpdate_AC = false;
            },
            error: function (a, b, c) {
            }
        });
    },
    //新增权限
    AddAuthority: function () {
        var pageContent = $('#div_AddAuthority');
        //App.blockUI(pageContent, false);
        var postData = jQuery.toObj("#form_Modal_AddAuthority :input");
        if (postData.ACID == "") {
            ShowError("请选择权限分类");
            App.unblockUI(pageContent);
            return;
        }
        if (postData.AuthName == null || $.trim(postData.AuthName) == "") {
            ShowError("请输入权限名称");
            App.unblockUI(pageContent);
            return;
        }
        if (postData.APIName == null || $.trim(postData.APIName) == "") {
            ShowError("请输入接口名称");
            App.unblockUI(pageContent);
            return;
        }
        if (postData.APIName.substr(0, 1) != "/" || postData.APIName.substr(postData.APIName.length - 1, 1) != "/") {
            ShowError("接口名称必须以/开头并且以/结束");
            App.unblockUI(pageContent);
            return;
        }
        if (postData.APIDesc.indexOf("<")>-1 && postData.APIDesc.indexOf(">")>-1 ) {
            ShowError("接口名称描述不能包含成对尖括号");
            App.unblockUI(pageContent);
            return;
        }
        postData.ACID = $.trim(postData.ACID);
        postData.AuthName = $.trim(postData.AuthName);
        postData.APIName = $.trim(postData.APIName);

        if ($("#ckb_IsRedirect").is(":checked")) {
            postData.IsRedirect = true;
        }
        else {
            postData.IsRedirect = false;
        }

        $.ajax({
            type: "Post",
            data: postData,
            url: "/API/Authority/AddAuthority/",
            success: function (res) {
                if (res.Code == 1) {
                    var html = Index.CreateAuthorityHmtl(res.Data, postData.AuthName, postData.APIName, postData.ACID, postData.APIDesc, postData.IsRedirect);
                    $("#" + Index.divIDName_AC_List + postData.ACID).find("div:eq(0)").append(html);
                    $("#txt_AName").val("");
                    $("#ddl_AuthorityClassify option:eq(0)").attr('selected', true);
                }
                App.unblockUI(pageContent);
                ShowError(res.Message);
                //关闭弹出层
                $('#div_Modal_AddAuthority').modal('hide');
            },
            error: function (a, b, c) {
                App.unblockUI(pageContent);
            }
        });
    },
    /**
     * 创建权限html
     * @param authID 权限ID
     * @param authName 权限名称
     * @param apiName 接口名称
     * @param acID 权限分类ID
     */
    CreateAuthorityHmtl: function (authID, authName, apiName, acID, apiDesc, isRedirect) {

        var html = $($("#template_Authority").text()).clone();
        html.attr("id", Index.divIDName_A + authID);
        html.attr("isRedirect", isRedirect);
        html.find('span:eq(0)').text(authName);
        html.find('span:eq(0)').attr("title", apiDesc);
        html.find('span:eq(1)').text(apiName);
        html.find('span:eq(1)').attr("title", apiDesc);

        //修改
        html.find('a:eq(0)').click(function () {
            Index.ShowUpdateAuthorityModel(authID, acID, apiDesc, isRedirect);
        });
        //删除
        html.find('a:eq(1)').click(function () {
            Index.ShowDeleteAuthorityModel(authID);
        });
        html.find('div:eq(3)').attr("id", Index.divIDName_A + authID);
        return html;
    },
    /**
     * 创建权限分类html
     * @param acID 权限分类ID
     * @param acName 权限分类名称
     */
    CreateAuthorityClassifyHtml: function (acID, acName) {
        var html = $($("#template_AuthorityClassify").text()).clone();
        html.attr("id", Index.divIDName_AC + acID);
        html.find('span:eq(0)').text(acName);
        html.find('span:eq(0) title').text(acName);
        //修改
        html.find('a:eq(0)').click(function () {
            Index.ShowUpdateAuthorityClassifyModel(acID);
        });
        //删除
        html.find('a:eq(1)').click(function () {
            Index.ShowDeleteAuthorityClassifyModel(acID);
        });
        html.find('div:eq(3)').attr("id", Index.divIDName_AC_List + acID);
        return html;
    },
    /**
     * 修改权限
     * @param AuthID 权限ID
     */
    UpdateAuthority: function (AuthID) {
        var pageContent = $('#div_AddAuthority');
        //App.blockUI(pageContent, false);
        var postData = jQuery.toObj("#form_Modal_AddAuthority :input");
        postData.AuthID = AuthID;
        if (postData.ACID == "") {
            ShowError("请选择权限分类");
            App.unblockUI(pageContent);
            return;
        }
        if (postData.AuthName == null || $.trim(postData.AuthName) == "") {
            ShowError("请输入权限名称");
            App.unblockUI(pageContent);
            return;
        }
        if (postData.APIName == null || $.trim(postData.APIName) == "") {
            ShowError("请输入接口名称");
            App.unblockUI(pageContent);
            return;
        }
        if (postData.APIName.substr(0, 1) != "/" || postData.APIName.substr(postData.APIName.length - 1, 1) != "/") {
            ShowError("接口名称必须以/开头并且以/结束");
            App.unblockUI(pageContent);
            return;
        }
        if (postData.APIDesc.indexOf("<") > -1 && postData.APIDesc.indexOf(">") > -1) {
            ShowError("接口名称描述不能包含成对尖括号");
            App.unblockUI(pageContent);
            return;
        }

        postData.ACID = $("#ddl_AuthorityClassify").val();
        postData.AuthName = $.trim(postData.AuthName);
        postData.APIName = $.trim(postData.APIName);

        if ($("#ckb_IsRedirect").is(":checked")) {
            postData.IsRedirect = true;
        }
        else {
            postData.IsRedirect = false;
        }

        $.ajax({
            type: "Post",
            data: postData,
            url: "/API/Authority/UpdateAuthority/",
            success: function (res) {
                if (res.Code == 1) {
                    $("#" + Index.divIDName_A + AuthID).attr("isRedirect", postData.IsRedirect);
                    $("#" + Index.divIDName_A + AuthID).find('span:eq(0)').text(postData.AuthName);
                    $("#" + Index.divIDName_A + AuthID).find('span:eq(1)').text(postData.APIName);
                    $("#" + Index.divIDName_A + AuthID).find('span:eq(0)').attr("title", postData.APIDesc);
                    $("#" + Index.divIDName_A + AuthID).find('span:eq(1)').attr("title", postData.APIDesc);

                    ShowError(res.Message);
                    //关闭弹出层
                    $('#div_Modal_AddAuthority').modal('hide');

                    location.reload();
                } else {
                    App.unblockUI(pageContent);
                    ShowError(res.Message);
                    //关闭弹出层
                    $('#div_Modal_AddAuthority').modal('hide');
                }
               
            },
            error: function (a, b, c) {
                App.unblockUI(pageContent);
            }
        });
    },
    /**
     * 删除权限
     * @param AuthID 权限ID
     */
    DeleteAuthority: function (AuthID) {
        var pageContent = $('#div_AddAuthority');
        App.blockUI(pageContent, false);
        var postData = {};
        postData.AuthID = AuthID;
        $.ajax({
            type: "Post",
            data: postData,
            url: "/API/Authority/DeleteAuthority/",
            success: function (res) {
                if (res.Code == 1) {
                    $("#" + Index.divIDName_A + AuthID).remove();
                }
                App.unblockUI(pageContent);
                ShowError(res.Message);
                HideDeleteConfirm();
            },
            error: function (a, b, c) {
                App.unblockUI(pageContent);
                HideDeleteConfirm();
            }
        });
        HideDeleteConfirm();
    },
};