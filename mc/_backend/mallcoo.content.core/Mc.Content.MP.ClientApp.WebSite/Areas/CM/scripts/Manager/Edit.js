var CMManagerEdit = function () {
    var form = $('#formInfo');

    var Innit = function () {
        var error = $('.alert-danger', form);
        var success = $('.alert-success', form);

        form.validate({
            errorElement: 'span', //default input error message container
            errorClass: 'help-block', // default input error message class
            focusInvalid: true, // do not focus the last invalid input
            ignore: "",
            rules: {
                CmsUserName: {
                    required: true,
                },
                RoleType: {
                    required: true
                },
                RealName: {
                    required: true
                },
                Nickname: {
                    required: true,
                },
                Motto: {
                    required: true,
                },
                Mobile: {
                    required: true,
                }
            },
            messages: {
                CmsUserName: {
                    required: "请输入客户经理账号",
                },
                RoleType: {
                    required: "请选择职位",
                },
                RealName: {
                    required: "请输入客户经理姓名",
                },
                Nickname: {
                    required: "请输入客户经理昵称",
                },
                Motto: {
                    required: "请输入个人介绍/座右铭",
                },
                Mobile: {
                    required: "请输入手机号",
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

        $("#btnSave").click(function () {
            saveCMManager();//保存
        });

        $("#Labels").select2({
            tags: [],
            maximumInputLength: 10,
        });
    }

    var saveCMManager = function () {
        if (form.validate().form()) {
            var data = form.serializeObject();
            data.Labels = data.Labels.split(",");
            if (data.Labels.length > 5) {
                App.showTips("最多添加5个标签");
                return;
            }
            if (data.CmsUserID == "" || data.CmsUserID ==0) {
                App.showTips('请点击空白处获取账号信息！');
                return;
            }
            var pageContent = $('.portlet-body');
            App.blockUI(pageContent, false);

            var postData = {
                postData: JSON.stringify(data)
            };


            $.ajax({
                url: "/CM/Manager/CMManagerSave",
                type: "POST",
                data: postData,
                success: function (res) {
                    App.unblockUI(pageContent);
                    if (res.success) {
                        App.showTips('保存成功', 1500, function () {
                            window.location.href = "/CM/Manager/List/?mallID=" + $("#MallID").val() + "&groupID=6";
                        });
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


    //搜索数据
    var getUserByName = function () {
        if ($("#CmsUserName").val() == "") {
            App.showTips('请输入客户经理账号！');
            return;
        }
        var Data = {
            name: $("#CmsUserName").val(),
            mallID: Tools.GetParam("mallID"),
        };
        var pageContent = $('#list');
        App.blockUI(pageContent, false);

        $.ajax({
            type: "POST",
            data: Data,
            url: "/CM/Manager/GetUserByName",
            success: function (res) {
                if (res.Code == 1) {
                    $("#CmsUserID").val(res.result.ID);
                    $("#CmsUserName").val(res.result.Name);
                    $("#RealName").val(res.result.RealName);
                    $("#Nickname").val(res.result.Nickname);
                    $("#Mobile").val(res.result.Mobile);
                } else {
                    App.showTips(res.Message);
                    return;
                }
                

            },
            error: function (res) {
                App.unblockUI(pageContent);
                App.showTips('查询失败，请重试！');
            }
        });
        return false;
    }

    return {
        init: function () {
            Innit();
        },
        getUserByName: getUserByName

    }
}();
