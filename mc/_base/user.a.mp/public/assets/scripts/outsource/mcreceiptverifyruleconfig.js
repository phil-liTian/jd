var Edit = function () {
    var form = $('#formConfig');
    var indexNum = 100;
    //新增、编辑
    var postData = function () {
        var pageContent = $('#formConfig');
        form = $('#formConfig');
        if (form.validate().form()) {
            App.blockUI(pageContent, false);

            var formData = form.serializeObject();

            var quickReplyData = [];
            $.each($('#divQuickReplyList table tbody tr[name="yesdata"]'), function (i, value) {
                if ($(value).attr("name") != "nodata") {
                    var td = $(value).find("td:eq(2)");

                    var replyContent = "";
                    if (td.find("input").val() == undefined && td.text() != undefined && td.text() != "") {
                        replyContent = td.text();
                    } else {
                        replyContent = td.find("input").val();
                    }

                    quickReplyData.push({
                        ID: $(value).attr("data-ID"),
                        ReplyType: $(value).find("td:eq(0)").text(),
                        ReplyMaxType: $(value).find("td:eq(1)").attr("data-ReplyMaxType"),
                        ReplyContent: replyContent
                    });
                }
            });
            $.ajax({
                type: "POST",
                data: "&postData=" + encodeURIComponent(JSON.stringify(formData)) + "&quickReplyData=" + encodeURIComponent(JSON.stringify(quickReplyData)),
                url: "/api/user/OutSource/DoMcReceiptVerifyRuleConfig",
                success: function (res) {
                    if (res.success == true) {
                        App.showTips("提交成功！", 3000, function () {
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

    var handleEdit = function () {
        form = $('#formConfig');
        var error = $('.alert-danger', form);
        var success = $('.alert-success', form);

        form.validate({
            errorElement: 'span', //default input error message container
            errorClass: 'help-block', // default input error message class
            focusInvalid: true, // do not focus the last invalid input
            ignore: "",
            rules: {
                ReceiptVerifyNumber: {
                    required: true,
                    digits: true,
                    min:1
                }
            },

            messages: {
                ReceiptVerifyNumber: {
                    required: "请输入同审人数",
                    digits: "请输入整数",
                    min:"请输入大于等于1的整数"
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

        //通过
        $('#btnSave').click(function () {
            postData();
        });

        $("a[name='doEditData']").click(function () {
            $(this).hide();
            $(this).parent().find("a[name='doSaveData']").show();
            var td = $(this).closest("tr").find("td:eq(2)");
            var newRowID = indexNum = indexNum + 1;
            var replyContent_newRowID = "ReplyContent_" + newRowID;
            td.html("<div class='form-group col-md-12'><input type='text' name='" + replyContent_newRowID + "' value=" + td.text() + "  class='form-control'></div>");
            validReplyContent($(td).find("[name='" + replyContent_newRowID + "']"));
            $(this).closest("tr").find("td:eq(2) input").blur();
        })

        $("a[name='doSaveData']").click(function () {
            if (!$(this).closest("tr").find("td:eq(2) input").valid()) {
                return;
            }
            $(this).hide();
            $(this).parent().find("a[name='doEditData']").show();
            var td = $(this).closest("tr").find("td:eq(2)");
            td.html($(td).find("input").val());
        })
    };

    //添加规则
    function validReplyContent(obj) {
        $(obj).rules("remove");
        $(obj).rules("add", { required: true, maxlength: 200, messages: { required: "回复话术不能为空", maxlength: "最多可输入200个字" } });
    }

    return {
        init: function () {
            handleEdit();
        }
    };
}();