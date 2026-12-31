var List = function () {

    var pageContent = $('#divList');

    var getList = function (pageIndex) {
        var postData = {
            pageIndex: pageIndex || 1,
            pageSize: 10,
            jsFunc: "List.getList",
            pageName: $("#sPageName").val(),
            status:$('#status').val(),
        };

        App.blockUI(pageContent, false);

        $.ajax({
            type: "POST",
            data: postData,
            async: false,
            url: "/Advers/AdsMask/PageLocationListView",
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
                PageName: {
                    required: true,
                },
                Url: {
                    required: true,
                },
                Rank: {
                    digits: true,
                }
            },
            messages: {
                PageName: {
                    required: "请输入名称",
                },
                Url: {
                    required: "请输入Url",
                },
                Rank: {
                    digits: "权重为数字",
                }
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
            url: "/Advers/AdsMask/PageLocationChangeStatus",
            success: function (res) {
                if (res != null && res != "") {
                    if (res.success) {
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
    //编辑弹出
    var edit = function (id) {
        $('#divEdit').modal("show");
        form[0].reset();
        editInitData(id);
    }
    //编辑加载数据
    var editInitData = function (id) {
        if (id == 0)
            return;
        $('#id').val(id);
        $.ajax({
            url: "/Advers/AdsMask/PageLocationGetData",
            type: "POST",
            data: { id: id },
            success: function (res) {
                if (res.data != null) {
                    $('#pageName').val(res.data.PageName);
                    $('#url').val(res.data.Url);
                    $('#rank').val(res.data.Rank);
                    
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

            var pageContent = $('.portlet-body');
            App.blockUI(pageContent, false);

            var postData = {
                formData: JSON.stringify(data)
            };

            $.ajax({
                url: "/Advers/AdsMask/PageLocationDoEdit",
                type: "POST",
                data: postData,
                success: function (res) {
                    App.unblockUI(pageContent);
                    if (res.success) {
                        $('#divEdit').modal("hide");
                        getList();
                    }
                    else {
                        App.showTips(res.message || '操作失败');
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
        },
        getList: getList,
        edit: edit,
        save: save,
        changeStatus: changeStatus,
    };
}();