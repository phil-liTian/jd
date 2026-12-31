var AppSettingList = function () {
    //搜索
    var searchData = function (pageIndex) {
        pageIndex = pageIndex || 1;

        var rqData = {
            appName: $("#AppName").val(),
            mallID: $("#MallID").val(),
            pageIndex: pageIndex,
            pageSize: 10,
            jsFunc: "searchData"
        };

        var pageContent = $('#divList');
        App.blockUI(pageContent, false);

        $.ajax({
            type: "POST",
            data: rqData,
            url: "/AppSetting/AppSettingListView",
            success: function (res) {
                App.unblockUI(pageContent);

                if (res != null && res != "") {
                    $("#divList").html(res);
                }
                //action
                fixedTableColumn();
            },
            error: function (res) {
                App.unblockUI(pageContent);

                $('#modal_tip_body').html('搜索失败，请重试!');
                $('#modal_tip').modal('show');
                setTimeout(function () {
                    $('#modal_tip').modal('hide');
                }, 2000);
            }
        });

        return false;
    }

    var handleForm = function () {

        //$('#keyword').keypress(function (e) {
        //    if (e.which == 13) {
        //        searchData();
        //        return false;
        //    }
        //});
  
        //删除图片
        $("button[id='AddAppSetting']").click(function () {
            $('#divAppSetting').modal('show');
        });

        $('#btnSearch').click(function () {
            searchData();
        });
        //保存
        $('#btnConfirm').click(function () {
            saveAppSettings();
        });
    }

    // 添加字段
    var addFeeType = function (obj) {

        $(obj).parents("thead").next().append($("#hidRaw").val());
        $("select[name='IDList']").select2({
            placeholder: "Select",
            allowClear: true
        });

    }

    // 删除字段
    function delFeeType(obj) {
        if (confirm("确认要删除该条数据？")) {
            $(obj).parents("tr").remove();
        }
    }
    var form = $('#formAdddAppSetting');

    //保存
    var saveAppSettings = function () {
        if (form.validate().form()) {
            var formJson = form.serializeObject();
            var mallIdArray = [];
            if (formJson.IDList)
                $.each(formJson.IDList.split(","), function (i, item) {
                    mallIdArray.push(item);
                });
            formJson.IDList = mallIdArray;
  
            $.ajax({
                type: "POST",
                data: "data=" + encodeURIComponent(JSON.stringify(formJson)) + "&isAdd=true" + "&appId=" + $("#ID").val(),
                url: "/AppSetting/SaveAppObj",
                success: function (res) {
                    if (res.result) {
                        App.showTips("保存成功，标识ID为：" + res.err);
                        $('#divAppSetting').modal('hide');
                        setTimeout(function () {
                            searchData();
                        }, 2000);
                    }
                    else
                        App.showTips(res.err);
                },
                error: function (res) {
                    App.showTips("保存失败，请重试!");
                }
            });
        }
    }

    return {
        init: function () {
            handleForm();
            window.searchData = searchData;
            window.addFeeType = addFeeType;
            window.delFeeType = delFeeType;
            searchData();
        }
    };
}();


var AppSettingEditor = function () {

    var form = $('#formAppSetting');

    //保存
    var saveAppSettings = function () {
        if (form.validate().form()) {
            var formJson = form.serializeObject();
            var mallIdArray = [];
            if (formJson.IDList)
                $.each(formJson.IDList.split(","), function (i, item) {
                    mallIdArray.push(item);
                });
            formJson.IDList = mallIdArray;
            $.ajax({
                type: "POST",
                data: "data=" + encodeURIComponent(JSON.stringify(formJson)) + "&isAdd=" + $("#IsAdd").val() + "&appId=" + $("#hidID").val(),
                url: "/AppSetting/SaveAppObj",
                success: function (res) {
                    if (res.result && $("#IsAdd").val().toUpperCase() == "TRUE") {
                        App.showTips("保存成功");
                        setTimeout(function () {
                            window.location.replace("/AppSetting/AppSettingEdit?appId=" + res.err);
                        }, 2000);
                    }
                    else
                        App.showTips(res.err);
                },
                error: function (res) {
                    App.showTips("保存失败，请重试!");
                }
            });
        }
    }

    // 添加字段
    var addFeeType = function (obj) {

        $(obj).parents("thead").next().append($("#hidRaw").val());
        $("select[name='IDList']").select2({
            placeholder: "Select",
            allowClear: true
        });
    
    }

    // 删除字段
    function delFeeType(obj) {
        if (confirm("确认要删除该条数据？")) {
            $(obj).parents("tr").remove();
        }
    }

    $('#btnRemoveAvatar').click(function () {
        var avt = $("#imgAvatar");
        avt.attr("src", avt.attr("defaultSrc"));
        $("#Logo").val('');
    });

    var handleUploadify = function () {
        //var folder = "mc";

        App.uploadifive("AvatarUploadify", "上传", 56, 25, "divQueueForUploadify", App.img_folder, App.UpLoadType.File, function () {
            if (arguments[3] != null && arguments[2] != null) {
                var resJSON = eval('(' + arguments[3] + ')');
                if (resJSON.err == '') {
                    $("#imgAvatar").attr("src", App.ImgBaseURL + "/" + App.img_folder + "/" + App.getNewImage(App.img_folder + "/" + resJSON.filePath, 500, 1));
                    $("#Logo").val($("#imgAvatar").attr("src"));
                }
                else {
                    window.alert(resJSON.err);
                }
            }
        });

    }

    var handleBasicInfo = function () {
        var error = $('.alert-danger', form);
        var success = $('.alert-success', form);
        form.validate({
            errorElement: 'span', //default input error message container
            errorClass: 'help-block', // default input error message class
            focusInvalid: false, // do not focus the last invalid input
            ignore: "",
            rules: {
                ID: {
                    required: true,
                    number: true
                },
                Name: {
                    required: true
                }
            },

            messages: {
                ID: {
                    required: "请填写表识Id",
                    number: "Id只能是数字"
                },
                Name: {
                    required: "请填写App名称"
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
            },
            errorPlacement: function (error, element) {
                if (element.is(":checkbox"))
                    error.appendTo($("#chkTargetParent"));
                else
                    error.insertAfter(element);
            }
        });

        $('#btnSave').click(function () {
            saveAppSettings();
        });

        //删除图片
        $("button[id^='AddAppSetting']").click(function () {
            alert(1);
        });
    }
    
 

    return {
        //main function to initiate the module
        init: function () {
            handleBasicInfo();
            handleUploadify();
            window.addFeeType = addFeeType;
            window.delFeeType = delFeeType;
        }
    };

}();