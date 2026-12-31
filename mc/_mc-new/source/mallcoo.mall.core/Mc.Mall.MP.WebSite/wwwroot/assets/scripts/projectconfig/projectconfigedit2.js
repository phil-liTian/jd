var Edit = function () {
    var form = $('#form');

    //保存
    var saveSettings = function () {
        if (form.validate().form()) {
            var formJson = form.serializeObject();

            if (formJson.IsGroupMember == "on") {
                formJson.IsGroupMember = true;
            }
            else {
                formJson.IsGroupMember = false;
            };

            var mallIdArray = [];
            if (formJson.IDList)
                $.each(formJson.IDList.split(","), function (i, item) {
                    if (item.length>0) {
                        mallIdArray.push(item);
                    }
                });
            formJson.IDList = mallIdArray;
            //if (formJson.IDList.length==0) {
            //    alert("请选择商场！");
            //    return false;
            //}
            var pageContent = $('form');
            App.blockUI(pageContent, false);
            $.ajax({
                type: "POST",
                data: "data=" + encodeURIComponent(JSON.stringify(formJson)),
                url: "/ProjectConfig/DoSaveProjectConfig",
                success: function (res) {
                    App.unblockUI(pageContent);
                    if (res != null && res != "") {
                        if (res.success) {
                            App.showTips(res.success ? "保存成功！" : res.err, 1500, function () {
                                window.location.reload();
                            });
                        } else {
                            App.showTips(res.err, 1500, function () {

                            });
                        }
                    }
                },
                error: function (res) {
                    App.unblockUI(pageContent);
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

    //处理表单
    var handleForm = function () {
        var error = $('.alert-danger', form);
        var success = $('.alert-success', form);
        form.validate({
            errorElement: 'span', //default input error message container
            errorClass: 'help-block', // default input error message class
            focusInvalid: false, // do not focus the last invalid input
            ignore: "",
            rules: {
                Name: {
                    required: true,
                    maxlength:30
                }
            },

            messages: {
                Name: {
                    required: "请填写集团商场名称",
                    maxlength:"长度不超过30个字符"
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

        //$(".make-switch").bootstrapSwitch();

        $('#btnSave').click(function () {
            saveSettings();
        });


    }

    return {
        init: function () {
            handleForm();
            window.addFeeType = addFeeType;
            window.delFeeType = delFeeType;
        },
    };
}();