var SalesData = function () {

    var pageContent = $('#divList');

    var sortBy = "";
    var getList = function (pageIndex) {

        if ($("#ShopID").val() == "")
        {
            alert("请选择商户");
            return;
        }

        var startTime = $("#StartTime").val();
        var endTime = $("#EndTime").val();
        var publishStartDate = new Date(startTime);
        var publishEndDate = new Date(endTime);
        var c = publishStartDate.dateDiff('m', publishEndDate);
        if (c >= 1) {
            App.showTips('只能查看1个月的销售数据；');
            return false;
        }

        var postData = {
            pageIndex: pageIndex || 1,
            pageSize: 10,
            jsFunc: "SalesData.getList",
            mallId: $("#MallID").val(),
            shopId: $("#ShopID").val(),
            shopName: $("#ShopName").val(),
            startTime: startTime,
            endTime: endTime,
        }

        App.blockUI(pageContent, false);

        $.ajax({
            type: "POST",
            data: postData,
            async: false,
            url: "/Sales/SalesData/ListView",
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

    var deleteSalesData = function (shopId,incomeDate) {
        if (confirm("将删除所选商户当天所有销售数据，是否继续？")) {
            App.blockUI(pageContent, false);
            $.ajax({
                url: "/Sales/SalesData/Delete",
                data: { mallId:$("#MallID").val(),shopId: shopId, incomeDate: incomeDate },
                type: "POST",
                success: function (result) {
                    App.unblockUI(pageContent);
                    if (result && result.success) {
                        App.showTips('删除成功,请联系商户重新上传');
                        getList();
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

    var updateSalesDataRecord = function () {
        App.blockUI(pageContent, false);
        $.ajax({
            url: "/Sales/SalesData/UpdateSalesDataRecordV2",
            type: "POST",
            success: function (result) {
                App.unblockUI(pageContent);
                if (result && result.success) {
                    App.showTips('同步成功');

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

    //导出
    var showExport = function () {

        var rqData = "mallID=" + $('#MallID').val();
        rqData += "&startTime=" + $('#StartTime').val();
        rqData += "&endTime=" + $('#EndTime').val();
        rqData += "&shopID=" + $('#ShopID').val();
        rqData += "&" + Math.random();

        var pageContent = $('#divList').closest('.portlet');
        App.blockUI(pageContent, false);

        $.ajax({
            type: "GET",
            url: "/Sales/SalesData/ExportSalesData?" + rqData,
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


        $("#ShopID").select2({
            placeholder: "请选择商户",
            minimumInputLength: 1,
            allowClear:true,
            ajax: {
                type: "POST",
                url: "/Service/GetShopList",
                dataType: 'json',
                data: function (term, page) {
                    return {
                        mallid: $("#MallID").val(),
                        name: term,
                        limit: 10,
                        isNormal: false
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
                markup = "<table class='movie-result'><tr><td valign='top'><h5 style='margin-left:5px;'>"  + shop.Name + "</h5></td></tr></table>";
                return markup;
            },
            formatSelection: function (shop) {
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
        },
        getList: getList,
        deleteSalesData: deleteSalesData,
        showExport: showExport,
        updateSalesDataRecord: updateSalesDataRecord
    };
}();