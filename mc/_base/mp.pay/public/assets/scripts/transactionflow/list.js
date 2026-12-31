var List = function () {
    var inputmaskHMS = function (str) {
        if (str != undefined && str != "") {
            return str.replace(/h/g, '0').replace(/m/g, '0').replace(/s/g, '0');
        } else {
            return "";
        }
    };

    var declareDTime = function () {
        var startDate = $("#startTradeTime").val();
        var endDate = $("#endTradeTime").val();

        if (endDate != "" && startDate > endDate) {
            $("#divMsg").html("交易结束时间必须大于交易开始时间");
            $("#divTipsForm").modal('show');
            return false;
        }
        return true;
    }

    var dataExport = function () {
        if (declareDTime()) {
            var pageContent = $('#divList');
            App.blockUI(pageContent, false);

            var searchModel = {
                MallID: $("#hidmallID").val(),
                Channel: $("#sel_Channel").val(),
                PayTarget: $("#sel_PayTarget").val(),
                TradeType: $("#sel_TradeType").val(),
                StartTime: $("#startTradeTime").val(),
                EndTime: $("#endTradeTime").val()
            };

            $.ajax({
                type: "POST",
                data: JSON.stringify(searchModel),
                contentType: "application/json;charset=UTF-8",
                url: mpGlobalUtils.createRequestPath("/TransactionFlow/Export"),
                success: function (res) {
                    App.unblockUI(pageContent);
                    $("#divMsg").html(res.d.mess);
                    $("#divTipsForm").modal('show');
                },
                error: function () {
                    App.unblockUI(pageContent);
                }
            });
        }
    }

    var getlist = function (pageIndex, queryAmount) {
        if (declareDTime()) {
            var pageContent = $('#divList');
            App.blockUI(pageContent, false);

            queryAmount = queryAmount || false;
            var postData = {
                searchModel: {
                    MallID: $("#hidmallID").val(),
                    Channel: $("#sel_Channel").val(),
                    PayTarget: $("#sel_PayTarget").val(),
                    TradeType: $("#sel_TradeType").val(),
                    StartTime: $("#startTradeTime").val(),
                    EndTime: $("#endTradeTime").val()
                },
                jsFunc: "List.getlist",
                pageIndex: (pageIndex == null) ? 1 : pageIndex,
                pageSize: App.PageSize,
                queryAmount: queryAmount
            }

            $.ajax({
                type: "POST",
                data: JSON.stringify(postData),
                contentType: "application/json;charset=UTF-8",
                url: mpGlobalUtils.createRequestPath("/TransactionFlow/ListView"),
                success: function (res) {
                    App.unblockUI(pageContent);
                    if (res && res.m === 1) {
                        var list = res.d.List || [];
                        var appAccountListData = res.d.AppAccountList || [];
                        list.forEach(function (item) {
                            var appEntity = appAccountListData.find(function (x) { return x.ID == item.PayTarget; });
                            item.AppAccountName = appEntity ? appEntity.Name : '';
                        });
                        var data = {
                            dataList: list,
                            totalIncomeAmount: res.d.TotalIncomeAmount,
                            paymentAmount: res.d.PaymentAmount,
                            incomeAmount: res.d.IncomeAmount
                        };
                        mpGlobalUtils.renderNjkTemplate({
                            containerId: 'divList',
                            templateId: 'b-template',
                            data: data
                        });
                        if (queryAmount) {
                            var total = $("#subtotal").val() || 0;
                            var payed = $("#subpayed").val() || 0;
                            var subincome = $("#subincome").val() || 0;
                            $("#totalAmount").text(total);
                            $("#outAmount").text(payed);
                            $("#inAmount").text(subincome);
                        }
                        $("#pager").mcPager({
                            pageIndex: (pageIndex == null) ? 1 : pageIndex,
                            pageSize: App.PageSize,
                            totalPageCount: res.d.TotalCount || 0,
                            className: "pagination",
                            ajaxProviderFormat: "List.getlist({0})"
                        });
                    } else {
                        $('#divList').html("暂无数据");
                    }
                    $("#btnSearch").attr("disabled", false);
                },
                error: function () {
                    App.unblockUI(pageContent);
                    $("#btnSearch").attr("disabled", false);
                }
            });
        }
    }

    var handForm = function () {
        Inputmask("hh:mm:ss").mask($(".inputmask"));

        $(".startForm_Date").datepicker({
            autoclose: true,
            format: 'yyyy-mm-dd',
            clearBtn: true,
            language: 'cn'
        });

        $(".endForm_Date").datepicker({
            autoclose: true,
            format: 'yyyy-mm-dd',
            clearBtn: true,
            language: 'cn'
        });

        $("#btnSearch").click(function () {
            $("#btnSearch").attr("disabled", true);
            getlist(1, true);
        });

        $(document).delegate("#btnExport", "click", function () {
            dataExport();
        });
    }

    return {
        init: function () {
            handForm();
            $("#btnSearch").click();
        },
        getlist: getlist
    }
}();
