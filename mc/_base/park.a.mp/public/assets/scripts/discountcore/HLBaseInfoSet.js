var Edit = function () {
    var form = $('#form');
    //保存
    var saveInfo = function () {

        if (form.validate().form()) {
            var pageContent = $('#divcontent');
            App.blockUI(pageContent, false);

            // 表单数据
            var formData = form.serializeObject();
            formData.MemberIsIntellegent = formData.MemberIsIntellegent == 'on';

            console.log(formData);
            //App.unblockUI(pageContent);
            //return
            var postData = {
                formData: JSON.stringify(formData)
            };
            $.ajax({
                type: "POST",
                data: postData,
                url: mpGlobalUtils.createRequestPath("/DiscountCore/DoHLBaseInfotSet"),
                success: function (res) {
                    App.unblockUI(pageContent);
                    if (res != null && res != "") {
                        if (res.success == true) {
                            App.showTips("保存成功！", 1500, function () {
                                setTimeout(function () {
                                    //window.location.reload();
                                    location.href = mpGlobalUtils.createPageRoutePath("/ParkExtend/List?mallID=" + $("#mallID").val() + "&groupid=6");
                                });
                            })
                        }
                        else {
                            $("#divErr").modal("show");
                            $("#divErr .modal-title").text(res.err);
                            $("#divErr .showErr").text(res.sames);
                            //App.showTips(res.err);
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

    $('#btnSave').click(function () {
        saveInfo();
    });

    var handleForm = function () {
         
    }

    return {
        init: function () {
            handleForm();

        }
    };
}();