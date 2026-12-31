;
var Edit = function () {
    var form = $('#formMallCategory');

    //新增、编辑
    var postData = function () {
        if (form.validate().form()) {

            var pageContent = $('form');
            App.blockUI(pageContent, false);

            var id = Number($("#id").val());
            var postData = {
                id: id > 0 ? id : null,
                mallId: Number($("#mallID").val()),
                parentCode: Number($("#ParentID").val()),
                name: $("#name").val(),
                order: Number($("#order").val()) || 0,
                color: $("#color").val(),
                icon: $("#icon").val(),
                categoryType: $("#CategoryType").is(':checked') ? 1 : 0
            };

            $.ajax({
                type: "POST",
                contentType: 'application/json',
                data: JSON.stringify(postData),
                url: "/api/mp/mallCategory/saveMallCategory",
                success: function (res) {
                    App.unblockUI(pageContent);
                    if (res != null && res != "") {
                        App.showTips(res.m === 1 ? "保存成功！" : res.e, 1500, function () {
                            if (res.m === 1) {
                                history.go(-1);
                            } 
                            //wisndow.location.reload();
                            //history.go(-1);
                            //location.href = "/MallCategory/list?mallID=" + Tools.GetParam("mallid") + "&groupID=" + App.getQueryStringByName('groupID');
                            //window.location.reload();
                        });
                    }
                },
                error: function (res) {
                    App.unblockUI(pageContent);

                    App.showTips('保存失败，请重试!');
                }
            });
        }
    }

    //处理上传
    var handleUploadify = function () {
        //var folder = "mc";

        App.uploadifive("photoUploadify", "上传", 56, 25, "divQueueForUploadify", App.img_folder, App.UpLoadType.File, function () {
            if (arguments[3] != null && arguments[2] != null) {
                var resJSON = eval('(' + arguments[3] + ')');
                if (resJSON.fileType != "png" && resJSON.fileType != "jpg" && resJSON.fileType!="jpeg") {
                    window.alert("图片格式不正确！");
                    return false;
                }
                if (resJSON.err == '') {
                    //$("#photoUrl").attr("src", App.ImgBaseURL + "/" + App.img_folder + "/" + App.getNewImage(App.img_folder + "/" + resJSON.filePath, 500, 1));
                    //$("#icon").val(App.img_folder + "/" + resJSON.filePath);

                    //var upUrl = App.UploadBaseURL + "/" + App.img_folder + "/" + resJSON.filePath;
                    var upUrl = App.ImgBaseURL + App.img_folder + "/" + resJSON.fileGuid + "." + resJSON.fileType;
                    App.imgLoad(upUrl, function (pw, ph) {
                        if (pw != 60 || ph != 60) {
                            var tips = MpTools.getUploadPhotoTips(1, 60, 60, 4, true);
                            window.alert(tips);
                            return false;
                        }
                        $("#photoUrl").attr("src", App.ImgBaseURL + "/" + App.img_folder + "/" + App.getNewImage(App.img_folder + "/" + resJSON.filePath, 50, 1));
                        $("#icon").val(App.img_folder + "/" + resJSON.filePath);
                    });

                }
                else {
                    window.alert(resJSON.err);
                }
            }
        });

        $('#btnRemovePhoto').click(function () {
            $("#photoUrl").attr("src", $("#photoUrl").attr("defaultSrc"));
            $("#icon").val("");
        });
    }

    var handleEdit = function () {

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
                    maxlength:20,
                }, 
                Order: {
                    digits: true
                }
            },

            messages: {
                Name: {
                    required: "请输入业态名称",
                    maxlength: "名称不能超过20个字符",
                }, 
                Order: {
                    digits: "排序权重格式错误，请输入正整数或0"
                }
            },

            invalidHandler: function (event, validator) { //display error alert on form submit
                success.hide();
                error.show();
            },
            highlight: function (element) { // hightlight error inputs
                $(element).closest('.form-group').addClass('has-error'); // set error class to the control group
            },
            unhighlight: function (element) { // revert the change done by hightlight
                $(element).closest('.form-group').removeClass('has-error'); // set error class to the control group
            },
            success: function (label) {
                label.closest('.form-group').removeClass('has-error'); // set success class to the control group
            },
            submitHandler: function (form) {
                success.show();
                error.hide();
            }
        });
         
        $('#color').colorpicker({
            format: 'hex'
        });
        $('#color').blur(function () {
            $('.coner-color').css("background-color", $('#color').val());
        }).click(function () {
            $('.coner-color').css("background-color", $('#color').val());
        });

        $('#btnSave').click(function () {
            postData();
        });

        $('#ParentID').change(function () {
            initCategoryTag();
        });
        $("#btnClear").click(function () {
            $('#formMallCategory')[0].reset();
            if ($("#formMallCategory #id").val()>0) {
                initCategoryTag();
            } else {
                $('#ParentID').val(0);
                initCategoryTag();
            }
        });

        var tips = MpTools.getUploadPhotoTips(1, 60, 60, 4);
        $("#spanTips_photoUrl").html(tips);
    }

    var initCategoryTag = function () {
        if ($('#ParentID').val() == "0") {

            $("#divCategoryTag").show();
            $("#divColor").show();
            $('#divIcon').show();
            $("#divCategoryType").hide();
        }
        else {
            $("#divCategoryTag").hide();
            $("#divColor").hide();
            $('#divIcon').hide();
            $("#divCategoryType").show();
        }
        //getMaxSubCode();
    }

    //获取子级最大编号
    var getMaxSubCode = function () {

        var rqData = {
            parentCode: $("#ParentID").val(),
            mallId: $("#mallID").val(),
            categoryId: $("#id").val() || 0,
        };

        $.ajax({
            type: "GET",
            data: rqData,
            url: "/api/mp/mallCategory/getNextMallCategoryCode",
            success: function (res) {
                if (res && res.m === 1 && res.d && res.d.success === 1) {
                    $("#code").val(res.d.maxCode);
                }
            },
            error: function (res) {
                App.showTips("获取二级业态失败，请重试!");
            }
        });
    }

    return {
        init: function () {
            handleEdit();
            handleUploadify();
            initCategoryTag();
        },
        //addContent: addContent,
        //delContent: delContent,
        //doAddContent: doAddContent,
        //editContent: editContent,
        //doEditContent: doEditContent
        getMaxSubCode: getMaxSubCode,
        initCategoryTag: initCategoryTag
    };
}();
