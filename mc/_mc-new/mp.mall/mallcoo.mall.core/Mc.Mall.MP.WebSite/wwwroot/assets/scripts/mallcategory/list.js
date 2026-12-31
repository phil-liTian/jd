;
var List = function () {
    var form = $('#formTheAllCategory');
    var formOrder = $("#formOrder");

    var pageIndex = 1;

    //获取分页列表
    var getMallCategoryList = function (pageIndex0) {

        pageIndex = pageIndex0 || 1;

        var pageContent = $('#divList');
        App.blockUI(pageContent, false);

        var postData = {
            mallId: $("#mallID").val(),
            status: $("#status").val(),
            name: $("#name").val(),
            id1: $("#level1").val(),
            level: $("#categorylevel").val(),
            jsFunc: "List.getMallCategoryList",
            //level: $("#level1").val() && $("#level1").val() != "" != null ? 2 : 0,
            pageIndex: (pageIndex == null) ? 1 : pageIndex,
            pageSize: App.PageSize
        };
        $.ajax({
            type: "POST",
            data: postData,
            url: "/MallCategory/ListView?groupID=" + App.getQueryStringByName('groupID'),
            success: function (res) {
                App.unblockUI(pageContent);

                if (res != null && res != "") {
                    $('#divList').html(res);
                } else {
                    $('#divList').html("暂无数据");
                }
                //fixedTableColumn();
            },
            error: function (res) {
            }
        });
    }

    //执行启用操作
    var changeEnabledStatus = function (name,id) {
        $('#divEnabled').modal('show');
        $('#enabletip').html(name);
        $("#btnEnabled").one("click",function () {
            var rqData = {
                id: id
            };

            $.ajax({
                type: "POST",
                data: rqData,
                url: "/MallCategory/ChangeEnabledStatus",
                success: function (res) {
                    App.showTips(res.success ? "启用成功！" : res.err);
                    getMallCategoryList(pageIndex);
                },
                error: function (res) {
                    App.showTips('启用失败，请重试!');
                }
            });
        });
    }

    //执行禁用操作
    var changeDisabledStatus = function (name,id) {
        $('#divDisabled').modal('show');
        $('#disabletip').html(name);
        $("#btnDisabled").one("click",function () {
            var rqData = {
                id: id
            };

            $.ajax({
                type: "POST",
                data: rqData,
                url: "/MallCategory/ChangeDisabledStatus",
                success: function (res) {
                    App.showTips(res.success ? "禁用成功！" : res.err);
                    getMallCategoryList(pageIndex);
                },
                error: function (res) {
                    App.showTips('禁用失败，请重试!');
                }
            });
        });
    }

    //执行删除操作
    var deleteMallCategory = function (name,id) {
        $('#divConfirm').modal('show');
        $('#deletetip').html(name);
        $("#btnConfirm").click(function () {
            var rqData = {
                id: id
            };

            $.ajax({
                type: "POST",
                data: rqData,
                url: "/MallCategory/DeleteMallCategory",
                success: function (res) {
                    App.showTips(res.success ? "删除成功！" : res.err);
                    getMallCategoryList(pageIndex);
                },
                error: function (res) {
                    App.showTips('删除失败，请重试!');
                }
            });
        });
    }


    //执行修改状态操作
    var changeStatus = function (id, status) {

        var rqData = {
            id: id,
            status: status
        };

        $.ajax({
            type: "POST",
            data: rqData,
            url: "/MallCategory/ChangeStatus",
            success: function (res) {
                getMallCategoryList(pageIndex);
            },
            error: function (res) {
                App.showTips('状态修改失败，请重试!');
            }
        });

        $("#btnConfirm").unbind("click");
    }

    //查询当前商场业态
    var getMallCategory = function () {
        var pageContent = $('#divList');
        App.blockUI(pageContent, false);

        var rqData = {
            mallID: $("#mallID").val(),
        };

        $.ajax({
            type: "POST",
            data: rqData,
            url: "/MallCategory/Check",
            success: function (res) {
                App.unblockUI(pageContent);
                if (res != null && res != "") {
                    if (res.success == -1) {
                        $("#divShowCopy").modal("show");
                    }
                    else {
                        if (confirm("确认要复制吗？")) {
                            mallCategoryCopy(0);
                        }
                    }
                }
            },
            error: function (res) {
            }
        });
    }

    //复制猫酷业态
    var mallCategoryCopy = function (isDelete) {
        var pageContent = $('#divList');
        App.blockUI(pageContent, false);

        var rqData = {
            mallID: $("#mallID").val(),
            isDelete: isDelete,
        };

        $.ajax({
            type: "POST",
            data: rqData,
            url: "/MallCategory/Copy",
            success: function (res) {
                App.unblockUI(pageContent);
                App.showTips(res.success ? "复制成功！" : res.err, 1500, function () {
                    window.location.reload();
                });
            },
            error: function (res) {
            }
        });
    }

    //提交页面—配置【全部】图标
    var postEditAllIcon = function () {
        if (form.validate().form()) {
            var pageContent = $('#divList');
            App.blockUI(pageContent, false);

            var rqData = {
                mallID: $("#mallID").val(),
                ID: $("#c_ID").val(),
                Name: $("#c_Name").val(),
                Icon: $("#c_Icon").val()
            };
            $.ajax({
                type: "POST",
                data: "formData=" + encodeURIComponent(JSON.stringify(rqData)),
                url: "/MallCategory/DoEditAllIcon",
                success: function (res) {
                    App.unblockUI(pageContent);
                    $("#divEditAllIcon").modal("hide");
                    App.showTips(res.success ? "保存成功！" : res.err, 1500, function () {
                        //window.location.reload();
                    });
                },
                error: function (res) {
                    App.unblockUI(pageContent);
                    $("#divEditAllIcon").modal("hide");
                    App.showTips('保存失败，请重试!');
                }
            });
        }
    }

    //配置【全部】图标
    var editAllIcon = function () {

        var pageContent = $('#divList');
        App.blockUI(pageContent, false);

        var rqData = {
            mallID: $("#mallID").val(),
        };

        $.ajax({
            type: "POST",
            data: rqData,
            url: "/MallCategory/EditAllIcon",
            success: function (res) {
                App.unblockUI(pageContent);
                if (res != null && res != "") {
                    if (res.theAllCategory != null) {
                        $("#c_ID").val(res.theAllCategory.ID);
                        $("#c_Name").val(res.theAllCategory.Name);
                        $("#c_Icon").val(res.theAllCategory.Icon);
                        if (res.iconUrl != "") {
                            $("#photoUrl").attr("src", res.iconUrl);
                        } else {
                            $("#photoUrl").attr("src", App.ImgBaseURL + App.DefaultSrc);
                        }
                    }
                    $("#divEditAllIcon").modal("show");
                }
            },
            error: function (res) {
            }
        });
    }

    //修改排序权重
    var showChangeRank = function (id, rank) {
        $("#Rank").val(rank);

        $("#divShowRank").modal("show");

        $("#btnPostRank").unbind("click").bind("click", function () {
            doChangeRank(id);
        });
    }

    //编辑排序权重
    var doChangeRank = function (id) {

        if (formOrder.validate().form()) {

            var postData = {
                id: id,
                rank: $("#Rank").val()
            };

            $.ajax({
                type: "POST",
                data: postData,
                url: "/MallCategory/ChangeRank",
                success: function (res) {
                    if (res != null && res != "") {
                        if (res.success) {
                            App.showTips(res.success ? "排序权重修改成功！" : res.err);
                            getMallCategoryList(pageIndex);
                            $("#divShowRank").modal("hide");
                        }
                    }
                },
                error: function (res) {
                    App.showTips('修改失败，请重试!');
                }
            });
        }
    }

    //处理上传
    var handleUploadify = function () {
        App.uploadifive("photoUploadify", "上传", 56, 25, "divQueueForUploadify", App.img_folder, App.UpLoadType.File, function () {
            if (arguments[3] != null && arguments[2] != null) {
                var resJSON = eval('(' + arguments[3] + ')');
                if (resJSON.fileType != "png" && resJSON.fileType != "jpg" && resJSON.fileType != "jpeg") {
                    window.alert("图片格式不正确！");
                    return false;
                }
                if (resJSON.err == '') {
                    //$("#photoUrl").attr("src", App.ImgBaseURL + "/" + App.img_folder + "/" + App.getNewImage(App.img_folder + "/" + resJSON.filePath, 500, 1));
                    //$("#c_Icon").val(App.img_folder + "/" + resJSON.filePath);
                    //var upUrl = App.UploadBaseURL + "/" + App.img_folder + "/" + resJSON.filePath;
                    var upUrl = App.ImgBaseURL + App.img_folder + "/" + resJSON.fileGuid + "." + resJSON.fileType;
                    App.imgLoad(upUrl, function (pw, ph) {
                        if (pw != 60 || ph != 60) {
                            var tips = MpTools.getUploadPhotoTips(1, 60, 60, 4, true);
                            window.alert(tips);
                            return false;
                        }
                        $("#photoUrl").attr("src", App.ImgBaseURL + "/" + App.img_folder + "/" + App.getNewImage(App.img_folder + "/" + resJSON.filePath, 500, 1));
                        $("#c_Icon").val(App.img_folder + "/" + resJSON.filePath);
                    });
                }
                else {
                    window.alert(resJSON.err);
                }
            }
        });

        $('#btnRemovePhoto').click(function () {
            $("#photoUrl").attr("src", $("#photoUrl").attr("defaultSrc"));
            $("#c_Icon").val("");
        });
    }

    //导出
    var exportMallCategoryList = function () {
        var rqData = "mallId=" + $("#mallID").val();
        rqData += "&status=" + $("#status").val();
        rqData += "&name=" + $("#name").val();
        rqData += "&id1=" + $("#level1").val();
        rqData += "&level=" + $("#categorylevel").val();
        rqData += "&" + Math.random();
        window.open("/MallCategory/ExportMallCategoryList?" + rqData);
    }

    var handleECard = function () {

        $(".form_datetime").datepicker({
            autoclose: true,
            format: 'yyyy-mm-dd',
            pickerPosition: 'bottom-left',
            language: 'cn'
        });


        $('#name').keypress(function (e) {
            if (e.which == 13) {
                getMallCategoryList();
            }
        });

        $("#btnSearch").click(function () {
            getMallCategoryList();
        });

        $("#btnPostCopy").click(function () {
            $("#divShowCopy").modal("hide");
            var isDelete = $('input:radio[name="RdCopy"]:checked').val();

            mallCategoryCopy(isDelete);
        });

        $("#btnPostEditAllIcon").click(function () {
            postEditAllIcon();
        });

        $('#c_Color').colorpicker({
            format: 'hex'
        });

        $("#btnExport").click(function () {
            exportMallCategoryList();
        });

        var error = $('.alert-danger', form);
        var success = $('.alert-success', form);

        form.validate({
            errorElement: 'span', //default input error message container
            errorClass: 'help-block', // default input error message class
            focusInvalid: true, // do not focus the last invalid input
            ignore: "",
            rules: {
                //c_Name: {
                //    required: true
                //}
            },

            messages: {
                //c_Name: {
                //    required: "请输入显示名称"
                //}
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

        formOrder.validate({
            errorElement: 'span', //default input error message container
            errorClass: 'help-block', // default input error message class
            focusInvalid: true, // do not focus the last invalid input
            ignore: "",
            rules: {
                Rank: {
                    digits: true,
                    required: true,
                    maxlength:9
                }
            },

            messages: {
                Rank: {
                    digits: "请输入不小于0的整数",
                    required: "请输入排序权重",
                    maxlength:"最长输入9位"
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

        var tips = MpTools.getUploadPhotoTips(1, 60, 60, 4);
        $("#spanTips_photoUrl").html("1."+tips);
    }

    return {
        init: function () {
            handleECard();
            handleUploadify();
            getMallCategoryList();
            window.changeStatus = changeStatus;
            window.showChangeRank = showChangeRank;
        },

        getMallCategoryList: getMallCategoryList,
        getMallCategory: getMallCategory,
        mallCategoryCopy: mallCategoryCopy,
        editAllIcon: editAllIcon,
        postEditAllIcon: postEditAllIcon,
        deleteMallCategory: deleteMallCategory,
        changeDisabledStatus: changeDisabledStatus,
        changeEnabledStatus: changeEnabledStatus
    };

}();