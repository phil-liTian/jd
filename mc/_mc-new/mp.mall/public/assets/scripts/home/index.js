var Index = function () {
    var form = $('#formMallSite');
    var isFirst = true;

    var handleForm = function () {
        var error = $('.alert-danger', form);
        var success = $('.alert-success', form);

        form.validate({
            errorElement: 'span', //default input error message container
            errorClass: 'help-block', // default input error message class
            focusInvalid: true, // do not focus the last invalid input
            ignore: "",
            rules: {
                Name: {
                    required: true,
                },
                Url: {
                    required: true
                },
                Photo: {
                    required: true
                }
            },
            messages: {
                Name: {
                    required: "请输入应用名称",
                    remote: "该分类已存在",
                },
                Url: {
                    required: "应用地址",
                },
                Photo: {
                    required: "请上传应用图片",
                }
            },

            invalidHandler: function (event, validator) { //display error alert on form submit
                success.hide();
                error.show();
            },
            highlight: function (element) { // hightlight error inputs
                $(element)
                    .closest('.form-group').addClass('has-error'); // set error class to the control group
            },
            unhighlight: function (element) { // revert the change done by hightlight
                $(element)
                    .closest('.form-group').removeClass('has-error'); // set error class to the control group
            },
            success: function (label) {
                label
                    .closest('.form-group').removeClass('has-error'); // set success class to the control group
            },
            submitHandler: function (form) {
                success.show();
                error.hide();
            }

        });

        //首页上新增应用(废弃)，已修改为跳转到应用列表新增
        $('#add').click(function () {
            form.validate().resetForm();
            clearText();
            $('#divShowMallSite').modal('show');
        });

        $('#btnConfirm').click(function () {
            if (isFirst) {
                isFirst = false;
                postData();
                isFirst = true;
            }
        });

        //初始化应用图片
        App.uploadifive("up_MallSitePhoto", "上传", 56, 25, "div_QueueForUploadShop", App.img_folder, App.UpLoadType.File, function () {
            if (arguments[3] != null && arguments[2] != null) {
                var resJSON = eval('(' + arguments[3] + ')');
                if (resJSON.err == '') {
                    //胜利ar upUrl = App.UploadBaseURL + "/" + App.img_folder + "/" + resJSON.filePath;
                    var upUrl = App.ImgBaseURL + App.img_folder + "/" + resJSON.fileGuid + "." + resJSON.fileType;
                    App.imgLoad(upUrl, function (pw, ph) {
                        if (pw != ph) {
                            var tips = "请上传宽高比例为1:1,大小在1M以内的图片；仅支持:png/jpg/jpeg模式";
                            window.alert(tips);
                            return false;
                        }
                        $("#img_MallSitePhoto").attr("src", App.ImgBaseURL + "/" + App.img_folder + "/" + App.getNewImage(App.img_folder + "/" + resJSON.filePath, 300, 1));
                        $("#Photo").val(App.img_folder + "/" + resJSON.filePath);
                    });
                }
                else {
                    window.alert(resJSON.err);
                }
            }
        });
        //初始化应用图片删除
        $('#btn_RemoveMallSitePhoto').click(function () {
            $("#img_MallSitePhoto").attr("src", App.FullDefaultSrc);
            $("#Photo").val('');
        });
        var tips = "请上传宽高比例为1:1,大小在1M以内的图片；仅支持:png/jpg/jpeg模式";
        $("#spanTips_Share").html(tips);
    }


    //清空数据
    var clearText = function () {
        $("#ID").val(0);
        $("#Name").val("");
        $("#Rank").val("");
        $("#Photo").val("");
        $("#Url").val("");
        $("#img_MallSitePhoto").attr("src", App.FullDefaultSrc);
    }
    //新增、编辑
    var postData = function () {
        if (form.validate().form()) {
            var pageContent = $('form');
            App.blockUI(pageContent, false);
            if ($("#Url").val().indexOf("http://") == -1 && $("#Url").val().indexOf("https://") == -1) {
                App.showTips("应用URL请输入全地址", 1500);
                App.unblockUI(pageContent);
                return;
            }
            if (isNaN($("#Rank").val())) {
                App.showTips("权重请输入数字", 1500);
                App.unblockUI(pageContent);
                return;
            }
            var formData = form.serializeObject();

            var postData = {
                postData: encodeURIComponent(JSON.stringify(formData)),
                similarName: false
            };
            $.ajax({
                type: "POST",
                async: false,
                data: postData,
                url: "/MallSite/MallSiteDoEdit",
                success: function (res) {
                    App.unblockUI(pageContent);
                    if (res != null && res != "") {
                        if (res.success) {
                            $('#divShowMallSite').modal('hide');
                            App.showTips("保存成功！", 1500, function () {
                                location.reload();
                            });
                        }
                        else {
                            App.unblockUI(pageContent);
                            App.showTips(res.err, 1500);
                        }
                    }
                },
                error: function (res) {
                    App.unblockUI(pageContent);
                    App.showTips('保存失败，请重试!');
                }
            });
        }
    }

    var loadDoc = function () {
        var env = getEnvirement();
        var docApi = "https://mp" + env + ".mallcoo.cn/api/docs/docinfos/notice/list";
        var docUrl = "https://docs" + env + ".mallcoo.cn/support/Doc/Home"
        $.ajax({
            type: "POST",
            data: { pageSize: 20 },
            url: docApi,
            success: function (res) {
                if (res && res.m == 1) {
                    var docList = res.d;
                    var html = "";
                    if (docList.length > 0) {
                        html += "<h4 class='clearfix'>公告<span>(" + docList.length + ")</span><a href=" + docUrl + ">更多</a></h4>" +
                            "<div class='page-right-content'>" +
                            "<ul class='announcement-list'>"
                        for (var i = 0; i < docList.length; i++) {
                            var d = docList[i];
                            var color = "pink";
                            var title = "产品更新";
                            switch (d.majorType) {
                                case 1:
                                    {
                                        title = "产品更新";
                                        color = "blue";
                                        break;
                                    }
                                case 2:
                                    {
                                        title = "使用说明";
                                        color = "blue";
                                        break;
                                    }
                                case 3:
                                    {
                                        title = "运营指南";
                                        color = "blue";
                                        break;
                                    }
                                default:
                                    break;
                            }
                            html += "<li>" +
                                "<span class='icon'><i></i></span>" +
                                "<div class='content'>" +
                                "<p class='time'>" + (d.updateTime ? d.updateTime.slice(5, 10) : new Date().Format("MM-dd")) + "</p>" +
                                "<span class=" + color + ">" + title + "</span>" +
                                "<a href=" + d.docsrc + ">" + d.title + "</a>" +
                                "</div>" +
                                "</li>";

                        }
                        html += "</ul></div >";
                        $("#docList").html(html);
                    }
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);
                App.showTips('保存失败，请重试!');
            }
        });
    }

    var getEnvirement = function () {
        var e = "";
        var domain = document.domain;
        if (domain.indexOf("mp-t") >= 0) {
            e = "-t";
        }
        if (domain.indexOf("mp-p") >= 0) {
            e = "-p";
        }
        return e;
    }

    return {
        init: function () {
            handleForm();
            loadDoc();
        }
    };

}();