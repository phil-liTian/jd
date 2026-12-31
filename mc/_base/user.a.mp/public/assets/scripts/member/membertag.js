var Edit = function () {
    var form = $('#formInfo');

    var searchData = function (pageIndex) {
        pageIndex = pageIndex || 1;

        var rqData = "mallID=" + $('#MallID').val();
        rqData += "&pageIndex=" + pageIndex;
        rqData += "&s_tagname=" + $('#S_TagName').val().trim();
        rqData += "&s_content=" + $('#S_Content').val().trim();
        rqData += "&pageSize=" + 20;
        rqData += "&jsfunc=searchData";

        var pageContent = $('#list').closest('.portlet');
        App.blockUI(pageContent, false);

        $.ajax({
            type: "POST",
            data: rqData,
            url: mpGlobalUtils.createRequestPath("/Member/MemberTagListView?groupID=" + App.getQueryStringByName('groupID')),
            success: function (res) {
                App.unblockUI(pageContent);
                if (res != null && res != "") {
                    const{ Data,PageIndex,PageSize,TotalCount } = res.Data
                    const _data = {
                        list: Data || [],
                        PageIndex,
                        PageSize,
                        TotalCount,
                        isHas
                    }

                    // 渲染搜索表单区域
                    mpGlobalUtils.renderNjkTemplate({
                        containerId: 'list',
                        templateId: 'b-template',
                        data: _data
                    });

                    // 初始化分页组件
                    $("#pager").mcPager({
                        pageIndex: pageIndex || _data.PageIndex,
                        pageSize: _data.PageSize || 20,
                        totalPageCount:_data.TotalCount || 0,
                        className: "pagination",
                        ajaxProviderFormat: "Edit.searchData({0})"
                    });
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);
                App.showTips('操作失败，请重试!');
            }
        });

    }

    var addContent = function (elem) {
        var form = $('#formInfo');
        form.validate().resetForm();
        $("#TagName").closest(".has-error").removeClass("has-error");
        $("#Content").closest(".has-error").removeClass("has-error");
        $("#divReply").modal("show");
        if (elem == undefined) {//新增
            $("#formInfo #ID").val("0");
            $("#TagName").val("");
            $("#Content").val("");
        } else {
            var editTr = $(elem).parent("td").parent("tr");
            $("#formInfo #ID").val(editTr.children("td:eq(0)").text());
            $("#TagName").val(editTr.children("td:eq(1)").text());
            $("#Content").val(editTr.children("td:eq(2)").text());
        }
    }

    var delContent = function (id) {
        $('#divConfirm').modal('show');
        $("#btnOK").unbind().bind("click", function () {
            var pageContent = $('.portlet');
            App.blockUI(pageContent, false);

            var rqData = {
                id: id,
                mallId: $("#MallID").val()
            };

            $.ajax({
                type: "POST",
                data: rqData,
                url: mpGlobalUtils.createRequestPath("/Member/DoDelMemberTag?mallID=" + $("#MallID").val()),
                success: function (res) {
                    App.unblockUI(pageContent);
                    $('#modal_tip_body').html(res.success ? "删除成功！" : res.Message);
                    $('#modal_tip').modal('show');
                    setTimeout(function () {
                        $('#modal_tip').modal('hide');
                    }, 2000);

                    searchData();

                },
                error: function (res) {
                    App.unblockUI(pageContent);

                    $('#modal_tip_body').html('删除失败，请重试!');
                    $('#modal_tip').modal('show');
                    setTimeout(function () {
                        $('#modal_tip').modal('hide');
                    }, 2000);
                }
            });
        });

    }

    var handleEdit = function () {
        var form = $('#formInfo');
        var error = $('.alert-danger', form);
        var success = $('.alert-success', form);

        form.validate({
            errorElement: 'span', //default input error message container
            errorClass: 'help-block', // default input error message class
            focusInvalid: true, // do not focus the last invalid input
            ignore: "",
            rules: {
                TagName: {
                    required: true,
                    maxlength: 10,
                    TypeRepeat: true
                },
                Content: {
                    required: true,
                    maxlength: 300,
                },
            },

            messages: {
                TagName: {
                    required: "请输入标签名称",
                    maxlength: "最多输入10个字符",
                    TypeRepeat: "标签名称已存在！"
                },
                Content: {
                    required: "请输入标签描述",
                    maxlength: "最多输入300个字符",
                },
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

        $('#btnConfirm').click(function () {
            var form = $('#formInfo');
            if (form.validate().form()) {
                var pageContent = $('.page-content');
                App.blockUI(pageContent, false);

                var data = {};
                var formJson = form.serializeObject();
                data.postData = JSON.stringify(formJson);
                $("#btnConfirm").attr("disabled", true);
                $.ajax({
                    type: "POST",
                    data: data,
                    url: mpGlobalUtils.createRequestPath("/Member/DoMemberTagSave?mallID=" + $("#MallID").val()),
                    success: function (res) {
                        App.unblockUI(pageContent);
                        $("#btnConfirm").attr("disabled", false);
                        if (res != null && res != "") {
                            $('#divReply').modal('hide');
                            App.showTips(res.success ? "保存成功！" : res.Message, 1500, function () {
                                if (res.success) {
                                    window.location.reload();
                                } else {
                                    $('#divReply').modal('show');
                                }
                            });
                        }
                    },
                    error: function (res) {
                        App.unblockUI(pageContent);
                        App.showTips('处理失败，请重试!');
                        $("#btnConfirm").attr("disabled", false);
                    }
                });
            }
        });

        //验证名称是否重复
        $.validator.addMethod("TypeRepeat", function (value, element, param) {
            var b = false;
            $.ajax({
                type: "POST",
                async: false,
                data: "id=" + $("#ID").val() + "&mallId=" + $("#MallID").val() + "&tagname=" + value,
                url: mpGlobalUtils.createRequestPath("/Member/CheckMemberTagIsExist"),
                success: function (res) {
                    b = res.success;
                },
                error: function (res) {

                }
            });
            return b;
        }, $.validator.format("回复类型已存在！"));

        $("#btnSearch").click(function () {
            searchData();
        })
    }


    return {
        init: function () {
            handleEdit();
            searchData();
            // window.searchData = searchData;
        },
        addContent: addContent,
        delContent: delContent,
        searchData: searchData,
    };
}();