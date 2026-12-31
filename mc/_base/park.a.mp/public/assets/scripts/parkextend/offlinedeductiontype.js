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
            $.ajax({
                type: "POST",
                data: postData,
                url: mpGlobalUtils.createRequestPath("/ParkExtend/DoEditOfflinedeductiontype"),
                success: function (res) {
                    App.unblockUI(pageContent);
                    flag = false;
                    if (res) {
                        App.showTips(res.m === 1 ? "保存成功！" : res.e, 1500, function () {
                            location.href = mpGlobalUtils.createPageRoutePath("/ParkExtend/List" + location.search);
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
        $('#btnClear').click(function () {
            formModel[0].reset();
            formModel.validate().resetForm();
        });
    }

    return {
        init: function () {
            handleEdit();
        }
    };
}();