;
var initEvent = function () {
    //点击小程序选择
    $("#selectMiniprogram").click(function () {
        $("#divLiteApp").modal("show");
        $("#btnSearchLiteapp").click();
    });

    //查询小程序列表
    $("#btnSearchLiteapp").click(function () {
        //var mallid = $("#mallid").val();
        getMiniprogramList(1);
    });

    //只能选择一个checkbox
    $(".cbopLiteappTemplate").live("click", function () {
        $(this).parent().parent().parent().find(".cbopLiteappTemplate").not($(this)).each(function (i, item) {
            console.log(item);
            $(item).removeAttr("checked")
        })
    });

    //选中小程序
    $("#btnConfirmLiteapp").click(function () {
        if ($(".cbopLiteappTemplate:checked").length < 1) {
            App.showTips("请选择草稿列表");
            return false;
        }
        //设置列表显示内容
        var trSelected = $(".cbopLiteappTemplate:checked").parent().parent();
        $("#selectliteapp_list_ID").text(trSelected.find(".liteapp_list_ID").text());
        $("#selectliteapp_list_Authorizer_Appid").text(trSelected.find(".liteapp_list_Authorizer_Appid").text());
        $("#selectliteapp_list_Authorizer_AppName").text(trSelected.find(".liteapp_list_Authorizer_AppName").text());
        $("#selectliteapp_list_MallIDs").text(trSelected.find(".liteapp_list_MallIDs").text());
        $("#selectliteapp_list_UpdateTime").text(trSelected.find(".liteapp_list_UpdateTime").text());
        $("#selectliteapp_list_Updator").text(trSelected.find(".liteapp_list_Updator").text());

        //设置隐藏域中的值
        $("#hidAppID").val(trSelected.find(".liteapp_list_Authorizer_Appid").text());

        //隐藏弹框
        $("#divLiteApp").modal("hide");

        //展示体验者列表
        getExpList($("#hidAppID").val(), function () {
            //暂时体验者列表展示出来没啥用
        });
    });

    //获取小程序体验者列表
    var getExpList = function (appid, callback) {
        var postData = {
            AppId: appid,
        };
        var pageContent = $('#configtable');
        App.blockUI(pageContent, false);
        $.ajax({
            type: "POST",
            data: postData,
            url: "/api/MemberApi/ExperienceList",
            success: function (res) {
                console.log(res);
                callback(res.d);
            },
            error: function (res) {
                App.unblockUI(pageContent);
            }
        });
    }


    //体验者管理
    $("#btnConfirm").click(function () {
        var addExp = $.trim($("#experienceAdd").val());
        var delExp = $.trim($("#experienceDel").val());
        if (!addExp && !delExp) {
            App.showTips("不能都为空！");
            return false;
        }

        var postData = {
            AppId: $("#hidAppID").val(),
            BindWechatId: addExp,
            UnBindWechatId: delExp
        };
        var pageContent = $('#configtable');
        App.blockUI(pageContent, false);
        $.ajax({
            type: "POST",
            data: postData,
            url: "/api/MemberApi/ExperienceManage",
            success: function (res) {
                console.log(res);
                if (res.m == 1) {
                    App.showTips("保存成功！");
                } else {
                    App.showTips(res.e);
                }

            },
            error: function (res) {
                App.unblockUI(pageContent);
            }
        });

    });
}


//获取小程序列表
var getMiniprogramList = function (pageIndex) {
    var postData = {
        PageIndex: pageIndex,
        PageSize: 10,
        MallId: $.trim($("#mallid").val())
    };
    var pageContent = $('#configtable');
    App.blockUI(pageContent, false);
    $.ajax({
        type: "POST",
        data: postData,
        url: "/api/WxMiniAppApi/Op_LiteAppList",
        success: function (res) {
            console.log(res);
            App.unblockUI(pageContent);
            var strHtml = doT.template($("#op_liteappTemplate").html())(res.d.Op_LiteAppList);;
            $('#divOpLiteappList').html(strHtml);
            $("#opLiteappPager").mcPager({
                pageIndex: pageIndex,
                pageSize: 10,
                className: "pagination",
                totalPageCount: res.d.TotalCount,
                ajaxProviderFormat: "Add.getMiniprogramList({0})"
            });

        },
        error: function (res) {
            App.unblockUI(pageContent);
        }
    });
}

var Add = {
    init: function () {
        initEvent();
    },
    getMiniprogramList: getMiniprogramList,
};