var Edit = function () {
    var forminfo = $('#formInfo');

    //新增、编辑
    var postData = function () {
        if (forminfo.validate().form()) {
            var formData = forminfo.serializeObject();
            formData.CuisineList = [];
            formData.OrderRules = getOrderRules();
            var pageContent = $('#formInfo');
            App.blockUI(pageContent, false);

            var rqData = "postData=" + JSON.stringify(formData);
            $.ajax({
                type: "POST",
                data: rqData,
                url: "/Restaurant/DoMallCateringConfigEdit",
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

                    App.showTips('保存失败，请重试!');
                }
            });
        }
    }

    var writeRISortItemUp = function (obj) {
        var $currentTR = $(obj).closest("tr");
        $currentTR.insertBefore($currentTR.prev());

        setItemState();
    }


    var writeRISortItemDown = function (obj) {
        var $currentTR = $(obj).closest("tr");
        $currentTR.insertAfter($currentTR.next());

        setItemState();
    }

    var getOrderRules = function () {
        var data = [];

        $.each($("#orderRulesInfo tbody tr input[type='checkbox']"), function (index) {
            var $this = $(this);
            var $input = $this.parents("tr").find("input[type = 'text']");
            data.push({ Key: $this.data("key"), Name: ($input.val() || $input.attr("placeholder")), Rank: index, IsSelected: $this.is(":checked"), IsDefault: $this.data("isdefault") });
        })
        return data;
    }

    //设置箭头状态
    var setItemState = function () {
        $("#orderRulesInfo tbody tr").find(".icon-arrow-up").parent().removeAttr("disabled");
        $("#orderRulesInfo tbody tr").find(".icon-arrow-down").parent().removeAttr("disabled");
        $("#orderRulesInfo tbody tr").eq(1).find(".icon-arrow-up").parent().attr("disabled", "disabled");
        $("#orderRulesInfo tbody tr").last().find(".icon-arrow-down").parent().attr("disabled", "disabled");
    }

    var handleBasicInfo = function () {

        //validate
        $('#btnSave').click(function () {
            postData();
        });

        //$(".make-switch").bootstrapSwitch();

        $("#goCategory").click(function () {
            window.open("/MallCategory/List/?mallID=" + $("#MallID").val() + "&groupID=4");
        })
    }



    return {
        //main function to initiate the module
        init: function () {
            handleBasicInfo();
        },
        writeRISortItemUp: writeRISortItemUp,
        writeRISortItemDown:writeRISortItemDown
    };
}();