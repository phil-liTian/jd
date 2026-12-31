var Edit = function () {

    var postData = function () {
        var postData = {};
        postData.ID = $("#id").val();
        postData.MallID = Tools.GetParam("mallid");
        postData.IsShow = $("#IsShow").is(":checked");
        var showEnvironment = [];
        $("#formAuditSettingForm input[type='checkbox'][name='ShowEnvironment']").each(function () {
            if ($(this).is(":checked")) {
                showEnvironment.push(Number($(this).val()));
            }
        });
        if (postData.IsShow) {
            if (showEnvironment == null || showEnvironment.length < 1) {
                App.showTips("展示环境不能为空");
                return;
            }
        }
        postData.ShowEnvironment = showEnvironment;
        var showLocation = [];
        $("#formAuditSettingForm input[type='checkbox'][name='ShowLocation']").each(function () {
            if ($(this).is(":checked")) {
                showLocation.push(Number($(this).val()));
            }
        });
        if (postData.IsShow) {
            if (showLocation == null || showLocation.length < 1) {
                App.showTips("展示位置不能为空");
                return;
            }
        }
        postData.ShowLocation = showLocation;
        if (postData.IsShow) {
            if ($("#hi_Photo").val() == "") {
                App.showTips("浮标图片不能为空");
                return;
            }
        }
        postData.Photo = $("#hi_Photo").val();
        if (postData.IsShow) {
            if ($("input[name='mc-sysfunction-cmstype0']:checked ").val() == undefined) {
                App.showTips("打开内容不能为空");
                return;
            }
        }
        if ($("input[name='mc-sysfunction-cmstype0']:checked ").val() != undefined) {
            var refLink = $("input[name='mc-sysfunction-cmstype0']:checked ").val();
            if (refLink == 0) {
                sysf.remove();
                postData.SysfunctionData = "";
            }
            else {
                if (!sysf.valid())
                    return false;
                postData.SysfunctionData = JSON.stringify(sysf.get());
            }
        } else {
            postData.SysfunctionData = "";
        }
        var pageContent = $('#formAuditSettingForm');
        App.blockUI(pageContent, false);
        $.ajax({
            url: "/Advers/AdsBuoy/DoBuoyEdit",
            type: "POST",
            data: postData,
            success: function (res) {
                App.unblockUI(pageContent);
                if (res.success) {
                    App.showTips("保存成功", 1000, function () {
                        window.location.reload();
                    });
                }
                else {
                    App.showTips(res.message || res.err || '操作失败');
                }
            },
            error: function () {
                App.unblockUI(pageContent);
                App.showTips('操作失败，请重试！');
            }
        });


    };

    var handleUploadify = function () {
        //$("#img_Photo").attr("defaultsrc", App.FullDefaultSrc).attr("src", App.FullDefaultSrc);
        /*$('.up_PhotoUploadifyRef').cropper({
            message: {
                'iframeUrl': `${Menu.$SiteDomain_MP}a/publicpage/cropper`
                // 'iframeUrl': `https://mp-t.mallcoo.cn/a/publicpage/cropper`
            },
            settings: {
                'buttonClass': 'button-size',//自定义样式
            },
            option: {
                'uploadType': 'original',
                'fixed': true,
                'maxSize': 4,
                'fixedNumber': [106, 106],
                'autoCropWidth': 106,
                'autoCropHeight': 106,
                'fixedBox': false,
                'canMoveBox': true,
                "canMove": false,
                'centerBox': true
            },
            callback: function (data) {
                if (data.resJSON && data.key == "up_PhotoUploadifyRef") {
                    var resJSON = data.resJSON;
                    $("#img_Photo").attr("src", App.ImgBaseURL + "/" + App.img_folder + "/" + App.getNewImage(App.img_folder + "/" + resJSON.filePath, 500, 1));
                    $("#hi_Photo").val(App.img_folder + "/" + resJSON.filePath);
                }
            }
        });
*/
        App.uploadifive("up_Photo", "上传", 56, 25, "div_QueueForUploadify", App.img_folder, App.UpLoadType.File, function () {
            if (arguments[3] != null && arguments[2] != null) {
                var resJSON = eval('(' + arguments[3] + ')');
                if (resJSON.err == '') {
                    var upUrl = App.ImgBaseURL + App.img_folder + "/" + resJSON.fileGuid + "." + resJSON.fileType;
                    var imgSrc;
                    App.imgLoad(upUrl, function (pw, ph) {
                        if (pw != ph) {
                            window.alert("请上传宽高比1:1，建议尺寸106PX * 106PX PX，大小在4MB以内的图片。仅支持png/jpg/jpeg/gif格式。 ");
                            return false;
                        }

                        $("#img_Photo").attr("src", App.ImgBaseURL + "/" + App.img_folder + "/" + App.getNewImage(App.img_folder + "/" + resJSON.filePath, 312, 1));
                        $("#hi_Photo").val(App.img_folder + "/" + resJSON.filePath);
                    });
                }
                else {
                    window.alert(resJSON.err);
                }
            }
        });

        $('#btn_RemovePhoto').click(function () {
            $("#img_Photo").attr("src", App.FullDefaultSrc);
            $("#hi_Photo").val('');
        });

    };

    var sysf = {
        //功能资源id
        resIDList: [],
        isUpdateSysRes: true,
        //当前选择资源结果
        NaviRightSysfunctionRes: null,
        //初始化
        load: function (callback) {
            $(".sysfunction").commonSysfunction({
                domain: Menu.$SiteDomain_MP,//MP后台的域名mp-t.mallcoo.cn
                mallID: Tools.GetParam("mallid"),//MallID
                isEdit: $("#id").val() > 0,//新增还是编辑
                resList: [],//资源列表，页面存在多个系统功能控件同时展现时会有多个资源
                resIDList: sysf.resIDList,//资源ID列表
                showMiniOption: true, //显示小程序跳转
                showNoOption: true,//显示“无”选项
                onChange: function () {//操作控件时，将当前控件的操作结果记录下来
                    if (sysf.isUpdateSysRes) {//isUpdateSysRes是自定义参数，是为了在操作控件时才赋值，而在展现控件时不赋值
                        //右侧系统功能
                        sysf.NaviRightSysfunctionRes = $(".sysfunction").getSysfunctionResult();//获取选择结果
                        //console.log(sysf.NaviRightSysfunctionRes);
                    }
                }
            });
        },
        //验证
        valid: function () {
            sysf.set();
            //var sysfuncRes = sysf.get();
            if (sysf.NaviRightSysfunctionRes == null) {//选了系统功能或自定义链接，但是又没选完时提示
                App.showTips("请设置跳转链接");
                return false;
            } if (sysf.NaviRightSysfunctionRes.success == false) {
                App.showTips("导航自定义按钮：" + sysf.NaviRightSysfunctionRes.err);
                return false;
            }
            return true;
        },
        //取数据
        get: function () {
            return sysf.NaviRightSysfunctionRes;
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

    return {
        init: function () {
            handleUploadify();

            var sysfId = $("#sysfunctionResID").val();
            if (Number(sysfId) > 0) {
                sysf.resIDList.push(sysfId);
            }
            sysf.load();

            $("#btn_Save").click(function () {
                postData()
            });
        }
    }

}();