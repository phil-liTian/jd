var List = function () {
    var form = $("#formReply");
    //查询
    var searchData = function (pageIndex) {
        pageIndex = pageIndex || 1;
        var pageContent = $("#divList");
        App.blockUI(pageContent, false);

        var postData = {
            mallID: $("#MallID").val(),
            jsFunc: "List.searchData",
            pageIndex: pageIndex,
            pageSize: 10
        };

        $.ajax({
            type: "POST",
            data: postData,
            url: "/api/mp/Mall/MallQAFastReplyListView",
            success: function (res) {
                App.unblockUI(pageContent);

                if (res != null && res != "") {
                    if (typeof res === 'object' && res.m === 1 && res.d && res.d.data) {
                        // JSON格式数据，使用Nunjucks模板渲染
                        var template = $('#MallQAFastReplyListTemplate').html();
                        var strHtml = nunjucks.renderString(template, res.d);
                        $("#divList").html(strHtml);

                        // 初始化分页控件
                        $("#pageContainer").mcPager({
                            pageIndex: res.d.pageIndex,
                            pageSize: res.d.pageSize,
                            className: "pagination",
                            totalPageCount: res.d.totalCount,
                            ajaxProviderFormat: "List.searchData({0})"
                        });

                        // 处理权限控制
                        $('[data-permission-cell]').each(function() {
                            var $element = $(this);
                            var permission = $element.data('permission');
                            if (permission) {
                                checkPermission([permission], $element[0]);
                            }
                        });
                    } else if (typeof res === 'string') {
                        // HTML格式数据，直接显示（兼容旧格式）
                        $("#divList").html(res);
                    }
                } else {
                    $("#divList").html("暂无数据");
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);
                setTimeout(function () {
                    App.showTips('操作失败，请重试!');
                }, 2000);
            }
        });
    };

    //新增编辑
    var doEdit = function () {
        var pageContent = $('#divReply');
        
        if (form.validate().form()) {
            App.blockUI(pageContent, false);

            $.ajax({
                type: "get",
                data: "id=" + $("#ID").val() + "&mallId=" + $("#MallID").val() + "&name=" + $("#Name").val(),
                url: "/api/mp/Mall/CheckReplyNameIsExist",
                success: function (res) {
                    if (res != null && res != "") {
                        if (res.m == 1) {
                            $.ajax({
                                type: "POST",
                                data: "postData=" + encodeURIComponent(JSON.stringify(form.serializeObject())),
                                url: "/api/mp/Mall/DoEditMallQAFastReply",
                                success: function (res) {
                                    App.unblockUI(pageContent);
                                    if (res != null && res != "" && res.m === 1) {
                                        App.showTips(res.m === 1 ? "保存成功！" : res.err);

                                        searchData();
                                        $("#divEdit").modal('hide');

                                    } else {
                                        App.showTips(res.e);
                                        searchData();
                                        $("#divEdit").modal('hide');
                                    }
                                },
                                error: function (res) {
                                    App.unblockUI(pageContent);
                                    setTimeout(function () {
                                        App.showTips('操作失败，请重试!');
                                    }, 2000);

                                }
                            });
                        } else {
                            App.unblockUI(pageContent);
                            $("#Name").closest('.form-group').addClass('has-error');
                            $("#Name").closest('.form-group').find('.help-block').text(res.err);
                        }
                    }

                },
                error: function (res) {
                    App.unblockUI(pageContent);
                    setTimeout(function () {
                        App.showTips('操作失败，请重试!');
                    }, 2000);
                }
            });
        }
    };

    var editItem = function (id, name, content) {
        $("#hxTitle").text("编辑快捷回复");
        $("#Name").closest('.form-group').removeClass('has-error');
        $("#Name").closest('.form-group').find('.help-block').text("");
        $("#Content").closest('.form-group').removeClass('has-error');
        $("#Content").closest('.form-group').find('.help-block').text("");

        $("#ID").val(id);
        $("#Name").val(name);
        $("#Content").val(content);
        $("#divEdit").modal('show');
        $("#btnPost").unbind().bind("click", function () {
            doEdit();
        });
    };

    var delItem = function (id) {
        $('#divConfirm').modal('show');
        $("#btnConfirm").unbind().bind("click", function () {
            doDelMallQAFastReply(id);
        });
    };

    var doDelMallQAFastReply = function (id) {
        var pageContent = $('.portlet');
        App.blockUI(pageContent, false);

        var rqData = {
            id: id,
            mallId: $("#MallID").val()
        };

        $.ajax({
            type: "POST",
            data: rqData,
            url: "/api/mp/Mall/DoDelMallQAFastReply",
            success: function (res) {
                App.unblockUI(pageContent);
                $('#modal_tip_body').html(res.m === 1 ? "删除成功！" : res.e);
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
    };

    //初始化
    var handleForm = function () {
        var error = $('.alert-danger', form);
        var success = $('.alert-success', form);

        $(".form_datetime").datepicker({
            autoclose: true,
            format: 'yyyy-mm-dd',
            pickerPosition: 'bottom-left',
            //todayBtn: true,
            //minuteStep: 1,
            clearBtn: true,
            language: 'cn'
        });

        form.validate({
            errorElement: 'span', //default input error message container
            errorClass: 'help-block', // default input error message class
            focusInvalid: true, // do not focus the last invalid input
            ignore: "",
            rules: {
                Name: {
                    required: true,
                    maxlength: 10
                },
                Content: {
                    required: true
                }
            },

            messages: {
                Name: {
                    required: "请输入回复名称",
                    maxlength: "回复名称不能超过10个字"
                },
                Content: {
                    required: "请输入回复内容"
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

        //新增
        $("#addReply").bind("click", function () {
            $("#hxTitle").text("新增快捷回复");
            $("#Name").closest('.form-group').removeClass('has-error');
            $("#Name").closest('.form-group').find('.help-block').text("");
            $("#Content").closest('.form-group').removeClass('has-error');
            $("#Content").closest('.form-group').find('.help-block').text("");

            $("#ID").val(0);
            $("#Name").val("");
            $("#Content").val("");
            $("#divEdit").modal('show');
            $("#btnPost").unbind().bind("click", function () {
                doEdit();
            });
        });

        //验证名称是否重复
        $("#Name").blur(function () {
            if ($(this).valid() == false) {
                return;
            }

            $.ajax({
                type: "GET",
                data: "id=" + $("#ID").val() + "&mallId=" + $("#MallID").val() + "&name=" + $(this).val(),
                url: "/api/mp/Mall/CheckReplyNameIsExist",
                success: function (res) {
                    if (res != null && res != "" && res.success == false) {
                        $("#Name").closest('.form-group').addClass('has-error');
                        $("#Name").closest('.form-group').find('.help-block').text(res.err);
                    }

                },
                error: function (res) {
                }
            });
        });
    };

    return {
        init: function () {
            searchData(1);
            handleForm();
        },
        searchData: searchData,
        editItem: editItem,
        delItem: delItem
    }
}();