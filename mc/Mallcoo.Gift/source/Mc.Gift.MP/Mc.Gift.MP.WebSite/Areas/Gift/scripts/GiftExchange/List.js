var List = function () {
    var pageContent = $('#divList');

    var getList = function (pageIndex) {
        var postData = {
            pageIndex: pageIndex || 1,
            pageSize: 10,
            jsFunc: "List.getList",
            keyword: $("#Keyword").val() || "",
            giftType: $("#GiftType").val(),
            mallId: $("#MallID").val()
        };

        App.blockUI(pageContent, false);

        $.ajax({
            type: "POST",
            data: postData,
            async: false,
            url: "/Gift/GiftExchange/ListView",
            success: function (res) {
                App.unblockUI(pageContent);
                if (res != null && res != "") {
                    $("#divList").html(res);
                }
                fixedTableColumn();
            },
            error: function (res) {
                App.unblockUI(pageContent);
                App.showTips('操作失败，请重试！');
            }
        });
    };

    var BasicInit = function () {
        $("input[name='BuyCount']").TouchSpin({
            min: 1,
            max: 999999999,
        });
    }
    var exchangeGid = 0;
    var showExchange = function (id, price, name, isUseNow) {
        exchangeGid = id;
        var postData = {
            gid: id,
            mallId: $("#MallID").val()
        };
        App.blockUI(pageContent, false);
        $.ajax({
            type: "POST",
            data: postData,
            async: false,
            url: "/Gift/GiftExchange/PreCheckForExchangeGift",
            success: function (res) {
                if (res && res.success) {
                    name = decodeURIComponent(name);
                    var data = res.data
                    $("#BuyGid").val(data.id);
                    var rows = $("#exchangeModal tbody tr");
                    $("#exchangeModal tbody tr:eq(0) td:eq(1)").find("input").val(1);
                    // 当前只有单个礼品
                    $("#exchangeModal tbody tr:eq(0) td:eq(0)").text(data.name);
                    $("#exchangeModal tbody tr:eq(0) td:eq(2)").find("span").text(price.toFixed(0));
                    $("#allMoney").text(data.price.toFixed(0));
                    $("#CardNo").val("");
                    $("#Mobile").val("");
                    $("#selectIsMPGiftUseNow").val(data.isUseNow)
                    $("#exchangeModal").modal("show");
                } else if (res && res.message) {
                    $("#errorModal .modal-body").html(res.message);
                    $("#errorModal .modal-footer").show()
                    $("#errorModal").modal("show")
                } else {
                    App.showTips('操作失败，请重试！');
                }
                App.unblockUI(pageContent);
            },
            error: function (res) {
                App.unblockUI(pageContent);
                App.showTips('操作失败，请重试！');
            }
        });
    }

    var changeBuyCount = function (target) {
        // 数据校验
        if (!/^[0-9]*[1-9][0-9]*$/.test($(target).val())) {
            App.showTips('只能输入正整数！', 3000);
            $(target).val(1);
        }
        var price = $("#exchangeModal tbody tr:eq(0) td:eq(2)").find("span").text();

        var allP = parseFloat(price) * parseInt($(target).val());
        $("#allMoney").text(allP.toFixed(0));
    }

    var doExchange = function () {
        if ($("#CardNo").val() == "" && $("#Mobile").val() == "") {
            App.showTips('请输入手机号或会员卡号！');
            return false;
        }

        var mobile = $("#Mobile").val();
        if (mobile != "" && (mobile.length != 11 || !/(^[0-9]{11}$)/.test(mobile))) {
            App.showTips('手机号不合法！');
            return false;
        }
        var isUseNow = $("#selectIsMPGiftUseNow").val();
        // 获取会员信息
        $.ajax({
            type: "POST",
            data: {
                mallid: $("#MallID").val(),
                cardNo: $("#CardNo").val(),
                mobile: $("#Mobile").val()
            },
            async: false,
            url: "/Gift/GiftExchange/GetCardInfo",
            success: function (res) {
                if (res != null && res.success) {
                    $("#cardNo").text(res.d.CardNo);
                    $("#level").text(res.d.Level);
                    $("#creatTime").text(res.d.CreateTime);
                    $("#bonus").text(res.d.Bonus);
                    $("#nickName").text(res.d.NickName)
                    $("#confirmMsg").text("是否确认兑换?消耗" + $("#allMoney").text() + "积分");
                    $("#cardInfoModal").modal("show");
                    if (isUseNow == 1) {
                        $("#exchangeModalBtn1").show();
                        $("#exchangeModalBtn").hide()
                        $("#doExchangeHelp").show();
                        btnReset($("#exchangeModalBtn1"))
                    } else {
                        $("#exchangeModalBtn").show();
                        $("#exchangeModalBtn1").hide()
                        $("#doExchangeHelp").hide();
                        btnReset($("#exchangeModalBtn"))
                    }
                   
                }
                else {
                    App.showTips(res.message);
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);
                App.showTips('操作失败，请重试！');
            }
        });
    }

    var confirmExchange = function (obj) {
        btnLoading($(obj))
        if ($("#CardNo").val() == "" && $("#Mobile").val() == "") {
            App.showTips('请输入手机号或会员卡号！');
            btnReset($(obj))
            return false;
        }
        blockUI_1($("#cardInfoModal .modal-content"), false)
        $.ajax({
            type: "POST",
            data: {
                mallid: $("#MallID").val(), gid: $("#BuyGid").val(), count: $("#exchangeModal tbody tr:eq(0) td:eq(1)").find("input").val(),
                cardNo: $("#CardNo").val(), mobile: $("#Mobile").val(),
                remarks: $("#remarks").val()
            },
            url: "/Gift/GiftExchange/DoExchange",
            success: function (res) {
                App.unblockUI($("#cardInfoModal .modal-content"));
                if (res != null && res.success) {
                    btnReset($(obj))
                    if (res.isMPGiftUseNow) {
                        blockUI($("#cardInfoModal .modal-content"), false)
                        btnLoading($(obj))
                        $("#exchangeModalBtn1").text("核销中")
                        setTimeout(getCouponUseStatus(res.orderId, obj), 1000)
                    } else {
                        App.showTips(res.message || '操作成功！');
                        $("#cardInfoModal").modal("hide");
                        $("#exchangeModal").modal("hide");
                        getList();
                    }
                }
                else {
                    btnReset($(obj))
                    $("#errorModal .modal-body").html(`<span style="color:red">${res.message}</span>`);
                    $("#errorModal .modal-footer").hide()
                    $("#errorModal").modal("show")
                }
               // fixedTableColumn();
            },
            error: function (res) {
                App.unblockUI($("#cardInfoModal .modal-content"));
                App.showTips('操作失败，请重试！');
                btnReset($(obj))
            }
        });
    }
    var blockUI_1 = function (el, centerY) {
        var el = jQuery(el);
        if (el.height() <= 400) {
            centerY = true;
        }
        el.block({
            message: '<img src="/assets/img/ajax-loading.gif" align=""><text style="display: block;">兑换中</text>',
            centerY: centerY != undefined ? centerY : true,
            css: {
                top: '10%',
                border: 'none',
                padding: '2px',
                backgroundColor: 'none'
            },
            overlayCSS: {
                backgroundColor: '#000',
                opacity: 0.05,
                cursor: 'wait'
            }
        });
    }
    var blockUI = function (el, centerY) {
        var el = jQuery(el);
        if (el.height() <= 400) {
            centerY = true;
        }
        el.block({
            message: '<img src="/assets/img/ajax-loading.gif" align=""><text style="display: block;">券核销中</text>',
            centerY: centerY != undefined ? centerY : true,
            css: {
                top: '10%',
                border: 'none',
                padding: '2px',
                backgroundColor: 'none'
            },
            overlayCSS: {
                backgroundColor: '#000',
                opacity: 0.05,
                cursor: 'wait'
            }
        });
    }
    var getCouponUseStatus = function (orderId,obj)
    {
        $.ajax({
            type: "POST",
            data: {
                mallId: $("#MallID").val(),
                orderId: orderId
            },
            url: "/Gift/GiftExchange/getCouponUseStatus",
            success: function (res) {
                if (res != null && res.success) {
                    if (!res.isUseRes)
                    {
                        setTimeout(getCouponUseStatus(orderId), 1000)
                    } else if (res.isUse) {
                        App.unblockUI($("#cardInfoModal .modal-content"));
                        btnReset($(obj))
                        App.showTips(res.message || '操作成功！');
                        $("#cardInfoModal").modal("hide");
                        $("#exchangeModal").modal("hide");
                        getList();
                    } else
                    {
                        App.unblockUI($("#cardInfoModal .modal-content"));
                        btnReset($(obj))
                        $("#errorModal .modal-body").html(`<span style="color:red">${res.message}</span>`);
                        $("#errorModal .modal-footer").hide()
                        $("#errorModal").modal("show")
                    }
                }
                else {
                    App.unblockUI($("#cardInfoModal .modal-content"));
                    btnReset($(obj))
                    $("#errorModal .modal-body").html(`<span style="color:red">${res.message}</span>`);
                    $("#errorModal .modal-footer").hide()
                    $("#errorModal").modal("show")
                }
            },
            error: function (res) {
                App.unblockUI($("#cardInfoModal .modal-content"));
                App.showTips('操作失败，请重试！');
                btnReset($(obj))
            }
        });

    }
    //按钮loading
    var btnLoading = function ($obj) {
        $obj.attr('disabled', 'disabled');
        $obj.button('loading');
    }
    var btnReset = function ($obj) {
        $obj.removeAttr('disabled');
        $obj.button('reset');
    }

    var gotoEdit = function () {
        if (!exchangeGid || exchangeGid<=0) {
            App.showTips('参数异常');
            return
        }
        $("#cardInfoModal").modal("hide");
        $("#exchangeModal").modal("hide");
        $("#errorModal").modal("hide");
        window.open(`${Menu.siteUrl}/Gift/Gift/Edit/${exchangeGid}?mallID=${Menu.mallID}&groupID=3`)
    }
    var goEdit = function (gid) {
        window.open(`${Menu.siteUrl}/Gift/Gift/Edit/${gid}?mallID=${Menu.mallID}&groupID=3`)
    }
    var BindEnter = function (obj) {
        if (obj.keyCode == 13) {
            getList(1);
        }
    }
    return {
        init: function () {
            getList();
            BasicInit();
        },
        getList: getList,
        showExchange: showExchange,
        changeBuyCount: changeBuyCount,
        doExchange, doExchange,
        confirmExchange: confirmExchange,
        gotoEdit: gotoEdit,
        goEdit: goEdit,
        BindEnter: BindEnter
    };
}();