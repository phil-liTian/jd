var RecordList = function () {

    var pageContent = $('#divList');
    var selectTab = 1;
    var getList = function (pageIndex) {
        
        var postData = {
            pageIndex: pageIndex || 1,
            pageSize: 10,
            jsFunc: "RecordList.getList",
            keyword: $("#Keyword").val() || "",
            mallID: $("#MallID").val(),
            GID: $("#GID").val(),
            payType: $("#PayType").val(),
            orderStatus: $("#OrderStatus").val() || "",
            sendCouponStatus: $("#SendCouponStatus").val() || "",
            reduceFeeStatus: $("#ReduceFeeStatus").val() || "",
            //StartTime: $("#StartTime").val(),
            //EndTime: $("#EndTime").val(),
            GiftType: $("#GiftType").val() || "",
            sortBy: sortBy,
            sortDirection: sortDirection,
            selectTab: selectTab,
            GiftCategoryID: $("#GiftCategoryID").val() || "",
            IsMPGift: $("#IsMPGift").val(),
        };

        var timeArea = $("#TimeArea").val();
        if (timeArea != null) {
            var timeAreas = timeArea.split('~');
            if (timeAreas.length == 2) {
                postData.StartTime = $.trim(timeAreas[0]);
                postData.EndTime = $.trim(timeAreas[1]);
            }
        }


        App.blockUI(pageContent, false);

        $.ajax({
            type: "POST",
            data: postData,
            url: "/Gift/GiftOrder/ListView",
            success: function (res) {
                App.unblockUI(pageContent);
                if (res != null && res != "") {
                    pageContent.html(res);
                }
                fixedTableColumn('', '', 4);
            },
            error: function (res) {
                App.unblockUI(pageContent);
                App.showTips('操作失败，请重试！');
            }
        });
    };






    var sortBy = "";
    var sortDirection = "";

    var handleForm = function () {
        $('.className-1').select2();
        $(".form_datetime").datepicker({
            autoclose: true,
            format: 'yyyy-mm-dd',
            pickerPosition: 'bottom-left',
            language: 'cn'
        });


        $('#TimeArea').daterangepicker({
            "ranges": {
                '今天': [moment().format('YYYY-MM-DD'), moment().add(1, 'days').format('YYYY-MM-DD')],
                '昨天': [moment().add(-1, 'days').format('YYYY-MM-DD'), moment().format('YYYY-MM-DD')],
                '近7天': [moment().add(-7, 'days').format('YYYY-MM-DD'), moment().format('YYYY-MM-DD')],
                '近30天': [moment().add(-30, 'days').format('YYYY-MM-DD'), moment().format('YYYY-MM-DD')],
            },
            "autoUpdateInput": false,
            "locale": {
                "direction": "ltr timeBtnRight",
                "customRangeLabel": "自定义",
                "separator": "~",
                "applyLabel": "确认",
                "cancelLabel": "删除",
                "format": "YYYY-MM-DD"
            },
        });

        $('#TimeArea').on('apply.daterangepicker', function (ev, picker) {
            $(this).val(picker.startDate.format('YYYY-MM-DD') + ' ~ ' + picker.endDate.format('YYYY-MM-DD'));
        });

        $('#TimeArea').on('cancel.daterangepicker', function (ev, picker) {
            $(this).val('');
        });

        $('#TimeArea').val(moment().subtract(30, 'days')
            .format('YYYY-MM-DD') + '~' + moment().add(1, 'days').format('YYYY-MM-DD'));

        $('#Keyword').keypress(function (e) {
            if (e.which == 13) {
                getList();
            }
        });

        $("#btnSearch").click(function () {
            getList();
        });

        $(".date-reset").click(function () {
            setTimeout(function () {
                $(".datepicker-dropdown").css("display", "none");
            }, 1);
            $(this).parent().parent().find("input").val("");
        });
    }

    var recordExport = function ()
    {
        var postData = {
            keyword: $("#Keyword").val() || "",
            mallID: $("#MallID").val(),
            GID:$("#GID").val(),
            orderStatus: $("#OrderStatus").val() || "",
            sendCouponStatus: $("#SendCouponStatus").val() || "",
            reduceFeeStatus: $("#ReduceFeeStatus").val() || "",
            //StartTime: $("#StartTime").val(),
            //EndTime: $("#EndTime").val(),
            GiftType: $("#GiftType").val() || "",
            GiftCategoryID: $("#GiftCategoryID").val() || "",
            IsMPGift: $("#IsMPGift").val(),
            payType: $("#PayType").val(),
        };
        var timeArea = $("#TimeArea").val();
        if (timeArea != null) {
            var timeAreas = timeArea.split('~');
            if (timeAreas.length == 2) {
                postData.StartTime = $.trim(timeAreas[0]);
                postData.EndTime = $.trim(timeAreas[1]);
            }
        }

        App.blockUI(pageContent, false);

        $.ajax({
            type: "POST",
            data: postData,
            async: false,
            url: "/Gift/GiftOrder/RecordExport",
            success: function (res) {
                App.unblockUI(pageContent);
                if (res.success) {
                    App.showTips('已成功加入下载列表', 1500, function () {
                        setTimeout(function () {
                            window.open(`${Menu.SiteDomain_MP}Export/ExportExcelList?mallID=${$("#MallID").val()}&groupID=6`);
                        }, 500);
                    });
                }
                else {
                    App.showTips(res.message || '操作失败');
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);
                App.showTips('操作失败，请重试！');
            }
        });
    }

     //查看订单日志
    var showRecordListLog = function (elem) {
        var param = {
            rid: elem,
        };
        $.ajax({
            type: "POST",
            data: param,
            url: "/Gift/GiftOrder/LogView",
            success: function (res) {
                if (res != null && res != "") {
                    $("#RecordLog").html(res);
                    $('#divRecordLog').modal('show');
                }
            },
            error: function (res) {
            }
        });

        
    }

    var refundStock = function (id) {
        App.blockUI(pageContent, false);
        $.ajax({
            type: "POST",
            data: {"rid":id},
            url: "/Gift/GiftExchangeRecord/refundStock",
            success: function (res) {
                App.unblockUI(pageContent);
                if (res.success) {
                    App.showTips('操作成功');
                    getList();
                }
                else
                {
                    App.showTips(res.message);
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);
                App.showTips('操作失败，请重试！');
            }
        });
    }

    var setTips = function (title,content,color) {
        $("#messageTips").find(".modal-title").text(title);
        if (typeof (color) != "undefined") {
            $("#contentTxt").css("color", color);
        }
        else {
            $("#contentTxt").css("color", "#000");
        }
        $("#contentTxt").text(content);
        $("#SendCouponF").hide();
        $("#ReduceBonusF").hide();
    }

    // 补发券
    var reSendCoupon = function (oid) {
        setTips("提示", "确认要补发券吗？");
        $("#contentTxt").data("oid", oid).data("optype", 4);// 补发券
        $("#messageTips").modal("show");
    }

    // 标记积分已退
    var returnedBonus = function(oid)
    {
        setTips("提示", "确认要标记为“已退积分”吗？");
        $("#contentTxt").data("oid", oid).data("optype", 3);// 标记为已退积分
        $("#messageTips").modal("show");
    }

    // 手动处理
    var commonDeal = function(oid,type)
    {
        var msg = "请务必确认是否已发券，若实际未发券，则根据客户意愿进行后台发券或者在CRM平台退积分，然后再标记为已发券或已退积分；若实际已发券，则直接标记为已发券；";
        if (type == 1) {
            msg = "请务必在CRM平台确认是否已扣积分，若实际未扣积分，则直接标记为未扣积分；若实际已扣积分，则需要在CRM平台退还积分，然后再标记为已退积分。";
            setTips("手动处理", msg, "red");
            $("#ReduceBonusF").show();
            $("#contentTxt").data("oid", oid).data("optype", 1);// 扣积分超时处理
        }
        else if (type == 2) {
            setTips("手动处理", msg, "red");
            $("#SendCouponF").show();
            $("#contentTxt").data("oid", oid).data("optype", 2);// 发券超时处理
        }
        else if (type == 3) {
            msg = "若补发券仍未成功，则根据客户意愿进行后台发券或者在CRM平台退积分,然后再标记成已发券或者已退积分。";
            setTips("手动处理", msg, "red");
            $("#SendCouponF").show();
            $("#contentTxt").data("oid", oid).data("optype", 2);// 发券超时处理
        }
        $("#messageTips").modal("show");
    }

    var orderUpdate = function () {
        var oid = $("#contentTxt").data("oid");
        if (typeof (oid) == 'undefined' || oid == "")
        {
            App.showTips('请选择需要操作的订单！');
            return false;
        }
        var optype = $("#contentTxt").data("optype");
        var opval = 0;
        if (optype == 1)
        {
            opval = $("input[name='ReduceBonusF']:checked").val();
        }
        else {
            opval = $("input[name='SendCouponF']:checked").val();
        }
        App.blockUI(pageContent, false);
        $.ajax({
            type: "POST",
            data: { "oid": oid, "optype": optype, "opval":opval },
            url: "/Gift/GiftOrder/UpdateGiftOrder",
            success: function (res) {
                App.unblockUI(pageContent);
                if (res.success) {
                    $("#messageTips").modal("hide");
                    App.showTips('操作成功');
                    getList();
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

    var doShip = function (oid) {
        $('#ExpressCompany').val([""]).trigger('change');
        $("#TrackingNumber").val("");
        $("#expressTips").data("oid",oid).modal("show");
    }

    var doShipCommit = function () {
        var expressCode = $("#ExpressCompany").val();
        var expressName = $("#ExpressCompany").find("option:selected").text();
        var trackingNumber = $("#TrackingNumber").val();
        if ($.trim(expressCode) == "" || $.trim(trackingNumber) == "")
        {
            App.showTips('快递公司与运单号均为必填项！');
            return false;
        }
        var oid = $("#expressTips").data("oid");
        var data = { expressCode: expressCode, expressName: expressName, trackingNumber: trackingNumber, oid: oid };
        App.blockUI(pageContent, false);
        $.ajax({
            type: "POST",
            data: data,
            url: "/Gift/GiftOrder/confirmSend",
            success: function (res) {
                App.unblockUI(pageContent);
                if (res.success) {
                    App.showTips('操作成功');
                    $("#expressTips").modal("hide");
                    getList();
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

    var updateRemarks = function (oid, remarks) {
        if (remarks) {
            $("#remarks").val(decodeURIComponent(remarks))
        } else {
            $("#remarks").val("")
        }
        $("#remarksTips").data("oid", oid).modal("show")
    }

    var doUpdateRemarks = function () {
        var remarks = $("#remarks").val();
        var oid = $("#remarksTips").data("oid");
        var data = { remarks: remarks, oid: oid };
        $.ajax({
            type: "POST",
            data: data,
            url: "/Gift/GiftOrder/UpdateRemarks",
            success: function (res) {
                App.unblockUI(pageContent);
                if (res.success) {
                    App.showTips('操作成功');
                    $("#remarksTips").modal("hide");
                    getList();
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

    return {
        init: function () {
            handleForm();
            getList();
        },
        getList: getList,
        recordExport: recordExport,
        showRecordListLog: showRecordListLog,
        reSendCoupon:reSendCoupon,
        refundStock: refundStock,
        returnedBonus: returnedBonus,
        commonDeal: commonDeal,
        orderUpdate: orderUpdate,
        doShip: doShip,
        doShipCommit: doShipCommit,
        updateRemarks: updateRemarks,
        doUpdateRemarks: doUpdateRemarks
    };
}();