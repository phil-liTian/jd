var TempEdit = function () {
    //提交
    var btnSubmit = function () {
        if (formTips()) {
            var form = $("#formInfo");
            App.blockUI(form, false);
            //if (form.validate().form) {
            //    var formData = form.serializeObject();
            //}
            var formData = {
                ID: $("#hidID").val(),
                JsonObj: $("#txt_JsonObj").val()
            }

            var postData = {
                strform: JSON.stringify(formData)
            }

            $.ajax({
                type: "POST",
                data: postData,
                url: "/PaperTemp/TempEditPost",
                success: function (res) {
                    App.unblockUI(form);
                    if (!res.IsSuccess) {
                        alert(res.mess);
                    } else {
                        //window.location.href = '/PaperTemp/List?mallid=' + $("#hidMallID").val();
                    }
                },
                error: function (res) {
                    App.unblockUI(form);
                }
            });
        }
    }

    //必填
    var formTips = function () {
        if($("#txt_JsonObj").val()=="")
        {
            alert("请输入模版！");
            return false;
        }
        return true;
    }

    var handleForm = function () {
        $("#btn_Save").click(function () {
            btnSubmit();
        });
    }

    return {
        init: function () {
            handleForm();
        }
    }
}();
