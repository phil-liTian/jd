var List = function () {

    var pageContent = $('#divList');

    var GetCarNoList = function (pageIndex) {
        var postData = {
            pageIndex: pageIndex || 1,
            pageSize: 10,
            jsFunc: "List.GetCarNoList",
            CarNo: $("#CarNo").val() || "",
            Mobile: $("#Mobile").val() || "",
            MallID: $("#MallID").val()
        };

        App.blockUI(pageContent, false);

        $.ajax({
            type: "POST",
            data: postData,
            async: false,
            url: "/GHHL/CarNoListView",
            success: function (res) {
                App.unblockUI(pageContent);

                if (res != null && res != "") {
                    $("#divList").html(res);
                }
                fixedTableColumn();
            },
            error: function (res) {
                App.unblockUI(pageContent);
                App.showTips('操作失败，请重试！');
            }
        });
    };
    var isNullOrEmpty = function (value) {

        if (value == null || String.prototype.trim.call(value) === "") {
            return true;
        }
        else {
            return false;
        }
    }

    var addCarNoFunc = function () {

        handleEdit("#formAdd")
        var form = $("#formAdd")
        if (!form.validate().form()) {
            return;
        }
        var formData = form.serializeObject()
        formData.Mobile = formData.UserMobile;
        formData.ID = 0;
        if (!isNullOrEmpty(formData.UserCarNo)) {
            var carNoString = formData.UserCarNo.replace(/\s+/g, "");
            carNoString = carNoString.toUpperCase();
            formData.CarNoList = carNoString.split(',');
            if (formData.CarNoList == null || formData.CarNoList.length <= 0) {
                App.showTips('车牌号输入有误，请重试！');
                return;
            }
        } else {
            App.showTips('车牌号输入有误，请重试！');
            return;
        }
        App.blockUI(pageContent, false);
        $.ajax({
            url: "/GHHL/SaveCarNo",
            data: { postData: JSON.stringify(formData)},
            type: "POST",
            success: function (result) {
                if (result && result.success) {
                    $("#AddCarNoModal").modal('hide');
                    $("#AddUserMobile").val("");
                    $("#AddUserCarNo").val("");
                    GetCarNoList();
                }
                else {
                    App.showTips(result.message);
                }
            },
            error: function (err) {
                App.unblockUI(pageContent);
                App.showTips('操作失败，请重试！');
            }
        });
    }

    var AddCarNo = function () {
        //弹出添加框
        $("#AddCarNoModal").modal('show')
    }
    var changeCarNoFunc = function () {

        handleEdit("#formChange")
        var form = $("#formChange")
        if (!form.validate().form()) {
            return;
        }
        var formData = form.serializeObject()
        formData.Mobile = formData.UserMobile;
        if (!isNullOrEmpty(formData.UserCarNo)) {
            var carNoString = formData.UserCarNo.replace(/\s+/g, "");
            carNoString = carNoString.toUpperCase();
            formData.CarNoList = carNoString.split(',');
            if (formData.CarNoList == null || formData.CarNoList.length <= 0) {
                App.showTips('车牌号输入有误，请重试！');
                return;
            }
        } else {
            App.showTips('车牌号输入有误，请重试！');
            return;
        }
        App.blockUI(pageContent, false);
        $.ajax({
            url: "/GHHL/SaveCarNo",
            data: { postData: JSON.stringify(formData) },
            type: "POST",
            success: function (result) {
                if (result && result.success) {
                    $("#CarNoModal").modal('hide');
                    $("#UserCarNo").val("");
                    GetCarNoList();
                }
                else {
                    App.showTips(result.message);
                }
            },
            error: function (err) {
                App.unblockUI(pageContent);
                App.showTips('操作失败，请重试！');
            }
        });
    }
    var ChangeCarNo = function (id,mobile,carNo) {
        $("#ModelID").val(id);
        $("#ChangeUserMobile").val(mobile);
        $("#UserMobile").text(mobile);
        $("#UserCarNo").val(carNo);
        $("#CarNoModal").modal('show');
    }

    var ImportCarNoList = function () {
        $('#sysfuncModal').modal('show');
    }
    function hideSysFuncModal() {
        $('#sysfuncModal').modal('hide');
    }
    function showSysFuncModal() {
        $('#sysfuncModal').modal('show');
    }

    //只重置部分标签
    if (handleEditValidate) {
        $("#divConfirmFrom .has-error").removeClass("has-error");
        handleEditValidate.resetForm();
    }

    //弹出框的表单提交
    var handleEditValidate;
    var handleEdit = function (idSelect) {
        var form = $(idSelect)
        var error = $('.alert-danger', form);
        var success = $('.alert-success', form);

        handleEditValidate = form.validate({
            errorElement: 'span', //default input error message container
            errorClass: 'help-block', // default input error message class
            focusInvalid: true, // do not focus the last invalid input
            ignore: "",
            rules: {
                UserCarNo: {
                    required: true
                },
                UserMobile: {
                    required: true,
                    maxlength: 11,
                },
            },

            messages: {
                UserCarNo: {
                    required: "请输入车牌号"
                },
                UserMobile: {
                    required: "请输入手机号"
                },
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

    }

    var handleForm = function () {

        $("#btnSearch").click(function () {
            GetCarNoList();
        });

    }

    var DeleteRow = function (id) {
        var message = "确认要删除该条记录吗？";
        if (confirm(message)) {
            App.blockUI(pageContent, false);
            $.ajax({
                url: "/GHHL/DeleteCarNoRow",
                data: { MallID:$("#MallID").val(),
                    ID: id 
                },
                type: "POST",
                success: function (result) {
                    if (result && result.success) {
                        GetCarNoList();
                    }
                    else {
                        App.showTips(result.message);
                    }
                },
                error: function () {
                    App.unblockUI(pageContent);
                    App.showTips('操作失败，请重试！');
                }
            });
        }
    }

    return {
        init: function () {
            handleForm();
            uploadifive();
            GetCarNoList();
        },
        GetCarNoList: GetCarNoList,
        DeleteRow: DeleteRow,
        AddCarNo: AddCarNo,
        addCarNoFunc: addCarNoFunc,
        ChangeCarNo: ChangeCarNo,
        changeCarNoFunc: changeCarNoFunc,
        isNullOrEmpty: isNullOrEmpty,
        ImportCarNoList: ImportCarNoList,
        hideSysFuncModal: hideSysFuncModal,


    };
}();

function uploadifive() {
    var formData = {
        mallID: $("#MallID").val(),
    }

    $('#modal_file').uploadifive({
        'auto': true,
        'multi': false,
        'buttonText': "选择Excel文件并导入",
        'buttonClass': 'button-size',//自定义样式
        'width': 135,
        'height': 38,
        'removeCompleted': true,
        'formData': formData,
        'uploadScript': '/GHHL/Import',
        'onSelect': function () {
        },
        'onError': function () {
            if (arguments[3] != null) {
                window.alert('上传错误请重试，代码：' + arguments[3].info);
            }
        },
        'onUploadComplete': function (file, data) {
            if (data != null) {
                data = JSON.parse(data);
                if (data.IsSuccess) {
                    if (data.err) {
                        App.showTips("导入成功</br>" + data.err, 5000);
                        var html = "";
                        if (data.updateData != null && data.updateData.length > 0) {
                            html += "已存在的手机号绑定车牌信息更新<br />";
                            $(data.updateData).each(function () {
                                html += this + "<br />";
                            })
                        }
                        if (data.errData != null && data.errData.length > 0) {
                            html += "存在手机号查询会员异常<br />";
                            $(data.errData).each(function () {
                                html += this + "<br />";
                            })
                        }

                        $('#modal_err').html(html);

                    }
                    else {
                        App.showTips("导入成功", 3000, List.hideSysFuncModal());
                    }
                    List.GetCarNoList();
                }
                else {
                    App.showTips("导入失败-" + data.err, 5000);
                }
            }
        }
    });
}