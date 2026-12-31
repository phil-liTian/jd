var Edit = function () {
    var form = $('#formInfo');

    function doEdit() {
        //var formData = form.serializeObject();
        var pageContent = $('#formInfo');

        if (form.validate().form()) {
            App.blockUI(pageContent, false);
            var mccSnsDataList = [];
            var firstValue = "";
            var isExe = true;
            $.each($("div[name='divCardTemplate']"), function (i, value) {
                if (i == 0) {
                    firstValue = $(value).find("div[name='divCardTemplateID'] div input").val();
                } else if (firstValue != $(value).find("div[name='divCardTemplateID'] div input").val()) {
                    isExe = false;
                }
                mccSnsDataList.push({
                    ID: $(value).attr("data-MemberCardConfigSNSID"),
                    MemberCardConfigID: $(value).attr("data-MemberCardConfigID"),
                    RefID: $(value).find("div[name='divCardTemplateID'] div input").val(),
                    BackgroundPictureUrl: encodeURIComponent($(value).find("div[name='divBackgroundPictureUrl'] div input").val()),
                });
            });

            if (!isExe) {
                App.showTips("云闪付卡模板ID必须填入相同的值！");
                App.unblockUI(pageContent);
                return false;
            }

            $.ajax({
                type: "POST",
                data: "&mallID=" + $("#MallID").val() + "&mccSnsDataList=" + encodeURIComponent(JSON.stringify(mccSnsDataList)),
                url: mpGlobalUtils.createRequestPath("/YunShanFu/DoEditYSFMemberCardConfig"),
                success: function (res) {
                    if (res.success == true) {
                        App.showTips("保存成功！", 3000, function () {
                            App.unblockUI(pageContent);
                            window.location.reload();
                        });
                    }
                    else {
                        App.unblockUI(pageContent);
                        App.showTips(res.Message);
                    }
                },
                error: function (res) {
                    App.unblockUI(pageContent);
                    App.showTips('处理失败，请重试!');
                }
            });
        }
    }

    function handleEdit() {
        var error = $('.alert-danger', form);
        var success = $('.alert-success', form);

        form.validate({
            errorElement: 'span', //default input error message container
            errorClass: 'help-block', // default input error message class
            focusInvalid: true, // do not focus the last invalid input
            ignore: "",
            rules: {

            },

            messages: {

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

        validInit();

        $("#btnSave").click(function () {
            doEdit();
        });
    };

    //初始化规则
    function validInit() {
        $.each($("div[name='divCardTemplateID']"), function (i, value) {
            var templateID_newRowID = "CardTemplateID_" + i;
            validTemplateID($(value).find("[name='" + templateID_newRowID + "']"));
        });
    }

    //添加规则

    function validTemplateID(obj) {
        $(obj).rules("remove");
        $(obj).rules("add", { required: true, messages: { required: "卡模板ID不能为空" } });
    }

    return {
        init: function () {
            handleEdit();
        }
    };
}();