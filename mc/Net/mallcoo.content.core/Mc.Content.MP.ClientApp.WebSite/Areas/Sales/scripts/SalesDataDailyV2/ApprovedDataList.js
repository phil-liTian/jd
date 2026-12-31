var ApprovedSalesDataV2 = function () {

    var pageContent = $('#divList');

    var getList = function (pageIndex) {
        var postData = {
            pageIndex: pageIndex || 1,
            pageSize: 20,
            jsFunc: "ApprovedSalesDataV2.getList",
            mallId: $("#MallID").val(),
            shopId: $("#ShopID").val(),
            status: 1,
            startTime: $("#StartTime").val(),
            endTime: $("#EndTime").val(),
            incomeStartTime: $("#IncomeStartTime").val(),
            incomeEndTime: $("#IncomeEndTime").val(),
            createStartTime: $("#CreateStartTime").val(),
            createEndTime: $("#CreateEndTime").val(),
            shopGroupID: $("#ShopGroupID").val(),
            cashTypeID: $("#CashTypeID").val(),
            sortType: $("#SortType").val()
        }

        App.blockUI(pageContent, false);

        $.ajax({
            type: "POST",
            data: postData,
            async: false,
            url: "/Sales/SalesDataDailyV2/ApprovedDataListView",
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

    //导出
    var showExport = function () {

        var rqData = "mallID=" + $('#MallID').val();
        rqData += "&shopID=" + $("#ShopID").val();
        rqData += "&status=" + 1;
        rqData += "&createStartTime=" + $('#CreateStartTime').val();
        rqData += "&createEndTime=" + $('#CreateEndTime').val();
        rqData += "&incomeStartTime=" + $('#IncomeStartTime').val();
        rqData += "&incomeEndTime=" + $('#IncomeEndTime').val();
        rqData += "&shopGroupID=" + $("#ShopGroupID").val();
        rqData += "&cashTypeID=" + $("#CashTypeID").val();
        rqData += "&sortType=" + $("#SortType").val();
        rqData += "&" + Math.random();

        var pageContent = $('#divList').closest('.portlet');
        App.blockUI(pageContent, false);

        $.ajax({
            type: "GET",
            url: "/Sales/SalesDataDailyV2/ExportApprovedDataList?" + rqData,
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


        $("#ShopID").select2({
            placeholder: "请选择商户",
            minimumInputLength: 1,
            allowClear: true,
            ajax: {
                type: "POST",
                url: "/Service/GetShopList",
                dataType: 'json',
                data: function (term, page) {
                    return {
                        mallid: $("#MallID").val(),
                        name: term,
                        limit: 10,
                        isAllStatus:false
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
            /*    App.blockUI($('.modal-content'), false);*/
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
        showSalesDoc: showSalesDoc,
        showExport: showExport
    };
}();