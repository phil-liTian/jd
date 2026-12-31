var List = function () {
    var form = $('#formInfo');

    //搜索
    var searchData = function (pageIndex) {
        pageIndex = pageIndex || 1;

        var rqData = "taskID=" + $('#TaskID').val().trim();
        rqData += "&mallid=" + $('#MallID').val();
        rqData += "&pageIndex=" + pageIndex;
        rqData += "&pageSize=" + 20;
        rqData += "&jsfunc=searchData";

        var pageContent = $('#list').closest('.portlet');
        App.blockUI(pageContent, false);

        $.ajax({
            type: "POST",
            data: rqData,
            url: "/ConsumeAudit/ConsumeBonusAuditRecordListView?groupID=" + App.getQueryStringByName('groupID'),
            success: function (res) {
                App.unblockUI(pageContent);

                if (res != null && res != "") {
                    $('#list').html(res);
                }
                fixedTableColumn();
            },
            error: function (res) {
                App.unblockUI(pageContent);

                App.showTips('操作失败，请重试!');
            }
        });

        return false;
    };

    //查看消费图片
    var showConsPhoto = function (src) {
        $("#divConsPhoto").modal('show');
        $("#consPhotoImg").attr("src", src);
    };

    //查看消费积分详情
    var conBonusDetail = function (id) {
        var data = {
            id: id,
            mallID:$("#MallID").val()
        };

        $("#lbCardNo").text("");
        $("#lbMobile").text("");
        $("#lbDeviceID").text("");
        $("#lbPayType").text("");
        $("#lbOrderTotalAmount").text("");
        $("#lbPromotionTotalAmount").text("");
        $("#lbDesc").text("");
        $("#lbAuditor").text("");
        $("#divConsumePayDetail table tbody tr").remove();
        $("#divConsumePromotionDetail table tbody tr").remove();

        var pageContent = $('#list').closest('.portlet');
        App.blockUI(pageContent, false);

        $.ajax({
            type: "POST",
            data: data,
            url: "/ConsumeAudit/GetConsBonusHistoryByID",
            success: function (res) {
                App.unblockUI(pageContent);
                if (res.data != null && res.data != "") {
                    if (!isNullOrEmpty(res.data.CardNo)) {
                        $("#lbCardNo").text(res.data.CardNo);
                    }
                    if (!isNullOrEmpty(res.data.Mobile)) {
                        $("#lbMobile").text(res.data.Mobile);
                    }
                    if (!isNullOrEmpty(res.data.DeviceID)) {
                        $("#lbDeviceID").text(res.data.DeviceID);
                    }
                    if (!isNullOrEmpty(res.data.PayType) && res.data.PayType != 0) {
                        var payTypeObj = consumePayList.find(t => t.Key == res.data.PayType);
                        if (payTypeObj != null && payTypeObj != undefined) {
                            $("#lbPayType").text(payTypeObj.Value);
                        }
                    }
                    if (!isNullOrEmpty(res.data.OrderTotalAmount)) {
                        $("#lbOrderTotalAmount").text(res.data.OrderTotalAmount);
                    }
                    if (!isNullOrEmpty(res.data.PromotionTotalAmount)) {
                        $("#lbPromotionTotalAmount").text(res.data.PromotionTotalAmount);
                    }
                    if (!isNullOrEmpty(res.data.Desc)) {
                        $("#lbDesc").text(res.data.Desc);
                    }
                    if (!isNullOrEmpty(res.data.Auditor)) {
                        $("#lbAuditor").text(res.data.Auditor);
                    }
                    if (res.data.ConsumePayList != null && res.data.ConsumePayList.length > 0) {
                        var payTr = "";
                        for (var i = 0; i < res.data.ConsumePayList.length; i++) {
                            var consPay = res.data.ConsumePayList[i];
                            var payTypeObj = consumePayList.find(t => t.Key == consPay.PayType);
                            var payTypeName = "";
                            if (payTypeObj != null && payTypeObj != undefined) {
                                payTypeName = payTypeObj.Value;
                            }
                            payTr += "<tr><td>" + payTypeName + "</td><td>" + consPay.Amount + "</td><td>" + consPay.PayNo +"</td></tr>";
                        }
                        $("#divConsumePayDetail table tbody").append(payTr);
                    }
                    if (res.data.ConsumePromotionList != null && res.data.ConsumePromotionList.length > 0) {
                        var promotionTr = "";
                        for (var i = 0; i < res.data.ConsumePromotionList.length; i++) {
                            var consPromotion = res.data.ConsumePromotionList[i];
                            var proTypeObj = consumePromotionTypeList.find(t => t.Key == consPromotion.PayType);
                            var proTypeName = "";
                            if (proTypeObj != null && proTypeObj != undefined) {
                                proTypeName = proTypeObj.Value;
                            }
                            promotionTr += "<tr><td>" + proTypeName + "</td><td>" + consPromotion.Desc + "</td><td>" + consPromotion.Amount + "</td></tr>";
                        }
                        $("#divConsumePromotionDetail table tbody").append(promotionTr);
                    }
                    $("#divConsBonusHistoryInfo").modal('show');
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);
                App.showTips('操作失败，请重试!');
            }
        });
    };

    //处理表单
    var handleForm = function () {
        //查询
        $('#btnSearch').click(function () {
            searchData();
        });

        //展开消费积分审计商户信息
        $('#btnShowShopInfo').click(function () {
            $("#divAuditShopInfo").modal('show');
        });

        //导出数据
        $('#exporExcel').click(function () {
            $("#divExportTipsForm").modal('show');
        });
        $('#btnExportCancel').click(function () {
            $("#divExportTipsForm").modal("hide");
        });
    }
    var ExporExcel = {
        init: function () {
            $('#btnExportOK').click(function () {
                ExporExcel.Expor();
            });
        },
        Expor: function () {
            var rqData = "taskID=" + $('#TaskID').val().trim();
            rqData += "&mallid=" + $('#MallID').val();
            rqData += "&jsfunc=searchData";
            rqData += "&exportCount=" + $(":radio[name='exportCount']:checked").val();

            var pageContent = $('#list').closest('.portlet');
            $.ajax({
                type: "GET",
                //data: rqData,
                url: "/ConsumeAudit/ConsBonusAuditRecordExpor?" + rqData,
                timeout: 2000,
                success: function (res) {
                    App.unblockUI(pageContent);
                    $("#divExporExcelMsg").html(res.mess);
                    $("#divExporExcel").modal('show');
                },
                complete: function (XMLHttpRequest, status) { //请求完成后最终执行参数
                    if (status == 'timeout') {//超时,status还有success,error等值的情况
                        App.unblockUI(pageContent);
                        $("#divExporExcelMsg").html("请等待一段时间后去下载中心下载");
                        $("#divExporExcel").modal('show');
                    }
                },
                error: function (res) {
                    //alert("发生错误，导出失败！");
                }
            });
        }
    }

    return {
        init: function () {
            handleForm();
            searchData();
            ExporExcel.init();
            window.searchData = searchData;
            window.conBonusDetail = conBonusDetail;
            window.showConsPhoto = showConsPhoto;
        }
    };
}();