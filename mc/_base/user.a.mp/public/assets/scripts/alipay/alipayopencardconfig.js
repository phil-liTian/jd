var Edit = function () {
    var form = $('#formInfo');
    var form1 = $('#formAliPayTemplateID');
    var _MallID = $("#MallID").val();
    var _ID = $("#ID").val();
    var indexNum = 100;

    function doEdit() {
        var formData = form.serializeObject();
        var pageContent = $('form');
        var openCardFieldList = [];
        //$("input[type='checkbox'][name='AliPayOpenCardField']:checked").each(function () {
        //    openCardFieldList.push($(this).val());
        //});
        $("#AliPayFieldTable tbody tr").each(function () {
            openCardFieldList.push({
                Field: $(this).attr("Data-Field"),
                IsOpenCard: $(this).find("input[type='checkbox'][name='IsOpenCard']").is(":checked"),
                IsMust: $(this).find("input[type='checkbox'][name='IsMust']").is(":checked")
            });
        });
        formData.AliPayOpenCardFieldList = openCardFieldList;
        console.log(formData);
        App.blockUI(pageContent, false);
        var postData = "formData=" + encodeURIComponent(JSON.stringify(formData));
        // MpService 中缺少此接口，暂时保留 $.ajax 调用
        $.ajax({
            type: "POST",
            data: postData,
            url: "/api/user/AliPay/AliPayOpenCardConfigDoEdit?mallID=" + $("#MallID").val(),
            success: function (res) {
                App.unblockUI(pageContent);
                if (res != null && res != "") {
                    if (res.success) {
                        App.showTips(res.success ? "保存成功！" : res.Message, 1500, function () {
                            window.location.reload();
                        });
                    }
                    else {
                        App.showTips(res.Message, 5000);
                    }
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);
                App.showTips('操作失败，请稍后重试！');
            }
        });
    }

    function handleEdit() {

        var error1 = $('.alert-danger', form);
        var success1 = $('.alert-success', form);

        form1.validate({
            errorElement: 'span', //default input error message container
            errorClass: 'help-block', // default input error message class
            focusInvalid: true, // do not focus the last invalid input
            ignore: "",
            rules: {

            },

            messages: {

            },

            invalidHandler: function (event, validator) { //display error alert on form submit
                success1.hide();
                error1.show();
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
                success1.show();
                error1.hide();
            }
        });

        $("#aEditAlipayTemplate").click(function () {
            $(this).hide();
            $("#aSaveAlipayTemplate").show();
            $.each($("div[name='divAlipayCardTemplateID']"), function (i, value) {
                var alipayTemplateID = $(value).attr("data-AlipayCardTemplateID");
                var newRowID = indexNum = indexNum + 1;
                var alipayTemplateID_newRowID = "AlipayCardTemplateID_" + newRowID;
                $(value).html("<div class='form-group col-md-5'><input type='text' name='" + alipayTemplateID_newRowID + "' value='" + alipayTemplateID + "'  class='form-control'></div>");

                validAliPayTemplateID($(value).find("[name='" + alipayTemplateID_newRowID + "']"));
            });
        });

        $("#aSaveAlipayTemplate").click(function () {
            //$(this).hide();
            var pageContent = $('#formAliPayTemplateID');

            if (form1.validate().form()) {
                App.blockUI(pageContent, false);
                var mccSnsDataList = [];
                $.each($("div[name='divAlipayCardTemplateID']"), function (i, value) {
                    mccSnsDataList.push({
                        ID: $(value).attr("data-MemberCardConfigSNSID"),
                        MemberCardConfigID: $(value).attr("data-MemberCardConfigID"),
                        RefID: $(value).find("div input").val(),
                    });
                });

                $.ajax({
                    type: "POST",
                    data: "&mallID=" + $("#MallID").val() + "&mccSnsDataList=" + encodeURIComponent(JSON.stringify(mccSnsDataList)),
                    url: "/api/user/AliPay/DoEditAlipayTemplateID",
                    success: function (res) {
                        if (res.success == true) {
                            App.showTips("支付宝卡模板ID配置提交成功！", 3000, function () {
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
        });

    };

    //添加规则

    function validAliPayTemplateID(obj) {
        $(obj).rules("remove");
        $(obj).rules("add", { required: true, messages: { required: "支付宝卡模板ID不能为空" } });
    }

    return {
        init: function () {
            handleEdit();
        },
        doEdit: doEdit
    };
}();