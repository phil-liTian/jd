;
var NewsEdit = function () {

    var form = $('#formNewsEdit');
    var newsId = $("#ID").val();

    var postNews = function () {
        if (form.validate().form()) {
            //$('#category').val($("#categoryID").find("option:selected").text());
            var pageContent = $('.portlet-body');
            App.blockUI(pageContent, false);
            var formJson = {};
            formJson.data = JSON.stringify(form.serializeObject());
            formJson.Category = $("#CategoryID option:selected").text();
            formJson.Platform = $("#PlatformID option:selected").text();
            formJson.pContent = $("#editor").xheditor().getSource();
            if (formJson.pContent == "") {
                App.showTips("请输入正文");
                App.unblockUI(pageContent);
                return;
            }
            $.ajax({
                type: "POST",
                data: formJson,
                url: "/News/PostNews",
                success: function (res) {
                    App.unblockUI(pageContent);
                    if (res != null && res != "" && res.success == true) {
                        $('#modal_tip_body').html(res.success ? "保存成功！" : res.err);
                        $('#modal_tip').modal('show');
                        setTimeout(function () {
                            $('#modal_tip').modal('hide');
                            window.location.href = "/News/List";
                        }, 2000);
                    }
                    else
                    {
                        $('#modal_tip_body').html(res.success ? "保存成功！" : res.err);
                    }
                },
                error: function (res) {
                    App.unblockUI(pageContent);

                    $('#modal_tip_body').html('保存失败，请重试!');
                    $('#modal_tip').modal('show');
                    setTimeout(function () {
                        $('#modal_tip').modal('hide');
                    }, 2000);
                }
            });
        }
        return false;
    }

    var handleNewsEdit = function () {
        var error = $('.alert-error', form);
        var success = $('.alert-success', form);

        form.validate({
            errorElement: 'span', //default input error message container
            errorClass: 'help-inline', // default input error message class
            focusInvalid: true, // do not focus the last invalid input
            ignore: "",
            rules: {
                Title: {
                    required: true,
                    //maxlength: 20,
                },
                CategoryID: {
                    required: true
                },
                Content: {
                    required: true
                },
                PubDateStart:{
                    required: true
                },
            },

            messages: {
                Title: {
                    required: "请填写标题"
                },
                CategoryID: {
                    required: "请选择发布类型"
                },
                Content: {
                    required: "请填写正文"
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

        $('.chosen', form).change(function () {
            form.validate().element($(this)); //revalidate the chosen dropdown value and show error or success message for the input
        });

        $('#btnPost').click(function () {
            postNews();
        });

        $('.form_datetime').datetimepicker({
            autoclose: true,
            format: 'yyyy-mm-dd hh:ii',
            pickerPosition: 'bottom-left',
            todayBtn: true,
            minuteStep: 1,
            language: 'cn',
        });


        //拓展验证方法
        //jQuery.validator.addMethod("compareTimeB", function (value, element, params) {
        //    var endTime = $("#PubDateEnd").val();
        //    return App.compareDateTime(endTime, value);
        //}, "开始日期不能大于结束日期");
        //jQuery.validator.addMethod("compareTimeE", function (value, element, params) {
        //    var startTime = $("#PubDateStart").val();
        //    return !App.compareDateTime(startTime, value);
        //}, "结束日期不能小于开始日期");
    }

    return {
        //main function to initiate the module
        init: function () {
            handleNewsEdit();
        }
    };
}();