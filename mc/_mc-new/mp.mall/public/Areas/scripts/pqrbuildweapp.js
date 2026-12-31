var Build = function () {
    //跳转链接click
    $("input[name='mc-sysfunction-cmstype0']").live("click", function () {
        if ($("input[name='mc-sysfunction-cmstype0']:checked").val() == "3") {
            $('.sysfunction .mc-sysfunction-first').hide();
            $('.sysfunction .mc-sysfunction-second').hide();
            $('.sysfunction .mc-sysfunction-detail').hide();
            $('.sysfunction .mc-sysfunction-url').hide();
        }
        else {
            $('.sysfunction .mc-sysfunction-first').show();
            $('.sysfunction .mc-sysfunction-second').show();
            $('.sysfunction .mc-sysfunction-detail').show();
            $('.sysfunction .mc-sysfunction-url').show();
        }
    });

    //sysfunction
    var sysf = {
        //功能资源id
        resIDList: [],
        isUpdateSysRes: true,
        //当前选择资源结果
        NaviRightSysfunctionRes: null,
        //初始化
        load: function (callback) {
            $(".sysfunction").commonSysfunction({
                domain: $siteDomain,
                mallID: $("#mallID").val(),//MallID
                resList: [],//资源列表，页面存在多个系统功能控件同时展现时会有多个资源
                resIDList: sysf.resIDList,//资源ID列表
                onChange: function () {//操作控件时，将当前控件的操作结果记录下来
                    if (sysf.isUpdateSysRes) {//isUpdateSysRes是自定义参数，是为了在操作控件时才赋值，而在展现控件时不赋值
                        //右侧系统功能
                        sysf.NaviRightSysfunctionRes = $(".sysfunction").getSysfunctionResult();//获取选择结果
                    }
                }
            });
        },
        valid: function () {
            sysf.set();
            if (sysf.NaviRightSysfunctionRes == null) {//选了系统功能或自定义链接，但是又没选完时提示
                App.showTips("请设置跳转链接");
                return false;
            } if (sysf.NaviRightSysfunctionRes.success == false) {
                App.showTips("导航自定义按钮：" + sysf.NaviRightSysfunctionRes.err);
                return false;
            }
            return true;
        },
        //设置数据
        set: function () {
            sysf.NaviRightSysfunctionRes = $(".sysfunction").getSysfunctionResult();
        },
        //清除数据
        remove: function () {
            sysf.NaviRightSysfunctionRes = null;
        }
    }

    var downLoadCode = function (width) {
        var mallID = $("#mallID").val() || Tools.GetParam('mallID');
        var weappid = $("#WeAppID").val();
        console.log('weappid', weappid);
        
        if (!weappid) {
            App.showTips("请选择小程序");
            return false;
        }
        if (!sysf.valid())
            return false;
        var postData = {
            mallID,
            appId: weappid,
            sysfunctionData: sysf.NaviRightSysfunctionRes != null ? JSON.stringify(sysf.NaviRightSysfunctionRes) : null,
            width: width
        }
        $.ajax({
            type: "POST",
            data: JSON.stringify(postData),
            contentType: "application/json",
            async: false,
            url: "/api/mp/PQRCode/GetWePQRCode",
            success: function (res) {
                if (res.m === 1 && res.d.success) {
                    downloadFileByBase64(res.d.base64String, res.d.fileName);
                } else {
                    App.showTips(res.d.err);
                }
            },
            error: function (res) {

            }
        });
    }

    var handleForm = function () {
        $("#btnSave").click(function () {
            if (!$("#WeAppID").val()) {
                App.showTips("请选择小程序");
                return false;
            }
            if (!sysf.valid())
                return false;
            //弹出下载二维码
            $("#DimensionModal").modal("show");
        });
        $("button[name='download_code']").click(function () {
            var width = $(this).attr('data-width');
            downLoadCode(width);
        });

        $("#btnReset").click(function () {
            $("#WeAppID").val("");
            $('.sysfunction .mc-sysfunction-first').val("");
            $('.sysfunction .mc-sysfunction-second').val("");
            $('.sysfunction .mc-sysfunction-detail').val("");
            $('.sysfunction .select2-choice').val("");
            $('.sysfunction .mc-sysfunction-funtionurl').val("");
        });
    };

    function dataURLtoBlob(dataurl) {
        var arr = dataurl.split(','), mime = arr[0].match(/:(.*?);/)[1],
            bstr = window.atob(arr[1]), n = bstr.length, u8arr = new Uint8Array(n);
        while (n--) {
            u8arr[n] = bstr.charCodeAt(n);
        }
        return new Blob([u8arr], { type: mime });
    }

    function downloadFile(url, name) {
        var a = document.createElement("a")
        a.setAttribute("href", url)
        a.setAttribute("download", name)
        a.setAttribute("target", "_blank")
        let clickEvent = document.createEvent("MouseEvents");
        clickEvent.initEvent("click", true, true);
        a.dispatchEvent(clickEvent);
    }

    function downloadFileByBase64(base64, name) {
        var myBlob = dataURLtoBlob(base64)
        var myUrl = URL.createObjectURL(myBlob)
        downloadFile(myUrl, name)
    }
    function cssFix() {
        $(".radio-list").parent().parent().parent().css("margin-left", "0px")
        $(".radio-inline").css("margin-left", "20px").css("margin-right", "20px");
        $("input[type = 'radio']").css("margin-top", "2px");
        $(".mc-sysfunction-funtionurl").attr("placeholder", "输入该小程序对应的H5页面路径即可（仅支持https）");
        $(".mc-sysfunction-funtionurl").parent().css("padding-right", "0px");
    };

    return {

        init: function () {
            handleForm();
            sysf.load();
            cssFix();
        },
        downLoadCode: downLoadCode
    };
}();