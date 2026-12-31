/// <autosync enabled="true" />
/// <reference path="../app.js" />

var canClick = false;

(function ($) {

    //获取积分兑换说明
    function InitBonusText() {
        invokeAPIAsync("/UserInfo/GetBonusText", null, true, "post",
            function (res) {
                $("#BonusText").html(res.d);
            }
        )
    }

    function LiangExchange() {
        this.init = function () {
            //获取兑换积分说明
            InitBonusText();

            //绑定积分框的输入事件
            $(document).delegate("#input_Bonus", "input propertychange", function () {
                var bonus = $(this).val();
                if (!util.isNum(bonus)) {
                    if (bonus && bonus.length > 0) {
                        $(this).val(bonus.substr(0, bonus.length - 1));
                    }
                }
                if (util.isNullOrEmpty($(this).val())) {
                    canClick = false;
                    if (!($("#btnSave").hasClass("disable"))) {
                        $("#btnSave").addClass("disable");
                    }
                }
                else {
                    canClick = true;
                    $("#btnSave").removeClass("disable");
                }
            });

            //积分兑换
            $(document).tapDelegate("#btnSave", function () {
                if (canClick) {
                    var bonus = $("#input_Bonus").val();
                    if (util.isNullOrEmpty(bonus)) {
                        dialog("请输入积分");
                        return;
                    }
                    if (!util.isNum(bonus)) {
                        dialog("非法字符，积分只支持数字");
                        return;
                    }
                    var data = {
                        maId: maId,
                        Strbonus: bonus
                    };
                    invokeAPIAsync("/UserInfo/LiangExchange", data, true, "post",
                        function (res) {
                            if (res.m == 1) {
                                dialog("兑换成功");
                            }
                            else if (res.m == 404) {
                                //使用从后台返回来的MallID，非当前MallID
                                var obcUrl = domain_user + res.d + "/obc?callbackUrl=" + encodeURIComponent(location.href);
                                $mcConfirm(res.e, "会员卡", function () {
                                    app.gotoPage(obcUrl);
                                }, "去开通会员卡", null, "取消");
                            }
                            else {
                                if (res && res.e) {
                                    dialog(res.e);
                                }
                                else {
                                    dialog("加载失败，请重试");
                                }
                            }
                        }
                    )
                }
            });
        };
        this.action = function () {

        }
    }

    window.liangExchange = new LiangExchange;

})(Zepto || jQuery);