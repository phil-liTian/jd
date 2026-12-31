var SalesDataV2 = function () {

    var pageContent = $('#divList');

    var getList = function (pageIndex) {
        var _pageIndex = pageIndex || 1;
        var postData = {
            pageIndex: _pageIndex,
            pageSize: 20,
            jsFunc: "SalesDataV2.getList",
            mallId: $("#MallID").val(),
            shopId: $("#ShopID").val(),
            status: $("#ApproveStatus").val(),
            incomeStartTime: $("#IncomeStartTime").val(),
            incomeEndTime: $("#IncomeEndTime").val(),
            createStartTime: $("#CreateStartTime").val(),
            createEndTime: $("#CreateEndTime").val(),
            shopGroupID: $("#ShopGroupID").val(),
        }

        App.blockUI(pageContent, false);
        $("#hidPageIndex").val(_pageIndex);
        $.ajax({
            type: "POST",
            data: postData,
            async: false,
            url: "/Sales/SalesDataDailyV2/DataListView",
            success: function (res) {
                App.unblockUI(pageContent);

                if (res != null && res != "") {
                    $("#divList").html(res);
                }
                //fixedTableColumn();
            },
            error: function (res) {
                App.unblockUI(pageContent);
                App.showTips('操作失败，请重试！');
            }
        });

    };

    var deleteSalesData = function (shopId,incomeDate) {
        if (confirm("将删除所选商户当天所有销售数据，是否继续？")) {
            App.blockUI(pageContent, false);
            $.ajax({
                url: "/Sales/SalesDataDaily/DataDelete",
                data: { mallId: $("#MallID").val(), shopId: shopId, incomeDate: incomeDate },
                type: "POST",
                success: function (result) {
                    App.unblockUI(pageContent);
                    if (result && result.success) {
                        App.showTips('删除成功,请联系商户重新上传');
                        getList(Number($("#hidPageIndex").val()));
                        //window.location.reload();
                    }
                    else {
                        App.showTips('操作失败，请重试！');
                    }
                },
                error: function () {
                    App.unblockUI(pageContent);
                    App.showTips('操作失败，请重试！');
                }
            });
        };
    };

    //显示销售表单
    var showSalesDoc = function (id) {
        $.ajax({
            type: "POST",
            data: { mallId: $("#MallID").val(), Id: id },
            async: false,
            url: "/Sales/SalesDataDaily/GetSalesOrder",
            success: function (res) {
                var arr = [];
                if (res.code != 1) {
                    App.showTips(res.msg);
                    return;
                }
                if (res.data == null) {
                    App.showTips("暂无销售单！");
                    return;
                }
                else {
                    for (var i = 0; i < res.data.length; i++) {
                        arr.push(res.data[i]);
                    }
                    //图片处理
                    var MCore = new map_core({ box: $('#svgFrame') });
                    MCore.showModalData(arr);
                }
            }
        });
    }


    //审核弹出
    var sid = 0;
    var incomeDate = "";
    var showApprove = function (shopId, date) {
        sid = shopId;
        incomeDate = date;
        $('#divApprove').modal("show");
    }

    var showReason = function (reason) {
        $("#ShowReason").val(reason);
        $('#divShowReason').modal("show");
    }
    //Save
    var saveApprove=function () {
        var status=parseInt($("#radioApproveStatus .radio .checked>input").val());
        var reason=$("#Reason").val();
        if(status==2 && reason==""){
            App.showTips('请填写驳回原因');
            return false;
        }
        if(status!=2){
            reason="";
        }

        var req = {
            mallId: $("#MallID").val(),
            shopId:sid,
            incomeDate: incomeDate,
            status:status,
            reason:reason
        };

        $.ajax({
            type: "POST",
            data: req,
            async: false,
            url: "/Sales/SalesDataDailyV2/Approve",
            success: function (res) {
                if (res != null && res != "" && res.success) {
                    App.showTips("操作成功",2500, function () {
                        $('#divApprove').modal("hide");
                        getList(Number($("#hidPageIndex").val()));
                    });
                } else {
                    App.showTips(res.Message);
                }
            },
            error: function (res) {
                App.showTips('操作失败，请重试！');
            }
        });
    }

    //导出
    var showExport = function () {

        var rqData = "mallID=" + $('#MallID').val();
        rqData += "&shopID=" + $("#ShopID").val();
        rqData += "&status=" + $("#ApproveStatus").val();
        rqData += "&createStartTime=" + $('#CreateStartTime').val();
        rqData += "&createEndTime=" + $('#CreateEndTime').val();
        rqData += "&incomeStartTime=" + $('#IncomeStartTime').val();
        rqData += "&incomeEndTime=" + $('#IncomeEndTime').val();
        rqData += "&shopGroupID=" + $("#ShopGroupID").val();
        rqData += "&" + Math.random();

        var pageContent = $('#divList').closest('.portlet');
        App.blockUI(pageContent, false);

        $.ajax({
            type: "GET",
            url: "/Sales/SalesDataDailyV2/ExportSalesDataDailyV2List?" + rqData,
            timeout: 2000,
            success: function (res) {
                App.unblockUI(pageContent);
                $("#divMsg").html(res.mess);
                $("#divTipsForm").modal('show');
            },
            complete: function (XMLHttpRequest, status) { //请求完成后最终执行参数
                if (status == 'timeout') {//超时,status还有success,error等值的情况
                    App.unblockUI(pageContent);
                    $("#divMsg").html("请等待一段时间后去下载中心下载");
                    $("#divTipsForm").modal('show');
                }
            },
            error: function (res) {
                //alert("发生错误，导出失败！");
            }
        });

    }

    var handleForm = function () {
        $(".form_datetime").datepicker({
            autoclose: true,
            format: 'yyyy-mm-dd',
            pickerPosition: 'bottom-left',
            //todayBtn: true,
            //minuteStep: 1,
            clearBtn: true,
            language: 'cn'
        });

        $('#Keyword').keypress(function (e) {
            if (e.which == 13) {
                getList();
            }
        });

        $("#btnSearch").click(function () {
            getList();
        });

        //审核
        $("#radioApproveStatus input[type='radio']").click(function () {
            if ($(this).val() == 2) {
                $("#divReason").show();
            } else {
                $("#divReason").hide();
            }
        });

        $("#btnSave").click(function () {
            saveApprove();
        });


        $("#ShopID").select2({
            placeholder: "请选择商户",
            minimumInputLength: 1,
            allowClear: true,
            ajax: {
                type: "POST",
                url: "/Service/GetShopListV2",
                dataType: 'json',
                data: function (term, page) {
                    return {
                        mallid: $("#MallID").val(),
                        name: term,
                        limit: 10
                    };
                },
                results: function (data, page) {
                    return {
                        results: data.shops
                    };
                }
            },
            id: function (obj) {
                return obj.ID;
            },
            formatResult: function (shop) {
                var folder, markup;
                folder = "mc";
                markup = "<table class='movie-result'><tr><td valign='top'><h5 style='margin-left:5px;'>"+ shop.ID + "-"  + shop.Name + "</h5></td></tr></table>";
                return markup;
            },
            formatSelection: function (shop) {
                //App.blockUI($('.modal-content'), false);
                $('#ShopName').val(shop.Name);
                return shop.Name;
            },
            dropdownCssClass: "bigdrop",
            escapeMarkup: function (m) {
                return m;
            }
        });
    }

    return {
        init: function () {
            handleForm();
            getList();
        },
        getList: getList,
        deleteSalesData: deleteSalesData,
        showSalesDoc: showSalesDoc,
        showApprove: showApprove,
        saveApprove: saveApprove,
        showReason: showReason,
        showExport: showExport
    };
}();