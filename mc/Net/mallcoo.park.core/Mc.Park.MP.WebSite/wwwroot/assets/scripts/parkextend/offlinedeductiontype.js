var Offlinedeductiontype = function () {
    var formModel = $('#formOfflinedeductiontype');
    var flag = false;


    // 新增、编辑
    var postData = function () {
        if (formModel.validate().form()) {
            var pageContent = $('.form');
            App.blockUI(pageContent, false);

            // 表单数据
            var formData = formModel.serializeObject();
           
            // 高级配置
            formData.OfflineDeductionTypes = formData.OfflineDeductionTypes == null ? [] : formData.OfflineDeductionTypes.split(",");


            var postData = {
                formData: JSON.stringify(formData)
            };
            console.log(postData);
            $.ajax({
                type: "POST",
                data: postData,
                url: "/ParkExtend/DoEditOfflinedeductiontype",
                success: function (res) {
                    App.unblockUI(pageContent);
                    flag = false;
                    if (res != null && res != "") {
                        App.showTips(res.success ? "保存成功！" : res.err, 1500, function () {
                            location.href = "/ParkExtend/List" + location.search;
                        });
                    }
                },
                error: function (res) {
                    App.unblockUI(pageContent);
                    flag = false;
                    App.showTips('保存失败，请重试!');
                }
            });
        }
    }

    //初始化数据
    var handleEdit = function () {

        $('#btnSave').click(function () {
            if (flag) {
                return false;
            }
            flag = true;
            postData();
        });


    }

    return {
        init: function () {
            handleEdit();
        }
    };
}();