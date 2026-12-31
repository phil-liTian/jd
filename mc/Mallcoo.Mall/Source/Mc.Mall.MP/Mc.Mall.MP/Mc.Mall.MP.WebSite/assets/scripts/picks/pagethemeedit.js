var Edit = function () {
    var form = $('#formInfo');

    return {
        init: function () {
            handleEdit();
        },
        edit: edit,
        doEditDefaut: doEditDefaut,
        doEdit: doEdit,
        publish: publish,
        cancel: cancel,
        confirmPub: confirmPub,
        preview: preview,
    };


    function handleEdit() {
        $("#leftTitle").text("当前配色");
        if ($("#ID").val() > 0) {//有数据
            $("#divList").show();
            $("#divLog").show();
        }
        else {
            $("#divFirst").show();
            $("#divLog").hide();
        }

        //事件绑定
        $("#btnConfirm").click(function () {
            var id = $("#pubID").val();
            publish(id);
        });


        $("#Remark").keyup(function () {
            $("#WordCount").text($("#Remark").val().length + "/200");
        });

        $(".radio-inline input").change(function () {
            var code = $(".radio-inline input:checked").val();
            if (code == "x" && $("#IsOperatingUser").val() != 1) {//非运营用户 不能选自定义皮肤
                App.showTips("需要自定义皮肤请联系运营");

                //还原之前的选择
                var orgCode = $(".radio-list").attr("data-code");
                switch (orgCode)
                {
                    case ""://之前未选择
                        $(".radio-inline span.checked").removeClass('checked');
                        $(".radio-inline input:checked").prop("checked", false);
                        break;
                    case "1":
                    case "2":
                    case "3":
                    case "4":
                    case "5":
                    case "6":
                        console.log(orgCode)
                        $(".radio-inline")[orgCode-1].click()
                        break;
                    default:
                        break;
                }

            }
            else {
                $(".radio-list").attr("data-code", code);

                $("#leftTitle").text("配色预览");

                //左侧图片预览
                leftPreView();
            }
        });

        var $hei1 = document.body.scrollHeight,//获取当前页面高度
            $hei2 = document.documentElement.clientHeight,//获取当前窗口高度
            $hei = $hei1 - $hei2;
            //console.log($hei1 + "--------" + $hei2);
            //console.log($hei);
        document.onscroll = function () {
            //滚动的高度
            //console.log(document.body.scrollTop);
            if ($hei - document.body.scrollTop >= 37) {
                document.getElementById('form-ac').style.bottom = "0";
            } else {
                document.getElementById('form-ac').style.bottom = "32px";
            }
            //console.log($hei - document.body.scrollTop);
        }
    }

    //进入更换配色
    function edit() {
        $("#divLog").hide();
        $("#divList").hide();
        $("#divFirst").hide();

        $("#divEdit").show();
        $("#btnSave").closest(".form-actions").show();
        //$("#btnPreview").show();

        //左侧图片预览
        leftPreView();
    }

    //左侧图片预览
    function leftPreView() {
        var themeCode = $(".radio-inline input:checked").val();
        if (themeCode == undefined || themeCode == "") {//未选中时，显示当前配色
            $("#imgPreview").show();
        }
        else if (themeCode == "x") {//选中自定义时
            $("#imgPreview").hide();
        }
        else {//选中1-6时，按选中预览
            var src = "/assets/img/them/bigthem" + themeCode + ".png";
            $("#imgPreview").attr("src", src);
            $("#imgPreview").show();
        }
    }

    //使用默认配色
    function doEditDefaut() {
        $.ajax({
            type: "POST",
            data: "mallID="+ $("#MallID").val(),
            url: "/Picks/PageThemeDoEditDefault",
            success: function (res) {
                console.log(res);
                if (res != null && res != "") {
                    App.showTips(res.success ? "保存成功！" : res.err, 2000, function () {
                        location.reload();
                    });

                }
            },
            error: function (res) {
                App.showTips('操作失败，请重试！');
            }
        });
    }

    //提交编辑，isPublish=1时发布
    function doEdit(isPublish) {
        var sucessMsg = isPublish == 1 ? "发布成功！" : "保存成功！";
        var formJson = form.serializeObject();
        if (formJson.ThemeCode == "") {
            App.showTips("操作失败，未选择皮肤！");
        }
        var remark = $("#Remark").val();

        $.ajax({
            type: "POST",
            data: "postData=" + encodeURIComponent(JSON.stringify(formJson)) + "&isPublish=" + isPublish + "&remark=" + remark,
            url: "/Picks/PageThemeDoEdit",
            success: function (res) {
                console.log(res);
                if (res != null && res != "") {
                    App.showTips(res.success ? sucessMsg : res.err, 2000, function () {
                        if (res.success) {
                            location.reload();
                        }
                    });

                }
            },
            error: function (res) {
                App.showTips('操作失败，请重试！');
            }
        });
    }

    //发布前确认
    function confirmPub(id) {
        $("#pubID").val(id);
        $("#Remark").val("");
        $('#divConfirm').modal('show');
        $("#WordCount").text($("#Remark").val().length + "/200");
    }

    //提交发布
    function publish(id) {
        var remark = $("#Remark").val();

        $.ajax({
            type: "POST",
            data: "ID=" + id + "&remark=" + remark,
            url: "/Picks/PageThemePublish",
            success: function (res) {

                if (res != null && res != "") {
                    App.showTips(res.success ? "发布成功！" : res.err, 2000, function () {
                        location.reload();
                    });

                }
            },
            error: function (res) {
                App.showTips('操作失败，请重试！');
            }
        });
    }

    //取消
    function cancel() {
        $('#divConfirm_Cancel').modal('show');
    }

    //预览
    function preview(themeCode) {
        themeCode = themeCode || $(".radio-inline input:checked").val();
        if (themeCode == undefined) {
            App.showTips('无法预览，未选择皮肤！');
            return;
        }

        //微网站二维码
        var url = $("#urlQR").val() + "?preTheme=" + themeCode;
        var imgSrc = "/service/QrCode?qr=" + url + "&w=300&h=300";
        $("#imgQR").attr("src", imgSrc);

        $('#divConfirm_QR').modal('show');
    }

   
}();