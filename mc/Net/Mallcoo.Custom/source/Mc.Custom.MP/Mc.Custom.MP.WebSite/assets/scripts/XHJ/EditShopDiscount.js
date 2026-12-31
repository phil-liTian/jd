var Edit = function () {
    var form = $('#formMedal');

    //新增、编辑
    var postData = function () {
        if (form.validate().form()) {

            var formData = form.serializeObject();

            var pageContent = $('form');
            App.blockUI(pageContent, false);

            var cards = $(".card-control");
            formData.CardLevelDiscounts = [];
            $.each(cards, function (index, card) {
                var cobj = {};
                if ($(card).val() != "") {
                    cobj.CardTitle = $(card).data('cardtitle');
                    cobj.CardID = $(card).data('cardid');
                    cobj.CardLevel = $(card).data('cardlevel');
                    cobj.DiscountDescribe = $(card).val();
                    formData.CardLevelDiscounts.push(cobj);
                }
            })

            var postData = {
                formData: JSON.stringify(formData),
            };

            debugger;
            $.ajax({
                type: "POST",
                data: postData,
                url: "/XHJ/SaveShopDiscount",
                success: function (res) {
                    App.unblockUI(pageContent);
                    if (res != null && res != "") {
                        App.showTips(res.success ? "保存成功！" : res.err, 1500, function () {
                            if (res.success) {
                                location.href = "/XHJ/MemberCardShopList?mallID=" + $("#mallID").val() + "&groupID=6";
                            }
                        });
                    }
                },
                error: function (res) {
                    App.unblockUI(pageContent);
                    App.showTips('保存失败，请重试!');
                }
            });
        }
    }
    var ConfirmClose = function () {
        if (confirm("是否放弃编辑返回列表页？")) {
            location.href = "/XHJ/MemberCardShopList?mallID=" + Menu.mallID + "&groupID=6";
        }
    }


    var handleEdit = function () {

        $('#btnSave').click(function () {
            postData();
        });
    }

    return {
        init: function () {
            handleEdit();
        },
        ConfirmClose: ConfirmClose,
    };
}();
