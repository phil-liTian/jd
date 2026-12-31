var parkEdit = (function () {
    
    //组件重新初始化
    var reloadPlugin = function () {
        $("input:radio").uniform();
        $('.tooltips').tooltip();
    };
    
    //获取模板
    //var getParkBonusRulesEdit = function () {
    //    $.ajax({
    //        type: "POST",
    //        data: "",
    //        url: "/ParkV3/ParkList",
    //        success: function (res) {
    //            if (res != null && res != "") {
    //                $('#listGroup').html(res);
    //                //初始化加载的组件
    //                reloadPlugin();
    //            }
    //        },
    //        error: function (res) {
    //        }
    //    });
    //};

    var handleEdit = function () {
        //新增
        $("#addNewPark").click(function () {
            $('.make-switch').addClass('switch-is-init'); //添加已加载标记
            var arrText = doT.template($("#DayDataTmpl").text());
            $('#listGroup').append(arrText());
            //初始化加载的组件
            reloadPlugin();
        });

        //删除
        $(document).on('click', '.js-removeBtn', function () {
            $(this).closest('.list-group-item').remove();
        });

        reloadPlugin();

        $(document).on("click", "input[name=AuthChannels]", function () {
            var val = $(this).val();
            switch (val) {
                case "AliPay":
                    $(this).closest('.row').siblings("div[data-name=AliPay]").show();
                    $(this).closest('.row').siblings("div[data-name=WeiXinPay]").hide();
                    break;
                case "WeiXinPay":
                    $(this).closest('.row').siblings("div[data-name=WeiXinPay]").show();
                    $(this).closest('.row').siblings("div[data-name=AliPay]").hide();
                    break;
            }
        });

        $(document).on("switch-change", ".nonInductiveParking-switch", function (e,data) {
            var $input = $(this).find('input');
            var $tag = $(this).closest('.row').find('.non-inductive-parking-tag');
            if (data.value) {
                $input.attr('checked', true);
                $tag.show();
                var val = $(this).closest('.row').find('input[name=AuthChannels]:checked').val();
                switch (val) {
                    case "AliPay":
                        $(this).closest('.row').siblings("div[data-name=AliPay]").show();
                        $(this).closest('.row').siblings("div[data-name=WeiXinPay]").hide();
                        break;
                    case "WeiXinPay":
                        $(this).closest('.row').siblings("div[data-name=WeiXinPay]").show();
                        $(this).closest('.row').siblings("div[data-name=AliPay]").hide();
                        break;
                }
            } else {
                $input.removeAttr("checked");
                $tag.hide();
                $(this).closest('.row').siblings("div[data-name=AliPay]").hide();
                $(this).closest('.row').siblings("div[data-name=WeiXinPay]").hide();
            }
        });
    };

    return {
        init: function () {
            //getParkBonusRulesEdit();
            handleEdit();
        }
    }
})();