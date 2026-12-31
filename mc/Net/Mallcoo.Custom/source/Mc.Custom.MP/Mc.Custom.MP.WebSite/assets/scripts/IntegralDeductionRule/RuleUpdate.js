
var seller_shopIdList = [];
var unselected_shopIdList = [];
var Edit = function () {

    //判断是否为空字符或null
    var isNullOrEmpty = function (value) {

        if (value == null || String.prototype.trim.call(value) === "") {
            return true;
        }
        else {
            return false;
        }
    }
    let initinputmask = function (selecter, options) {
        selecter.inputmask("datetime", options);
    }

    //新增、编辑
    var postData = function () {
        let form = $(".form-horizontal")
        var data = form.serializeObject();
        data.Shops = []
        if ($("#SelectShops").data("sobjs")) {
            $("#SelectShops").data("sobjs").forEach(x => {
                data.Shops.push({ "ShopId": x.ShopID, "ShopName": x.ShopName })
            })
        }
        if (data.Shops.length == 0) {
            App.showTips("请选择店铺");
            return false;
        }
        let pageContent = $(document)
        $.ajax({
            url: "/IntegralDeductionRule/UpdateIntegralDeductionRule",    //请求的url地址
            dataType: "json",   //返回格式为json
            contentType: "application/json",
            data: JSON.stringify(data),    //参数值
            type: "POST",   //请求方式
            success: function (res) {
                //请求成功时处理
                if (res.success == true) {
                    App.unblockUI(pageContent);
                    App.showTips('保存成功!', 2000, function () {
                        location.href = "/IntegralDeductionRule/IntegralDeductionRuleList?mallid=" + $("#MallID").val();
                    });
                } else {
                    App.unblockUI(pageContent);
                    var $msg = $("<div></div>");
                    if (res.dic != null) {
                        var $hr = function () {
                            return $("<hr />");
                        };
                        $.each(res.dic, function (o,index) {
                            if (index > 0) {
                                $msg.append($hr);
                            }
                            $msg.append("活动：" + o);
                            $msg.append("<br />")
                            $msg.append("会员卡级：" + this.Item1.join(','));

                            var shops = [];
                            $.each(this.Item2, function (s) {
                                shops.push(this.ShopName);
                            });
                            $msg.append("<br />")
                            $msg.append("商户：" + shops.join(','));
                        });
                    }
                    showErrModal($msg, res.err);
                }
            },
            error: function (res) {
                //请求出错处理
                App.unblockUI(pageContent);
                App.showTips('处理失败，请重试!');
            }
        });
    }

    var showErrModal = function (msg, title) {
        if (title) {
            $('#modal_err_title').html(title);
        }
        $('#modal_err_body').html(msg);
        $('#modal_err').modal();
    }

    var handleEdit = function () {
        $("#SelectShops").click(function () {
            Page.selectShop($("#MallID").val(), this)
        })

        $('#ActivityTime').daterangepicker({
            "showDropdowns": true,
            "linkedCalendars": false,
            "autoUpdateInput": false,
            "locale": {
                "separator": "~",
                "applyLabel": "确认",
                "cancelLabel": "删除",
                "format": "YYYY-MM-DD"
            }
        });

        $('#ActivityTime').on('apply.daterangepicker', function (ev, picker) {
            $(this).val(picker.startDate.format('YYYY-MM-DD') + ' ~ ' + picker.endDate.format('YYYY-MM-DD'));
        });

        $('#ActivityTime').on('cancel.daterangepicker', function (ev, picker) {
            $(this).val('');
        });

        initinputmask($("#AvailableTimeBegin"), {
            inputFormat: "HH:MM:ss",
            outputFormat: "HH:MM:ss",
            inputEventOnly: false,
            placeholder: '__ __ 000'
        })

        initinputmask($("#AvailableTimeEnd"), {
            inputFormat: "HH:MM:ss",
            outputFormat: "HH:MM:ss",
            inputEventOnly: false,
            placeholder: '__ __ 000'
        })

        $("#btnSave").click(function () {
            postData()
        })

        $("#HasAvailableWeek").change(function () {
            if ($(this).attr("checked")) {
                $(".HasAvailableWeek").removeClass("hideContent")
            } else {
                $(".HasAvailableWeek").addClass("hideContent")
            }
            $(this).attr("checked")
        })
        $("#HasAvailableTime").change(function () {
            if ($(this).attr("checked")) {
                $(".HasAvailableTime").removeClass("hideContent")
            } else {
                $(".HasAvailableTime").addClass("hideContent")
                $("#AvailableTimeBegin").val("")
                $("#AvailableTimeEnd").val("")
            }
            $(this).attr("checked")
        })
        $("#HasSingeTotalAmountLimit").change(function () {
            if ($(this).attr("checked")) {
                $("#SingeTotalAmountLimit").removeAttr("disabled")
            } else {
                $("#SingeTotalAmountLimit").val("")
                $("#SingeTotalAmountLimit").attr("disabled", "disabled")
            }
        })
        $("#HasSingeTotalNumberLimit").change(function () {
            if ($(this).attr("checked")) {
                $("#SingeTotalNumberLimit").removeAttr("disabled")
            } else {
                $("#SingeTotalNumberLimit").val("")
                $("#SingeTotalNumberLimit").attr("disabled", "disabled")
            }
        })
        $("#CardRule input[type='checkbox']").change(function () {
            if ($(this).attr("checked")) {
                $(this).parents("tr").find("input:gt(0)").removeAttr("disabled")
            } else {
                $(this).parents("tr").find("input:gt(0)").val("")
                $(this).parents("tr").find("input:gt(0)").attr("disabled", "disabled")
            }
        })
        $.each($("#CardRule tr"), function (index, ele) {
            if (!$(ele).find("td:first input").attr("checked")) {
                $(ele).find("input:gt(0)").attr("disabled", "disabled")
            }
        })
    }


    return {
        init: function () {
            handleEdit();
        }
    };
}();

var Page = function () {
    var opShop;
    var addShop = function (shops, sids) {
        opShop.data("sobjs", shops).data("sids", sids);
        $("#shopCount").text(shops.length)
    };

    var selectShop = function (mallid, target) {
        opShop = $(target);
        seller_shopIdList = opShop.data("sids") || [];

        unselected_shopIdList = [];
        unselected_shopIdList = $.unique(unselected_shopIdList);
        form = $("#formData")
        App.blockUI(form, false);
        $.ajax({
            type: "Get",
            xhrFields: { withCredentials: true },
            url: Menu.siteUrl + "/Coupons/SelectShopView?mallID=" + mallid,
            success: function (res) {
                $("#seller_Content").html(res);
                App.unblockUI(form);

                $('#seller_Modal').modal('show');
            },
            error: function (res) {
                App.showTips('加载数据失败!');
                App.unblockUI(form);
            }
        });
        return false;
    };
    return {
        addShop: addShop,
        selectShop: selectShop
    }
}();