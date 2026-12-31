//最终返回的项目ID（适用项目控件）
var seller_mallIdList = [];

var Edit = function () {

    var form = $('#form');
    var _IsMallChanged = false;
    var _Saving = false;
    var txtHtml, txtJs, txtCss;

    //保存
    var doSave = function () {
        if (seller_mallIdList.length <1) {
            App.showTips("请选择项目！");
            _Saving = false;
            return false;
        }
        if ($("#Name").val().trim().length == 0) {
            App.showTips("请填写组件名称！");
            _Saving = false;
            return false;
        }

        var formJson = form.serializeObject();
        formJson.Html = txtHtml.getValue();
        formJson.Js = txtJs.getValue();
        formJson.Css = txtCss.getValue();
        //if ($("#MallID").is(":disabled")) {
        //    formJson.MallID = $("#MallID").val();
        //}
        formJson.MallID = 0; //批量先预设为0
        if (!formJson.Html && !formJson.Js && !formJson.Css) {
            App.showTips("HTML、JS、CSS不能同时为空！");
            _Saving = false;
            return false;
        }
        var postData = {
            CustomPageItem: formJson,
            MallIdList: seller_mallIdList
        }
        var pageContent = $('form');
        App.blockUI(pageContent, false);
        $.ajax({
            type: "POST",
            data: postData ,//"data=" + encodeURIComponent(JSON.stringify(formJson)),
            url: "/CustomPageItem/DoSaveList",
            success: function (res) {
                App.unblockUI(pageContent);
                if (res.success) {
                    App.showTips(res.success ? "保存成功！" : res.err, 1500, function () {
                        window.location.href = "/CustomPageItem/CustomPageItemList/";
                    });
                } else {
                    App.showTips(res.err, 1500, function () {
                        _Saving = false;
                    });
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);
                App.showTips("保存失败，请重试!");
                _Saving = false;
            }
        });
    }

    function showResDlg() {
        //if ($("#MallID").val() == 0) {
        //    App.showTips("请选择项目！");
        //    return false;
        //}

        if (_IsMallChanged) {
            _IsMallChanged = false;
            $("#divConfirm_SysRes .sysfunction").emptyCommonSysfunction();
            //showThirdUrl();
        }
        if ($("#divConfirm_SysRes [name=mc-sysfunction-cmstype0][value=1]:checked").length == 0) {
            $("#divConfirm_SysRes [name=mc-sysfunction-cmstype0][value=1]").trigger("click");
            $("#divConfirm_SysRes .mc-sysfunction-root .row:first").hide();
        }

        $('#divConfirm_SysRes').modal('show');
    }

    function getSysResUrlByObj_Third(sysRes, autoHeader) {
        if (!sysRes.success) {
            $("#SysResUrl").text("");
            return;
        }

        if (sysRes.MallID == 0) {
            sysRes.MallID = $("#MallID").val();
        }

        $.ajax({
            type: "POST",
            data: sysRes,
            url: "/Sysfunction/GetSysfunctionUrlByObj",
            success: function (res) {
                if (res && res.success && res.data) {
                    var resUrl = (autoHeader && res.data.Url.indexOf("http") != 0 ? "https:" : "") + res.data.Url;
                    $("#SysResUrl").text(resUrl);
                }
                else {
                    $("#SysResUrl").text("");
                }
            },
            error: function (res) {
                $("#SysResUrl").text("");
                App.showTips('操作失败，请稍后重试！');
            }
        });
    }

    var showThirdUrl = function () {
        var thirdSysRes = $("#divConfirm_SysRes .sysfunction").getSysfunctionResult();
        if (thirdSysRes.success) {
            $("#ThirdSysResDesc").text(thirdSysRes.ResDesc);
        }
        else {
            $("#ThirdSysResDesc").text("");
        }
        getSysResUrlByObj_Third(thirdSysRes, true);
    }

    /* 获取集团列表 */
    var getGroupList = function () {

    };


    function codeMirrorInit() {
        //初始化代码高亮插件
        txtHtml = CodeMirror.fromTextArea(document.getElementById("txtHtml"), {
            lineNumbers: true,
            mode: "text/html",
            matchBrackets: true,
            indentUnit: 4
        });
        txtJs = CodeMirror.fromTextArea(document.getElementById("txtJs"), {
            lineNumbers: true,
            mode: "text/javascript",
            matchBrackets: true,
            indentUnit: 4
        });
        txtCss = CodeMirror.fromTextArea(document.getElementById("txtCss"), {
            lineNumbers: true,
            mode: "text/css",
            matchBrackets: true,
            indentUnit: 4
        });
    }

    var btnSelMallClick = function () {

        //$("#divSelMall").modal('show');

        var pageContent = $('btnSelMall');
        App.blockUI(pageContent, false);

        var postData = {

        }

        $.ajax({
            type: "POST",
            data: postData,
            url: "/CustomPageItem/ShowMallList",
            success: function (res) {
                App.unblockUI(pageContent);
                $("#seller_Mall_Content").html(res);
                $("#divSelMall").modal('show');
            },
            error: function (res) {
                App.unblockUI(pageContent);
                App.showTips("加载失败，请重试!");
            }
        });

    }



    //处理表单
    var handleForm = function () {
        //if ($("#ID").val() > 0) {
        //    $("#MallID").attr("disabled", true);
        //}

        $("#btnSelMall").click(function () {
            btnSelMallClick();
        });

        $('#btnSave').click(function () {
            if (_Saving) {
                return;
            }
            _Saving = true;
            doSave();
        });

        $("#MallID").change(function () {
            if ($("#MallID").val() > 0) {
                _IsMallChanged = true;
            }
        });

        codeMirrorInit();

        var clip = new ZeroClipboard($("#aCopy"));
        // 当触发copy事件时，设置用于复制的文本数据
        clip.on("copy", function (e) {
            e.clipboardData.setData("text/plain", $("#SysResUrl").text());
            //alert("复制成功");
        });

        //初始化系统功能组件
        $(".sysfunction").commonSysfunction({
            domain: App.currentDomainUrl,
            mallID: 0,
            isEdit: false,
            resList: [],
            resIDList: [],
            supportKeyup: true,
            onChange: function () {
                showThirdUrl();
            }
        });
    }

    return {
        init: function () {
            handleForm();

        },
        showResDlg: showResDlg,
    };
}();