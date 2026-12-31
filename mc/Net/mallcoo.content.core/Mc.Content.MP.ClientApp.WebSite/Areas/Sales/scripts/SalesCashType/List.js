var List = function () {
    var md = {
        _name: "现金",
    };
    var pageContent = $('#divList');

    var getList = function (pageIndex) {
        var postData = {
            //pageIndex: pageIndex || 1,
            //pageSize: 10,
            //jsFunc: "List.getList",
            //pageName: $("#sPageName").val(),
            //status: $('#status').val(),
            mallID: $('#mallID').val(),
        };

        App.blockUI(pageContent, false);

        $.ajax({
            type: "POST",
            data: postData,
            async: false,
            url: "/Sales/SalesCashType/ListView",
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


    var form = $("#formEdit");
    var handleForm = function () {
        var error = $('.alert-danger', form);
        var success = $('.alert-success', form);

        form.validate({
            errorElement: 'span',
            errorClass: 'help-block',
            focusInvalid: true,
            ignore: '',
            rules: {
                Name: {
                    required: true,
                    nameLen: true,
                    nameSymbol: true,
                },
            },
            messages: {
                Name: {
                    required: "请输入名称",
                    nameLen: "名称最多只能30个字符",
                    nameSymbol: "请输入中文、英文或者数字",
                },
            },
            invalidHandler: function (event, validator) { //display error alert on form submit
                success.hide();
                error.show();
            },
            highlight: function (element) {
                $(element).closest('.form-group').addClass('has-error'); // set error class to the control group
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

        $("#btnSearch").click(function () {
            getList();
        });

        $("#btnPostSave").click(function () {
            save();
        });

        jQuery.validator.addMethod('nameLen', function (value, element) { if (charCodeLen(value) > 30) return false; return true; }, '名称最多只能30个字符');//!false
        jQuery.validator.addMethod('nameSymbol', function (value, element) { return charCodeSymbol(value) }, '请输入中文、英文或者数字');//!false


    }

    //执行修改状态操作
    var changeStatus = function (id, status, name) {
        if (md._name == name) {
            App.showTips('现金类别不能删除'); return;
        }
        if (!confirm("删除后将不可恢复，是否继续？"))
            return false;
        var rqData = {
            id: id,
            status: status
        };

        $.ajax({
            type: "POST",
            data: rqData,
            url: "/Sales/SalesCashType/ChangeStatus",
            success: function (res) {
                if (res != null && res != "") {
                    if (res.success) {
                        App.showTips("删除成功");
                        getList();
                    }
                    else {
                        App.showTips(res.err);
                    }
                }
            },
            error: function (res) {
                App.showTips('状态修改失败，请重试!');
            }
        });

        //$("#btnConfirm").unbind("click");
    }

    //设置默认
    var setDefault = function (mallID, id, isdefault) {
        if (isdefault == 1)
            return false;
        if (!confirm("是否设置为默认类别"))
            return false;
        var rqData = {
            mallID: mallID,
            id: id,
        };

        $.ajax({
            type: "POST",
            data: rqData,
            url: "/Sales/SalesCashType/SetDefault",
            success: function (res) {
                if (res != null && res != "") {
                    if (res.success) {
                        App.showTips("已修改为默认类别");
                        getList();
                    }
                    else {
                        App.showTips(res.err);
                    }
                }
            },
            error: function (res) {
                App.showTips('设置失败，请重试!');
            }
        });

        //$("#btnConfirm").unbind("click");
    }

    //编辑弹出
    var edit = function (id, name) {
        //if (md._name == name) {
        //    App.showTips('现金类别不能编辑'); return;
        //}
        $('#divEdit').modal("show");
        form[0].reset();
        editInitData(id);
    }

    //编辑加载数据
    var editInitData = function (id) {
        $('#id').val(id);
        $('#hxTitles').text("编辑");
        if (id == 0) {
            $('#hxTitles').text("新增");
            return;
        }
        $.ajax({
            url: "/Sales/SalesCashType/GetData",
            type: "POST",
            data: { id: id },
            success: function (res) {
                if (res.data != null) {

                    $('#name').val(res.data.Name);
                    //Radio
                    $(".radio").find("span").removeClass("checked");
                    if (res.data.IsRequire) {
                        $(".radio:first").find("span").addClass("checked");
                    }
                    else {
                        $(".radio:last").find("span").addClass("checked");
                    }
                }
            },
            error: function () {
                App.unblockUI(pageContent);
                App.showTips('加载数据失败，请重试！');
            }
        });

    }

    //保存
    var save = function () {
        if (form.validate().form()) {
            var data = form.serializeObject();
            data.MallID = $('#mallID').val();
            data.IsRequire = Boolean(parseInt($(".radio .checked>input").val()));

            var pageContent = $('.portlet-body');
            App.blockUI(pageContent, false);

            var postData = {
                formData: JSON.stringify(data)
            };
            $.ajax({
                url: "/Sales/SalesCashType/DoEdit",
                type: "POST",
                data: postData,
                success: function (res) {
                    App.unblockUI(pageContent);
                    if (res.success) {
                        $('#divEdit').modal("hide");
                        App.showTips("操作成功", 2500, function () {
                            getList();
                        });
                    }
                    else {
                        App.showTips(res.err || '操作失败');
                    }
                },
                error: function () {
                    App.unblockUI(pageContent);
                    App.showTips('操作失败，请重试！');
                }
            });
        }
    }

    var sortBy = "";
    var sortDirection = "";
    var toggleSort = function (elem, name) {
        var preSortDirection = $(elem).attr("class");

        if (preSortDirection.indexOf("desc") > 0) {
            $(elem).attr("class", "sorting_asc");
            sortDirection = "asc";
        } else {
            $(elem).attr("class", "sorting_desc");
            sortDirection = "desc";
        }
        sortBy = name;

        getList();
    }

    return {
        init: function () {
            handleForm();
            getList();
            //var n = "微信1a^b";
            //var c = n.charCodeLen();
            //console.log(c)
        },
        getList: getList,
        edit: edit,
        save: save,
        changeStatus: changeStatus,
        setDefault: setDefault
    };
}();
//字符长度
function charCodeLen(str) {
    var len = 0;
    for (var i = 0; i < str.length; i++) {
        if (str.charCodeAt(i) > 127 || str.charCodeAt(i) == 94) {
            len += 2;
        } else {
            len++;
        }
    }
    return len;
}
//验证不能有特殊符号
function charCodeSymbol(str) {
    var req = /^[^~!@#$%^&*()_+{}:"<>?！￥……（）——：“《》？\[\];',.\/，。、]+$/;
    return req.test(str);
}
//数字: 48 - 57
//小写字母: 97 - 122
//大写字母: 65 - 90