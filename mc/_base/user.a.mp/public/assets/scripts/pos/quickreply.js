var Edit = function () {
    var form = $('#formInfo');

    var searchData = function (pageIndex) {
        pageIndex = pageIndex || 1;

        var rqData = "mallID=" + $('#MallID').val();
        rqData += "&pageIndex=" + pageIndex;
        rqData += "&pageSize=" + 20;
        rqData += "&jsfunc=searchData";

        var pageContent = $('#list').closest('.portlet');
        App.blockUI(pageContent, false);

        $.ajax({
            type: "POST",
            data: rqData,
            url: "/api/user/Pos/QuickReplyListView?groupID=" + App.getQueryStringByName('groupID'),
            success: function (res) {
                App.unblockUI(pageContent);
                if (res?.success) {
                    const { List, TotalCount } = res.Data
                    var container = document.getElementById('list');
                    var template = document.getElementById('listview-template').innerHTML;
                    var data = {
                        list: List
                    };
                    container.innerHTML = nunjucks.renderString(template, data);
                    $("#pager").mcPager({
                        pageIndex: (pageIndex == null) ? 1 : pageIndex,
                        pageSize: 20,
                        totalPageCount: TotalCount || 0,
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

        return false;
    }

    var addContent = function (elem) {
        form.validate().resetForm();
        $("#ReplyType").closest(".has-error").removeClass("has-error");
        $("#ReplyContent").closest(".has-error").removeClass("has-error");
        $("#divReply").modal("show");
        if (elem == undefined) {//新增
            $("#formInfo #ID").val("0");
            $("#ReplyType").val("");
            $("#ReplyContent").val("");
        } else {
            var editTr = $(elem).parent("td").parent("tr");
            $("#formInfo #ID").val(editTr.children("td:eq(0)").text());
            $("#ReplyType").val(editTr.children("td:eq(1)").text());
            $("#ReplyContent").val(editTr.children("td:eq(2)").text());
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
                url: "/api/user/Pos/DoDelQuickReply?mallID=" + $("#MallID").val(),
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
        var error = $('.alert-danger', form);
        var success = $('.alert-success', form);

        form.validate({
            errorElement: 'span', //default input error message container
            errorClass: 'help-block', // default input error message class
            focusInvalid: true, // do not focus the last invalid input
            ignore: "",
            rules: {
                ReplyType: {
                    required: true,
                    TypeRepeat: true
                },
                ReplyContent: {
                    required: true,
                },
            },

            messages: {
                ReplyType: {
                    required: "请输入回复类型",
                    TypeRepeat:"回复类型已存在！"
                },
                ReplyContent: {
                    required: "请输入回复内容",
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
            if (form.validate().form()) {
                var pageContent = $('.page-content');
                App.blockUI(pageContent, false);

                var data = {};
                var formJson = form.serializeObject();
                data.postData = JSON.stringify(formJson);
                $.ajax({
                    type: "POST",
                    data: data,
                    url: "/api/user/Pos/DoQuickReplySave?mallID=" + $("#MallID").val(),
                    success: function (res) {
                        App.unblockUI(pageContent);
                        if (res?.success) {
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
                data: "id=" + $("#ID").val() + "&mallId=" + $("#MallID").val() + "&replytype=" + value,
                url: "/api/user/Pos/CheckReplyTypeIsExist",
                success: function (res) {
                    b = res.success;
                },
                error: function (res) {

                }
            });
            return b;
        }, $.validator.format("回复类型已存在！"));
    }


    return {
        init: function () {
            handleEdit();
            searchData();
            window.searchData = searchData;
        },
        addContent: addContent,
        delContent: delContent,
        searchData: searchData,
    };
}();